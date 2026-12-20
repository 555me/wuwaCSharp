using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckBvbChallengeState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ChallengeId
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

	public EBvbChallengeStateType ChallengeState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EBvbChallengeStateType.Default;
			}
			return (EBvbChallengeStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckBvbChallengeState GetRootAsICheckBvbChallengeState(ByteBuffer _bb)
	{
		return GetRootAsICheckBvbChallengeState(_bb, default);
	}

	public static ICheckBvbChallengeState GetRootAsICheckBvbChallengeState(ByteBuffer _bb, ICheckBvbChallengeState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckBvbChallengeState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
