namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroySummonedVehicleT
{
	public ESummonEntityType Type { get; set; }

	public string TemplateId { get; set; }

	public IDestroySummonedVehicleT()
	{
		Type = ESummonEntityType.Vehicle;
		TemplateId = null;
	}
}
