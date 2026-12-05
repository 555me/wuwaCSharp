using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishRoleTowerCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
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

	public TRoleTowerConditionStep StepType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRoleTowerConditionStep.NONE;
			}
			return (TRoleTowerConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef BatchType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishRoleTowerCondition GetRootAsIFinishRoleTowerCondition(ByteBuffer _bb)
	{
		return GetRootAsIFinishRoleTowerCondition(_bb, default);
	}

	public static IFinishRoleTowerCondition GetRootAsIFinishRoleTowerCondition(ByteBuffer _bb, IFinishRoleTowerCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishRoleTowerCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Step<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRoleTowerConditionStepBattle StepAsIRoleTowerConditionStepBattle()
	{
		return this.Step<IRoleTowerConditionStepBattle>().Value;
	}

	public IRoleTowerConditionStepLoadSubLevel StepAsIRoleTowerConditionStepLoadSubLevel()
	{
		return this.Step<IRoleTowerConditionStepLoadSubLevel>().Value;
	}

	public IRoleTowerConditionStepPrepare StepAsIRoleTowerConditionStepPrepare()
	{
		return this.Step<IRoleTowerConditionStepPrepare>().Value;
	}

	public IRoleTowerConditionStepSettle StepAsIRoleTowerConditionStepSettle()
	{
		return this.Step<IRoleTowerConditionStepSettle>().Value;
	}

	public IRoleTowerConditionStepTeamUpgrade StepAsIRoleTowerConditionStepTeamUpgrade()
	{
		return this.Step<IRoleTowerConditionStepTeamUpgrade>().Value;
	}

	public TTable? Batch<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef BatchAsIConstVarRef()
	{
		return this.Batch<IConstVarRef>().Value;
	}

	public IGlobalVarRef BatchAsIGlobalVarRef()
	{
		return this.Batch<IGlobalVarRef>().Value;
	}

	public IOtherVarRef BatchAsIOtherVarRef()
	{
		return this.Batch<IOtherVarRef>().Value;
	}

	public ISelfVarRef BatchAsISelfVarRef()
	{
		return this.Batch<ISelfVarRef>().Value;
	}

	public ISystemVarRef BatchAsISystemVarRef()
	{
		return this.Batch<ISystemVarRef>().Value;
	}

	public static Offset<IFinishRoleTowerCondition> CreateIFinishRoleTowerCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TRoleTowerConditionStep Step_type = TRoleTowerConditionStep.NONE, int StepOffset = 0, TVarRef Batch_type = TVarRef.NONE, int BatchOffset = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddBatch(builder, BatchOffset);
		AddStep(builder, StepOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddBatchType(builder, Batch_type);
		AddStepType(builder, Step_type);
		AddType(builder, Type);
		return EndIFinishRoleTowerCondition(builder);
	}

	public static void StartIFinishRoleTowerCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddStepType(FlatBufferBuilder builder, TRoleTowerConditionStep stepType)
	{
		builder.AddByte(2, (byte)stepType, (byte)0);
	}

	public static void AddStep(FlatBufferBuilder builder, int stepOffset)
	{
		builder.AddOffset(3, stepOffset, 0);
	}

	public static void AddBatchType(FlatBufferBuilder builder, TVarRef batchType)
	{
		builder.AddByte(4, (byte)batchType, (byte)0);
	}

	public static void AddBatch(FlatBufferBuilder builder, int batchOffset)
	{
		builder.AddOffset(5, batchOffset, 0);
	}

	public static Offset<IFinishRoleTowerCondition> EndIFinishRoleTowerCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishRoleTowerCondition>(builder.EndTable());
	}

	public IFinishRoleTowerConditionT UnPack()
	{
		IFinishRoleTowerConditionT finishRoleTowerConditionT = new IFinishRoleTowerConditionT();
		UnPackTo(finishRoleTowerConditionT);
		return finishRoleTowerConditionT;
	}

	public void UnPackTo(IFinishRoleTowerConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Step = new TRoleTowerConditionStepUnion();
		_o.Step.Type = StepType;
		switch (StepType)
		{
		case TRoleTowerConditionStep.IRoleTowerConditionStepBattle:
			_o.Step.Value = (this.Step<IRoleTowerConditionStepBattle>().HasValue ? this.Step<IRoleTowerConditionStepBattle>().Value.UnPack() : null);
			break;
		case TRoleTowerConditionStep.IRoleTowerConditionStepLoadSubLevel:
			_o.Step.Value = (this.Step<IRoleTowerConditionStepLoadSubLevel>().HasValue ? this.Step<IRoleTowerConditionStepLoadSubLevel>().Value.UnPack() : null);
			break;
		case TRoleTowerConditionStep.IRoleTowerConditionStepPrepare:
			_o.Step.Value = (this.Step<IRoleTowerConditionStepPrepare>().HasValue ? this.Step<IRoleTowerConditionStepPrepare>().Value.UnPack() : null);
			break;
		case TRoleTowerConditionStep.IRoleTowerConditionStepSettle:
			_o.Step.Value = (this.Step<IRoleTowerConditionStepSettle>().HasValue ? this.Step<IRoleTowerConditionStepSettle>().Value.UnPack() : null);
			break;
		case TRoleTowerConditionStep.IRoleTowerConditionStepTeamUpgrade:
			_o.Step.Value = (this.Step<IRoleTowerConditionStepTeamUpgrade>().HasValue ? this.Step<IRoleTowerConditionStepTeamUpgrade>().Value.UnPack() : null);
			break;
		}
		_o.Batch = new TVarRefUnion();
		_o.Batch.Type = BatchType;
		switch (BatchType)
		{
		case TVarRef.IConstVarRef:
			_o.Batch.Value = (this.Batch<IConstVarRef>().HasValue ? this.Batch<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Batch.Value = (this.Batch<IGlobalVarRef>().HasValue ? this.Batch<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Batch.Value = (this.Batch<IOtherVarRef>().HasValue ? this.Batch<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Batch.Value = (this.Batch<ISelfVarRef>().HasValue ? this.Batch<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Batch.Value = (this.Batch<ISystemVarRef>().HasValue ? this.Batch<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFinishRoleTowerCondition> Pack(FlatBufferBuilder builder, IFinishRoleTowerConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TRoleTowerConditionStep step_type = ((_o.Step != null) ? _o.Step.Type : TRoleTowerConditionStep.NONE);
		int stepOffset = ((_o.Step != null) ? TRoleTowerConditionStepUnion.Pack(builder, _o.Step) : 0);
		TVarRef batch_type = ((_o.Batch != null) ? _o.Batch.Type : TVarRef.NONE);
		int batchOffset = ((_o.Batch != null) ? TVarRefUnion.Pack(builder, _o.Batch) : 0);
		return CreateIFinishRoleTowerCondition(builder, _o.Type, preConditionsOffset, step_type, stepOffset, batch_type, batchOffset);
	}
}
