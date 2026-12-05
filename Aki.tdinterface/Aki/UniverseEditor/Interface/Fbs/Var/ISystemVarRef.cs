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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<ISystemVarRef> CreateISystemVarRef(FlatBufferBuilder builder, EVar Type = EVar.Boolean, EVarRefSource Source = EVarRefSource.Constant, TSystemVar Var_type = TSystemVar.NONE, int VarOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddVar(builder, VarOffset);
		AddVarType(builder, Var_type);
		AddSource(builder, Source);
		AddType(builder, Type);
		return EndISystemVarRef(builder);
	}

	public static void StartISystemVarRef(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVar type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSource(FlatBufferBuilder builder, EVarRefSource source)
	{
		builder.AddByte(1, (byte)source, (byte)0);
	}

	public static void AddVarType(FlatBufferBuilder builder, TSystemVar varType)
	{
		builder.AddByte(2, (byte)varType, (byte)0);
	}

	public static void AddVar(FlatBufferBuilder builder, int varOffset)
	{
		builder.AddOffset(3, varOffset, 0);
	}

	public static Offset<ISystemVarRef> EndISystemVarRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISystemVarRef>(builder.EndTable());
	}

	public ISystemVarRefT UnPack()
	{
		ISystemVarRefT systemVarRefT = new ISystemVarRefT();
		UnPackTo(systemVarRefT);
		return systemVarRefT;
	}

	public void UnPackTo(ISystemVarRefT _o)
	{
		_o.Type = Type;
		_o.Source = Source;
		_o.Var = new TSystemVarUnion();
		_o.Var.Type = VarType;
		switch (VarType)
		{
		case TSystemVar.IBvbAdjustPosPreference:
			_o.Var.Value = (this.Var<IBvbAdjustPosPreference>().HasValue ? this.Var<IBvbAdjustPosPreference>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbCurRound:
			_o.Var.Value = (this.Var<IBvbCurRound>().HasValue ? this.Var<IBvbCurRound>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbDungeonStage:
			_o.Var.Value = (this.Var<IBvbDungeonStage>().HasValue ? this.Var<IBvbDungeonStage>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbFetchHandCard:
			_o.Var.Value = (this.Var<IBvbFetchHandCard>().HasValue ? this.Var<IBvbFetchHandCard>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbGetBoardCard:
			_o.Var.Value = (this.Var<IBvbGetBoardCard>().HasValue ? this.Var<IBvbGetBoardCard>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbGetCardChangeUse:
			_o.Var.Value = (this.Var<IBvbGetCardChangeUse>().HasValue ? this.Var<IBvbGetCardChangeUse>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbGetCardEvolvedUse:
			_o.Var.Value = (this.Var<IBvbGetCardEvolvedUse>().HasValue ? this.Var<IBvbGetCardEvolvedUse>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbGetCardPos:
			_o.Var.Value = (this.Var<IBvbGetCardPos>().HasValue ? this.Var<IBvbGetCardPos>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbMaxBoardCardCount:
			_o.Var.Value = (this.Var<IBvbMaxBoardCardCount>().HasValue ? this.Var<IBvbMaxBoardCardCount>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbMaxRound:
			_o.Var.Value = (this.Var<IBvbMaxRound>().HasValue ? this.Var<IBvbMaxRound>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbNpcCardNum:
			_o.Var.Value = (this.Var<IBvbNpcCardNum>().HasValue ? this.Var<IBvbNpcCardNum>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbNpcCurBoardCardCount:
			_o.Var.Value = (this.Var<IBvbNpcCurBoardCardCount>().HasValue ? this.Var<IBvbNpcCurBoardCardCount>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbNpcCurEnergy:
			_o.Var.Value = (this.Var<IBvbNpcCurEnergy>().HasValue ? this.Var<IBvbNpcCurEnergy>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbNpcHp:
			_o.Var.Value = (this.Var<IBvbNpcHp>().HasValue ? this.Var<IBvbNpcHp>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbNpcHpValue:
			_o.Var.Value = (this.Var<IBvbNpcHpValue>().HasValue ? this.Var<IBvbNpcHpValue>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbNpcScore:
			_o.Var.Value = (this.Var<IBvbNpcScore>().HasValue ? this.Var<IBvbNpcScore>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbPlayerHp:
			_o.Var.Value = (this.Var<IBvbPlayerHp>().HasValue ? this.Var<IBvbPlayerHp>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbPlayerHpValue:
			_o.Var.Value = (this.Var<IBvbPlayerHpValue>().HasValue ? this.Var<IBvbPlayerHpValue>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbPlayerScore:
			_o.Var.Value = (this.Var<IBvbPlayerScore>().HasValue ? this.Var<IBvbPlayerScore>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbRemainEvolveTimeThisTurn:
			_o.Var.Value = (this.Var<IBvbRemainEvolveTimeThisTurn>().HasValue ? this.Var<IBvbRemainEvolveTimeThisTurn>().Value.UnPack() : null);
			break;
		case TSystemVar.ICommonHostToTargetDistance:
			_o.Var.Value = (this.Var<ICommonHostToTargetDistance>().HasValue ? this.Var<ICommonHostToTargetDistance>().Value.UnPack() : null);
			break;
		case TSystemVar.ICommonHotFixVar:
			_o.Var.Value = (this.Var<ICommonHotFixVar>().HasValue ? this.Var<ICommonHotFixVar>().Value.UnPack() : null);
			break;
		case TSystemVar.IQuestBranchPageId:
			_o.Var.Value = (this.Var<IQuestBranchPageId>().HasValue ? this.Var<IQuestBranchPageId>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbCustomSystemVarInt:
			_o.Var.Value = (this.Var<IBvbCustomSystemVarInt>().HasValue ? this.Var<IBvbCustomSystemVarInt>().Value.UnPack() : null);
			break;
		case TSystemVar.IBvbCustomSystemVarFloat:
			_o.Var.Value = (this.Var<IBvbCustomSystemVarFloat>().HasValue ? this.Var<IBvbCustomSystemVarFloat>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISystemVarRef> Pack(FlatBufferBuilder builder, ISystemVarRefT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSystemVar var_type = ((_o.Var != null) ? _o.Var.Type : TSystemVar.NONE);
		int varOffset = ((_o.Var != null) ? TSystemVarUnion.Pack(builder, _o.Var) : 0);
		return CreateISystemVarRef(builder, _o.Type, _o.Source, var_type, varOffset);
	}
}
