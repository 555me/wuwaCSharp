namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICurveControlConfigT
{
	public ECurveControlType Type { get; set; }

	public ICurveControlConfigT()
	{
		Type = ECurveControlType.ChargeSlash;
	}
}
