namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IManualOccupationRefSourceT
{
	public ERefSourceType Type { get; set; }

	public IManualOccupationRefSourceT()
	{
		Type = ERefSourceType.AwakeEntity;
	}
}
