using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Ardalis.Result;
using Forumz.Localization;
using Forumz.Models;
using Localize;

namespace Forumz.Tests;

public sealed class LocalizationTests
{
    [Fact]
    public void Every_culture_covers_the_catalog()
    {
        var keys = CatalogKeys();
        Assert.NotEmpty(keys);

        var packs = typeof(ForumzStrings).Assembly.GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToList();

        Assert.Equal(25, packs.Count);
        var invariant = packs.Single(pack => string.IsNullOrEmpty(pack.CultureCode));
        var english = packs.Single(pack => pack.CultureCode == "en");

        foreach (string key in keys)
        {
            Assert.False(string.IsNullOrWhiteSpace(invariant.LocalizedStrings[key]));
            Assert.Equal(invariant.LocalizedStrings[key], english.LocalizedStrings[key]);
        }

        foreach (var pack in packs)
        {
            foreach (string key in keys)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? text), $"{pack.CultureCode ?? "invariant"} {key}");
                Assert.False(string.IsNullOrWhiteSpace(text));
                Assert.Equal(Placeholders(invariant.LocalizedStrings[key]), Placeholders(text!));
            }
        }

        string Text(string culture, string key)
        {
            return packs.Single(pack => pack.CultureCode == culture).LocalizedStrings[key];
        }

        Assert.Equal("Enregistrer", Text("fr-FR", ForumzStrings.Common.Save));
        Assert.Equal("Sauvegarder", Text("fr-CA", ForumzStrings.Common.Save));
        Assert.Equal("Beitrag", Text("de-DE", ForumzStrings.Common.Post));
        Assert.Equal("Artikel", Text("de-AT", ForumzStrings.Common.Post));
        Assert.Equal("Eliminar", Text("es-ES", ForumzStrings.Common.Delete));
        Assert.Equal("Borrar", Text("es-MX", ForumzStrings.Common.Delete));
        Assert.Equal("Salvar", Text("pt-BR", ForumzStrings.Common.Save));
        Assert.Equal("Guardar", Text("pt-PT", ForumzStrings.Common.Save));
        Assert.Equal("保存", Text("zh-Hans", ForumzStrings.Common.Save));
        Assert.Equal("儲存", Text("zh-Hant", ForumzStrings.Common.Save));
    }

    [Fact]
    public async Task Blank_subject_follows_the_ui_culture()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
            using var database = new TestForumDatabase();
            var user = new TestUser { Administrator = true };
            var service = ForumHarness.Create(database, user);
            int groupId = (await service.SaveGroupAsync(new SaveForumGroupRequest(null, "General", 1))).Value;
            int forumId = (await service.SaveForumAsync(new SaveForumRequest(null, groupId, "Chat", string.Empty, 1))).Value;

            var created = await service.CreateTopicAsync(new CreateTopicRequest(forumId, "   ", "Hello"), null);

            Assert.Equal(ResultStatus.Invalid, created.Status);
            Assert.Equal("Donnez un objet au sujet.", created.ValidationErrors.Single().ErrorMessage);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private static List<string> CatalogKeys() =>
        typeof(ForumzStrings).GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToList();

    private static List<string> Placeholders(string text) =>
        Regex.Matches(text, @"\{(\d+)").Select(match => match.Groups[1].Value).ToList();
}