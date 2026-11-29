namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IUnlockAtlasSystemTypeV2T
{
	public EUnlockAtlasSystemTypeV2 Type { get; set; }

	public IUnlockAtlasSystemTypeV2T()
	{
		Type = EUnlockAtlasSystemTypeV2.GeographicalAtlas;
	}
}
