namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IUnlockGeographicalAtlasV2T
{
	public EUnlockAtlasSystemTypeV2 Type { get; set; }

	public int Id { get; set; }

	public IUnlockGeographicalAtlasV2T()
	{
		Type = EUnlockAtlasSystemTypeV2.GeographicalAtlas;
		Id = 0;
	}
}
