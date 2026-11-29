using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IGroupAiCommunicateMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGroupAiCommunicateMode_Union)typeId switch
		{
			IGroupAiCommunicateMode_Union.IGroupAiCommunicateMode => IGroupAiCommunicateModeVerify.Verify(verifier, tablePos), 
			IGroupAiCommunicateMode_Union.IGroupAiCommunicateAddTag => IGroupAiCommunicateAddTagVerify.Verify(verifier, tablePos), 
			IGroupAiCommunicateMode_Union.IGroupAiCommunicateRemoveTag => IGroupAiCommunicateRemoveTagVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
