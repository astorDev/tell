using Superpower;

namespace Tell.Playground;

[TestClass]
public class RecipeRunnerTests
{
    [TestMethod]
    public void Basic()
    {
        var recipeString = 
"""
    dotnet run --environment $(ENV)
""";

        var recipe = Recipe.Parser.Parse(recipeString);
        var interpolated = recipe.ToCommandString(new Dictionary<string, string> { ["ENV"] = "Development" });

        Console.WriteLine(interpolated);
    }

    [TestMethod]
    public void MaterializedReplacementsAlwaysContainMake()
    {
        var replacements = Array.Empty<Replacement>();
        var result = replacements.Materialize();
        result["MAKE"].ShouldBe("tell");
    }

    [TestMethod]
    public void MaterializedReplacementsOverrideMakeAssignment()
    {
        var makefile = Makefile.Parse("MAKE = make\nrun:\n\t$(MAKE) build\n");
        var settings = ReplacementSettings.AllFor(makefile.FirstRule);
        var replacements = settings.Select(setting => new Replacement(setting.OriginalIdentifier, setting.DefaultValue));
        replacements.Materialize()["MAKE"].ShouldBe("tell");
    }

    [TestMethod]
    public void MaterializedReplacementsOverrideMakeArgument()
    {
        Replacement[] replacements = [new("MAKE", [RecipeFragment.FromLiteral("make")])];
        var result = replacements.Materialize();
        var recipe = Recipe.Parser.Parse("\t$(MAKE) build\n");
        var command = recipe.ToCommandString(result);
        command.ShouldBe("tell build");
    }
}