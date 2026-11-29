namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ILaunchSettingShowInMainEditorT
{
	public bool DisableAutoStartServer { get; set; }

	public bool IsNetMode { get; set; }

	public bool UseTemp { get; set; }

	public bool EnableDeltaReload { get; set; }

	public bool ReloadEditorConfig { get; set; }

	public bool ReloadConfigTable { get; set; }

	public bool Account { get; set; }

	public bool IsBornAtCamera { get; set; }

	public bool IsOpenDebugService { get; set; }

	public bool IsMale { get; set; }

	public bool WaitDebug { get; set; }

	public bool EnableAllSystemWithoutPopWin { get; set; }

	public bool IsUnlockExplore { get; set; }

	public bool IsUnlockSpecial { get; set; }

	public bool EnableAllTeleportPoints { get; set; }

	public bool IsUnlockAllFog { get; set; }

	public bool IsDisableTeleportDungeon { get; set; }

	public bool IsSkipQuests { get; set; }

	public bool LevelSetting { get; set; }

	public bool NewLevelSetting { get; set; }

	public bool DataLayerSetting { get; set; }

	public bool DisableEntitySetting { get; set; }

	public bool GmPathOnLogin { get; set; }

	public bool IsUseMobileStreamingParamsInPie { get; set; }

	public bool IsUseHighAoi { get; set; }

	public bool IsOpenUseWorldPartitionLoadedZone { get; set; }

	public bool IsCloseSkinnedMeshAlwaysTick { get; set; }

	public bool IsOpenReloadSpeed { get; set; }

	public bool IsStayInSubWp { get; set; }

	public bool CustomPlayerName { get; set; }

	public uint NullMask { get; set; }

	public ILaunchSettingShowInMainEditorT()
	{
		DisableAutoStartServer = false;
		IsNetMode = false;
		UseTemp = false;
		EnableDeltaReload = false;
		ReloadEditorConfig = false;
		ReloadConfigTable = false;
		Account = false;
		IsBornAtCamera = false;
		IsOpenDebugService = false;
		IsMale = false;
		WaitDebug = false;
		EnableAllSystemWithoutPopWin = false;
		IsUnlockExplore = false;
		IsUnlockSpecial = false;
		EnableAllTeleportPoints = false;
		IsUnlockAllFog = false;
		IsDisableTeleportDungeon = false;
		IsSkipQuests = false;
		LevelSetting = false;
		NewLevelSetting = false;
		DataLayerSetting = false;
		DisableEntitySetting = false;
		GmPathOnLogin = false;
		IsUseMobileStreamingParamsInPie = false;
		IsUseHighAoi = false;
		IsOpenUseWorldPartitionLoadedZone = false;
		IsCloseSkinnedMeshAlwaysTick = false;
		IsOpenReloadSpeed = false;
		IsStayInSubWp = false;
		CustomPlayerName = false;
		NullMask = 0u;
	}
}
