namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDataLayerT
{
	public int DataLayerId { get; set; }

	public bool IsLoad { get; set; }

	public ICheckDataLayerT()
	{
		DataLayerId = 0;
		IsLoad = false;
	}
}
