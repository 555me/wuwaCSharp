using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TStateOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TStateOption)typeId switch
		{
			TStateOption.INotifyMonsterPerception => INotifyMonsterPerceptionVerify.Verify(verifier, tablePos), 
			TStateOption.INotifyMonsterPlayStandbyTags => INotifyMonsterPlayStandbyTagsVerify.Verify(verifier, tablePos), 
			TStateOption.ISetBattleTag => ISetBattleTagVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
