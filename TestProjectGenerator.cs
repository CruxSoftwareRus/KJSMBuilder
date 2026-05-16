using System.Text.Json;

namespace KJSMBuilder {
	public static class TestProjectGenerator {
		public static void GenerateTestProject(string OutputPath) {
			KJSMProject project = new() {
                Name = "Cruxdustry",
                SystemName = "cruxdustry",
                AuthorName = "Volvox",
                MCVersion = "1.20"
            };

			AddonItem item1 = new() {
				SystemName = "new_item_1",
                DisplayName = "New Item 1",
                TextureName = "item1",
				MaxInStack = 64,
				IsGlowing = false,
				Rarity = Rarity.common
			};

			AddonItem item2 = new() {
				SystemName = "new_item_2",
                DisplayName = "New Item 2",
                TextureName = "item2",
				Tooltip = "Cool KubeJS item maded with KubeJS Maker!",
				MaxInStack = 32,
				IsGlowing = false,
                Rarity = Rarity.uncommon
            };

			AddonItem item3 = new() {
				SystemName = "new_item_3",
				DisplayName = "New Item 3",
				TextureName = "item3",
				MaxInStack = 64,
				IsGlowing = true,
                Rarity = Rarity.epic
            };

			project.AddonItems.Add(item1);
			project.AddonItems.Add(item2);
			project.AddonItems.Add(item3);

			File.WriteAllText(OutputPath, JsonSerializer.Serialize<KJSMProject>(project));
		}
	}
}