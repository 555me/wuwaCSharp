using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TUnlockAtlasSystemOptionV2Verify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TUnlockAtlasSystemOptionV2)typeId switch
		{
			TUnlockAtlasSystemOptionV2.IUnlockGeographicalAtlasV2 => IUnlockGeographicalAtlasV2Verify.Verify(verifier, tablePos), 
			TUnlockAtlasSystemOptionV2.IUnlockNounAtlasV2 => IUnlockNounAtlasV2Verify.Verify(verifier, tablePos), 
			TUnlockAtlasSystemOptionV2.IUnlockPanoramaAtlasV2 => IUnlockPanoramaAtlasV2Verify.Verify(verifier, tablePos), 
			TUnlockAtlasSystemOptionV2.IUnlockPlotPhotoAtlasV2 => IUnlockPlotPhotoAtlasV2Verify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
