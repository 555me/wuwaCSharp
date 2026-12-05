using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TShowUiUnion
{
	public TShowUi Type { get; set; }

	public object Value { get; set; }

	public TShowUiUnion()
	{
		Type = TShowUi.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICiacconaAvgBoardT AsICiacconaAvgBoard()
	{
		return As<ICiacconaAvgBoardT>();
	}

	public static TShowUiUnion FromICiacconaAvgBoard(ICiacconaAvgBoardT _iciacconaavgboard)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.ICiacconaAvgBoard,
			Value = _iciacconaavgboard
		};
	}

	public IInformationViewT AsIInformationView()
	{
		return As<IInformationViewT>();
	}

	public static TShowUiUnion FromIInformationView(IInformationViewT _iinformationview)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IInformationView,
			Value = _iinformationview
		};
	}

	public IItemObtainT AsIItemObtain()
	{
		return As<IItemObtainT>();
	}

	public static TShowUiUnion FromIItemObtain(IItemObtainT _iitemobtain)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IItemObtain,
			Value = _iitemobtain
		};
	}

	public IMowBuffDistributeT AsIMowBuffDistribute()
	{
		return As<IMowBuffDistributeT>();
	}

	public static TShowUiUnion FromIMowBuffDistribute(IMowBuffDistributeT _imowbuffdistribute)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IMowBuffDistribute,
			Value = _imowbuffdistribute
		};
	}

	public IPermanentRogueUiT AsIPermanentRogueUi()
	{
		return As<IPermanentRogueUiT>();
	}

	public static TShowUiUnion FromIPermanentRogueUi(IPermanentRogueUiT _ipermanentrogueui)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IPermanentRogueUi,
			Value = _ipermanentrogueui
		};
	}

	public IRogueAbilitySelectT AsIRogueAbilitySelect()
	{
		return As<IRogueAbilitySelectT>();
	}

	public static TShowUiUnion FromIRogueAbilitySelect(IRogueAbilitySelectT _irogueabilityselect)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IRogueAbilitySelect,
			Value = _irogueabilityselect
		};
	}

	public IRogueRandomEventT AsIRogueRandomEvent()
	{
		return As<IRogueRandomEventT>();
	}

	public static TShowUiUnion FromIRogueRandomEvent(IRogueRandomEventT _iroguerandomevent)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IRogueRandomEvent,
			Value = _iroguerandomevent
		};
	}

	public IRoleSkinTrialActivitiesT AsIRoleSkinTrialActivities()
	{
		return As<IRoleSkinTrialActivitiesT>();
	}

	public static TShowUiUnion FromIRoleSkinTrialActivities(IRoleSkinTrialActivitiesT _iroleskintrialactivities)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IRoleSkinTrialActivities,
			Value = _iroleskintrialactivities
		};
	}

	public IRoleTrialActivitiesT AsIRoleTrialActivities()
	{
		return As<IRoleTrialActivitiesT>();
	}

	public static TShowUiUnion FromIRoleTrialActivities(IRoleTrialActivitiesT _iroletrialactivities)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IRoleTrialActivities,
			Value = _iroletrialactivities
		};
	}

	public IShowUiAllT AsIShowUiAll()
	{
		return As<IShowUiAllT>();
	}

	public static TShowUiUnion FromIShowUiAll(IShowUiAllT _ishowuiall)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IShowUiAll,
			Value = _ishowuiall
		};
	}

	public IShowUiCookT AsIShowUiCook()
	{
		return As<IShowUiCookT>();
	}

	public static TShowUiUnion FromIShowUiCook(IShowUiCookT _ishowuicook)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IShowUiCook,
			Value = _ishowuicook
		};
	}

	public IShowUiForgingT AsIShowUiForging()
	{
		return As<IShowUiForgingT>();
	}

	public static TShowUiUnion FromIShowUiForging(IShowUiForgingT _ishowuiforging)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IShowUiForging,
			Value = _ishowuiforging
		};
	}

	public IShowUiSyntheticT AsIShowUiSynthetic()
	{
		return As<IShowUiSyntheticT>();
	}

	public static TShowUiUnion FromIShowUiSynthetic(IShowUiSyntheticT _ishowuisynthetic)
	{
		return new TShowUiUnion
		{
			Type = TShowUi.IShowUiSynthetic,
			Value = _ishowuisynthetic
		};
	}

	public static int Pack(FlatBufferBuilder builder, TShowUiUnion _o)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TShowUi.ICiacconaAvgBoard => ICiacconaAvgBoard.Pack(builder, _o.AsICiacconaAvgBoard()).Value, 
			TShowUi.IInformationView => IInformationView.Pack(builder, _o.AsIInformationView()).Value, 
			TShowUi.IItemObtain => IItemObtain.Pack(builder, _o.AsIItemObtain()).Value, 
			TShowUi.IMowBuffDistribute => IMowBuffDistribute.Pack(builder, _o.AsIMowBuffDistribute()).Value, 
			TShowUi.IPermanentRogueUi => IPermanentRogueUi.Pack(builder, _o.AsIPermanentRogueUi()).Value, 
			TShowUi.IRogueAbilitySelect => IRogueAbilitySelect.Pack(builder, _o.AsIRogueAbilitySelect()).Value, 
			TShowUi.IRogueRandomEvent => IRogueRandomEvent.Pack(builder, _o.AsIRogueRandomEvent()).Value, 
			TShowUi.IRoleSkinTrialActivities => IRoleSkinTrialActivities.Pack(builder, _o.AsIRoleSkinTrialActivities()).Value, 
			TShowUi.IRoleTrialActivities => IRoleTrialActivities.Pack(builder, _o.AsIRoleTrialActivities()).Value, 
			TShowUi.IShowUiAll => IShowUiAll.Pack(builder, _o.AsIShowUiAll()).Value, 
			TShowUi.IShowUiCook => IShowUiCook.Pack(builder, _o.AsIShowUiCook()).Value, 
			TShowUi.IShowUiForging => IShowUiForging.Pack(builder, _o.AsIShowUiForging()).Value, 
			TShowUi.IShowUiSynthetic => IShowUiSynthetic.Pack(builder, _o.AsIShowUiSynthetic()).Value, 
			_ => 0, 
		};
	}
}
