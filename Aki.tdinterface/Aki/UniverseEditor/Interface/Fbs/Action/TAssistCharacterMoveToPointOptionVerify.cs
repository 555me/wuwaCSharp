using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TAssistCharacterMoveToPointOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAssistCharacterMoveToPointOption)typeId switch
		{
			TAssistCharacterMoveToPointOption.IAssistCharacterEnterMoveToPoint => IAssistCharacterEnterMoveToPointVerify.Verify(verifier, tablePos), 
			TAssistCharacterMoveToPointOption.IAssistCharacterExitMoveToPoint => IAssistCharacterExitMoveToPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
