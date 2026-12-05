namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneUiSubtitleStyleBaseT
{
	public TSceneUiSubtitlePositionUnion Position { get; set; }

	public bool LockFacingCamera { get; set; }

	public bool IsOccluded { get; set; }

	public ISceneUiSubtitleLocalizationConfigT LocalizationConfig { get; set; }

	public ESceneUiSubtitleStyleType Type { get; set; }

	public byte NullMask { get; set; }

	public ISceneUiSubtitleStyleBaseT()
	{
		Position = null;
		LockFacingCamera = false;
		IsOccluded = false;
		LocalizationConfig = null;
		Type = ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
		NullMask = 0;
	}
}
