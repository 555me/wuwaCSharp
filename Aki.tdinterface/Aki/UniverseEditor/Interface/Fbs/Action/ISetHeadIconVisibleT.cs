namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetHeadIconVisibleT
{
	public THeadStyleUnion HeadStyleConfig { get; set; }

	public bool Visible { get; set; }

	public ISetHeadIconVisibleT()
	{
		HeadStyleConfig = null;
		Visible = false;
	}
}
