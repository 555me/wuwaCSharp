using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TAccessQuestConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAccessQuestCondition)typeId switch
		{
			TAccessQuestCondition.IDungeonQuestPreCondition => IDungeonQuestPreConditionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IExploreLevelCondtion => IExploreLevelCondtionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IFeatureCollectionLevelPreCondition => IFeatureCollectionLevelPreConditionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IItemCondition => IItemConditionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IPreChildQuestCondtion => IPreChildQuestCondtionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IPreGenderCondtion => IPreGenderCondtionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IPreLevelPlayCondtion => IPreLevelPlayCondtionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IPreQuestCondtion => IPreQuestCondtionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IReachAreaCondtion => IReachAreaCondtionVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.ISystemStateConditon => ISystemStateConditonVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IOpenDateConditon => IOpenDateConditonVerify.Verify(verifier, tablePos), 
			TAccessQuestCondition.IMapThemedActivityReachRank => IMapThemedActivityReachRankVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
