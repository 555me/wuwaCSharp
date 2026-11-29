namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleAppearT
{
	public TSceneUiSubtitlePositionUnion Position { get; set; }

	public bool LockFacingCamera { get; set; }

	public bool IsOccluded { get; set; }

	public ISceneUiSubtitleLocalizationConfigT LocalizationConfig { get; set; }

	public ESceneUiSubtitleStyleType Type { get; set; }

	public byte NullMask { get; set; }

	public ISceneUiSubtitleAppearT()
	{
		Position = null;
		LockFacingCamera = false;
		IsOccluded = false;
		LocalizationConfig = null;
		Type = ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
		NullMask = 0;
	}
}
