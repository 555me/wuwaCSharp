namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerActionT
{
	public ELimitPlayOperation Type { get; set; }

	public ILimitPlayerActionT()
	{
		Type = ELimitPlayOperation.AllowCamera;
	}
}
