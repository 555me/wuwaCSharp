using Aki.Protocol;

public class DiceGameDiceSnapshot
{
	public int Id { get; }

	public int Num { get; }

	public DiceGameDiceSnapshot(DiceGameDiceInfo diceInfo)
	{
		Id = diceInfo.Id;
		Num = diceInfo.Num;
	}

	public DiceGameDiceSnapshot(int id, int num)
	{
		Id = id;
		Num = num;
	}
}
