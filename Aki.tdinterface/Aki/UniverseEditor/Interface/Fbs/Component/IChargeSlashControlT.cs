namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChargeSlashControlT
{
	public ECurveControlType Type { get; set; }

	public int UpHeight { get; set; }

	public string UpCurvePath { get; set; }

	public IChargeSlashControlT()
	{
		Type = ECurveControlType.ChargeSlash;
		UpHeight = 0;
		UpCurvePath = null;
	}
}
