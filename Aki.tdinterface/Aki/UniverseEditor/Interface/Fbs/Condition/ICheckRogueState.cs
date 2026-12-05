using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRogueState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRogueStateType ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRogueStateType.NONE;
			}
			return (TRogueStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckRogueState GetRootAsICheckRogueState(ByteBuffer _bb)
	{
		return GetRootAsICheckRogueState(_bb, default);
	}

	public static ICheckRogueState GetRootAsICheckRogueState(ByteBuffer _bb, ICheckRogueState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRogueState __assign(int _i, ByteBuffer _bb)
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

	public ICheckRogueMiracleCreation ConfigAsICheckRogueMiracleCreation()
	{
		return this.Config<ICheckRogueMiracleCreation>().Value;
	}

	public ICheckRogueTalent ConfigAsICheckRogueTalent()
	{
		return this.Config<ICheckRogueTalent>().Value;
	}

	public static Offset<ICheckRogueState> CreateICheckRogueState(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, TRogueStateType Config_type = TRogueStateType.NONE, int ConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		AddType(builder, Type);
		return EndICheckRogueState(builder);
	}

	public static void StartICheckRogueState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TRogueStateType configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static Offset<ICheckRogueState> EndICheckRogueState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckRogueState>(builder.EndTable());
	}

	public ICheckRogueStateT UnPack()
	{
		ICheckRogueStateT checkRogueStateT = new ICheckRogueStateT();
		UnPackTo(checkRogueStateT);
		return checkRogueStateT;
	}

	public void UnPackTo(ICheckRogueStateT _o)
	{
		_o.Type = Type;
		_o.Config = new TRogueStateTypeUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TRogueStateType.ICheckRogueMiracleCreation:
			_o.Config.Value = (this.Config<ICheckRogueMiracleCreation>().HasValue ? this.Config<ICheckRogueMiracleCreation>().Value.UnPack() : null);
			break;
		case TRogueStateType.ICheckRogueTalent:
			_o.Config.Value = (this.Config<ICheckRogueTalent>().HasValue ? this.Config<ICheckRogueTalent>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckRogueState> Pack(FlatBufferBuilder builder, ICheckRogueStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRogueStateType config_type = ((_o.Config != null) ? _o.Config.Type : TRogueStateType.NONE);
		int configOffset = ((_o.Config != null) ? TRogueStateTypeUnion.Pack(builder, _o.Config) : 0);
		return CreateICheckRogueState(builder, _o.Type, config_type, configOffset);
	}
}
