using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITetrisPlayModeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITetrisPlayModeBase_Union)typeId switch
		{
			ITetrisPlayModeBase_Union.ITetrisPlayModeBase => ITetrisPlayModeBaseVerify.Verify(verifier, tablePos), 
			ITetrisPlayModeBase_Union.ITetrisPlayModeNormal => ITetrisPlayModeNormalVerify.Verify(verifier, tablePos), 
			ITetrisPlayModeBase_Union.ITetrisPlayModeEndless => ITetrisPlayModeEndlessVerify.Verify(verifier, tablePos), 
			ITetrisPlayModeBase_Union.ITetrisPlayModeMainLine => ITetrisPlayModeMainLineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
