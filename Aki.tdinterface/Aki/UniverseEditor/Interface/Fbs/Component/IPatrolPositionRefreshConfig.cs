using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPatrolPositionRefreshConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TriggerConditionsTypeLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TriggerConditionsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IPatrolPositionRefreshAtNearestSplinePointToPlayer? Refresh
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPatrolPositionRefreshAtNearestSplinePointToPlayer).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IPatrolPositionRefreshConfig GetRootAsIPatrolPositionRefreshConfig(ByteBuffer _bb)
	{
		return GetRootAsIPatrolPositionRefreshConfig(_bb, default);
	}

	public static IPatrolPositionRefreshConfig GetRootAsIPatrolPositionRefreshConfig(ByteBuffer _bb, IPatrolPositionRefreshConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPatrolPositionRefreshConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPatrolPositionRefreshTrigger TriggerConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TPatrolPositionRefreshTrigger.NONE;
		}
		return (TPatrolPositionRefreshTrigger)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? TriggerConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
