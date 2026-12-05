using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IShowUi_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IShowUi_Union)typeId switch
		{
			IShowUi_Union.IShowUi => IShowUiVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IShowUiAll => IShowUiAllVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IRogueAbilitySelect => IRogueAbilitySelectVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IInformationView => IInformationViewVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IRogueRandomEvent => IRogueRandomEventVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IRoleTrialActivities => IRoleTrialActivitiesVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IRoleSkinTrialActivities => IRoleSkinTrialActivitiesVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IMowBuffDistribute => IMowBuffDistributeVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IPermanentRogueUi => IPermanentRogueUiVerify.Verify(verifier, tablePos), 
			IShowUi_Union.ICiacconaAvgBoard => ICiacconaAvgBoardVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IItemObtain => IItemObtainVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IShowUiCrafting => IShowUiCraftingVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IShowUiCook => IShowUiCookVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IShowUiSynthetic => IShowUiSyntheticVerify.Verify(verifier, tablePos), 
			IShowUi_Union.IShowUiForging => IShowUiForgingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
