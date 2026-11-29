using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IHandInHandInitiatorType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHandInHandInitiatorType_Union)typeId switch
		{
			IHandInHandInitiatorType_Union.IHandInHandInitiatorType => IHandInHandInitiatorTypeVerify.Verify(verifier, tablePos), 
			IHandInHandInitiatorType_Union.IPlayerHandInHandInitiator => IPlayerHandInHandInitiatorVerify.Verify(verifier, tablePos), 
			IHandInHandInitiatorType_Union.IEntityHandInHandInitiator => IEntityHandInHandInitiatorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
