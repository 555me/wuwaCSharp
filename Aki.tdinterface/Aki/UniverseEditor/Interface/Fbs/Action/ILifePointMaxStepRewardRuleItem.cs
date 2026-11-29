using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILifePointMaxStepRewardRuleItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PaintCount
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

	public static ILifePointMaxStepRewardRuleItem GetRootAsILifePointMaxStepRewardRuleItem(ByteBuffer _bb)
	{
		return GetRootAsILifePointMaxStepRewardRuleItem(_bb, default);
	}

	public static ILifePointMaxStepRewardRuleItem GetRootAsILifePointMaxStepRewardRuleItem(ByteBuffer _bb, ILifePointMaxStepRewardRuleItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILifePointMaxStepRewardRuleItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILifePointMaxStepRewardRuleItem> CreateILifePointMaxStepRewardRuleItem(FlatBufferBuilder builder, int PaintCount = 0, int AddStep = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAddStep(builder, AddStep);
		AddPaintCount(builder, PaintCount);
		return EndILifePointMaxStepRewardRuleItem(builder);
	}

	public static void StartILifePointMaxStepRewardRuleItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPaintCount(FlatBufferBuilder builder, int paintCount)
	{
		builder.AddInt(0, paintCount, 0);
	}

	public static void AddAddStep(FlatBufferBuilder builder, int addStep)
	{
		builder.AddInt(1, addStep, 0);
	}

	public static Offset<ILifePointMaxStepRewardRuleItem> EndILifePointMaxStepRewardRuleItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILifePointMaxStepRewardRuleItem>(builder.EndTable());
	}

	public ILifePointMaxStepRewardRuleItemT UnPack()
	{
		ILifePointMaxStepRewardRuleItemT lifePointMaxStepRewardRuleItemT = new ILifePointMaxStepRewardRuleItemT();
		UnPackTo(lifePointMaxStepRewardRuleItemT);
		return lifePointMaxStepRewardRuleItemT;
	}

	public void UnPackTo(ILifePointMaxStepRewardRuleItemT _o)
	{
		_o.PaintCount = PaintCount;
		_o.AddStep = AddStep;
	}

	public static Offset<ILifePointMaxStepRewardRuleItem> Pack(FlatBufferBuilder builder, ILifePointMaxStepRewardRuleItemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILifePointMaxStepRewardRuleItem(builder, _o.PaintCount, _o.AddStep);
	}
}
