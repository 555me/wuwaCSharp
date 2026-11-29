namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsSupportedWalkingT
{
	public ECondition Type { get; set; }

	public bool IsSupported { get; set; }

	public ICheckIsSupportedWalkingT()
	{
		Type = ECondition.CompareVar;
		IsSupported = false;
	}
}
