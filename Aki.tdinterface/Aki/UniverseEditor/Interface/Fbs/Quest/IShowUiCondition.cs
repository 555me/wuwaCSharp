using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IShowUiCondition : IFlatbufferObject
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

	public TShowUi UiTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TShowUi.NONE;
			}
			return (TShowUi)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepUiOpen
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IShowUiCondition GetRootAsIShowUiCondition(ByteBuffer _bb)
	{
		return GetRootAsIShowUiCondition(_bb, default);
	}

	public static IShowUiCondition GetRootAsIShowUiCondition(ByteBuffer _bb, IShowUiCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowUiCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UiType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICiacconaAvgBoard UiTypeAsICiacconaAvgBoard()
	{
		return this.UiType<ICiacconaAvgBoard>().Value;
	}

	public IInformationView UiTypeAsIInformationView()
	{
		return this.UiType<IInformationView>().Value;
	}

	public IItemObtain UiTypeAsIItemObtain()
	{
		return this.UiType<IItemObtain>().Value;
	}

	public IMowBuffDistribute UiTypeAsIMowBuffDistribute()
	{
		return this.UiType<IMowBuffDistribute>().Value;
	}

	public IPermanentRogueUi UiTypeAsIPermanentRogueUi()
	{
		return this.UiType<IPermanentRogueUi>().Value;
	}

	public IRogueAbilitySelect UiTypeAsIRogueAbilitySelect()
	{
		return this.UiType<IRogueAbilitySelect>().Value;
	}

	public IRogueRandomEvent UiTypeAsIRogueRandomEvent()
	{
		return this.UiType<IRogueRandomEvent>().Value;
	}

	public IRoleSkinTrialActivities UiTypeAsIRoleSkinTrialActivities()
	{
		return this.UiType<IRoleSkinTrialActivities>().Value;
	}

	public IRoleTrialActivities UiTypeAsIRoleTrialActivities()
	{
		return this.UiType<IRoleTrialActivities>().Value;
	}

	public IShowUiAll UiTypeAsIShowUiAll()
	{
		return this.UiType<IShowUiAll>().Value;
	}

	public IShowUiCook UiTypeAsIShowUiCook()
	{
		return this.UiType<IShowUiCook>().Value;
	}

	public IShowUiForging UiTypeAsIShowUiForging()
	{
		return this.UiType<IShowUiForging>().Value;
	}

	public IShowUiSynthetic UiTypeAsIShowUiSynthetic()
	{
		return this.UiType<IShowUiSynthetic>().Value;
	}
}
