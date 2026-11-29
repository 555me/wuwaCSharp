using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ILaunchSettingShowInMainEditor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool DisableAutoStartServer
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsNetMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool UseTemp
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableDeltaReload
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ReloadEditorConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ReloadConfigTable
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Account
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsBornAtCamera
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsOpenDebugService
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsMale
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool WaitDebug
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableAllSystemWithoutPopWin
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUnlockExplore
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUnlockSpecial
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EnableAllTeleportPoints
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUnlockAllFog
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDisableTeleportDungeon
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsSkipQuests
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool LevelSetting
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool NewLevelSetting
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DataLayerSetting
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableEntitySetting
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool GmPathOnLogin
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUseMobileStreamingParamsInPie
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUseHighAoi
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsOpenUseWorldPartitionLoadedZone
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsCloseSkinnedMeshAlwaysTick
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsOpenReloadSpeed
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsStayInSubWp
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CustomPlayerName
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILaunchSettingShowInMainEditor GetRootAsILaunchSettingShowInMainEditor(ByteBuffer _bb)
	{
		return GetRootAsILaunchSettingShowInMainEditor(_bb, default);
	}

	public static ILaunchSettingShowInMainEditor GetRootAsILaunchSettingShowInMainEditor(ByteBuffer _bb, ILaunchSettingShowInMainEditor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILaunchSettingShowInMainEditor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILaunchSettingShowInMainEditor> CreateILaunchSettingShowInMainEditor(FlatBufferBuilder builder, bool DisableAutoStartServer = false, bool IsNetMode = false, bool UseTemp = false, bool EnableDeltaReload = false, bool ReloadEditorConfig = false, bool ReloadConfigTable = false, bool Account = false, bool IsBornAtCamera = false, bool IsOpenDebugService = false, bool IsMale = false, bool WaitDebug = false, bool EnableAllSystemWithoutPopWin = false, bool IsUnlockExplore = false, bool IsUnlockSpecial = false, bool EnableAllTeleportPoints = false, bool IsUnlockAllFog = false, bool IsDisableTeleportDungeon = false, bool IsSkipQuests = false, bool LevelSetting = false, bool NewLevelSetting = false, bool DataLayerSetting = false, bool DisableEntitySetting = false, bool GmPathOnLogin = false, bool IsUseMobileStreamingParamsInPie = false, bool IsUseHighAoi = false, bool IsOpenUseWorldPartitionLoadedZone = false, bool IsCloseSkinnedMeshAlwaysTick = false, bool IsOpenReloadSpeed = false, bool IsStayInSubWp = false, bool CustomPlayerName = false, uint NullMask = 0u)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(31);
		AddNullMask(builder, NullMask);
		AddCustomPlayerName(builder, CustomPlayerName);
		AddIsStayInSubWp(builder, IsStayInSubWp);
		AddIsOpenReloadSpeed(builder, IsOpenReloadSpeed);
		AddIsCloseSkinnedMeshAlwaysTick(builder, IsCloseSkinnedMeshAlwaysTick);
		AddIsOpenUseWorldPartitionLoadedZone(builder, IsOpenUseWorldPartitionLoadedZone);
		AddIsUseHighAoi(builder, IsUseHighAoi);
		AddIsUseMobileStreamingParamsInPie(builder, IsUseMobileStreamingParamsInPie);
		AddGmPathOnLogin(builder, GmPathOnLogin);
		AddDisableEntitySetting(builder, DisableEntitySetting);
		AddDataLayerSetting(builder, DataLayerSetting);
		AddNewLevelSetting(builder, NewLevelSetting);
		AddLevelSetting(builder, LevelSetting);
		AddIsSkipQuests(builder, IsSkipQuests);
		AddIsDisableTeleportDungeon(builder, IsDisableTeleportDungeon);
		AddIsUnlockAllFog(builder, IsUnlockAllFog);
		AddEnableAllTeleportPoints(builder, EnableAllTeleportPoints);
		AddIsUnlockSpecial(builder, IsUnlockSpecial);
		AddIsUnlockExplore(builder, IsUnlockExplore);
		AddEnableAllSystemWithoutPopWin(builder, EnableAllSystemWithoutPopWin);
		AddWaitDebug(builder, WaitDebug);
		AddIsMale(builder, IsMale);
		AddIsOpenDebugService(builder, IsOpenDebugService);
		AddIsBornAtCamera(builder, IsBornAtCamera);
		AddAccount(builder, Account);
		AddReloadConfigTable(builder, ReloadConfigTable);
		AddReloadEditorConfig(builder, ReloadEditorConfig);
		AddEnableDeltaReload(builder, EnableDeltaReload);
		AddUseTemp(builder, UseTemp);
		AddIsNetMode(builder, IsNetMode);
		AddDisableAutoStartServer(builder, DisableAutoStartServer);
		return EndILaunchSettingShowInMainEditor(builder);
	}

	public static void StartILaunchSettingShowInMainEditor(FlatBufferBuilder builder)
	{
		builder.StartTable(31);
	}

	public static void AddDisableAutoStartServer(FlatBufferBuilder builder, bool disableAutoStartServer)
	{
		builder.AddBool(0, disableAutoStartServer, false);
	}

	public static void AddIsNetMode(FlatBufferBuilder builder, bool isNetMode)
	{
		builder.AddBool(1, isNetMode, false);
	}

	public static void AddUseTemp(FlatBufferBuilder builder, bool useTemp)
	{
		builder.AddBool(2, useTemp, false);
	}

	public static void AddEnableDeltaReload(FlatBufferBuilder builder, bool enableDeltaReload)
	{
		builder.AddBool(3, enableDeltaReload, false);
	}

	public static void AddReloadEditorConfig(FlatBufferBuilder builder, bool reloadEditorConfig)
	{
		builder.AddBool(4, reloadEditorConfig, false);
	}

	public static void AddReloadConfigTable(FlatBufferBuilder builder, bool reloadConfigTable)
	{
		builder.AddBool(5, reloadConfigTable, false);
	}

	public static void AddAccount(FlatBufferBuilder builder, bool account)
	{
		builder.AddBool(6, account, false);
	}

	public static void AddIsBornAtCamera(FlatBufferBuilder builder, bool isBornAtCamera)
	{
		builder.AddBool(7, isBornAtCamera, false);
	}

	public static void AddIsOpenDebugService(FlatBufferBuilder builder, bool isOpenDebugService)
	{
		builder.AddBool(8, isOpenDebugService, false);
	}

	public static void AddIsMale(FlatBufferBuilder builder, bool isMale)
	{
		builder.AddBool(9, isMale, false);
	}

	public static void AddWaitDebug(FlatBufferBuilder builder, bool waitDebug)
	{
		builder.AddBool(10, waitDebug, false);
	}

	public static void AddEnableAllSystemWithoutPopWin(FlatBufferBuilder builder, bool enableAllSystemWithoutPopWin)
	{
		builder.AddBool(11, enableAllSystemWithoutPopWin, false);
	}

	public static void AddIsUnlockExplore(FlatBufferBuilder builder, bool isUnlockExplore)
	{
		builder.AddBool(12, isUnlockExplore, false);
	}

	public static void AddIsUnlockSpecial(FlatBufferBuilder builder, bool isUnlockSpecial)
	{
		builder.AddBool(13, isUnlockSpecial, false);
	}

	public static void AddEnableAllTeleportPoints(FlatBufferBuilder builder, bool enableAllTeleportPoints)
	{
		builder.AddBool(14, enableAllTeleportPoints, false);
	}

	public static void AddIsUnlockAllFog(FlatBufferBuilder builder, bool isUnlockAllFog)
	{
		builder.AddBool(15, isUnlockAllFog, false);
	}

	public static void AddIsDisableTeleportDungeon(FlatBufferBuilder builder, bool isDisableTeleportDungeon)
	{
		builder.AddBool(16, isDisableTeleportDungeon, false);
	}

	public static void AddIsSkipQuests(FlatBufferBuilder builder, bool isSkipQuests)
	{
		builder.AddBool(17, isSkipQuests, false);
	}

	public static void AddLevelSetting(FlatBufferBuilder builder, bool levelSetting)
	{
		builder.AddBool(18, levelSetting, false);
	}

	public static void AddNewLevelSetting(FlatBufferBuilder builder, bool newLevelSetting)
	{
		builder.AddBool(19, newLevelSetting, false);
	}

	public static void AddDataLayerSetting(FlatBufferBuilder builder, bool dataLayerSetting)
	{
		builder.AddBool(20, dataLayerSetting, false);
	}

	public static void AddDisableEntitySetting(FlatBufferBuilder builder, bool disableEntitySetting)
	{
		builder.AddBool(21, disableEntitySetting, false);
	}

	public static void AddGmPathOnLogin(FlatBufferBuilder builder, bool gmPathOnLogin)
	{
		builder.AddBool(22, gmPathOnLogin, false);
	}

	public static void AddIsUseMobileStreamingParamsInPie(FlatBufferBuilder builder, bool isUseMobileStreamingParamsInPie)
	{
		builder.AddBool(23, isUseMobileStreamingParamsInPie, false);
	}

	public static void AddIsUseHighAoi(FlatBufferBuilder builder, bool isUseHighAoi)
	{
		builder.AddBool(24, isUseHighAoi, false);
	}

	public static void AddIsOpenUseWorldPartitionLoadedZone(FlatBufferBuilder builder, bool isOpenUseWorldPartitionLoadedZone)
	{
		builder.AddBool(25, isOpenUseWorldPartitionLoadedZone, false);
	}

	public static void AddIsCloseSkinnedMeshAlwaysTick(FlatBufferBuilder builder, bool isCloseSkinnedMeshAlwaysTick)
	{
		builder.AddBool(26, isCloseSkinnedMeshAlwaysTick, false);
	}

	public static void AddIsOpenReloadSpeed(FlatBufferBuilder builder, bool isOpenReloadSpeed)
	{
		builder.AddBool(27, isOpenReloadSpeed, false);
	}

	public static void AddIsStayInSubWp(FlatBufferBuilder builder, bool isStayInSubWp)
	{
		builder.AddBool(28, isStayInSubWp, false);
	}

	public static void AddCustomPlayerName(FlatBufferBuilder builder, bool customPlayerName)
	{
		builder.AddBool(29, customPlayerName, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, uint nullMask)
	{
		builder.AddUint(30, nullMask, 0u);
	}

	public static Offset<ILaunchSettingShowInMainEditor> EndILaunchSettingShowInMainEditor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILaunchSettingShowInMainEditor>(builder.EndTable());
	}

	public ILaunchSettingShowInMainEditorT UnPack()
	{
		ILaunchSettingShowInMainEditorT launchSettingShowInMainEditorT = new ILaunchSettingShowInMainEditorT();
		UnPackTo(launchSettingShowInMainEditorT);
		return launchSettingShowInMainEditorT;
	}

	public void UnPackTo(ILaunchSettingShowInMainEditorT _o)
	{
		_o.DisableAutoStartServer = DisableAutoStartServer;
		_o.IsNetMode = IsNetMode;
		_o.UseTemp = UseTemp;
		_o.EnableDeltaReload = EnableDeltaReload;
		_o.ReloadEditorConfig = ReloadEditorConfig;
		_o.ReloadConfigTable = ReloadConfigTable;
		_o.Account = Account;
		_o.IsBornAtCamera = IsBornAtCamera;
		_o.IsOpenDebugService = IsOpenDebugService;
		_o.IsMale = IsMale;
		_o.WaitDebug = WaitDebug;
		_o.EnableAllSystemWithoutPopWin = EnableAllSystemWithoutPopWin;
		_o.IsUnlockExplore = IsUnlockExplore;
		_o.IsUnlockSpecial = IsUnlockSpecial;
		_o.EnableAllTeleportPoints = EnableAllTeleportPoints;
		_o.IsUnlockAllFog = IsUnlockAllFog;
		_o.IsDisableTeleportDungeon = IsDisableTeleportDungeon;
		_o.IsSkipQuests = IsSkipQuests;
		_o.LevelSetting = LevelSetting;
		_o.NewLevelSetting = NewLevelSetting;
		_o.DataLayerSetting = DataLayerSetting;
		_o.DisableEntitySetting = DisableEntitySetting;
		_o.GmPathOnLogin = GmPathOnLogin;
		_o.IsUseMobileStreamingParamsInPie = IsUseMobileStreamingParamsInPie;
		_o.IsUseHighAoi = IsUseHighAoi;
		_o.IsOpenUseWorldPartitionLoadedZone = IsOpenUseWorldPartitionLoadedZone;
		_o.IsCloseSkinnedMeshAlwaysTick = IsCloseSkinnedMeshAlwaysTick;
		_o.IsOpenReloadSpeed = IsOpenReloadSpeed;
		_o.IsStayInSubWp = IsStayInSubWp;
		_o.CustomPlayerName = CustomPlayerName;
		_o.NullMask = NullMask;
	}

	public static Offset<ILaunchSettingShowInMainEditor> Pack(FlatBufferBuilder builder, ILaunchSettingShowInMainEditorT _o)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILaunchSettingShowInMainEditor(builder, _o.DisableAutoStartServer, _o.IsNetMode, _o.UseTemp, _o.EnableDeltaReload, _o.ReloadEditorConfig, _o.ReloadConfigTable, _o.Account, _o.IsBornAtCamera, _o.IsOpenDebugService, _o.IsMale, _o.WaitDebug, _o.EnableAllSystemWithoutPopWin, _o.IsUnlockExplore, _o.IsUnlockSpecial, _o.EnableAllTeleportPoints, _o.IsUnlockAllFog, _o.IsDisableTeleportDungeon, _o.IsSkipQuests, _o.LevelSetting, _o.NewLevelSetting, _o.DataLayerSetting, _o.DisableEntitySetting, _o.GmPathOnLogin, _o.IsUseMobileStreamingParamsInPie, _o.IsUseHighAoi, _o.IsOpenUseWorldPartitionLoadedZone, _o.IsCloseSkinnedMeshAlwaysTick, _o.IsOpenReloadSpeed, _o.IsStayInSubWp, _o.CustomPlayerName, _o.NullMask);
	}
}
