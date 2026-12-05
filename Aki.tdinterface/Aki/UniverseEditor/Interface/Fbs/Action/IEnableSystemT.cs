namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSystemT
{
	public ESystem SystemType { get; set; }

	public bool IsEnable { get; set; }

	public IEnableSystemT()
	{
		SystemType = ESystem.None;
		IsEnable = false;
	}
}
