using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ICheckPlayerInputBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckPlayerInputBase_Union)typeId switch
		{
			ICheckPlayerInputBase_Union.ICheckPlayerInputBase => ICheckPlayerInputBaseVerify.Verify(verifier, tablePos), 
			ICheckPlayerInputBase_Union.ICheckPlayerPressButton => ICheckPlayerPressButtonVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
