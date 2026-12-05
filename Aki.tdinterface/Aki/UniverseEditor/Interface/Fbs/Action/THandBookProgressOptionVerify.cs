using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class THandBookProgressOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (THandBookProgressOption)typeId switch
		{
			THandBookProgressOption.IHandBookGrantEmojiOption => IHandBookGrantEmojiOptionVerify.Verify(verifier, tablePos), 
			THandBookProgressOption.IHandBookRollbackEmojiOption => IHandBookRollbackEmojiOptionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
