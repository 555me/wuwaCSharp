namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILifePointCenterComponentT
{
	public bool Disabled { get; set; }

	public byte NullMask { get; set; }

	public ILifePointCenterComponentT()
	{
		Disabled = false;
		NullMask = 0;
	}
}
