namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorSaveConfigT
{
	public string Account { get; set; }

	public EEditorLoginAccountType LoginAccountType { get; set; }

	public string CustomAccount { get; set; }

	public string ArchiveAccount { get; set; }

	public bool IsNetMode { get; set; }

	public bool IsMale { get; set; }

	public bool UseTemp { get; set; }

	public string ServerIp { get; set; }

	public bool IsRelaxMode { get; set; }

	public int DungeonId { get; set; }

	public bool IsBornAtCamera { get; set; }

	public bool IsOpenDebugService { get; set; }

	public bool DisableAutoStartServer { get; set; }

	public bool ReloadEditorConfig { get; set; }

	public bool ReloadConfigTable { get; set; }

	public bool IsLoginByNewUserName { get; set; }

	public EAccountType AccountType { get; set; }

	public string GmPathOnLogin { get; set; }

	public int EditorPort { get; set; }

	public int GameClientGmPort { get; set; }

	public bool IsReLoadArchive { get; set; }

	public int PackageVersion { get; set; }

	public bool IsCustomAttachServerIp { get; set; }

	public string AttachServerIp { get; set; }

	public int AttachPlayerId { get; set; }

	public bool IsUseMobileStreamingParamsInPie { get; set; }

	public bool IsUseHighAoi { get; set; }

	public bool IsStayInSubWp { get; set; }

	public string CustomPlayerName { get; set; }

	public IEditorSaveConfigT()
	{
		Account = null;
		LoginAccountType = EEditorLoginAccountType.Custom;
		CustomAccount = null;
		ArchiveAccount = null;
		IsNetMode = false;
		IsMale = false;
		UseTemp = false;
		ServerIp = null;
		IsRelaxMode = false;
		DungeonId = 0;
		IsBornAtCamera = false;
		IsOpenDebugService = false;
		DisableAutoStartServer = false;
		ReloadEditorConfig = false;
		ReloadConfigTable = false;
		IsLoginByNewUserName = false;
		AccountType = EAccountType.Custom;
		GmPathOnLogin = null;
		EditorPort = 0;
		GameClientGmPort = 0;
		IsReLoadArchive = false;
		PackageVersion = 0;
		IsCustomAttachServerIp = false;
		AttachServerIp = null;
		AttachPlayerId = 0;
		IsUseMobileStreamingParamsInPie = false;
		IsUseHighAoi = false;
		IsStayInSubWp = false;
		CustomPlayerName = null;
	}
}
