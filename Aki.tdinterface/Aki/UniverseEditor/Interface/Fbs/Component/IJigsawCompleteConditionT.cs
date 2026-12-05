namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IJigsawCompleteConditionT
{
	public EJigsawCompleteCondition Type { get; set; }

	public IJigsawCompleteConditionT()
	{
		Type = EJigsawCompleteCondition.ActivateAllCorrectPiece;
	}
}
