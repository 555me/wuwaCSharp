using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IRoadNetworkNavigationTarget_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRoadNetworkNavigationTarget_Union)typeId switch
		{
			IRoadNetworkNavigationTarget_Union.IRoadNetworkNavigationTarget => IRoadNetworkNavigationTargetVerify.Verify(verifier, tablePos), 
			IRoadNetworkNavigationTarget_Union.ISceneItemRoadNetworkNavigation => ISceneItemRoadNetworkNavigationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
