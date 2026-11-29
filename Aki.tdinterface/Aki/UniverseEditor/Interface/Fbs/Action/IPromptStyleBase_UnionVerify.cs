using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPromptStyleBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPromptStyleBase_Union)typeId switch
		{
			IPromptStyleBase_Union.IPromptStyleBase => IPromptStyleBaseVerify.Verify(verifier, tablePos), 
			IPromptStyleBase_Union.IPromptStyleDefault => IPromptStyleDefaultVerify.Verify(verifier, tablePos), 
			IPromptStyleBase_Union.IPromptStylePhoto => IPromptStylePhotoVerify.Verify(verifier, tablePos), 
			IPromptStyleBase_Union.IPromptStyleBattle => IPromptStyleBattleVerify.Verify(verifier, tablePos), 
			IPromptStyleBase_Union.IPromptStyleBattle2 => IPromptStyleBattle2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
