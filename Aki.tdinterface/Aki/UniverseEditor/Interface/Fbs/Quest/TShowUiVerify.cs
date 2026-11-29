using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TShowUiVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TShowUi)typeId switch
		{
			TShowUi.ICiacconaAvgBoard => ICiacconaAvgBoardVerify.Verify(verifier, tablePos), 
			TShowUi.IInformationView => IInformationViewVerify.Verify(verifier, tablePos), 
			TShowUi.IItemObtain => IItemObtainVerify.Verify(verifier, tablePos), 
			TShowUi.IMowBuffDistribute => IMowBuffDistributeVerify.Verify(verifier, tablePos), 
			TShowUi.IPermanentRogueUi => IPermanentRogueUiVerify.Verify(verifier, tablePos), 
			TShowUi.IRogueAbilitySelect => IRogueAbilitySelectVerify.Verify(verifier, tablePos), 
			TShowUi.IRogueRandomEvent => IRogueRandomEventVerify.Verify(verifier, tablePos), 
			TShowUi.IRoleSkinTrialActivities => IRoleSkinTrialActivitiesVerify.Verify(verifier, tablePos), 
			TShowUi.IRoleTrialActivities => IRoleTrialActivitiesVerify.Verify(verifier, tablePos), 
			TShowUi.IShowUiAll => IShowUiAllVerify.Verify(verifier, tablePos), 
			TShowUi.IShowUiCook => IShowUiCookVerify.Verify(verifier, tablePos), 
			TShowUi.IShowUiForging => IShowUiForgingVerify.Verify(verifier, tablePos), 
			TShowUi.IShowUiSynthetic => IShowUiSyntheticVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
