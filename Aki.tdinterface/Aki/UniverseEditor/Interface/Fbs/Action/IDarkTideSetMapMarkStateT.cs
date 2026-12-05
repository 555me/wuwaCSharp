namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDarkTideSetMapMarkStateT
{
	public int MapMarkId { get; set; }

	public EDarkTideMapMarkStateType StateType { get; set; }

	public IDarkTideSetMapMarkStateT()
	{
		MapMarkId = 0;
		StateType = EDarkTideMapMarkStateType.Hide;
	}
}
