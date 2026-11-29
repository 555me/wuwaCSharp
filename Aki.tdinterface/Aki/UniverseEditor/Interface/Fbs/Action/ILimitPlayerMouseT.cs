namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILimitPlayerMouseT
{
	public ELimitPlayOperation Type { get; set; }

	public ILimitPlayerMouseT()
	{
		Type = ELimitPlayOperation.AllowCamera;
	}
}
