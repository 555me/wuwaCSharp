namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleStyleBase_SetValue
{
	public ISceneUiSubtitlePositionBase Position;

	public bool? LockFacingCamera;

	public bool? IsOccluded;

	public ISceneUiSubtitleLocalizationConfig? LocalizationConfig;

	public ESceneUiSubtitleStyleType Type;
}
