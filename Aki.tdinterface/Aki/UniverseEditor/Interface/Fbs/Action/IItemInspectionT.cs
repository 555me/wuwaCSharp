namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IItemInspectionT
{
	public ESimpleGameplayType Type { get; set; }

	public string PrefabPath { get; set; }

	public float RotateSpeed { get; set; }

	public ISequenceUnlockPointsT InteractPointsConfig { get; set; }

	public IConeRangeCheckT RangeCheckConfig { get; set; }

	public IAstrologyTextUiConfigT TextUiConfig { get; set; }

	public bool CanExit { get; set; }

	public float ItemOffsetDistance { get; set; }

	public IItemInspectFinishEffectT ItemInteractFinishEffect { get; set; }

	public byte NullMask { get; set; }

	public IItemInspectionT()
	{
		Type = ESimpleGameplayType.Cipher;
		PrefabPath = null;
		RotateSpeed = 0f;
		InteractPointsConfig = null;
		RangeCheckConfig = null;
		TextUiConfig = null;
		CanExit = false;
		ItemOffsetDistance = 0f;
		ItemInteractFinishEffect = null;
		NullMask = 0;
	}
}
