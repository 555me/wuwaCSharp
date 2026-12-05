using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INpcGroupPerformInitiatorType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcGroupPerformInitiatorType_Union)typeId switch
		{
			INpcGroupPerformInitiatorType_Union.INpcGroupPerformInitiatorType => INpcGroupPerformInitiatorTypeVerify.Verify(verifier, tablePos), 
			INpcGroupPerformInitiatorType_Union.IPlayerInitiator => IPlayerInitiatorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
