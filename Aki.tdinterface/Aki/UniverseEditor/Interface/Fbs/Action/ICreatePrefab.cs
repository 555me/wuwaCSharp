using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICreatePrefab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PosEntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TPrefabConfig ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPrefabConfig.NONE;
			}
			return (TPrefabConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarNameType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICreatePrefab GetRootAsICreatePrefab(ByteBuffer _bb)
	{
		return GetRootAsICreatePrefab(_bb, default);
	}

	public static ICreatePrefab GetRootAsICreatePrefab(ByteBuffer _bb, ICreatePrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICreatePrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPrefabConfig ConfigAsIPrefabConfig()
	{
		return this.Config<IPrefabConfig>().Value;
	}

	public IRandomPrefabConfig ConfigAsIRandomPrefabConfig()
	{
		return this.Config<IRandomPrefabConfig>().Value;
	}

	public IRoguePrefabConfig ConfigAsIRoguePrefabConfig()
	{
		return this.Config<IRoguePrefabConfig>().Value;
	}

	public IRoleTowerPrefabConfig ConfigAsIRoleTowerPrefabConfig()
	{
		return this.Config<IRoleTowerPrefabConfig>().Value;
	}

	public ISlashTowerPrefabConfig ConfigAsISlashTowerPrefabConfig()
	{
		return this.Config<ISlashTowerPrefabConfig>().Value;
	}

	public ITowerDungeonPrefabConfig ConfigAsITowerDungeonPrefabConfig()
	{
		return this.Config<ITowerDungeonPrefabConfig>().Value;
	}

	public TTable? VarName<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarNameAsIConstVarRef()
	{
		return this.VarName<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarNameAsIGlobalVarRef()
	{
		return this.VarName<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarNameAsIOtherVarRef()
	{
		return this.VarName<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarNameAsISelfVarRef()
	{
		return this.VarName<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarNameAsISystemVarRef()
	{
		return this.VarName<ISystemVarRef>().Value;
	}

	public static Offset<ICreatePrefab> CreateICreatePrefab(FlatBufferBuilder builder, int PosEntityId = 0, TPrefabConfig Config_type = TPrefabConfig.NONE, int ConfigOffset = 0, TVarRef VarName_type = TVarRef.NONE, int VarNameOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddVarName(builder, VarNameOffset);
		AddConfig(builder, ConfigOffset);
		AddPosEntityId(builder, PosEntityId);
		AddVarNameType(builder, VarName_type);
		AddConfigType(builder, Config_type);
		return EndICreatePrefab(builder);
	}

	public static void StartICreatePrefab(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddPosEntityId(FlatBufferBuilder builder, int posEntityId)
	{
		builder.AddInt(0, posEntityId, 0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TPrefabConfig configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static void AddVarNameType(FlatBufferBuilder builder, TVarRef varNameType)
	{
		builder.AddByte(3, (byte)varNameType, (byte)0);
	}

	public static void AddVarName(FlatBufferBuilder builder, int varNameOffset)
	{
		builder.AddOffset(4, varNameOffset, 0);
	}

	public static Offset<ICreatePrefab> EndICreatePrefab(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICreatePrefab>(builder.EndTable());
	}

	public ICreatePrefabT UnPack()
	{
		ICreatePrefabT createPrefabT = new ICreatePrefabT();
		UnPackTo(createPrefabT);
		return createPrefabT;
	}

	public void UnPackTo(ICreatePrefabT _o)
	{
		_o.PosEntityId = PosEntityId;
		_o.Config = new TPrefabConfigUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TPrefabConfig.IPrefabConfig:
			_o.Config.Value = (this.Config<IPrefabConfig>().HasValue ? this.Config<IPrefabConfig>().Value.UnPack() : null);
			break;
		case TPrefabConfig.IRandomPrefabConfig:
			_o.Config.Value = (this.Config<IRandomPrefabConfig>().HasValue ? this.Config<IRandomPrefabConfig>().Value.UnPack() : null);
			break;
		case TPrefabConfig.IRoguePrefabConfig:
			_o.Config.Value = (this.Config<IRoguePrefabConfig>().HasValue ? this.Config<IRoguePrefabConfig>().Value.UnPack() : null);
			break;
		case TPrefabConfig.IRoleTowerPrefabConfig:
			_o.Config.Value = (this.Config<IRoleTowerPrefabConfig>().HasValue ? this.Config<IRoleTowerPrefabConfig>().Value.UnPack() : null);
			break;
		case TPrefabConfig.ISlashTowerPrefabConfig:
			_o.Config.Value = (this.Config<ISlashTowerPrefabConfig>().HasValue ? this.Config<ISlashTowerPrefabConfig>().Value.UnPack() : null);
			break;
		case TPrefabConfig.ITowerDungeonPrefabConfig:
			_o.Config.Value = (this.Config<ITowerDungeonPrefabConfig>().HasValue ? this.Config<ITowerDungeonPrefabConfig>().Value.UnPack() : null);
			break;
		}
		_o.VarName = new TVarRefUnion();
		_o.VarName.Type = VarNameType;
		switch (VarNameType)
		{
		case TVarRef.IConstVarRef:
			_o.VarName.Value = (this.VarName<IConstVarRef>().HasValue ? this.VarName<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.VarName.Value = (this.VarName<IGlobalVarRef>().HasValue ? this.VarName<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.VarName.Value = (this.VarName<IOtherVarRef>().HasValue ? this.VarName<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.VarName.Value = (this.VarName<ISelfVarRef>().HasValue ? this.VarName<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.VarName.Value = (this.VarName<ISystemVarRef>().HasValue ? this.VarName<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICreatePrefab> Pack(FlatBufferBuilder builder, ICreatePrefabT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPrefabConfig config_type = ((_o.Config != null) ? _o.Config.Type : TPrefabConfig.NONE);
		int configOffset = ((_o.Config != null) ? TPrefabConfigUnion.Pack(builder, _o.Config) : 0);
		TVarRef varName_type = ((_o.VarName != null) ? _o.VarName.Type : TVarRef.NONE);
		int varNameOffset = ((_o.VarName != null) ? TVarRefUnion.Pack(builder, _o.VarName) : 0);
		return CreateICreatePrefab(builder, _o.PosEntityId, config_type, configOffset, varName_type, varNameOffset);
	}
}
