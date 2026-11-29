namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleLanguageOverrideT
{
	public string Language { get; set; }

	public TSceneUiSubtitlePositionUnion Position { get; set; }

	public float Scale { get; set; }

	public byte NullMask { get; set; }

	public ISceneUiSubtitleLanguageOverrideT()
	{
		Language = null;
		Position = null;
		Scale = 0f;
		NullMask = 0;
	}
}
