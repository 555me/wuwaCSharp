namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class LimitWall
{
	private IHexPos? PosInternal;

	private int LimitRoundInternal;

	public IHexPos? Pos
	{
		get
		{
			return PosInternal;
		}
		set
		{
			PosInternal = value;
		}
	}

	public int LimitRound
	{
		get
		{
			return LimitRoundInternal;
		}
		set
		{
			LimitRoundInternal = value;
		}
	}

	public LimitWall(IHexPos pos, int limitRound)
	{
		PosInternal = pos;
		LimitRoundInternal = limitRound;
	}
}
