using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TInteractPlayerDiractionOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInteractPlayerDiractionOption)typeId switch
		{
			TInteractPlayerDiractionOption.IInteractPlayerDiractionToLeisure => IInteractPlayerDiractionToLeisureVerify.Verify(verifier, tablePos), 
			TInteractPlayerDiractionOption.IInteractPlayerDiractionToNpc => IInteractPlayerDiractionToNpcVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
