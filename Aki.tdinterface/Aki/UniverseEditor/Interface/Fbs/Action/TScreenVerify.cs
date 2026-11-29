using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TScreenVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TScreen)typeId switch
		{
			TScreen.IMainScreen => IMainScreenVerify.Verify(verifier, tablePos), 
			TScreen.ISubScreen => ISubScreenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
