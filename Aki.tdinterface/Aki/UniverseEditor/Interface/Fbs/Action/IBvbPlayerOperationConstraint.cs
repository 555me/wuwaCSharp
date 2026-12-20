using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbPlayerOperationConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TBvbPlayerOperationType EnableOperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TBvbPlayerOperationType.NONE;
			}
			return (TBvbPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsTheLast
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TidPromptTxt
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static IBvbPlayerOperationConstraint GetRootAsIBvbPlayerOperationConstraint(ByteBuffer _bb)
	{
		return GetRootAsIBvbPlayerOperationConstraint(_bb, default);
	}

	public static IBvbPlayerOperationConstraint GetRootAsIBvbPlayerOperationConstraint(ByteBuffer _bb, IBvbPlayerOperationConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbPlayerOperationConstraint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EnableOperation<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBvbChangeBoardCard EnableOperationAsIBvbChangeBoardCard()
	{
		return this.EnableOperation<IBvbChangeBoardCard>().Value;
	}

	public IBvbChangeHandCard EnableOperationAsIBvbChangeHandCard()
	{
		return this.EnableOperation<IBvbChangeHandCard>().Value;
	}

	public IBvbDeploy EnableOperationAsIBvbDeploy()
	{
		return this.EnableOperation<IBvbDeploy>().Value;
	}

	public IBvbEndTurn EnableOperationAsIBvbEndTurn()
	{
		return this.EnableOperation<IBvbEndTurn>().Value;
	}

	public IBvbEvolution EnableOperationAsIBvbEvolution()
	{
		return this.EnableOperation<IBvbEvolution>().Value;
	}

	public IBvbRecycleBoardCard EnableOperationAsIBvbRecycleBoardCard()
	{
		return this.EnableOperation<IBvbRecycleBoardCard>().Value;
	}

	public IBvbRecycleHandCard EnableOperationAsIBvbRecycleHandCard()
	{
		return this.EnableOperation<IBvbRecycleHandCard>().Value;
	}

	public IBvbSelectCard EnableOperationAsIBvbSelectCard()
	{
		return this.EnableOperation<IBvbSelectCard>().Value;
	}

	public IBvbUseFieldCardSkill EnableOperationAsIBvbUseFieldCardSkill()
	{
		return this.EnableOperation<IBvbUseFieldCardSkill>().Value;
	}

	public IBvbUseItemCardSkill EnableOperationAsIBvbUseItemCardSkill()
	{
		return this.EnableOperation<IBvbUseItemCardSkill>().Value;
	}
}
