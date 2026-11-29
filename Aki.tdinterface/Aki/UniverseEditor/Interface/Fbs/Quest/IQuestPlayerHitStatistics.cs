using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestPlayerHitStatistics : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStatisticsEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStatisticsEventType.Collect;
			}
			return (EStatisticsEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TQuestPlayerHitStatistics ConfigType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TQuestPlayerHitStatistics.NONE;
			}
			return (TQuestPlayerHitStatistics)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestPlayerHitStatistics GetRootAsIQuestPlayerHitStatistics(ByteBuffer _bb)
	{
		return GetRootAsIQuestPlayerHitStatistics(_bb, default);
	}

	public static IQuestPlayerHitStatistics GetRootAsIQuestPlayerHitStatistics(ByteBuffer _bb, IQuestPlayerHitStatistics obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestPlayerHitStatistics __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarAsIConstVarRef()
	{
		return this.Var<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarAsIGlobalVarRef()
	{
		return this.Var<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarAsIOtherVarRef()
	{
		return this.Var<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarAsISelfVarRef()
	{
		return this.Var<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarAsISystemVarRef()
	{
		return this.Var<ISystemVarRef>().Value;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IQuestPlayerBeDamage ConfigAsIQuestPlayerBeDamage()
	{
		return this.Config<IQuestPlayerBeDamage>().Value;
	}

	public IQuestPlayerHitCount ConfigAsIQuestPlayerHitCount()
	{
		return this.Config<IQuestPlayerHitCount>().Value;
	}

	public static Offset<IQuestPlayerHitStatistics> CreateIQuestPlayerHitStatistics(FlatBufferBuilder builder, EStatisticsEventType Type = EStatisticsEventType.Collect, TVarRef Var_type = TVarRef.NONE, int VarOffset = 0, TQuestPlayerHitStatistics Config_type = TQuestPlayerHitStatistics.NONE, int ConfigOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddConfig(builder, ConfigOffset);
		AddVar(builder, VarOffset);
		AddConfigType(builder, Config_type);
		AddVarType(builder, Var_type);
		AddType(builder, Type);
		return EndIQuestPlayerHitStatistics(builder);
	}

	public static void StartIQuestPlayerHitStatistics(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EStatisticsEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVarType(FlatBufferBuilder builder, TVarRef varType)
	{
		builder.AddByte(1, (byte)varType, (byte)0);
	}

	public static void AddVar(FlatBufferBuilder builder, int varOffset)
	{
		builder.AddOffset(2, varOffset, 0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TQuestPlayerHitStatistics configType)
	{
		builder.AddByte(3, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(4, configOffset, 0);
	}

	public static Offset<IQuestPlayerHitStatistics> EndIQuestPlayerHitStatistics(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestPlayerHitStatistics>(builder.EndTable());
	}

	public IQuestPlayerHitStatisticsT UnPack()
	{
		IQuestPlayerHitStatisticsT questPlayerHitStatisticsT = new IQuestPlayerHitStatisticsT();
		UnPackTo(questPlayerHitStatisticsT);
		return questPlayerHitStatisticsT;
	}

	public void UnPackTo(IQuestPlayerHitStatisticsT _o)
	{
		_o.Type = Type;
		_o.Var = new TVarRefUnion();
		_o.Var.Type = VarType;
		switch (VarType)
		{
		case TVarRef.IConstVarRef:
			_o.Var.Value = (this.Var<IConstVarRef>().HasValue ? this.Var<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Var.Value = (this.Var<IGlobalVarRef>().HasValue ? this.Var<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Var.Value = (this.Var<IOtherVarRef>().HasValue ? this.Var<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Var.Value = (this.Var<ISelfVarRef>().HasValue ? this.Var<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Var.Value = (this.Var<ISystemVarRef>().HasValue ? this.Var<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.Config = new TQuestPlayerHitStatisticsUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TQuestPlayerHitStatistics.IQuestPlayerBeDamage:
			_o.Config.Value = (this.Config<IQuestPlayerBeDamage>().HasValue ? this.Config<IQuestPlayerBeDamage>().Value.UnPack() : null);
			break;
		case TQuestPlayerHitStatistics.IQuestPlayerHitCount:
			_o.Config.Value = (this.Config<IQuestPlayerHitCount>().HasValue ? this.Config<IQuestPlayerHitCount>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IQuestPlayerHitStatistics> Pack(FlatBufferBuilder builder, IQuestPlayerHitStatisticsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var_type = ((_o.Var != null) ? _o.Var.Type : TVarRef.NONE);
		int varOffset = ((_o.Var != null) ? TVarRefUnion.Pack(builder, _o.Var) : 0);
		TQuestPlayerHitStatistics config_type = ((_o.Config != null) ? _o.Config.Type : TQuestPlayerHitStatistics.NONE);
		int configOffset = ((_o.Config != null) ? TQuestPlayerHitStatisticsUnion.Pack(builder, _o.Config) : 0);
		return CreateIQuestPlayerHitStatistics(builder, _o.Type, var_type, varOffset, config_type, configOffset);
	}
}
