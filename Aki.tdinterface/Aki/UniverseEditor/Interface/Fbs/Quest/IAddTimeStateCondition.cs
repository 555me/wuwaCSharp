using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAddTimeStateCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IEntityStateCondition? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityStateCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AddTime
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

	public static IAddTimeStateCondition GetRootAsIAddTimeStateCondition(ByteBuffer _bb)
	{
		return GetRootAsIAddTimeStateCondition(_bb, default);
	}

	public static IAddTimeStateCondition GetRootAsIAddTimeStateCondition(ByteBuffer _bb, IAddTimeStateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddTimeStateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAddTimeStateCondition> CreateIAddTimeStateCondition(FlatBufferBuilder builder, Offset<IEntityStateCondition> ConditionOffset = default(Offset<IEntityStateCondition>), int AddTime = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAddTime(builder, AddTime);
		AddCondition(builder, ConditionOffset);
		return EndIAddTimeStateCondition(builder);
	}

	public static void StartIAddTimeStateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IEntityStateCondition> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddAddTime(FlatBufferBuilder builder, int addTime)
	{
		builder.AddInt(1, addTime, 0);
	}

	public static Offset<IAddTimeStateCondition> EndIAddTimeStateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddTimeStateCondition>(builder.EndTable());
	}

	public IAddTimeStateConditionT UnPack()
	{
		IAddTimeStateConditionT addTimeStateConditionT = new IAddTimeStateConditionT();
		UnPackTo(addTimeStateConditionT);
		return addTimeStateConditionT;
	}

	public void UnPackTo(IAddTimeStateConditionT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.AddTime = AddTime;
	}

	public static Offset<IAddTimeStateCondition> Pack(FlatBufferBuilder builder, IAddTimeStateConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityStateCondition> conditionOffset = ((_o.Condition == null) ? default(Offset<IEntityStateCondition>) : IEntityStateCondition.Pack(builder, _o.Condition));
		return CreateIAddTimeStateCondition(builder, conditionOffset, _o.AddTime);
	}
}
