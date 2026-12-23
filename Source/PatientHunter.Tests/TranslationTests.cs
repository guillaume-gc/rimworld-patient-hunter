using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace PatientHunter.Tests;

// The game shows the name of a text that is missing, or its English version, without any error. The project file copies
// the languages and the mod's sources next to the tests.
public partial class TranslationTests
{
    private const string ReferenceLanguage = "English";

    private static readonly string LanguagesFolder = Path.Combine(AppContext.BaseDirectory, "Languages");
    private static readonly string SourcesFolder = Path.Combine(AppContext.BaseDirectory, "ModSources");

    public static TheoryData<string> OtherLanguages =>
        new(Directory.GetDirectories(LanguagesFolder)
            .Select(folder => Path.GetFileName(folder)!)
            .Where(language => language != ReferenceLanguage));

    [Fact]
    public void EveryTextUsedByTheCode_Exists()
    {
        Assert.Empty(KeysUsedByTheCode().Except(Texts(ReferenceLanguage).Keys));
    }

    [Fact]
    public void EveryText_IsUsedByTheCode()
    {
        Assert.Empty(Texts(ReferenceLanguage).Keys.Except(KeysUsedByTheCode()));
    }

    [Theory]
    [MemberData(nameof(OtherLanguages))]
    public void EveryLanguage_HasTheSameTexts(string language)
    {
        Assert.Equal(Texts(ReferenceLanguage).Keys.Order(), Texts(language).Keys.Order());
    }

    [Theory]
    [MemberData(nameof(OtherLanguages))]
    public void EveryLanguage_UsesTheSameParameters(string language)
    {
        Dictionary<string, string> translations = Texts(language);
        foreach ((string key, string text) in Texts(ReferenceLanguage))
        {
            Assert.True(Parameters(text).SetEquals(Parameters(translations[key])), $"{key} uses other parameters.");
        }
    }

    private static HashSet<string> KeysUsedByTheCode() =>
        Directory.GetFiles(SourcesFolder, "*.cs", SearchOption.AllDirectories)
            .SelectMany(file => KeyInCode().Matches(File.ReadAllText(file)))
            .Select(match => match.Groups[1].Value)
            .ToHashSet();

    // Fails when a text is defined twice, or is empty.
    private static Dictionary<string, string> Texts(string language)
    {
        var texts = new Dictionary<string, string>();
        foreach (string file in Directory.GetFiles(Path.Combine(LanguagesFolder, language), "*.xml", SearchOption.AllDirectories))
        {
            foreach (XElement text in XDocument.Load(file).Root!.Elements())
            {
                Assert.False(string.IsNullOrWhiteSpace(text.Value), $"{text.Name} is empty in {language}.");
                Assert.True(texts.TryAdd(text.Name.LocalName, text.Value), $"{text.Name} is defined twice in {language}.");
            }
        }

        Assert.NotEmpty(texts);
        return texts;
    }

    private static HashSet<string> Parameters(string text) =>
        Parameter().Matches(text).Select(match => match.Value).ToHashSet();

    [GeneratedRegex("""
                    "(PatientHunter\.[A-Za-z.]+)"
                    """)]
    private static partial Regex KeyInCode();

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex Parameter();
}
