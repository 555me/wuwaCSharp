using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPlayerAiControlVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPlayerAiControl)typeId switch
		{
			TPlayerAiControl.IDisablePlayerAiControl => IDisablePlayerAiControlVerify.Verify(verifier, tablePos), 
			TPlayerAiControl.IEnablePlayerAiControl => IEnablePlayerAiControlVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
