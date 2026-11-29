namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbChangeHandCardT
{
	public EBvbPlayerOperationType Type { get; set; }

	public int HandCardIndex { get; set; }

	public byte NullMask { get; set; }

	public IBvbChangeHandCardT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
		HandCardIndex = 0;
		NullMask = 0;
	}
}
