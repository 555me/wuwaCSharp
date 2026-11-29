using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IHandBookProgressOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IHandBookProgressOption_Union)typeId switch
		{
			IHandBookProgressOption_Union.IHandBookProgressOption => IHandBookProgressOptionVerify.Verify(verifier, tablePos), 
			IHandBookProgressOption_Union.IHandBookGrantEmojiOption => IHandBookGrantEmojiOptionVerify.Verify(verifier, tablePos), 
			IHandBookProgressOption_Union.IHandBookRollbackEmojiOption => IHandBookRollbackEmojiOptionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
