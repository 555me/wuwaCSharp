using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPhoneBoardTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhoneBoardTypeBase_Union)typeId switch
		{
			IPhoneBoardTypeBase_Union.IPhoneBoardTypeBase => IPhoneBoardTypeBaseVerify.Verify(verifier, tablePos), 
			IPhoneBoardTypeBase_Union.IMessageBoard => IMessageBoardVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
