using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IUnlockAtlasSystemTypeV2_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUnlockAtlasSystemTypeV2_Union)typeId switch
		{
			IUnlockAtlasSystemTypeV2_Union.IUnlockAtlasSystemTypeV2 => IUnlockAtlasSystemTypeV2Verify.Verify(verifier, tablePos), 
			IUnlockAtlasSystemTypeV2_Union.IUnlockGeographicalAtlasV2 => IUnlockGeographicalAtlasV2Verify.Verify(verifier, tablePos), 
			IUnlockAtlasSystemTypeV2_Union.IUnlockPlotPhotoAtlasV2 => IUnlockPlotPhotoAtlasV2Verify.Verify(verifier, tablePos), 
			IUnlockAtlasSystemTypeV2_Union.IUnlockNounAtlasV2 => IUnlockNounAtlasV2Verify.Verify(verifier, tablePos), 
			IUnlockAtlasSystemTypeV2_Union.IUnlockPanoramaAtlasV2 => IUnlockPanoramaAtlasV2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
