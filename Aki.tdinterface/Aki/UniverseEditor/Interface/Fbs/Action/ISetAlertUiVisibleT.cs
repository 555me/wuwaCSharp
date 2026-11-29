namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAlertUiVisibleT
{
	public EAlertSystemOption Type { get; set; }

	public int AreaId { get; set; }

	public bool IsVisible { get; set; }

	public ISetAlertUiVisibleT()
	{
		Type = EAlertSystemOption.EnableAlertArea;
		AreaId = 0;
		IsVisible = false;
	}
}
