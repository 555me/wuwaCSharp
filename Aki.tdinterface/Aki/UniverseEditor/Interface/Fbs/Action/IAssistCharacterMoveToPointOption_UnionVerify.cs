using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAssistCharacterMoveToPointOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAssistCharacterMoveToPointOption_Union)typeId switch
		{
			IAssistCharacterMoveToPointOption_Union.IAssistCharacterMoveToPointOption => IAssistCharacterMoveToPointOptionVerify.Verify(verifier, tablePos), 
			IAssistCharacterMoveToPointOption_Union.IAssistCharacterEnterMoveToPoint => IAssistCharacterEnterMoveToPointVerify.Verify(verifier, tablePos), 
			IAssistCharacterMoveToPointOption_Union.IAssistCharacterExitMoveToPoint => IAssistCharacterExitMoveToPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
