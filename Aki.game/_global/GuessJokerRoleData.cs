public class GuessJokerRoleData
{
	private readonly EGuessJokerPlayerType PlayerTypeInternal;

	private int HpInternal;

	private readonly int MaxHpInternal;

	public GuessJokerRoleData(EGuessJokerPlayerType playerType, int maxHp)
	{
		PlayerTypeInternal = playerType;
		HpInternal = maxHp;
		MaxHpInternal = maxHp;
	}

	public void RemoveHp(int value)
	{
		int num = HpInternal - value;
		if (num < 0)
		{
			num = 0;
		}
		if (num > MaxHpInternal)
		{
			num = MaxHpInternal;
		}
		HpInternal = num;
	}

	public void SetHp(int value)
	{
		int hpInternal = value;
		if (value < 0)
		{
			hpInternal = 0;
		}
		if (value > MaxHpInternal)
		{
			hpInternal = MaxHpInternal;
		}
		HpInternal = hpInternal;
	}

	public int GetHp()
	{
		return HpInternal;
	}

	public int GetMaxHp()
	{
		return MaxHpInternal;
	}

	public EGuessJokerPlayerType GetPlayerType()
	{
		return PlayerTypeInternal;
	}
}
