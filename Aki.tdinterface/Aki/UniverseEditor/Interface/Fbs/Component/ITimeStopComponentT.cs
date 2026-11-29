namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeStopComponentT
{
	public bool Disabled { get; set; }

	public string ActiveState { get; set; }

	public int StopTime { get; set; }

	public ITimeStopTargetT Target { get; set; }

	public byte NullMask { get; set; }

	public ITimeStopComponentT()
	{
		Disabled = false;
		ActiveState = null;
		StopTime = 0;
		Target = null;
		NullMask = 0;
	}
}
