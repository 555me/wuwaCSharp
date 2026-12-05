namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IUnlockPlotPhotoAtlasV2T
{
	public EUnlockAtlasSystemTypeV2 Type { get; set; }

	public int Id { get; set; }

	public IUnlockPlotPhotoAtlasV2T()
	{
		Type = EUnlockAtlasSystemTypeV2.GeographicalAtlas;
		Id = 0;
	}
}
