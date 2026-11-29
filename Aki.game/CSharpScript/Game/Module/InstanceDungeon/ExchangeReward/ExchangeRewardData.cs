namespace CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;

public class ExchangeRewardData
{
	private int Id;

	private int Count;

	public int GetId()
	{
		return Id;
	}

	public int GetCount()
	{
		return Count;
	}

	public void Phrase(int id, int count)
	{
		Id = id;
		Count = count;
	}
}
