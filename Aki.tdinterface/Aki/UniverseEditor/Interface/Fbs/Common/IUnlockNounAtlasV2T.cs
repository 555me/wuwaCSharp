namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IUnlockNounAtlasV2T
{
	public EUnlockAtlasSystemTypeV2 Type { get; set; }

	public int Id { get; set; }

	public IUnlockNounAtlasV2T()
	{
		Type = EUnlockAtlasSystemTypeV2.GeographicalAtlas;
		Id = 0;
	}
}
