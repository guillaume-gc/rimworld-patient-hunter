using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace PatientHunter.DevTools;

// Fills or empties the weapons of hunters, for the ammunition mods that this mod supports. Each one is recognized
// by the comp it adds to weapons: without any of them, as in the vanilla game, nothing is done.
public static class HunterAmmunition
{
    // Combat Extended's magazines are small: hunters also carry a reserve of this many magazines.
    private const int ReserveMagazines = 3;

    // The reserve for weapons without a magazine, such as bows.
    private const int ReserveWithoutMagazine = 30;

    // What LeaveFewShots leaves in a weapon: enough to start a hunt, not to finish it.
    private const int FewShots = 2;

    // Combat Extended is not referenced by the build, so its comp is read by reflection. Null without that mod.
    private static readonly Type CombatExtendedComp = GenTypes.GetTypeInAnyAssembly("CombatExtended.CompAmmoUser");

    public static bool UsesCombatExtended => CombatExtendedComp != null;

    // Whether an ammunition mod makes this weapon use ammunition.
    public static bool IsUsedBy(string weaponDefName)
    {
        ThingDef weaponDef = DefDatabase<ThingDef>.GetNamedSilentFail(weaponDefName);
        return weaponDef != null && weaponDef.comps.Exists(comp =>
            typeof(CompApparelReloadable).IsAssignableFrom(comp.compClass)
            || (CombatExtendedComp != null && CombatExtendedComp.IsAssignableFrom(comp.compClass)));
    }

    // Returns whether the hunter's equipped weapon, or their reserve, needed ammunition.
    public static bool Refill(Pawn hunter)
    {
        ThingWithComps weapon = hunter.equipment?.Primary;
        if (weapon == null)
        {
            return false;
        }

        ThingComp combatExtendedComp = FindCombatExtendedComp(weapon);
        return combatExtendedComp != null
            ? RefillCombatExtended(hunter, combatExtendedComp)
            : RefillReloadable(weapon.GetComp<CompApparelReloadable>());
    }

    // Leaves only a few shots in the hunter's weapon, and nothing in reserve.
    public static void LeaveFewShots(Pawn hunter)
    {
        ThingWithComps weapon = hunter.equipment?.Primary;
        if (weapon == null)
        {
            return;
        }

        ThingComp combatExtendedComp = FindCombatExtendedComp(weapon);
        if (combatExtendedComp != null)
        {
            LeaveFewShotsCombatExtended(hunter, combatExtendedComp);
            return;
        }

        CompApparelReloadable reloadable = weapon.GetComp<CompApparelReloadable>();
        if (reloadable == null)
        {
            return;
        }

        for (int shots = reloadable.RemainingCharges; shots > FewShots; shots--)
        {
            reloadable.UsedOnce();
        }

        // Yayo's Combat 3 reloads from the inventory.
        RemoveFromInventory(hunter, reloadable.AmmoDef);
    }

    private static ThingComp FindCombatExtendedComp(ThingWithComps weapon) =>
        CombatExtendedComp == null
            ? null
            : weapon.AllComps.Find(comp => CombatExtendedComp.IsInstanceOfType(comp));

    private static void LeaveFewShotsCombatExtended(Pawn hunter, ThingComp comp)
    {
        PropertyInfo shotsInMagazine = AccessTools.Property(CombatExtendedComp, "CurMagCount");
        PropertyInfo selectedAmmo = AccessTools.Property(CombatExtendedComp, "SelectedAmmo");
        if (shotsInMagazine == null || selectedAmmo == null)
        {
            WarnCombatExtendedChanged();
            return;
        }

        shotsInMagazine.SetValue(comp, Mathf.Min(FewShots, (int)shotsInMagazine.GetValue(comp)));
        RemoveFromInventory(hunter, selectedAmmo.GetValue(comp) as ThingDef);
    }

    private static void RemoveFromInventory(Pawn hunter, ThingDef ammunitionDef)
    {
        int count = ammunitionDef == null ? 0 : hunter.inventory?.Count(ammunitionDef) ?? 0;
        if (count > 0)
        {
            hunter.inventory.RemoveCount(ammunitionDef, count);
        }
    }

    private static void WarnCombatExtendedChanged() =>
        Log.Warning("[Patient Hunter] Combat Extended has changed: the test tools cannot change its ammunition.");

    // Yayo's Combat 3 gives weapons the game's own reloadable comp, empty when a weapon is made during a game.
    private static bool RefillReloadable(CompApparelReloadable reloadable)
    {
        // ReloadFrom needs a wearer. The game only finds one for apparel, and Yayo's Combat 3 adds equipped weapons.
        if (reloadable?.Wearer == null)
        {
            return false;
        }

        int ammunitionNeeded = reloadable.MaxAmmoNeeded(allowForcedReload: true);
        if (ammunitionNeeded <= 0)
        {
            return false;
        }

        Thing ammunition = ThingMaker.MakeThing(reloadable.AmmoDef);
        ammunition.stackCount = ammunitionNeeded;
        reloadable.ReloadFrom(ammunition);
        return true;
    }

    // Fills the magazine with the selected ammunition, then completes the reserve in the hunter's inventory.
    private static bool RefillCombatExtended(Pawn hunter, ThingComp comp)
    {
        PropertyInfo useAmmo = AccessTools.Property(CombatExtendedComp, "UseAmmo");
        PropertyInfo selectedAmmo = AccessTools.Property(CombatExtendedComp, "SelectedAmmo");
        PropertyInfo hasMagazine = AccessTools.Property(CombatExtendedComp, "HasMagazine");
        PropertyInfo fullMagazine = AccessTools.Property(CombatExtendedComp, "FullMagazine");
        PropertyInfo ammunitionPerMagazine = AccessTools.Property(CombatExtendedComp, "MagAmmoCount");
        MethodInfo fillMagazine = AccessTools.Method(CombatExtendedComp, "ResetAmmoCount");
        if (useAmmo == null || selectedAmmo == null || hasMagazine == null || fullMagazine == null
            || ammunitionPerMagazine == null || fillMagazine == null)
        {
            WarnCombatExtendedChanged();
            return false;
        }

        // False when Combat Extended's ammunition setting is off.
        if (!(bool)useAmmo.GetValue(comp) || selectedAmmo.GetValue(comp) is not ThingDef ammunitionDef)
        {
            return false;
        }

        bool refilled = false;
        int reserve = ReserveWithoutMagazine;
        if ((bool)hasMagazine.GetValue(comp))
        {
            if (!(bool)fullMagazine.GetValue(comp))
            {
                fillMagazine.Invoke(comp, [ammunitionDef]);
                refilled = true;
            }

            reserve = Mathf.Max(1, (int)ammunitionPerMagazine.GetValue(comp)) * ReserveMagazines;
        }

        if (hunter.inventory == null)
        {
            return refilled;
        }

        int ammunitionNeeded = reserve - hunter.inventory.Count(ammunitionDef);
        if (ammunitionNeeded > 0)
        {
            Thing ammunition = ThingMaker.MakeThing(ammunitionDef);
            ammunition.stackCount = ammunitionNeeded;
            refilled |= hunter.inventory.innerContainer.TryAdd(ammunition);
        }

        return refilled;
    }
}
