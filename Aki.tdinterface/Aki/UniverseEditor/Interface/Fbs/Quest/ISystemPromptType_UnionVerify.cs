using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ISystemPromptType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISystemPromptType_Union)typeId switch
		{
			ISystemPromptType_Union.ISystemPromptType => ISystemPromptTypeVerify.Verify(verifier, tablePos), 
			ISystemPromptType_Union.IAreaNameSystemPrompt => IAreaNameSystemPromptVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
