using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorSaveConfig : IFlatbufferObject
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

	public bool IsBornAtCamera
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

	public bool IsOpenDebugService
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

	public bool DisableAutoStartServer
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

	public bool ReloadEditorConfig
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

	public bool ReloadConfigTable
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

	public bool IsLoginByNewUserName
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

	public EAccountType AccountType
	{
		get
		{
			int num = __p.__offset(36);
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
			int num = __p.__offset(38);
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
			int num = __p.__offset(40);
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
			int num = __p.__offset(42);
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
			int num = __p.__offset(44);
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
			int num = __p.__offset(46);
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
			int num = __p.__offset(48);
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
			int num = __p.__offset(50);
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
			int num = __p.__offset(52);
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
			int num = __p.__offset(54);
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
			int num = __p.__offset(56);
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
			int num = __p.__offset(58);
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
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorSaveConfig GetRootAsIEditorSaveConfig(ByteBuffer _bb)
	{
		return GetRootAsIEditorSaveConfig(_bb, default);
	}

	public static IEditorSaveConfig GetRootAsIEditorSaveConfig(ByteBuffer _bb, IEditorSaveConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorSaveConfig __assign(int _i, ByteBuffer _bb)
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
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetGmPathOnLoginArray()
	{
		return __p.__vector_as_array<byte>(38);
	}

	public Span<byte> GetAttachServerIpBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetAttachServerIpArray()
	{
		return __p.__vector_as_array<byte>(50);
	}

	public Span<byte> GetCustomPlayerNameBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetCustomPlayerNameArray()
	{
		return __p.__vector_as_array<byte>(60);
	}

	public static Offset<IEditorSaveConfig> CreateIEditorSaveConfig(FlatBufferBuilder builder, StringOffset AccountOffset = default(StringOffset), EEditorLoginAccountType LoginAccountType = EEditorLoginAccountType.Custom, StringOffset CustomAccountOffset = default(StringOffset), StringOffset ArchiveAccountOffset = default(StringOffset), bool IsNetMode = false, bool IsMale = false, bool UseTemp = false, StringOffset ServerIpOffset = default(StringOffset), bool IsRelaxMode = false, int DungeonId = 0, bool IsBornAtCamera = false, bool IsOpenDebugService = false, bool DisableAutoStartServer = false, bool ReloadEditorConfig = false, bool ReloadConfigTable = false, bool IsLoginByNewUserName = false, EAccountType AccountType = EAccountType.Custom, StringOffset GmPathOnLoginOffset = default(StringOffset), int EditorPort = 0, int GameClientGmPort = 0, bool IsReLoadArchive = false, int PackageVersion = 0, bool IsCustomAttachServerIp = false, StringOffset AttachServerIpOffset = default(StringOffset), int AttachPlayerId = 0, bool IsUseMobileStreamingParamsInPie = false, bool IsUseHighAoi = false, bool IsStayInSubWp = false, StringOffset CustomPlayerNameOffset = default(StringOffset))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(29);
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
		AddIsBornAtCamera(builder, IsBornAtCamera);
		AddIsRelaxMode(builder, IsRelaxMode);
		AddUseTemp(builder, UseTemp);
		AddIsMale(builder, IsMale);
		AddIsNetMode(builder, IsNetMode);
		AddLoginAccountType(builder, LoginAccountType);
		return EndIEditorSaveConfig(builder);
	}

	public static void StartIEditorSaveConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(29);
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

	public static void AddIsBornAtCamera(FlatBufferBuilder builder, bool isBornAtCamera)
	{
		builder.AddBool(10, isBornAtCamera, false);
	}

	public static void AddIsOpenDebugService(FlatBufferBuilder builder, bool isOpenDebugService)
	{
		builder.AddBool(11, isOpenDebugService, false);
	}

	public static void AddDisableAutoStartServer(FlatBufferBuilder builder, bool disableAutoStartServer)
	{
		builder.AddBool(12, disableAutoStartServer, false);
	}

	public static void AddReloadEditorConfig(FlatBufferBuilder builder, bool reloadEditorConfig)
	{
		builder.AddBool(13, reloadEditorConfig, false);
	}

	public static void AddReloadConfigTable(FlatBufferBuilder builder, bool reloadConfigTable)
	{
		builder.AddBool(14, reloadConfigTable, false);
	}

	public static void AddIsLoginByNewUserName(FlatBufferBuilder builder, bool isLoginByNewUserName)
	{
		builder.AddBool(15, isLoginByNewUserName, false);
	}

	public static void AddAccountType(FlatBufferBuilder builder, EAccountType accountType)
	{
		builder.AddByte(16, (byte)accountType, (byte)0);
	}

	public static void AddGmPathOnLogin(FlatBufferBuilder builder, StringOffset gmPathOnLoginOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, gmPathOnLoginOffset.Value, 0);
	}

	public static void AddEditorPort(FlatBufferBuilder builder, int editorPort)
	{
		builder.AddInt(18, editorPort, 0);
	}

	public static void AddGameClientGmPort(FlatBufferBuilder builder, int gameClientGmPort)
	{
		builder.AddInt(19, gameClientGmPort, 0);
	}

	public static void AddIsReLoadArchive(FlatBufferBuilder builder, bool isReLoadArchive)
	{
		builder.AddBool(20, isReLoadArchive, false);
	}

	public static void AddPackageVersion(FlatBufferBuilder builder, int packageVersion)
	{
		builder.AddInt(21, packageVersion, 0);
	}

	public static void AddIsCustomAttachServerIp(FlatBufferBuilder builder, bool isCustomAttachServerIp)
	{
		builder.AddBool(22, isCustomAttachServerIp, false);
	}

	public static void AddAttachServerIp(FlatBufferBuilder builder, StringOffset attachServerIpOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(23, attachServerIpOffset.Value, 0);
	}

	public static void AddAttachPlayerId(FlatBufferBuilder builder, int attachPlayerId)
	{
		builder.AddInt(24, attachPlayerId, 0);
	}

	public static void AddIsUseMobileStreamingParamsInPie(FlatBufferBuilder builder, bool isUseMobileStreamingParamsInPie)
	{
		builder.AddBool(25, isUseMobileStreamingParamsInPie, false);
	}

	public static void AddIsUseHighAoi(FlatBufferBuilder builder, bool isUseHighAoi)
	{
		builder.AddBool(26, isUseHighAoi, false);
	}

	public static void AddIsStayInSubWp(FlatBufferBuilder builder, bool isStayInSubWp)
	{
		builder.AddBool(27, isStayInSubWp, false);
	}

	public static void AddCustomPlayerName(FlatBufferBuilder builder, StringOffset customPlayerNameOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(28, customPlayerNameOffset.Value, 0);
	}

	public static Offset<IEditorSaveConfig> EndIEditorSaveConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorSaveConfig>(builder.EndTable());
	}

	public IEditorSaveConfigT UnPack()
	{
		IEditorSaveConfigT editorSaveConfigT = new IEditorSaveConfigT();
		UnPackTo(editorSaveConfigT);
		return editorSaveConfigT;
	}

	public void UnPackTo(IEditorSaveConfigT _o)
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
		_o.IsBornAtCamera = IsBornAtCamera;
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
	}

	public static Offset<IEditorSaveConfig> Pack(FlatBufferBuilder builder, IEditorSaveConfigT _o)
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
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateIEditorSaveConfig(builder, accountOffset, _o.LoginAccountType, customAccountOffset, archiveAccountOffset, _o.IsNetMode, _o.IsMale, _o.UseTemp, serverIpOffset, _o.IsRelaxMode, _o.DungeonId, _o.IsBornAtCamera, _o.IsOpenDebugService, _o.DisableAutoStartServer, _o.ReloadEditorConfig, _o.ReloadConfigTable, _o.IsLoginByNewUserName, _o.AccountType, gmPathOnLoginOffset, _o.EditorPort, _o.GameClientGmPort, _o.IsReLoadArchive, _o.PackageVersion, _o.IsCustomAttachServerIp, attachServerIpOffset, _o.AttachPlayerId, _o.IsUseMobileStreamingParamsInPie, _o.IsUseHighAoi, _o.IsStayInSubWp, customPlayerNameOffset);
	}
}
