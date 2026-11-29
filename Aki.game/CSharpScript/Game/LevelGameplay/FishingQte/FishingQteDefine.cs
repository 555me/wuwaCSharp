namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteDefine
{
	public const int FISHINGQTE_RINGCELLCOUNT = 36;

	public const int FISHINGQTE_RING_ANGLE = 360;

	public const int FISHINGQTE_SINGLECELL_ANGLE = 10;

	public static int calculateCellSize(int startIndex, int endIndex)
	{
		if (endIndex >= startIndex)
		{
			return endIndex - startIndex + 1;
		}
		return 36 - startIndex + endIndex + 1;
	}

	public static int fixedCellIndex(int index)
	{
		if (index > 36)
		{
			int num = index % 36;
			if (num != 0)
			{
				return num;
			}
			return 36;
		}
		if (index <= 0)
		{
			return index + 36;
		}
		return index;
	}
}
