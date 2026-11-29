using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPerformerAiMoveTo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPerformerAiMoveToConfig ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPerformerAiMoveToConfig.NONE;
			}
			return (TPerformerAiMoveToConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StopDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformerAiMoveTo GetRootAsIPerformerAiMoveTo(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiMoveTo(_bb, default);
	}

	public static IPerformerAiMoveTo GetRootAsIPerformerAiMoveTo(ByteBuffer _bb, IPerformerAiMoveTo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiMoveTo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPerformerAiMoveToEntity ConfigAsIPerformerAiMoveToEntity()
	{
		return this.Config<IPerformerAiMoveToEntity>().Value;
	}

	public IPerformerAiMoveToPlayer ConfigAsIPerformerAiMoveToPlayer()
	{
		return this.Config<IPerformerAiMoveToPlayer>().Value;
	}

	public IPerformerAiMoveToPosition ConfigAsIPerformerAiMoveToPosition()
	{
		return this.Config<IPerformerAiMoveToPosition>().Value;
	}

	public static Offset<IPerformerAiMoveTo> CreateIPerformerAiMoveTo(FlatBufferBuilder builder, TPerformerAiMoveToConfig Config_type = TPerformerAiMoveToConfig.NONE, int ConfigOffset = 0, float StopDistance = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddStopDistance(builder, StopDistance);
		AddConfig(builder, ConfigOffset);
		AddNullMask(builder, NullMask);
		AddConfigType(builder, Config_type);
		return EndIPerformerAiMoveTo(builder);
	}

	public static void StartIPerformerAiMoveTo(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TPerformerAiMoveToConfig configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static void AddStopDistance(FlatBufferBuilder builder, float stopDistance)
	{
		builder.AddFloat(2, stopDistance, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPerformerAiMoveTo> EndIPerformerAiMoveTo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiMoveTo>(builder.EndTable());
	}

	public IPerformerAiMoveToT UnPack()
	{
		IPerformerAiMoveToT performerAiMoveToT = new IPerformerAiMoveToT();
		UnPackTo(performerAiMoveToT);
		return performerAiMoveToT;
	}

	public void UnPackTo(IPerformerAiMoveToT _o)
	{
		_o.Config = new TPerformerAiMoveToConfigUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TPerformerAiMoveToConfig.IPerformerAiMoveToEntity:
			_o.Config.Value = (this.Config<IPerformerAiMoveToEntity>().HasValue ? this.Config<IPerformerAiMoveToEntity>().Value.UnPack() : null);
			break;
		case TPerformerAiMoveToConfig.IPerformerAiMoveToPlayer:
			_o.Config.Value = (this.Config<IPerformerAiMoveToPlayer>().HasValue ? this.Config<IPerformerAiMoveToPlayer>().Value.UnPack() : null);
			break;
		case TPerformerAiMoveToConfig.IPerformerAiMoveToPosition:
			_o.Config.Value = (this.Config<IPerformerAiMoveToPosition>().HasValue ? this.Config<IPerformerAiMoveToPosition>().Value.UnPack() : null);
			break;
		}
		_o.StopDistance = StopDistance;
		_o.NullMask = NullMask;
	}

	public static Offset<IPerformerAiMoveTo> Pack(FlatBufferBuilder builder, IPerformerAiMoveToT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPerformerAiMoveToConfig config_type = ((_o.Config != null) ? _o.Config.Type : TPerformerAiMoveToConfig.NONE);
		int configOffset = ((_o.Config != null) ? TPerformerAiMoveToConfigUnion.Pack(builder, _o.Config) : 0);
		return CreateIPerformerAiMoveTo(builder, config_type, configOffset, _o.StopDistance, _o.NullMask);
	}
}
