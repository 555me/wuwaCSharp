using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IRemovePreloadResourceCharacterType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRemovePreloadResourceCharacterType_Union)typeId switch
		{
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourceCharacterType => IRemovePreloadResourceCharacterTypeVerify.Verify(verifier, tablePos), 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourceTrialCharacter => IRemovePreloadResourceTrialCharacterVerify.Verify(verifier, tablePos), 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadFlows => IRemovePreloadFlowsVerify.Verify(verifier, tablePos), 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourcePhantomCharacter => IRemovePreloadResourcePhantomCharacterVerify.Verify(verifier, tablePos), 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadLinkResource => IRemovePreloadLinkResourceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
