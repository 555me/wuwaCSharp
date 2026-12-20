using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcMoveState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPatrolMoveState MoveState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPatrolMoveState.None;
			}
			return (EPatrolMoveState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECharPositionStateType CharPositionState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECharPositionStateType.Ground;
			}
			return (ECharPositionStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MoveSpeed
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

	public bool UseAbpMappingSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPasserbyNpcMoveState GetRootAsIPasserbyNpcMoveState(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcMoveState(_bb, default);
	}

	public static IPasserbyNpcMoveState GetRootAsIPasserbyNpcMoveState(ByteBuffer _bb, IPasserbyNpcMoveState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcMoveState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
