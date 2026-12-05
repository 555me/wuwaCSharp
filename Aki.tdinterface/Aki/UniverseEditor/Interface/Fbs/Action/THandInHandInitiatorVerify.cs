using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class THandInHandInitiatorVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THandInHandInitiator)typeId switch
		{
			THandInHandInitiator.IEntityHandInHandInitiator => IEntityHandInHandInitiatorVerify.Verify(verifier, tablePos), 
			THandInHandInitiator.IPlayerHandInHandInitiator => IPlayerHandInHandInitiatorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
