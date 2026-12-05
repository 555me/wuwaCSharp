namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public class IDarkTideSpotDrawRequestT
{
	public int InstId { get; set; }

	public int GameTypeId { get; set; }

	public int Seed { get; set; }

	public IDarkTideSpotDrawRequestT()
	{
		InstId = 0;
		GameTypeId = 0;
		Seed = 0;
	}
}
