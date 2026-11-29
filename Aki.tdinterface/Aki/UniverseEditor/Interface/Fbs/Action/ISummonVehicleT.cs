namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISummonVehicleT
{
	public ESummonEntityType Type { get; set; }

	public string TemplateId { get; set; }

	public int PositionEntityId { get; set; }

	public ISummonVehicleT()
	{
		Type = ESummonEntityType.Vehicle;
		TemplateId = null;
		PositionEntityId = 0;
	}
}
