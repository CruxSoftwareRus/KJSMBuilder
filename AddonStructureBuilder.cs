namespace KJSMBuilder {
	static class AddonStructureBuilder {
		public static void BuildBuildStructure() {
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/data");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/textures");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/textures/item");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/textures/block");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/models");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/models/item");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/assets/{GlobalData.Project.SystemName}/models/block");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/startup_scripts");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/client_scripts");
			Directory.CreateDirectory($"{GlobalData.Links.ProjectRootPath}/Build/{GlobalData.Project.SystemName}/server_scripts");
		}
	}
}