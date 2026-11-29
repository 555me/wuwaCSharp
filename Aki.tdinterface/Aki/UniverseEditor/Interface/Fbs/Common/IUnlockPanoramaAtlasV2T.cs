namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IUnlockPanoramaAtlasV2T
{
	public EUnlockAtlasSystemTypeV2 Type { get; set; }

	public int Id { get; set; }

	public IUnlockPanoramaAtlasV2T()
	{
		Type = EUnlockAtlasSystemTypeV2.GeographicalAtlas;
		Id = 0;
	}
}
