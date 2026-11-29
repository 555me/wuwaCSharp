using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IBaseAccessQuestCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBaseAccessQuestCondition_Union)typeId switch
		{
			IBaseAccessQuestCondition_Union.IBaseAccessQuestCondition => IBaseAccessQuestConditionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IExploreLevelCondtion => IExploreLevelCondtionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IPreQuestCondtion => IPreQuestCondtionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IPreChildQuestCondtion => IPreChildQuestCondtionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IItemCondition => IItemConditionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IPreLevelPlayCondtion => IPreLevelPlayCondtionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IPreGenderCondtion => IPreGenderCondtionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IReachAreaCondtion => IReachAreaCondtionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IOpenDateConditon => IOpenDateConditonVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.ISystemStateConditon => ISystemStateConditonVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IDungeonQuestPreCondition => IDungeonQuestPreConditionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IFeatureCollectionLevelPreCondition => IFeatureCollectionLevelPreConditionVerify.Verify(verifier, tablePos), 
			IBaseAccessQuestCondition_Union.IMapThemedActivityReachRank => IMapThemedActivityReachRankVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
