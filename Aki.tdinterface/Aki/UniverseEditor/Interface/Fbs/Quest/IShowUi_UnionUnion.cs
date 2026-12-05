using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IShowUi_UnionUnion
{
	public IShowUi_Union Type { get; set; }

	public object Value { get; set; }

	public IShowUi_UnionUnion()
	{
		Type = IShowUi_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IShowUiT AsIShowUi()
	{
		return As<IShowUiT>();
	}

	public static IShowUi_UnionUnion FromIShowUi(IShowUiT _ishowui)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IShowUi,
			Value = _ishowui
		};
	}

	public IShowUiAllT AsIShowUiAll()
	{
		return As<IShowUiAllT>();
	}

	public static IShowUi_UnionUnion FromIShowUiAll(IShowUiAllT _ishowuiall)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IShowUiAll,
			Value = _ishowuiall
		};
	}

	public IRogueAbilitySelectT AsIRogueAbilitySelect()
	{
		return As<IRogueAbilitySelectT>();
	}

	public static IShowUi_UnionUnion FromIRogueAbilitySelect(IRogueAbilitySelectT _irogueabilityselect)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IRogueAbilitySelect,
			Value = _irogueabilityselect
		};
	}

	public IInformationViewT AsIInformationView()
	{
		return As<IInformationViewT>();
	}

	public static IShowUi_UnionUnion FromIInformationView(IInformationViewT _iinformationview)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IInformationView,
			Value = _iinformationview
		};
	}

	public IRogueRandomEventT AsIRogueRandomEvent()
	{
		return As<IRogueRandomEventT>();
	}

	public static IShowUi_UnionUnion FromIRogueRandomEvent(IRogueRandomEventT _iroguerandomevent)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IRogueRandomEvent,
			Value = _iroguerandomevent
		};
	}

	public IRoleTrialActivitiesT AsIRoleTrialActivities()
	{
		return As<IRoleTrialActivitiesT>();
	}

	public static IShowUi_UnionUnion FromIRoleTrialActivities(IRoleTrialActivitiesT _iroletrialactivities)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IRoleTrialActivities,
			Value = _iroletrialactivities
		};
	}

	public IRoleSkinTrialActivitiesT AsIRoleSkinTrialActivities()
	{
		return As<IRoleSkinTrialActivitiesT>();
	}

	public static IShowUi_UnionUnion FromIRoleSkinTrialActivities(IRoleSkinTrialActivitiesT _iroleskintrialactivities)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IRoleSkinTrialActivities,
			Value = _iroleskintrialactivities
		};
	}

	public IMowBuffDistributeT AsIMowBuffDistribute()
	{
		return As<IMowBuffDistributeT>();
	}

	public static IShowUi_UnionUnion FromIMowBuffDistribute(IMowBuffDistributeT _imowbuffdistribute)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IMowBuffDistribute,
			Value = _imowbuffdistribute
		};
	}

	public IPermanentRogueUiT AsIPermanentRogueUi()
	{
		return As<IPermanentRogueUiT>();
	}

	public static IShowUi_UnionUnion FromIPermanentRogueUi(IPermanentRogueUiT _ipermanentrogueui)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IPermanentRogueUi,
			Value = _ipermanentrogueui
		};
	}

	public ICiacconaAvgBoardT AsICiacconaAvgBoard()
	{
		return As<ICiacconaAvgBoardT>();
	}

	public static IShowUi_UnionUnion FromICiacconaAvgBoard(ICiacconaAvgBoardT _iciacconaavgboard)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.ICiacconaAvgBoard,
			Value = _iciacconaavgboard
		};
	}

	public IItemObtainT AsIItemObtain()
	{
		return As<IItemObtainT>();
	}

	public static IShowUi_UnionUnion FromIItemObtain(IItemObtainT _iitemobtain)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IItemObtain,
			Value = _iitemobtain
		};
	}

	public IShowUiCraftingT AsIShowUiCrafting()
	{
		return As<IShowUiCraftingT>();
	}

	public static IShowUi_UnionUnion FromIShowUiCrafting(IShowUiCraftingT _ishowuicrafting)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IShowUiCrafting,
			Value = _ishowuicrafting
		};
	}

	public IShowUiCookT AsIShowUiCook()
	{
		return As<IShowUiCookT>();
	}

	public static IShowUi_UnionUnion FromIShowUiCook(IShowUiCookT _ishowuicook)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IShowUiCook,
			Value = _ishowuicook
		};
	}

	public IShowUiSyntheticT AsIShowUiSynthetic()
	{
		return As<IShowUiSyntheticT>();
	}

	public static IShowUi_UnionUnion FromIShowUiSynthetic(IShowUiSyntheticT _ishowuisynthetic)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IShowUiSynthetic,
			Value = _ishowuisynthetic
		};
	}

	public IShowUiForgingT AsIShowUiForging()
	{
		return As<IShowUiForgingT>();
	}

	public static IShowUi_UnionUnion FromIShowUiForging(IShowUiForgingT _ishowuiforging)
	{
		return new IShowUi_UnionUnion
		{
			Type = IShowUi_Union.IShowUiForging,
			Value = _ishowuiforging
		};
	}

	public static int Pack(FlatBufferBuilder builder, IShowUi_UnionUnion _o)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IShowUi_Union.IShowUi => IShowUi.Pack(builder, _o.AsIShowUi()).Value, 
			IShowUi_Union.IShowUiAll => IShowUiAll.Pack(builder, _o.AsIShowUiAll()).Value, 
			IShowUi_Union.IRogueAbilitySelect => IRogueAbilitySelect.Pack(builder, _o.AsIRogueAbilitySelect()).Value, 
			IShowUi_Union.IInformationView => IInformationView.Pack(builder, _o.AsIInformationView()).Value, 
			IShowUi_Union.IRogueRandomEvent => IRogueRandomEvent.Pack(builder, _o.AsIRogueRandomEvent()).Value, 
			IShowUi_Union.IRoleTrialActivities => IRoleTrialActivities.Pack(builder, _o.AsIRoleTrialActivities()).Value, 
			IShowUi_Union.IRoleSkinTrialActivities => IRoleSkinTrialActivities.Pack(builder, _o.AsIRoleSkinTrialActivities()).Value, 
			IShowUi_Union.IMowBuffDistribute => IMowBuffDistribute.Pack(builder, _o.AsIMowBuffDistribute()).Value, 
			IShowUi_Union.IPermanentRogueUi => IPermanentRogueUi.Pack(builder, _o.AsIPermanentRogueUi()).Value, 
			IShowUi_Union.ICiacconaAvgBoard => ICiacconaAvgBoard.Pack(builder, _o.AsICiacconaAvgBoard()).Value, 
			IShowUi_Union.IItemObtain => IItemObtain.Pack(builder, _o.AsIItemObtain()).Value, 
			IShowUi_Union.IShowUiCrafting => IShowUiCrafting.Pack(builder, _o.AsIShowUiCrafting()).Value, 
			IShowUi_Union.IShowUiCook => IShowUiCook.Pack(builder, _o.AsIShowUiCook()).Value, 
			IShowUi_Union.IShowUiSynthetic => IShowUiSynthetic.Pack(builder, _o.AsIShowUiSynthetic()).Value, 
			IShowUi_Union.IShowUiForging => IShowUiForging.Pack(builder, _o.AsIShowUiForging()).Value, 
			_ => 0, 
		};
	}
}
