using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorStartConfigT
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

	public List<string> SubLevels { get; set; }

	public List<Record_Int_StringsT> SubLevelsMap { get; set; }

	public List<Record_Int_IntsT> DataLayers { get; set; }

	public List<Record_Int_IDisableEntitiesT> DisableEntities { get; set; }

	public List<Record_Int_IntT> DungeonIdMap { get; set; }

	public List<int> SkipQuests { get; set; }

	public bool IsBornAtCamera { get; set; }

	public bool EnableDeltaReload { get; set; }

	public bool IsSkipQuests { get; set; }

	public bool IsUnlockExplore { get; set; }

	public bool IsUnlockSpecial { get; set; }

	public IPosAT Location { get; set; }

	public bool EnableAllSystemWithoutPopWin { get; set; }

	public bool EnableAllTeleportPoints { get; set; }

	public bool IsUnlockAllFog { get; set; }

	public bool IsDisableTeleportDungeon { get; set; }

	public IEditorStartConfigT()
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
		SubLevels = null;
		SubLevelsMap = null;
		DataLayers = null;
		DisableEntities = null;
		DungeonIdMap = null;
		SkipQuests = null;
		IsBornAtCamera = false;
		EnableDeltaReload = false;
		IsSkipQuests = false;
		IsUnlockExplore = false;
		IsUnlockSpecial = false;
		Location = null;
		EnableAllSystemWithoutPopWin = false;
		EnableAllTeleportPoints = false;
		IsUnlockAllFog = false;
		IsDisableTeleportDungeon = false;
	}
}
