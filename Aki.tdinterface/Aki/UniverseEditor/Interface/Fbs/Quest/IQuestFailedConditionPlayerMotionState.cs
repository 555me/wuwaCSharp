using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestFailedConditionPlayerMotionState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerMotionState MotionState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerMotionState.Ground;
			}
			return (EPlayerMotionState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestFailedConditionPlayerMotionState GetRootAsIQuestFailedConditionPlayerMotionState(ByteBuffer _bb)
	{
		return GetRootAsIQuestFailedConditionPlayerMotionState(_bb, default);
	}

	public static IQuestFailedConditionPlayerMotionState GetRootAsIQuestFailedConditionPlayerMotionState(ByteBuffer _bb, IQuestFailedConditionPlayerMotionState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestFailedConditionPlayerMotionState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestFailedConditionPlayerMotionState> CreateIQuestFailedConditionPlayerMotionState(FlatBufferBuilder builder, EPlayerMotionState MotionState = EPlayerMotionState.Ground, ECompare Compare = ECompare.Eq)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCompare(builder, Compare);
		AddMotionState(builder, MotionState);
		return EndIQuestFailedConditionPlayerMotionState(builder);
	}

	public static void StartIQuestFailedConditionPlayerMotionState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMotionState(FlatBufferBuilder builder, EPlayerMotionState motionState)
	{
		builder.AddByte(0, (byte)motionState, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static Offset<IQuestFailedConditionPlayerMotionState> EndIQuestFailedConditionPlayerMotionState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestFailedConditionPlayerMotionState>(builder.EndTable());
	}

	public IQuestFailedConditionPlayerMotionStateT UnPack()
	{
		IQuestFailedConditionPlayerMotionStateT questFailedConditionPlayerMotionStateT = new IQuestFailedConditionPlayerMotionStateT();
		UnPackTo(questFailedConditionPlayerMotionStateT);
		return questFailedConditionPlayerMotionStateT;
	}

	public void UnPackTo(IQuestFailedConditionPlayerMotionStateT _o)
	{
		_o.MotionState = MotionState;
		_o.Compare = Compare;
	}

	public static Offset<IQuestFailedConditionPlayerMotionState> Pack(FlatBufferBuilder builder, IQuestFailedConditionPlayerMotionStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestFailedConditionPlayerMotionState(builder, _o.MotionState, _o.Compare);
	}
}
