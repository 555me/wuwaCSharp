using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITrackEffectType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrackEffectType_Union)typeId switch
		{
			ITrackEffectType_Union.ITrackEffectType => ITrackEffectTypeVerify.Verify(verifier, tablePos), 
			ITrackEffectType_Union.ITrackEffectAutoChange => ITrackEffectAutoChangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
