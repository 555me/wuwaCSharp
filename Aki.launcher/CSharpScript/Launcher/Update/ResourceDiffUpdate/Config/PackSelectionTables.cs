namespace CSharpScript.Launcher.Update.ResourceDiffUpdate.Config;

public class PackSelectionTables : IStaticVariableResetter
{
	public static DownLoadSubPackageTable DownLoadSubPackageTableInstance;

	public static DungeonPackInfoTable DungeonPackInfoTableInstance;

	public static MapBlockInfoTable MapBlockInfoTableInstance;

	public static QuestRefMapBlockTable QuestRefMapBlockTableInstance;

	public static QuestRefVideoConfigTable QuestRefVideoConfigTableInstance;

	public static RefResourceQuestListTable RefResourceQuestListTableInstance;

	public static RecommendPackTable RecommendPackTableInstance;

	public static RoleVoiceLanguageTable RoleVoiceLanguageTableInstance;

	public static RecallConfigTable RecallConfigTableInstance;

	public static void CreateStaticDefaultValue()
	{
		DownLoadSubPackageTableInstance = new DownLoadSubPackageTable();
		DungeonPackInfoTableInstance = new DungeonPackInfoTable();
		MapBlockInfoTableInstance = new MapBlockInfoTable();
		QuestRefMapBlockTableInstance = new QuestRefMapBlockTable();
		QuestRefVideoConfigTableInstance = new QuestRefVideoConfigTable();
		RefResourceQuestListTableInstance = new RefResourceQuestListTable();
		RecommendPackTableInstance = new RecommendPackTable();
		RoleVoiceLanguageTableInstance = new RoleVoiceLanguageTable();
		RecallConfigTableInstance = new RecallConfigTable();
	}

	public static void ResetStaticDefaultValue()
	{
		DownLoadSubPackageTableInstance = null;
		DungeonPackInfoTableInstance = null;
		MapBlockInfoTableInstance = null;
		QuestRefMapBlockTableInstance = null;
		QuestRefVideoConfigTableInstance = null;
		RefResourceQuestListTableInstance = null;
		RecommendPackTableInstance = null;
		RoleVoiceLanguageTableInstance = null;
		RecallConfigTableInstance = null;
	}

	static PackSelectionTables()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
