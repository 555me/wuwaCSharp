namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerOptionT
{
	public ELimitPlayOperation Type { get; set; }

	public ILimitPlayerOptionT()
	{
		Type = ELimitPlayOperation.AllowCamera;
	}
}
