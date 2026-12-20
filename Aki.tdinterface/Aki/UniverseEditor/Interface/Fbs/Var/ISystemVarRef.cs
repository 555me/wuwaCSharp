using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ISystemVarRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVar Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVar.Boolean;
			}
			return (EVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVarRefSource Source
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarRefSource.Constant;
			}
			return (EVarRefSource)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSystemVar VarType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSystemVar.NONE;
			}
			return (TSystemVar)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISystemVarRef GetRootAsISystemVarRef(ByteBuffer _bb)
	{
		return GetRootAsISystemVarRef(_bb, default);
	}

	public static ISystemVarRef GetRootAsISystemVarRef(ByteBuffer _bb, ISystemVarRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISystemVarRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBvbAdjustPosPreference VarAsIBvbAdjustPosPreference()
	{
		return this.Var<IBvbAdjustPosPreference>().Value;
	}

	public IBvbCurRound VarAsIBvbCurRound()
	{
		return this.Var<IBvbCurRound>().Value;
	}

	public IBvbDungeonStage VarAsIBvbDungeonStage()
	{
		return this.Var<IBvbDungeonStage>().Value;
	}

	public IBvbFetchHandCard VarAsIBvbFetchHandCard()
	{
		return this.Var<IBvbFetchHandCard>().Value;
	}

	public IBvbGetBoardCard VarAsIBvbGetBoardCard()
	{
		return this.Var<IBvbGetBoardCard>().Value;
	}

	public IBvbGetCardChangeUse VarAsIBvbGetCardChangeUse()
	{
		return this.Var<IBvbGetCardChangeUse>().Value;
	}

	public IBvbGetCardEvolvedUse VarAsIBvbGetCardEvolvedUse()
	{
		return this.Var<IBvbGetCardEvolvedUse>().Value;
	}

	public IBvbGetCardPos VarAsIBvbGetCardPos()
	{
		return this.Var<IBvbGetCardPos>().Value;
	}

	public IBvbMaxBoardCardCount VarAsIBvbMaxBoardCardCount()
	{
		return this.Var<IBvbMaxBoardCardCount>().Value;
	}

	public IBvbMaxRound VarAsIBvbMaxRound()
	{
		return this.Var<IBvbMaxRound>().Value;
	}

	public IBvbNpcCardNum VarAsIBvbNpcCardNum()
	{
		return this.Var<IBvbNpcCardNum>().Value;
	}

	public IBvbNpcCurBoardCardCount VarAsIBvbNpcCurBoardCardCount()
	{
		return this.Var<IBvbNpcCurBoardCardCount>().Value;
	}

	public IBvbNpcCurEnergy VarAsIBvbNpcCurEnergy()
	{
		return this.Var<IBvbNpcCurEnergy>().Value;
	}

	public IBvbNpcHp VarAsIBvbNpcHp()
	{
		return this.Var<IBvbNpcHp>().Value;
	}

	public IBvbNpcHpValue VarAsIBvbNpcHpValue()
	{
		return this.Var<IBvbNpcHpValue>().Value;
	}

	public IBvbNpcScore VarAsIBvbNpcScore()
	{
		return this.Var<IBvbNpcScore>().Value;
	}

	public IBvbPlayerHp VarAsIBvbPlayerHp()
	{
		return this.Var<IBvbPlayerHp>().Value;
	}

	public IBvbPlayerHpValue VarAsIBvbPlayerHpValue()
	{
		return this.Var<IBvbPlayerHpValue>().Value;
	}

	public IBvbPlayerScore VarAsIBvbPlayerScore()
	{
		return this.Var<IBvbPlayerScore>().Value;
	}

	public IBvbRemainEvolveTimeThisTurn VarAsIBvbRemainEvolveTimeThisTurn()
	{
		return this.Var<IBvbRemainEvolveTimeThisTurn>().Value;
	}

	public ICommonHostToTargetDistance VarAsICommonHostToTargetDistance()
	{
		return this.Var<ICommonHostToTargetDistance>().Value;
	}

	public ICommonHotFixVar VarAsICommonHotFixVar()
	{
		return this.Var<ICommonHotFixVar>().Value;
	}

	public IQuestBranchPageId VarAsIQuestBranchPageId()
	{
		return this.Var<IQuestBranchPageId>().Value;
	}

	public IBvbCustomSystemVarInt VarAsIBvbCustomSystemVarInt()
	{
		return this.Var<IBvbCustomSystemVarInt>().Value;
	}

	public IBvbCustomSystemVarFloat VarAsIBvbCustomSystemVarFloat()
	{
		return this.Var<IBvbCustomSystemVarFloat>().Value;
	}
}
