using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TRemovePreloadResourceConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRemovePreloadResourceConfig)typeId switch
		{
			TRemovePreloadResourceConfig.IRemovePreloadFlows => IRemovePreloadFlowsVerify.Verify(verifier, tablePos), 
			TRemovePreloadResourceConfig.IRemovePreloadLinkResource => IRemovePreloadLinkResourceVerify.Verify(verifier, tablePos), 
			TRemovePreloadResourceConfig.IRemovePreloadResourcePhantomCharacter => IRemovePreloadResourcePhantomCharacterVerify.Verify(verifier, tablePos), 
			TRemovePreloadResourceConfig.IRemovePreloadResourceTrialCharacter => IRemovePreloadResourceTrialCharacterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
