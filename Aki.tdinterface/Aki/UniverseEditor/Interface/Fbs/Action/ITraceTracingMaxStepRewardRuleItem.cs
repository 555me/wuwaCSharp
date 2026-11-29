using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITraceTracingMaxStepRewardRuleItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RestartCount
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

	public int AddStep
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITraceTracingMaxStepRewardRuleItem GetRootAsITraceTracingMaxStepRewardRuleItem(ByteBuffer _bb)
	{
		return GetRootAsITraceTracingMaxStepRewardRuleItem(_bb, default);
	}

	public static ITraceTracingMaxStepRewardRuleItem GetRootAsITraceTracingMaxStepRewardRuleItem(ByteBuffer _bb, ITraceTracingMaxStepRewardRuleItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITraceTracingMaxStepRewardRuleItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITraceTracingMaxStepRewardRuleItem> CreateITraceTracingMaxStepRewardRuleItem(FlatBufferBuilder builder, int RestartCount = 0, int AddStep = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAddStep(builder, AddStep);
		AddRestartCount(builder, RestartCount);
		return EndITraceTracingMaxStepRewardRuleItem(builder);
	}

	public static void StartITraceTracingMaxStepRewardRuleItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRestartCount(FlatBufferBuilder builder, int restartCount)
	{
		builder.AddInt(0, restartCount, 0);
	}

	public static void AddAddStep(FlatBufferBuilder builder, int addStep)
	{
		builder.AddInt(1, addStep, 0);
	}

	public static Offset<ITraceTracingMaxStepRewardRuleItem> EndITraceTracingMaxStepRewardRuleItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITraceTracingMaxStepRewardRuleItem>(builder.EndTable());
	}

	public ITraceTracingMaxStepRewardRuleItemT UnPack()
	{
		ITraceTracingMaxStepRewardRuleItemT traceTracingMaxStepRewardRuleItemT = new ITraceTracingMaxStepRewardRuleItemT();
		UnPackTo(traceTracingMaxStepRewardRuleItemT);
		return traceTracingMaxStepRewardRuleItemT;
	}

	public void UnPackTo(ITraceTracingMaxStepRewardRuleItemT _o)
	{
		_o.RestartCount = RestartCount;
		_o.AddStep = AddStep;
	}

	public static Offset<ITraceTracingMaxStepRewardRuleItem> Pack(FlatBufferBuilder builder, ITraceTracingMaxStepRewardRuleItemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITraceTracingMaxStepRewardRuleItem(builder, _o.RestartCount, _o.AddStep);
	}
}
