namespace KJSMBuilder {
	public class BuilderLinks {
		public string ProjectFilePath = String.Empty;
        public string ProjectRootPath = String.Empty;
    }

	public static class GlobalData {
		public static KJSMProject Project = new();
		public static BuilderLinks Links = new();
	}
}