namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRewardData
{
	public int Id;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public int Current;

	public int Target = 1;

	public DreamLinkRewardData(int id)
	{
		Id = id;
	}
}
