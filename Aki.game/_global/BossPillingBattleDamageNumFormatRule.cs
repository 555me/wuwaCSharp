using System;

public class BossPillingBattleDamageNumFormatRule : IDamageNumFormatRule
{
	private const double DAMAGECHECK = 100000.0;

	public string FormatNumber(float num)
	{
		if ((double)num >= 100000.0)
		{
			return Math.Floor((double)num / 100000.0 * 100.0) / 100.0 + "M";
		}
		return num.ToString();
	}
}
