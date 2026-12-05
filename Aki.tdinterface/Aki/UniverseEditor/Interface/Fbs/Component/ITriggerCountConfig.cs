using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerCountConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TriggerCount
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

	public float TriggerInterval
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITriggerCountConfig GetRootAsITriggerCountConfig(ByteBuffer _bb)
	{
		return GetRootAsITriggerCountConfig(_bb, default);
	}

	public static ITriggerCountConfig GetRootAsITriggerCountConfig(ByteBuffer _bb, ITriggerCountConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerCountConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITriggerCountConfig> CreateITriggerCountConfig(FlatBufferBuilder builder, int TriggerCount = 0, float TriggerInterval = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTriggerInterval(builder, TriggerInterval);
		AddTriggerCount(builder, TriggerCount);
		return EndITriggerCountConfig(builder);
	}

	public static void StartITriggerCountConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTriggerCount(FlatBufferBuilder builder, int triggerCount)
	{
		builder.AddInt(0, triggerCount, 0);
	}

	public static void AddTriggerInterval(FlatBufferBuilder builder, float triggerInterval)
	{
		builder.AddFloat(1, triggerInterval, 0.0);
	}

	public static Offset<ITriggerCountConfig> EndITriggerCountConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerCountConfig>(builder.EndTable());
	}

	public ITriggerCountConfigT UnPack()
	{
		ITriggerCountConfigT triggerCountConfigT = new ITriggerCountConfigT();
		UnPackTo(triggerCountConfigT);
		return triggerCountConfigT;
	}

	public void UnPackTo(ITriggerCountConfigT _o)
	{
		_o.TriggerCount = TriggerCount;
		_o.TriggerInterval = TriggerInterval;
	}

	public static Offset<ITriggerCountConfig> Pack(FlatBufferBuilder builder, ITriggerCountConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITriggerCountConfig(builder, _o.TriggerCount, _o.TriggerInterval);
	}
}
