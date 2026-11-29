namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICurveControlComponentT
{
	public bool Disabled { get; set; }

	public IChargeSlashControlT CurveControlConfig { get; set; }

	public byte NullMask { get; set; }

	public ICurveControlComponentT()
	{
		Disabled = false;
		CurveControlConfig = null;
		NullMask = 0;
	}
}
