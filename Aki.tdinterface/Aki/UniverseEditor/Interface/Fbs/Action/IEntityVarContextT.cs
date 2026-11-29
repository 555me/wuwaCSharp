namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityVarContextT
{
	public EVarContext Type { get; set; }

	public int Id { get; set; }

	public EEntityVarMatchType MatchType { get; set; }

	public byte NullMask { get; set; }

	public IEntityVarContextT()
	{
		Type = EVarContext.None;
		Id = 0;
		MatchType = EEntityVarMatchType.EntityId;
		NullMask = 0;
	}
}
