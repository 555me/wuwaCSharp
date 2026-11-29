using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IOutAreaBorderTimerConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOutAreaBorderType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOutAreaBorderType.TeleportTimer;
			}
			return (EOutAreaBorderType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float OutAreaBorderTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TeleportTransitionConfigId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IOutAreaBorderDownTimeTextTip? OutAreaBorderTipOption
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IOutAreaBorderDownTimeTextTip).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOutAreaBorderBuffEffect? OutAreaBorderEffectOption
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IOutAreaBorderBuffEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOutAreaBorderTimerConfig GetRootAsIOutAreaBorderTimerConfig(ByteBuffer _bb)
	{
		return GetRootAsIOutAreaBorderTimerConfig(_bb, default);
	}

	public static IOutAreaBorderTimerConfig GetRootAsIOutAreaBorderTimerConfig(ByteBuffer _bb, IOutAreaBorderTimerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOutAreaBorderTimerConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOutAreaBorderTimerConfig> CreateIOutAreaBorderTimerConfig(FlatBufferBuilder builder, EOutAreaBorderType Type = EOutAreaBorderType.TeleportTimer, float OutAreaBorderTime = 0f, int TeleportTransitionConfigId = 0, Offset<IOutAreaBorderDownTimeTextTip> OutAreaBorderTipOptionOffset = default(Offset<IOutAreaBorderDownTimeTextTip>), Offset<IOutAreaBorderBuffEffect> OutAreaBorderEffectOptionOffset = default(Offset<IOutAreaBorderBuffEffect>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOutAreaBorderEffectOption(builder, OutAreaBorderEffectOptionOffset);
		AddOutAreaBorderTipOption(builder, OutAreaBorderTipOptionOffset);
		AddTeleportTransitionConfigId(builder, TeleportTransitionConfigId);
		AddOutAreaBorderTime(builder, OutAreaBorderTime);
		AddType(builder, Type);
		return EndIOutAreaBorderTimerConfig(builder);
	}

	public static void StartIOutAreaBorderTimerConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EOutAreaBorderType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOutAreaBorderTime(FlatBufferBuilder builder, float outAreaBorderTime)
	{
		builder.AddFloat(1, outAreaBorderTime, 0.0);
	}

	public static void AddTeleportTransitionConfigId(FlatBufferBuilder builder, int teleportTransitionConfigId)
	{
		builder.AddInt(2, teleportTransitionConfigId, 0);
	}

	public static void AddOutAreaBorderTipOption(FlatBufferBuilder builder, Offset<IOutAreaBorderDownTimeTextTip> outAreaBorderTipOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, outAreaBorderTipOptionOffset.Value, 0);
	}

	public static void AddOutAreaBorderEffectOption(FlatBufferBuilder builder, Offset<IOutAreaBorderBuffEffect> outAreaBorderEffectOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, outAreaBorderEffectOptionOffset.Value, 0);
	}

	public static Offset<IOutAreaBorderTimerConfig> EndIOutAreaBorderTimerConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOutAreaBorderTimerConfig>(builder.EndTable());
	}

	public IOutAreaBorderTimerConfigT UnPack()
	{
		IOutAreaBorderTimerConfigT outAreaBorderTimerConfigT = new IOutAreaBorderTimerConfigT();
		UnPackTo(outAreaBorderTimerConfigT);
		return outAreaBorderTimerConfigT;
	}

	public void UnPackTo(IOutAreaBorderTimerConfigT _o)
	{
		_o.Type = Type;
		_o.OutAreaBorderTime = OutAreaBorderTime;
		_o.TeleportTransitionConfigId = TeleportTransitionConfigId;
		_o.OutAreaBorderTipOption = (OutAreaBorderTipOption.HasValue ? OutAreaBorderTipOption.Value.UnPack() : null);
		_o.OutAreaBorderEffectOption = (OutAreaBorderEffectOption.HasValue ? OutAreaBorderEffectOption.Value.UnPack() : null);
	}

	public static Offset<IOutAreaBorderTimerConfig> Pack(FlatBufferBuilder builder, IOutAreaBorderTimerConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IOutAreaBorderDownTimeTextTip> outAreaBorderTipOptionOffset = ((_o.OutAreaBorderTipOption == null) ? default(Offset<IOutAreaBorderDownTimeTextTip>) : IOutAreaBorderDownTimeTextTip.Pack(builder, _o.OutAreaBorderTipOption));
		Offset<IOutAreaBorderBuffEffect> outAreaBorderEffectOptionOffset = ((_o.OutAreaBorderEffectOption == null) ? default(Offset<IOutAreaBorderBuffEffect>) : IOutAreaBorderBuffEffect.Pack(builder, _o.OutAreaBorderEffectOption));
		return CreateIOutAreaBorderTimerConfig(builder, _o.Type, _o.OutAreaBorderTime, _o.TeleportTransitionConfigId, outAreaBorderTipOptionOffset, outAreaBorderEffectOptionOffset);
	}
}
