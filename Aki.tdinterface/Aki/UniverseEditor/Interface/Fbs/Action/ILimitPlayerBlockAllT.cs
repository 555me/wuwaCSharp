namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerBlockAllT
{
	public ELimitPlayOperation Type { get; set; }

	public ILimitPlayerBlockAllT()
	{
		Type = ELimitPlayOperation.AllowCamera;
	}
}
