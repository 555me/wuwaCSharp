namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TCsvOutAreaBorderDataT
{
	public int Id { get; set; }

	public IOutAreaBorderTimerConfigT Data { get; set; }

	public TCsvOutAreaBorderDataT()
	{
		Id = 0;
		Data = null;
	}
}
