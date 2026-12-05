using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPromptStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPromptStyle)typeId switch
		{
			TPromptStyle.IPromptStyleBattle => IPromptStyleBattleVerify.Verify(verifier, tablePos), 
			TPromptStyle.IPromptStyleBattle2 => IPromptStyleBattle2Verify.Verify(verifier, tablePos), 
			TPromptStyle.IPromptStyleDefault => IPromptStyleDefaultVerify.Verify(verifier, tablePos), 
			TPromptStyle.IPromptStylePhoto => IPromptStylePhotoVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
