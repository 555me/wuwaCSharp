using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IWordArtEffectiveTargetType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWordArtEffectiveTargetType_Union)typeId switch
		{
			IWordArtEffectiveTargetType_Union.IWordArtEffectiveTargetType => IWordArtEffectiveTargetTypeVerify.Verify(verifier, tablePos), 
			IWordArtEffectiveTargetType_Union.INumberWordArtEffectiveTargetType => INumberWordArtEffectiveTargetTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
