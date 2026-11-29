namespace Aki.TDConfigMgr.Action;

public class IItemInspection_SetValue
{
	public ESimpleGameplayType Type;

	public string PrefabPath;

	public float RotateSpeed;

	public ISequenceUnlockPoints InteractPointsConfig;

	public IConeRangeCheck RangeCheckConfig;

	public IAstrologyTextUiConfig TextUiConfig;

	public bool? CanExit;

	public float? ItemOffsetDistance;

	public IItemInspectFinishEffect? ItemInteractFinishEffect;
}
