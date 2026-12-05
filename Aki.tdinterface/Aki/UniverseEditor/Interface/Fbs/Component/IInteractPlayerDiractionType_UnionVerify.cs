using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IInteractPlayerDiractionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractPlayerDiractionType_Union)typeId switch
		{
			IInteractPlayerDiractionType_Union.IInteractPlayerDiractionType => IInteractPlayerDiractionTypeVerify.Verify(verifier, tablePos), 
			IInteractPlayerDiractionType_Union.IInteractPlayerDiractionToNpc => IInteractPlayerDiractionToNpcVerify.Verify(verifier, tablePos), 
			IInteractPlayerDiractionType_Union.IInteractPlayerDiractionToLeisure => IInteractPlayerDiractionToLeisureVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
