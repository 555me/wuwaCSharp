using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemPatrol : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneItemAiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneItemAiType.SceneItemPatrol;
			}
			return (ESceneItemAiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? EnableCondition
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

	public IConditionGroup? DisableCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool HideWhenDisable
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

	public TSceneItemAiPatrolType PatrolTypeType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TSceneItemAiPatrolType.NONE;
			}
			return (TSceneItemAiPatrolType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISceneItemPatrol GetRootAsISceneItemPatrol(ByteBuffer _bb)
	{
		return GetRootAsISceneItemPatrol(_bb, default);
	}

	public static ISceneItemPatrol GetRootAsISceneItemPatrol(ByteBuffer _bb, ISceneItemPatrol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemPatrol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PatrolType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneItemAiPatrolByGameTime PatrolTypeAsISceneItemAiPatrolByGameTime()
	{
		return this.PatrolType<ISceneItemAiPatrolByGameTime>().Value;
	}

	public ISceneItemAiPatrolBySpline PatrolTypeAsISceneItemAiPatrolBySpline()
	{
		return this.PatrolType<ISceneItemAiPatrolBySpline>().Value;
	}
}
