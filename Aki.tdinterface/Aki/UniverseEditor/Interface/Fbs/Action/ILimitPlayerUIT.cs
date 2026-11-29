namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerUIT
{
	public ELimitPlayOperation Type { get; set; }

	public ILimitPlayerUIT()
	{
		Type = ELimitPlayOperation.AllowCamera;
	}
}
