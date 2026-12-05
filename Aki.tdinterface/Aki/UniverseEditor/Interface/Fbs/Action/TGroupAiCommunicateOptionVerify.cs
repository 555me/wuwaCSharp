using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TGroupAiCommunicateOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGroupAiCommunicateOption)typeId switch
		{
			TGroupAiCommunicateOption.IGroupAiCommunicateAddTag => IGroupAiCommunicateAddTagVerify.Verify(verifier, tablePos), 
			TGroupAiCommunicateOption.IGroupAiCommunicateRemoveTag => IGroupAiCommunicateRemoveTagVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
