using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishTrapDefenseCondition : IFlatbufferObject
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

	public TTrapDefenseConditionStep StepType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTrapDefenseConditionStep.NONE;
			}
			return (TTrapDefenseConditionStep)__p.bb.Get(num + __p.bb_pos);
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

	public bool NeedArchive
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishTrapDefenseCondition GetRootAsIFinishTrapDefenseCondition(ByteBuffer _bb)
	{
		return GetRootAsIFinishTrapDefenseCondition(_bb, default);
	}

	public static IFinishTrapDefenseCondition GetRootAsIFinishTrapDefenseCondition(ByteBuffer _bb, IFinishTrapDefenseCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishTrapDefenseCondition __assign(int _i, ByteBuffer _bb)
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

	public ITrapDefenseConditionStepLoadAndRestoreMap StepAsITrapDefenseConditionStepLoadAndRestoreMap()
	{
		return this.Step<ITrapDefenseConditionStepLoadAndRestoreMap>().Value;
	}

	public ITrapDefenseConditionStepMapChange StepAsITrapDefenseConditionStepMapChange()
	{
		return this.Step<ITrapDefenseConditionStepMapChange>().Value;
	}

	public ITrapDefenseConditionStepPreview StepAsITrapDefenseConditionStepPreview()
	{
		return this.Step<ITrapDefenseConditionStepPreview>().Value;
	}

	public ITrapDefenseConditionStepReward StepAsITrapDefenseConditionStepReward()
	{
		return this.Step<ITrapDefenseConditionStepReward>().Value;
	}

	public ITrapDefenseConditionStepSpawnMonster StepAsITrapDefenseConditionStepSpawnMonster()
	{
		return this.Step<ITrapDefenseConditionStepSpawnMonster>().Value;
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

	public static Offset<IFinishTrapDefenseCondition> CreateIFinishTrapDefenseCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TTrapDefenseConditionStep Step_type = TTrapDefenseConditionStep.NONE, int StepOffset = 0, TVarRef Batch_type = TVarRef.NONE, int BatchOffset = 0, bool NeedArchive = false, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddBatch(builder, BatchOffset);
		AddStep(builder, StepOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddNeedArchive(builder, NeedArchive);
		AddBatchType(builder, Batch_type);
		AddStepType(builder, Step_type);
		AddType(builder, Type);
		return EndIFinishTrapDefenseCondition(builder);
	}

	public static void StartIFinishTrapDefenseCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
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

	public static void AddStepType(FlatBufferBuilder builder, TTrapDefenseConditionStep stepType)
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

	public static void AddNeedArchive(FlatBufferBuilder builder, bool needArchive)
	{
		builder.AddBool(6, needArchive, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IFinishTrapDefenseCondition> EndIFinishTrapDefenseCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishTrapDefenseCondition>(builder.EndTable());
	}

	public IFinishTrapDefenseConditionT UnPack()
	{
		IFinishTrapDefenseConditionT finishTrapDefenseConditionT = new IFinishTrapDefenseConditionT();
		UnPackTo(finishTrapDefenseConditionT);
		return finishTrapDefenseConditionT;
	}

	public void UnPackTo(IFinishTrapDefenseConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Step = new TTrapDefenseConditionStepUnion();
		_o.Step.Type = StepType;
		switch (StepType)
		{
		case TTrapDefenseConditionStep.ITrapDefenseConditionStepLoadAndRestoreMap:
			_o.Step.Value = (this.Step<ITrapDefenseConditionStepLoadAndRestoreMap>().HasValue ? this.Step<ITrapDefenseConditionStepLoadAndRestoreMap>().Value.UnPack() : null);
			break;
		case TTrapDefenseConditionStep.ITrapDefenseConditionStepMapChange:
			_o.Step.Value = (this.Step<ITrapDefenseConditionStepMapChange>().HasValue ? this.Step<ITrapDefenseConditionStepMapChange>().Value.UnPack() : null);
			break;
		case TTrapDefenseConditionStep.ITrapDefenseConditionStepPreview:
			_o.Step.Value = (this.Step<ITrapDefenseConditionStepPreview>().HasValue ? this.Step<ITrapDefenseConditionStepPreview>().Value.UnPack() : null);
			break;
		case TTrapDefenseConditionStep.ITrapDefenseConditionStepReward:
			_o.Step.Value = (this.Step<ITrapDefenseConditionStepReward>().HasValue ? this.Step<ITrapDefenseConditionStepReward>().Value.UnPack() : null);
			break;
		case TTrapDefenseConditionStep.ITrapDefenseConditionStepSpawnMonster:
			_o.Step.Value = (this.Step<ITrapDefenseConditionStepSpawnMonster>().HasValue ? this.Step<ITrapDefenseConditionStepSpawnMonster>().Value.UnPack() : null);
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
		_o.NeedArchive = NeedArchive;
		_o.NullMask = NullMask;
	}

	public static Offset<IFinishTrapDefenseCondition> Pack(FlatBufferBuilder builder, IFinishTrapDefenseConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TTrapDefenseConditionStep step_type = ((_o.Step != null) ? _o.Step.Type : TTrapDefenseConditionStep.NONE);
		int stepOffset = ((_o.Step != null) ? TTrapDefenseConditionStepUnion.Pack(builder, _o.Step) : 0);
		TVarRef batch_type = ((_o.Batch != null) ? _o.Batch.Type : TVarRef.NONE);
		int batchOffset = ((_o.Batch != null) ? TVarRefUnion.Pack(builder, _o.Batch) : 0);
		return CreateIFinishTrapDefenseCondition(builder, _o.Type, preConditionsOffset, step_type, stepOffset, batch_type, batchOffset, _o.NeedArchive, _o.NullMask);
	}
}
