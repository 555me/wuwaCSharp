namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQteTypeT
{
	public EQteType Type { get; set; }

	public int QteId { get; set; }

	public IQteTypeT()
	{
		Type = EQteType.SingleBtn;
		QteId = 0;
	}
}
