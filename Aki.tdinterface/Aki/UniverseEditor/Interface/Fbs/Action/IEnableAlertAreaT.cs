namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableAlertAreaT
{
	public EAlertSystemOption Type { get; set; }

	public int AreaId { get; set; }

	public bool IsEnable { get; set; }

	public TDisableAlertConditionUnion AutoDisableCondition { get; set; }

	public IEnableAlertAreaT()
	{
		Type = EAlertSystemOption.EnableAlertArea;
		AreaId = 0;
		IsEnable = false;
		AutoDisableCondition = null;
	}
}
