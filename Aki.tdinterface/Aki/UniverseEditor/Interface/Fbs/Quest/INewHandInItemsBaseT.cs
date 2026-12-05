namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class INewHandInItemsBaseT
{
	public ENewHandInItemsType Type { get; set; }

	public INewHandInItemsBaseT()
	{
		Type = ENewHandInItemsType.ProjectionMachine;
	}
}
