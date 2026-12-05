namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterNpcVehicleT
{
	public int Target { get; set; }

	public int Seat { get; set; }

	public IEnterNpcVehicleT()
	{
		Target = 0;
		Seat = 0;
	}
}
