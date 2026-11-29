using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckActivityStateCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActivityId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EActivityState ActivityState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EActivityState.BeforeOpen;
			}
			return (EActivityState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckActivityStateCondition GetRootAsICheckActivityStateCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckActivityStateCondition(_bb, default);
	}

	public static ICheckActivityStateCondition GetRootAsICheckActivityStateCondition(ByteBuffer _bb, ICheckActivityStateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckActivityStateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckActivityStateCondition> CreateICheckActivityStateCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int ActivityId = 0, ECompare Compare = ECompare.Eq, EActivityState ActivityState = EActivityState.BeforeOpen)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddActivityId(builder, ActivityId);
		AddPreConditions(builder, PreConditionsOffset);
		AddActivityState(builder, ActivityState);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckActivityStateCondition(builder);
	}

	public static void StartICheckActivityStateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddActivityId(FlatBufferBuilder builder, int activityId)
	{
		builder.AddInt(2, activityId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static void AddActivityState(FlatBufferBuilder builder, EActivityState activityState)
	{
		builder.AddByte(4, (byte)activityState, (byte)0);
	}

	public static Offset<ICheckActivityStateCondition> EndICheckActivityStateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckActivityStateCondition>(builder.EndTable());
	}

	public ICheckActivityStateConditionT UnPack()
	{
		ICheckActivityStateConditionT checkActivityStateConditionT = new ICheckActivityStateConditionT();
		UnPackTo(checkActivityStateConditionT);
		return checkActivityStateConditionT;
	}

	public void UnPackTo(ICheckActivityStateConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.ActivityId = ActivityId;
		_o.Compare = Compare;
		_o.ActivityState = ActivityState;
	}

	public static Offset<ICheckActivityStateCondition> Pack(FlatBufferBuilder builder, ICheckActivityStateConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		return CreateICheckActivityStateCondition(builder, _o.Type, preConditionsOffset, _o.ActivityId, _o.Compare, _o.ActivityState);
	}
}
