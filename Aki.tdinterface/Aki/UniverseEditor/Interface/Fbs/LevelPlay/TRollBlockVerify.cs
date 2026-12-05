using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TRollBlockVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRollBlock)typeId switch
		{
			TRollBlock.IRollBlock1 => IRollBlock1Verify.Verify(verifier, tablePos), 
			TRollBlock.IRollBlock2 => IRollBlock2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
