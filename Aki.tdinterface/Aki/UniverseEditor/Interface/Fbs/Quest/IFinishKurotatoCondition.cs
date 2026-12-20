using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishKurotatoCondition : IFlatbufferObject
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

	public TKurotatoConditionStep StepType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TKurotatoConditionStep.NONE;
			}
			return (TKurotatoConditionStep)__p.bb.Get(num + __p.bb_pos);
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

	public static IFinishKurotatoCondition GetRootAsIFinishKurotatoCondition(ByteBuffer _bb)
	{
		return GetRootAsIFinishKurotatoCondition(_bb, default);
	}

	public static IFinishKurotatoCondition GetRootAsIFinishKurotatoCondition(ByteBuffer _bb, IFinishKurotatoCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishKurotatoCondition __assign(int _i, ByteBuffer _bb)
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

	public IKurotatoConditionStepBattle StepAsIKurotatoConditionStepBattle()
	{
		return this.Step<IKurotatoConditionStepBattle>().Value;
	}

	public IKurotatoConditionStepChestReward StepAsIKurotatoConditionStepChestReward()
	{
		return this.Step<IKurotatoConditionStepChestReward>().Value;
	}

	public IKurotatoConditionStepEnd StepAsIKurotatoConditionStepEnd()
	{
		return this.Step<IKurotatoConditionStepEnd>().Value;
	}

	public IKurotatoConditionStepPrepare StepAsIKurotatoConditionStepPrepare()
	{
		return this.Step<IKurotatoConditionStepPrepare>().Value;
	}

	public IKurotatoConditionStepSaveRole StepAsIKurotatoConditionStepSaveRole()
	{
		return this.Step<IKurotatoConditionStepSaveRole>().Value;
	}

	public IKurotatoConditionStepShopping StepAsIKurotatoConditionStepShopping()
	{
		return this.Step<IKurotatoConditionStepShopping>().Value;
	}

	public IKurotatoConditionStepUpdateBatch StepAsIKurotatoConditionStepUpdateBatch()
	{
		return this.Step<IKurotatoConditionStepUpdateBatch>().Value;
	}

	public IKurotatoConditionStepUpgradeReward StepAsIKurotatoConditionStepUpgradeReward()
	{
		return this.Step<IKurotatoConditionStepUpgradeReward>().Value;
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
}
