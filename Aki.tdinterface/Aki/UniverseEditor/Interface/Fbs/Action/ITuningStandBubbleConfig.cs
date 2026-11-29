using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITuningStandBubbleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETuningStandBubbleTriggerType TriggerType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETuningStandBubbleTriggerType.Enter;
			}
			return (ETuningStandBubbleTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? Flow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITuningStandBubbleConfig GetRootAsITuningStandBubbleConfig(ByteBuffer _bb)
	{
		return GetRootAsITuningStandBubbleConfig(_bb, default);
	}

	public static ITuningStandBubbleConfig GetRootAsITuningStandBubbleConfig(ByteBuffer _bb, ITuningStandBubbleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITuningStandBubbleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITuningStandBubbleConfig> CreateITuningStandBubbleConfig(FlatBufferBuilder builder, ETuningStandBubbleTriggerType TriggerType = ETuningStandBubbleTriggerType.Enter, Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFlow(builder, FlowOffset);
		AddTriggerType(builder, TriggerType);
		return EndITuningStandBubbleConfig(builder);
	}

	public static void StartITuningStandBubbleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTriggerType(FlatBufferBuilder builder, ETuningStandBubbleTriggerType triggerType)
	{
		builder.AddByte(0, (byte)triggerType, (byte)0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowOffset.Value, 0);
	}

	public static Offset<ITuningStandBubbleConfig> EndITuningStandBubbleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITuningStandBubbleConfig>(builder.EndTable());
	}

	public ITuningStandBubbleConfigT UnPack()
	{
		ITuningStandBubbleConfigT tuningStandBubbleConfigT = new ITuningStandBubbleConfigT();
		UnPackTo(tuningStandBubbleConfigT);
		return tuningStandBubbleConfigT;
	}

	public void UnPackTo(ITuningStandBubbleConfigT _o)
	{
		_o.TriggerType = TriggerType;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
	}

	public static Offset<ITuningStandBubbleConfig> Pack(FlatBufferBuilder builder, ITuningStandBubbleConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		return CreateITuningStandBubbleConfig(builder, _o.TriggerType, flowOffset);
	}
}
