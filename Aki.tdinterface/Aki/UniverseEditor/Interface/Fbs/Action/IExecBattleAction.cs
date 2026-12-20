using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecBattleAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TExecBattleOption BattleOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TExecBattleOption.NONE;
			}
			return (TExecBattleOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExecBattleAction GetRootAsIExecBattleAction(ByteBuffer _bb)
	{
		return GetRootAsIExecBattleAction(_bb, default);
	}

	public static IExecBattleAction GetRootAsIExecBattleAction(ByteBuffer _bb, IExecBattleAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecBattleAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BattleOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IExitMonsterMoveTarget BattleOptionAsIExitMonsterMoveTarget()
	{
		return this.BattleOption<IExitMonsterMoveTarget>().Value;
	}

	public IExitMonsterMoveWithSpline BattleOptionAsIExitMonsterMoveWithSpline()
	{
		return this.BattleOption<IExitMonsterMoveWithSpline>().Value;
	}

	public ISendBattleEvents BattleOptionAsISendBattleEvents()
	{
		return this.BattleOption<ISendBattleEvents>().Value;
	}

	public ISendBattleEventsForMonsterSummon BattleOptionAsISendBattleEventsForMonsterSummon()
	{
		return this.BattleOption<ISendBattleEventsForMonsterSummon>().Value;
	}

	public ISetBattleTags BattleOptionAsISetBattleTags()
	{
		return this.BattleOption<ISetBattleTags>().Value;
	}

	public ISetMonsterMoveTarget BattleOptionAsISetMonsterMoveTarget()
	{
		return this.BattleOption<ISetMonsterMoveTarget>().Value;
	}

	public ISetMonsterMoveWithSpline BattleOptionAsISetMonsterMoveWithSpline()
	{
		return this.BattleOption<ISetMonsterMoveWithSpline>().Value;
	}
}
