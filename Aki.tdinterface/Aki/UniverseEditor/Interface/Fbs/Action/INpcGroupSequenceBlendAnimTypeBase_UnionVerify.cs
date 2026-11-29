using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INpcGroupSequenceBlendAnimTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcGroupSequenceBlendAnimTypeBase_Union)typeId switch
		{
			INpcGroupSequenceBlendAnimTypeBase_Union.INpcGroupSequenceBlendAnimTypeBase => INpcGroupSequenceBlendAnimTypeBaseVerify.Verify(verifier, tablePos), 
			INpcGroupSequenceBlendAnimTypeBase_Union.INpcGroupSequenceMontageBlendAnimType => INpcGroupSequenceMontageBlendAnimTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
