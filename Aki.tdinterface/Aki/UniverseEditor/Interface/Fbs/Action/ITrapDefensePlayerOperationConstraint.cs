using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITrapDefensePlayerOperationConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTrapDefensePlayerOperationType DisableOperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTrapDefensePlayerOperationType.NONE;
			}
			return (TTrapDefensePlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsConstrained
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

	public static ITrapDefensePlayerOperationConstraint GetRootAsITrapDefensePlayerOperationConstraint(ByteBuffer _bb)
	{
		return GetRootAsITrapDefensePlayerOperationConstraint(_bb, default);
	}

	public static ITrapDefensePlayerOperationConstraint GetRootAsITrapDefensePlayerOperationConstraint(ByteBuffer _bb, ITrapDefensePlayerOperationConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefensePlayerOperationConstraint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DisableOperation<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITrapDefensePlayerOperationConstructTrap DisableOperationAsITrapDefensePlayerOperationConstructTrap()
	{
		return this.DisableOperation<ITrapDefensePlayerOperationConstructTrap>().Value;
	}

	public ITrapDefensePlayerOperationRecycleTrap DisableOperationAsITrapDefensePlayerOperationRecycleTrap()
	{
		return this.DisableOperation<ITrapDefensePlayerOperationRecycleTrap>().Value;
	}

	public ITrapDefensePlayerOperationSpawnMonster DisableOperationAsITrapDefensePlayerOperationSpawnMonster()
	{
		return this.DisableOperation<ITrapDefensePlayerOperationSpawnMonster>().Value;
	}
}
