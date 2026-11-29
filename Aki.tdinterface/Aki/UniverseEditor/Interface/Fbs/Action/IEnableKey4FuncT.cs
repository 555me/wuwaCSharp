namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableKey4FuncT
{
	public bool IsEnable { get; set; }

	public EEnableKey4FuncKey FuncKey { get; set; }

	public IEnableKey4FuncT()
	{
		IsEnable = false;
		FuncKey = EEnableKey4FuncKey.TimeScaled;
	}
}
