namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAlertSystemOptionT
{
	public EAlertSystemOption Type { get; set; }

	public int AreaId { get; set; }

	public IAlertSystemOptionT()
	{
		Type = EAlertSystemOption.EnableAlertArea;
		AreaId = 0;
	}
}
