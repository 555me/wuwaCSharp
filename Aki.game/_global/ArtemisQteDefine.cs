public static class ArtemisQteDefine
{
	public const int QTE_RINGCELLCOUNT = 36;

	public const int QTE_RING_ANGLE = 360;

	public const int QTE_SINGLECELL_ANGLE = 10;

	public static int CalculateCellSize(int startIndex, int endIndex)
	{
		if (endIndex >= startIndex)
		{
			return endIndex - startIndex + 1;
		}
		return 36 - startIndex + endIndex + 1;
	}

	public static int FixedCellIndex(int index)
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
