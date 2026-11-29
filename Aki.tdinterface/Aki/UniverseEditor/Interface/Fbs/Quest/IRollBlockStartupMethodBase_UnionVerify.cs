using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRollBlockStartupMethodBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRollBlockStartupMethodBase_Union)typeId switch
		{
			IRollBlockStartupMethodBase_Union.IRollBlockStartupMethodBase => IRollBlockStartupMethodBaseVerify.Verify(verifier, tablePos), 
			IRollBlockStartupMethodBase_Union.IRollBlockLaunchMethodInteract => IRollBlockLaunchMethodInteractVerify.Verify(verifier, tablePos), 
			IRollBlockStartupMethodBase_Union.IRollBlockLaunchMethodRange => IRollBlockLaunchMethodRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
