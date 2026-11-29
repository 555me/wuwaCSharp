namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshContentT
{
	public ERefreshContent Type { get; set; }

	public IRefreshContentT()
	{
		Type = ERefreshContent.All;
	}
}
