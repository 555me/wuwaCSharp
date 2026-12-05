namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyAlertValueT
{
	public EAlertSystemOption Type { get; set; }

	public int AreaId { get; set; }

	public TSetAlertValueTypeUnion SetType { get; set; }

	public TAlertValueChangeSpeedUnion ChangeSpeed { get; set; }

	public IModifyAlertValueT()
	{
		Type = EAlertSystemOption.EnableAlertArea;
		AreaId = 0;
		SetType = null;
		ChangeSpeed = null;
	}
}
