using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INotifyMonsterPerception : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetBattleStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetBattleStateType.SetBattleTag;
			}
			return (ESetBattleStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityIdsLength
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

	public TBattleStatePerceptionBehavior PerceptionBehaviorOptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TBattleStatePerceptionBehavior.NONE;
			}
			return (TBattleStatePerceptionBehavior)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INotifyMonsterPerception GetRootAsINotifyMonsterPerception(ByteBuffer _bb)
	{
		return GetRootAsINotifyMonsterPerception(_bb, default);
	}

	public static INotifyMonsterPerception GetRootAsINotifyMonsterPerception(ByteBuffer _bb, INotifyMonsterPerception obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INotifyMonsterPerception __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TTable? PerceptionBehaviorOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPerceptionNotifyGatherToEntity PerceptionBehaviorOptionAsIPerceptionNotifyGatherToEntity()
	{
		return this.PerceptionBehaviorOption<IPerceptionNotifyGatherToEntity>().Value;
	}

	public IPerceptionNotifyGatherToPlayer PerceptionBehaviorOptionAsIPerceptionNotifyGatherToPlayer()
	{
		return this.PerceptionBehaviorOption<IPerceptionNotifyGatherToPlayer>().Value;
	}
}
