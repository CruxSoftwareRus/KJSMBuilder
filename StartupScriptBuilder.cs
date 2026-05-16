using System.Text;

namespace KJSMBuilder {
	static class StartupScriptBuilder {
		//in startup script we registering items, blocks
		public static void BuildStartupScript() {
			Console.WriteLine("Startup script build started");
			Console.WriteLine("Item building...");

			List<string> FileData = [];

			FileData.Add("StartupEvents.registry('item', event => {");

			foreach (AddonItem item in GlobalData.Project.AddonItems) {
				FileData.Add($"\n\t{ItemBuilder.BuildItem(item)}");
			}

			FileData.Add("\n})");
			FileData.Add("\n");
			FileData.Add("StartupEvents.registry('block', event => {");

			foreach (AddonBlock block in GlobalData.Project.AddonBlocks) {
				FileData.Add($"\n\t{BlockBuilder.BuildBlock(block)}");
			}

            FileData.Add("\n})");

            Console.WriteLine($"Writing {GlobalData.Project.SystemName}_startup.js file");
			FileStream StartupScriptFile = File.OpenWrite($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/startup_scripts/{GlobalData.Project.SystemName}_startup.js");

			foreach (string row in FileData) {
                byte[] RowData = Encoding.UTF8.GetBytes(row);
                StartupScriptFile.Write(RowData);
            }

			StartupScriptFile.Close();
		}
	}
}