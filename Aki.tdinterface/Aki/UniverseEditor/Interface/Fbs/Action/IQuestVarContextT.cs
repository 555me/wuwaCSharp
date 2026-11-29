namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IQuestVarContextT
{
	public EVarContext Type { get; set; }

	public int Id { get; set; }

	public IQuestVarContextT()
	{
		Type = EVarContext.None;
		Id = 0;
	}
}
