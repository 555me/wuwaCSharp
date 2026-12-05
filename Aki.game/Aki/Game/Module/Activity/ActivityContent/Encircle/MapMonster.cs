namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

internal class MapMonster
{
	private IHexPos? PosInternal;

	private int? MapItemIdInternal;

	private bool BeTrappedInternal;

	private bool BeCaughtInternal;

	private readonly int PriorityInternal = 1;

	public int Priority => PriorityInternal;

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

	public bool BeTrapped
	{
		get
		{
			return BeTrappedInternal;
		}
		set
		{
			BeTrappedInternal = value;
		}
	}

	public bool BeCaught
	{
		get
		{
			return BeCaughtInternal;
		}
		set
		{
			BeCaughtInternal = value;
		}
	}

	public int? MapItemId
	{
		get
		{
			return MapItemIdInternal;
		}
		set
		{
			MapItemIdInternal = value;
		}
	}

	public MapMonster(IHexPos pos, int mapItemId, int priority)
	{
		PosInternal = pos;
		MapItemIdInternal = mapItemId;
		PriorityInternal = priority;
	}
}
