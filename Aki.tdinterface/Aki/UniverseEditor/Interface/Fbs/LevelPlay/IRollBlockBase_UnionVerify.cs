using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IRollBlockBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRollBlockBase_Union)typeId switch
		{
			IRollBlockBase_Union.IRollBlockBase => IRollBlockBaseVerify.Verify(verifier, tablePos), 
			IRollBlockBase_Union.IRollBlock1 => IRollBlock1Verify.Verify(verifier, tablePos), 
			IRollBlockBase_Union.IRollBlock2 => IRollBlock2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
