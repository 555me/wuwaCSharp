namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILevelPlayVarContextT
{
	public EVarContext Type { get; set; }

	public int Id { get; set; }

	public ILevelPlayVarContextT()
	{
		Type = EVarContext.None;
		Id = 0;
	}
}
