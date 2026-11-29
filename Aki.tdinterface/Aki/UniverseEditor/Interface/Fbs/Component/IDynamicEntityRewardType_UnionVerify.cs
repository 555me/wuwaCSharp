using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IDynamicEntityRewardType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDynamicEntityRewardType_Union)typeId switch
		{
			IDynamicEntityRewardType_Union.IDynamicEntityRewardType => IDynamicEntityRewardTypeVerify.Verify(verifier, tablePos), 
			IDynamicEntityRewardType_Union.IDynamicTrafficReward => IDynamicTrafficRewardVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
