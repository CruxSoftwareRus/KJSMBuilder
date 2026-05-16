namespace KJSMBuilder {
	static class AssetManager {
		public static void MoveAddonAssetsInBuild() {
			foreach (string AssetFile in Directory.GetFiles($"{GlobalData.Links.ProjectRootPath}/Assets/Textures/Items")) {
				Console.WriteLine($"INFO: AssetManager: copying item texture {Path.GetFileName(AssetFile)} in build");
				File.Copy(AssetFile, $"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/textures/item/{Path.GetFileName(AssetFile)}");
			}

			foreach (string AssetFile in Directory.GetFiles($"{GlobalData.Links.ProjectRootPath}/Assets/Textures/Blocks")) {
                Console.WriteLine($"INFO: AssetManager: copying block texture {Path.GetFileName(AssetFile)} in build");
                File.Copy(AssetFile, $"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/textures/block/{Path.GetFileName(AssetFile)}");
			}
		}
	}
}