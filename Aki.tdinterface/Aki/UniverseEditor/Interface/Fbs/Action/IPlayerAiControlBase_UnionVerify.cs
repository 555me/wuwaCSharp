using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPlayerAiControlBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPlayerAiControlBase_Union)typeId switch
		{
			IPlayerAiControlBase_Union.IPlayerAiControlBase => IPlayerAiControlBaseVerify.Verify(verifier, tablePos), 
			IPlayerAiControlBase_Union.IEnablePlayerAiControl => IEnablePlayerAiControlVerify.Verify(verifier, tablePos), 
			IPlayerAiControlBase_Union.IDisablePlayerAiControl => IDisablePlayerAiControlVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
