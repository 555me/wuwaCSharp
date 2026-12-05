namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustFixedLookAtTargetBaseT
{
	public EFixedLookAtTargetType Type { get; set; }

	public IAdjustFixedLookAtTargetBaseT()
	{
		Type = EFixedLookAtTargetType.RangeEntity;
	}
}
