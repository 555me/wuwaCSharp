using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorStartConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Account
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EEditorLoginAccountType LoginAccountType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEditorLoginAccountType.Custom;
			}
			return (EEditorLoginAccountType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string CustomAccount
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ArchiveAccount
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsNetMode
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

	public bool IsMale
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

	public bool UseTemp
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

	public string ServerIp
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsRelaxMode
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

	public int DungeonId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsOpenDebugService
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

	public bool DisableAutoStartServer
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

	public bool ReloadEditorConfig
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

	public bool ReloadConfigTable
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

	public bool IsLoginByNewUserName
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

	public EAccountType AccountType
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return EAccountType.Custom;
			}
			return (EAccountType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string GmPathOnLogin
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int EditorPort
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GameClientGmPort
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsReLoadArchive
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

	public int PackageVersion
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsCustomAttachServerIp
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

	public string AttachServerIp
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AttachPlayerId
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsUseMobileStreamingParamsInPie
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

	public bool IsUseHighAoi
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

	public bool IsStayInSubWp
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

	public string CustomPlayerName
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SubLevelsLength
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SubLevelsMapLength
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DataLayersLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DisableEntitiesLength
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DungeonIdMapLength
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkipQuestsLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsBornAtCamera
	{
		get
		{
			int num = __p.__offset(72);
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
			int num = __p.__offset(74);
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
			int num = __p.__offset(76);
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
			int num = __p.__offset(78);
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
			int num = __p.__offset(80);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IPosA? Location
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool EnableAllSystemWithoutPopWin
	{
		get
		{
			int num = __p.__offset(84);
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
			int num = __p.__offset(86);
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
			int num = __p.__offset(88);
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
			int num = __p.__offset(90);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorStartConfig GetRootAsIEditorStartConfig(ByteBuffer _bb)
	{
		return GetRootAsIEditorStartConfig(_bb, default);
	}

	public static IEditorStartConfig GetRootAsIEditorStartConfig(ByteBuffer _bb, IEditorStartConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorStartConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAccountBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetAccountArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetCustomAccountBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCustomAccountArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetArchiveAccountBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetArchiveAccountArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetServerIpBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetServerIpArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public Span<byte> GetGmPathOnLoginBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetGmPathOnLoginArray()
	{
		return __p.__vector_as_array<byte>(36);
	}

	public Span<byte> GetAttachServerIpBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetAttachServerIpArray()
	{
		return __p.__vector_as_array<byte>(48);
	}

	public Span<byte> GetCustomPlayerNameBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetCustomPlayerNameArray()
	{
		return __p.__vector_as_array<byte>(58);
	}

	public string SubLevels(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Record_Int_Strings? SubLevelsMap(int j)
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_Strings).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_Ints? DataLayers(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_Ints).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_IDisableEntities? DisableEntities(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_IDisableEntities).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_Int? DungeonIdMap(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_Int).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int SkipQuests(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSkipQuestsBytes()
	{
		return __p.__vector_as_span<int>(70, 4);
	}

	public int[] GetSkipQuestsArray()
	{
		return __p.__vector_as_array<int>(70);
	}

	public static Offset<IEditorStartConfig> CreateIEditorStartConfig(FlatBufferBuilder builder, StringOffset AccountOffset = default(StringOffset), EEditorLoginAccountType LoginAccountType = EEditorLoginAccountType.Custom, StringOffset CustomAccountOffset = default(StringOffset), StringOffset ArchiveAccountOffset = default(StringOffset), bool IsNetMode = false, bool IsMale = false, bool UseTemp = false, StringOffset ServerIpOffset = default(StringOffset), bool IsRelaxMode = false, int DungeonId = 0, bool IsOpenDebugService = false, bool DisableAutoStartServer = false, bool ReloadEditorConfig = false, bool ReloadConfigTable = false, bool IsLoginByNewUserName = false, EAccountType AccountType = EAccountType.Custom, StringOffset GmPathOnLoginOffset = default(StringOffset), int EditorPort = 0, int GameClientGmPort = 0, bool IsReLoadArchive = false, int PackageVersion = 0, bool IsCustomAttachServerIp = false, StringOffset AttachServerIpOffset = default(StringOffset), int AttachPlayerId = 0, bool IsUseMobileStreamingParamsInPie = false, bool IsUseHighAoi = false, bool IsStayInSubWp = false, StringOffset CustomPlayerNameOffset = default(StringOffset), VectorOffset SubLevelsOffset = default(VectorOffset), VectorOffset SubLevelsMapOffset = default(VectorOffset), VectorOffset DataLayersOffset = default(VectorOffset), VectorOffset DisableEntitiesOffset = default(VectorOffset), VectorOffset DungeonIdMapOffset = default(VectorOffset), VectorOffset SkipQuestsOffset = default(VectorOffset), bool IsBornAtCamera = false, bool EnableDeltaReload = false, bool IsSkipQuests = false, bool IsUnlockExplore = false, bool IsUnlockSpecial = false, Offset<IPosA> LocationOffset = default(Offset<IPosA>), bool EnableAllSystemWithoutPopWin = false, bool EnableAllTeleportPoints = false, bool IsUnlockAllFog = false, bool IsDisableTeleportDungeon = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(44);
		AddLocation(builder, LocationOffset);
		AddSkipQuests(builder, SkipQuestsOffset);
		AddDungeonIdMap(builder, DungeonIdMapOffset);
		AddDisableEntities(builder, DisableEntitiesOffset);
		AddDataLayers(builder, DataLayersOffset);
		AddSubLevelsMap(builder, SubLevelsMapOffset);
		AddSubLevels(builder, SubLevelsOffset);
		AddCustomPlayerName(builder, CustomPlayerNameOffset);
		AddAttachPlayerId(builder, AttachPlayerId);
		AddAttachServerIp(builder, AttachServerIpOffset);
		AddPackageVersion(builder, PackageVersion);
		AddGameClientGmPort(builder, GameClientGmPort);
		AddEditorPort(builder, EditorPort);
		AddGmPathOnLogin(builder, GmPathOnLoginOffset);
		AddDungeonId(builder, DungeonId);
		AddServerIp(builder, ServerIpOffset);
		AddArchiveAccount(builder, ArchiveAccountOffset);
		AddCustomAccount(builder, CustomAccountOffset);
		AddAccount(builder, AccountOffset);
		AddIsDisableTeleportDungeon(builder, IsDisableTeleportDungeon);
		AddIsUnlockAllFog(builder, IsUnlockAllFog);
		AddEnableAllTeleportPoints(builder, EnableAllTeleportPoints);
		AddEnableAllSystemWithoutPopWin(builder, EnableAllSystemWithoutPopWin);
		AddIsUnlockSpecial(builder, IsUnlockSpecial);
		AddIsUnlockExplore(builder, IsUnlockExplore);
		AddIsSkipQuests(builder, IsSkipQuests);
		AddEnableDeltaReload(builder, EnableDeltaReload);
		AddIsBornAtCamera(builder, IsBornAtCamera);
		AddIsStayInSubWp(builder, IsStayInSubWp);
		AddIsUseHighAoi(builder, IsUseHighAoi);
		AddIsUseMobileStreamingParamsInPie(builder, IsUseMobileStreamingParamsInPie);
		AddIsCustomAttachServerIp(builder, IsCustomAttachServerIp);
		AddIsReLoadArchive(builder, IsReLoadArchive);
		AddAccountType(builder, AccountType);
		AddIsLoginByNewUserName(builder, IsLoginByNewUserName);
		AddReloadConfigTable(builder, ReloadConfigTable);
		AddReloadEditorConfig(builder, ReloadEditorConfig);
		AddDisableAutoStartServer(builder, DisableAutoStartServer);
		AddIsOpenDebugService(builder, IsOpenDebugService);
		AddIsRelaxMode(builder, IsRelaxMode);
		AddUseTemp(builder, UseTemp);
		AddIsMale(builder, IsMale);
		AddIsNetMode(builder, IsNetMode);
		AddLoginAccountType(builder, LoginAccountType);
		return EndIEditorStartConfig(builder);
	}

	public static void StartIEditorStartConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(44);
	}

	public static void AddAccount(FlatBufferBuilder builder, StringOffset accountOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, accountOffset.Value, 0);
	}

	public static void AddLoginAccountType(FlatBufferBuilder builder, EEditorLoginAccountType loginAccountType)
	{
		builder.AddByte(1, (byte)loginAccountType, (byte)0);
	}

	public static void AddCustomAccount(FlatBufferBuilder builder, StringOffset customAccountOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, customAccountOffset.Value, 0);
	}

	public static void AddArchiveAccount(FlatBufferBuilder builder, StringOffset archiveAccountOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, archiveAccountOffset.Value, 0);
	}

	public static void AddIsNetMode(FlatBufferBuilder builder, bool isNetMode)
	{
		builder.AddBool(4, isNetMode, false);
	}

	public static void AddIsMale(FlatBufferBuilder builder, bool isMale)
	{
		builder.AddBool(5, isMale, false);
	}

	public static void AddUseTemp(FlatBufferBuilder builder, bool useTemp)
	{
		builder.AddBool(6, useTemp, false);
	}

	public static void AddServerIp(FlatBufferBuilder builder, StringOffset serverIpOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, serverIpOffset.Value, 0);
	}

	public static void AddIsRelaxMode(FlatBufferBuilder builder, bool isRelaxMode)
	{
		builder.AddBool(8, isRelaxMode, false);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(9, dungeonId, 0);
	}

	public static void AddIsOpenDebugService(FlatBufferBuilder builder, bool isOpenDebugService)
	{
		builder.AddBool(10, isOpenDebugService, false);
	}

	public static void AddDisableAutoStartServer(FlatBufferBuilder builder, bool disableAutoStartServer)
	{
		builder.AddBool(11, disableAutoStartServer, false);
	}

	public static void AddReloadEditorConfig(FlatBufferBuilder builder, bool reloadEditorConfig)
	{
		builder.AddBool(12, reloadEditorConfig, false);
	}

	public static void AddReloadConfigTable(FlatBufferBuilder builder, bool reloadConfigTable)
	{
		builder.AddBool(13, reloadConfigTable, false);
	}

	public static void AddIsLoginByNewUserName(FlatBufferBuilder builder, bool isLoginByNewUserName)
	{
		builder.AddBool(14, isLoginByNewUserName, false);
	}

	public static void AddAccountType(FlatBufferBuilder builder, EAccountType accountType)
	{
		builder.AddByte(15, (byte)accountType, (byte)0);
	}

	public static void AddGmPathOnLogin(FlatBufferBuilder builder, StringOffset gmPathOnLoginOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, gmPathOnLoginOffset.Value, 0);
	}

	public static void AddEditorPort(FlatBufferBuilder builder, int editorPort)
	{
		builder.AddInt(17, editorPort, 0);
	}

	public static void AddGameClientGmPort(FlatBufferBuilder builder, int gameClientGmPort)
	{
		builder.AddInt(18, gameClientGmPort, 0);
	}

	public static void AddIsReLoadArchive(FlatBufferBuilder builder, bool isReLoadArchive)
	{
		builder.AddBool(19, isReLoadArchive, false);
	}

	public static void AddPackageVersion(FlatBufferBuilder builder, int packageVersion)
	{
		builder.AddInt(20, packageVersion, 0);
	}

	public static void AddIsCustomAttachServerIp(FlatBufferBuilder builder, bool isCustomAttachServerIp)
	{
		builder.AddBool(21, isCustomAttachServerIp, false);
	}

	public static void AddAttachServerIp(FlatBufferBuilder builder, StringOffset attachServerIpOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, attachServerIpOffset.Value, 0);
	}

	public static void AddAttachPlayerId(FlatBufferBuilder builder, int attachPlayerId)
	{
		builder.AddInt(23, attachPlayerId, 0);
	}

	public static void AddIsUseMobileStreamingParamsInPie(FlatBufferBuilder builder, bool isUseMobileStreamingParamsInPie)
	{
		builder.AddBool(24, isUseMobileStreamingParamsInPie, false);
	}

	public static void AddIsUseHighAoi(FlatBufferBuilder builder, bool isUseHighAoi)
	{
		builder.AddBool(25, isUseHighAoi, false);
	}

	public static void AddIsStayInSubWp(FlatBufferBuilder builder, bool isStayInSubWp)
	{
		builder.AddBool(26, isStayInSubWp, false);
	}

	public static void AddCustomPlayerName(FlatBufferBuilder builder, StringOffset customPlayerNameOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(27, customPlayerNameOffset.Value, 0);
	}

	public static void AddSubLevels(FlatBufferBuilder builder, VectorOffset subLevelsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(28, subLevelsOffset.Value, 0);
	}

	public static VectorOffset CreateSubLevelsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubLevelsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubLevelsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubLevelsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubLevelsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSubLevelsMap(FlatBufferBuilder builder, VectorOffset subLevelsMapOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(29, subLevelsMapOffset.Value, 0);
	}

	public static VectorOffset CreateSubLevelsMapVector(FlatBufferBuilder builder, Offset<Record_Int_Strings>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubLevelsMapVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_Strings>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_Strings>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubLevelsMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_Strings>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_Strings>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubLevelsMapVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_Strings>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubLevelsMapVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDataLayers(FlatBufferBuilder builder, VectorOffset dataLayersOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(30, dataLayersOffset.Value, 0);
	}

	public static VectorOffset CreateDataLayersVector(FlatBufferBuilder builder, Offset<Record_Int_Ints>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_Ints>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_Ints>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_Ints>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_Ints>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_Ints>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDataLayersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDisableEntities(FlatBufferBuilder builder, VectorOffset disableEntitiesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, disableEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateDisableEntitiesVector(FlatBufferBuilder builder, Offset<Record_Int_IDisableEntities>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableEntitiesVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_IDisableEntities>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_IDisableEntities>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_IDisableEntities>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_IDisableEntities>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_IDisableEntities>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDisableEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDungeonIdMap(FlatBufferBuilder builder, VectorOffset dungeonIdMapOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(32, dungeonIdMapOffset.Value, 0);
	}

	public static VectorOffset CreateDungeonIdMapVector(FlatBufferBuilder builder, Offset<Record_Int_Int>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonIdMapVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_Int>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_Int>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonIdMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_Int>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_Int>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonIdMapVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_Int>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDungeonIdMapVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSkipQuests(FlatBufferBuilder builder, VectorOffset skipQuestsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(33, skipQuestsOffset.Value, 0);
	}

	public static VectorOffset CreateSkipQuestsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSkipQuestsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSkipQuestsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSkipQuestsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSkipQuestsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsBornAtCamera(FlatBufferBuilder builder, bool isBornAtCamera)
	{
		builder.AddBool(34, isBornAtCamera, false);
	}

	public static void AddEnableDeltaReload(FlatBufferBuilder builder, bool enableDeltaReload)
	{
		builder.AddBool(35, enableDeltaReload, false);
	}

	public static void AddIsSkipQuests(FlatBufferBuilder builder, bool isSkipQuests)
	{
		builder.AddBool(36, isSkipQuests, false);
	}

	public static void AddIsUnlockExplore(FlatBufferBuilder builder, bool isUnlockExplore)
	{
		builder.AddBool(37, isUnlockExplore, false);
	}

	public static void AddIsUnlockSpecial(FlatBufferBuilder builder, bool isUnlockSpecial)
	{
		builder.AddBool(38, isUnlockSpecial, false);
	}

	public static void AddLocation(FlatBufferBuilder builder, Offset<IPosA> locationOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(39, locationOffset.Value, 0);
	}

	public static void AddEnableAllSystemWithoutPopWin(FlatBufferBuilder builder, bool enableAllSystemWithoutPopWin)
	{
		builder.AddBool(40, enableAllSystemWithoutPopWin, false);
	}

	public static void AddEnableAllTeleportPoints(FlatBufferBuilder builder, bool enableAllTeleportPoints)
	{
		builder.AddBool(41, enableAllTeleportPoints, false);
	}

	public static void AddIsUnlockAllFog(FlatBufferBuilder builder, bool isUnlockAllFog)
	{
		builder.AddBool(42, isUnlockAllFog, false);
	}

	public static void AddIsDisableTeleportDungeon(FlatBufferBuilder builder, bool isDisableTeleportDungeon)
	{
		builder.AddBool(43, isDisableTeleportDungeon, false);
	}

	public static Offset<IEditorStartConfig> EndIEditorStartConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorStartConfig>(builder.EndTable());
	}

	public IEditorStartConfigT UnPack()
	{
		IEditorStartConfigT editorStartConfigT = new IEditorStartConfigT();
		UnPackTo(editorStartConfigT);
		return editorStartConfigT;
	}

	public void UnPackTo(IEditorStartConfigT _o)
	{
		_o.Account = Account;
		_o.LoginAccountType = LoginAccountType;
		_o.CustomAccount = CustomAccount;
		_o.ArchiveAccount = ArchiveAccount;
		_o.IsNetMode = IsNetMode;
		_o.IsMale = IsMale;
		_o.UseTemp = UseTemp;
		_o.ServerIp = ServerIp;
		_o.IsRelaxMode = IsRelaxMode;
		_o.DungeonId = DungeonId;
		_o.IsOpenDebugService = IsOpenDebugService;
		_o.DisableAutoStartServer = DisableAutoStartServer;
		_o.ReloadEditorConfig = ReloadEditorConfig;
		_o.ReloadConfigTable = ReloadConfigTable;
		_o.IsLoginByNewUserName = IsLoginByNewUserName;
		_o.AccountType = AccountType;
		_o.GmPathOnLogin = GmPathOnLogin;
		_o.EditorPort = EditorPort;
		_o.GameClientGmPort = GameClientGmPort;
		_o.IsReLoadArchive = IsReLoadArchive;
		_o.PackageVersion = PackageVersion;
		_o.IsCustomAttachServerIp = IsCustomAttachServerIp;
		_o.AttachServerIp = AttachServerIp;
		_o.AttachPlayerId = AttachPlayerId;
		_o.IsUseMobileStreamingParamsInPie = IsUseMobileStreamingParamsInPie;
		_o.IsUseHighAoi = IsUseHighAoi;
		_o.IsStayInSubWp = IsStayInSubWp;
		_o.CustomPlayerName = CustomPlayerName;
		_o.SubLevels = new List<string>();
		for (int i = 0; i < SubLevelsLength; i++)
		{
			_o.SubLevels.Add(SubLevels(i));
		}
		_o.SubLevelsMap = new List<Record_Int_StringsT>();
		for (int j = 0; j < SubLevelsMapLength; j++)
		{
			_o.SubLevelsMap.Add(SubLevelsMap(j).HasValue ? SubLevelsMap(j).Value.UnPack() : null);
		}
		_o.DataLayers = new List<Record_Int_IntsT>();
		for (int k = 0; k < DataLayersLength; k++)
		{
			_o.DataLayers.Add(DataLayers(k).HasValue ? DataLayers(k).Value.UnPack() : null);
		}
		_o.DisableEntities = new List<Record_Int_IDisableEntitiesT>();
		for (int l = 0; l < DisableEntitiesLength; l++)
		{
			_o.DisableEntities.Add(DisableEntities(l).HasValue ? DisableEntities(l).Value.UnPack() : null);
		}
		_o.DungeonIdMap = new List<Record_Int_IntT>();
		for (int m = 0; m < DungeonIdMapLength; m++)
		{
			_o.DungeonIdMap.Add(DungeonIdMap(m).HasValue ? DungeonIdMap(m).Value.UnPack() : null);
		}
		_o.SkipQuests = new List<int>();
		for (int n = 0; n < SkipQuestsLength; n++)
		{
			_o.SkipQuests.Add(SkipQuests(n));
		}
		_o.IsBornAtCamera = IsBornAtCamera;
		_o.EnableDeltaReload = EnableDeltaReload;
		_o.IsSkipQuests = IsSkipQuests;
		_o.IsUnlockExplore = IsUnlockExplore;
		_o.IsUnlockSpecial = IsUnlockSpecial;
		_o.Location = (Location.HasValue ? Location.Value.UnPack() : null);
		_o.EnableAllSystemWithoutPopWin = EnableAllSystemWithoutPopWin;
		_o.EnableAllTeleportPoints = EnableAllTeleportPoints;
		_o.IsUnlockAllFog = IsUnlockAllFog;
		_o.IsDisableTeleportDungeon = IsDisableTeleportDungeon;
	}

	public static Offset<IEditorStartConfig> Pack(FlatBufferBuilder builder, IEditorStartConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset accountOffset = ((_o.Account == null) ? default(StringOffset) : builder.CreateString(_o.Account));
		StringOffset customAccountOffset = ((_o.CustomAccount == null) ? default(StringOffset) : builder.CreateString(_o.CustomAccount));
		StringOffset archiveAccountOffset = ((_o.ArchiveAccount == null) ? default(StringOffset) : builder.CreateString(_o.ArchiveAccount));
		StringOffset serverIpOffset = ((_o.ServerIp == null) ? default(StringOffset) : builder.CreateString(_o.ServerIp));
		StringOffset gmPathOnLoginOffset = ((_o.GmPathOnLogin == null) ? default(StringOffset) : builder.CreateString(_o.GmPathOnLogin));
		StringOffset attachServerIpOffset = ((_o.AttachServerIp == null) ? default(StringOffset) : builder.CreateString(_o.AttachServerIp));
		StringOffset customPlayerNameOffset = ((_o.CustomPlayerName == null) ? default(StringOffset) : builder.CreateString(_o.CustomPlayerName));
		VectorOffset subLevelsOffset = default;
		if (_o.SubLevels != null)
		{
			StringOffset[] array = new StringOffset[_o.SubLevels.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.SubLevels[i]);
			}
			subLevelsOffset = CreateSubLevelsVector(builder, array);
		}
		VectorOffset subLevelsMapOffset = default;
		if (_o.SubLevelsMap != null)
		{
			Offset<Record_Int_Strings>[] array2 = new Offset<Record_Int_Strings>[_o.SubLevelsMap.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = Record_Int_Strings.Pack(builder, _o.SubLevelsMap[j]);
			}
			subLevelsMapOffset = CreateSubLevelsMapVector(builder, array2);
		}
		VectorOffset dataLayersOffset = default;
		if (_o.DataLayers != null)
		{
			Offset<Record_Int_Ints>[] array3 = new Offset<Record_Int_Ints>[_o.DataLayers.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = Record_Int_Ints.Pack(builder, _o.DataLayers[k]);
			}
			dataLayersOffset = CreateDataLayersVector(builder, array3);
		}
		VectorOffset disableEntitiesOffset = default;
		if (_o.DisableEntities != null)
		{
			Offset<Record_Int_IDisableEntities>[] array4 = new Offset<Record_Int_IDisableEntities>[_o.DisableEntities.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = Record_Int_IDisableEntities.Pack(builder, _o.DisableEntities[l]);
			}
			disableEntitiesOffset = CreateDisableEntitiesVector(builder, array4);
		}
		VectorOffset dungeonIdMapOffset = default;
		if (_o.DungeonIdMap != null)
		{
			Offset<Record_Int_Int>[] array5 = new Offset<Record_Int_Int>[_o.DungeonIdMap.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = Record_Int_Int.Pack(builder, _o.DungeonIdMap[m]);
			}
			dungeonIdMapOffset = CreateDungeonIdMapVector(builder, array5);
		}
		VectorOffset skipQuestsOffset = default;
		if (_o.SkipQuests != null)
		{
			int[] data = _o.SkipQuests.ToArray();
			skipQuestsOffset = CreateSkipQuestsVector(builder, data);
		}
		Offset<IPosA> locationOffset = ((_o.Location == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Location));
		return CreateIEditorStartConfig(builder, accountOffset, _o.LoginAccountType, customAccountOffset, archiveAccountOffset, _o.IsNetMode, _o.IsMale, _o.UseTemp, serverIpOffset, _o.IsRelaxMode, _o.DungeonId, _o.IsOpenDebugService, _o.DisableAutoStartServer, _o.ReloadEditorConfig, _o.ReloadConfigTable, _o.IsLoginByNewUserName, _o.AccountType, gmPathOnLoginOffset, _o.EditorPort, _o.GameClientGmPort, _o.IsReLoadArchive, _o.PackageVersion, _o.IsCustomAttachServerIp, attachServerIpOffset, _o.AttachPlayerId, _o.IsUseMobileStreamingParamsInPie, _o.IsUseHighAoi, _o.IsStayInSubWp, customPlayerNameOffset, subLevelsOffset, subLevelsMapOffset, dataLayersOffset, disableEntitiesOffset, dungeonIdMapOffset, skipQuestsOffset, _o.IsBornAtCamera, _o.EnableDeltaReload, _o.IsSkipQuests, _o.IsUnlockExplore, _o.IsUnlockSpecial, locationOffset, _o.EnableAllSystemWithoutPopWin, _o.EnableAllTeleportPoints, _o.IsUnlockAllFog, _o.IsDisableTeleportDungeon);
	}
}
