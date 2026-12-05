namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableAlertUiT
{
	public EAlertSystemOption Type { get; set; }

	public int AreaId { get; set; }

	public bool IsEnable { get; set; }

	public IEnableAlertUiT()
	{
		Type = EAlertSystemOption.EnableAlertArea;
		AreaId = 0;
		IsEnable = false;
	}
}
