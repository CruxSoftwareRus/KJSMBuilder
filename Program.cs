using System.Text.Json;

namespace KJSMBuilder {
	internal class Program {
		static void Main(string[] args) {
			//TestProjectGenerator.GenerateTestProject("C:/Users/andre/Desktop/TestProject.kjsm");
			//return;

			if (args.Length != 1) return; // Exit program if no params
			GlobalData.Links.ProjectFilePath = args[0];
			var path = Path.GetDirectoryName(args[0]);
			if (path is not null) {
				GlobalData.Links.ProjectRootPath = path;
            }

			Console.WriteLine($"Preparing build project {GlobalData.Links.ProjectFilePath}");

			if (!File.Exists(GlobalData.Links.ProjectFilePath)) {
				Console.WriteLine("File doesn't exists");
				return;
			}
			if (Path.GetExtension(GlobalData.Links.ProjectFilePath) != ".kjsm") {
				Console.WriteLine("Incorrect file extension");
				return;
			}

			var jsonDeserialized = JsonSerializer.Deserialize<KJSMProject>(File.ReadAllText(GlobalData.Links.ProjectFilePath));
			if (jsonDeserialized is not null) {
				GlobalData.Project = jsonDeserialized;
            }


			if (!Directory.Exists($"{GlobalData.Links.ProjectRootPath}/Assets")) {
				Console.WriteLine("WARN: Assets folder doesn't exists and will be created automaticly");
				Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Assets");
			}

			if (Directory.Exists($"{GlobalData.Links.ProjectRootPath}/Build")) {
				Console.WriteLine("Deleting previous build");
				Directory.Delete($"{GlobalData.Links.ProjectRootPath}/Build", true);
			}

			Console.WriteLine("Building start");
			AddonStructureBuilder.BuildBuildStructure(); // building addon base
			Console.WriteLine("Addon base created");

			AssetManager.MoveAddonAssetsInBuild();

			Console.WriteLine("All assets moved in build");

			StartupScriptBuilder.BuildStartupScript();
			ClientScriptBuilder.BuildClientScript();
			ServerScriptBuilder.BuildServerScript();

			Console.WriteLine("Build done successfully!");
			return;
		}
	}
}