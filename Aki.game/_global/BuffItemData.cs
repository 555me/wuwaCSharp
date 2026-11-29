using System;

public class BuffItemData
{
	private readonly int ItemConfigIdInternal;

	private double EndCdTimeStampInternal;

	private double StartCdTimeStampInternal;

	private double StartCdWorldTime;

	private double TotalCdTime;

	public int ItemConfigId => ItemConfigIdInternal;

	public double EndCdTimeStamp => EndCdTimeStampInternal;

	public BuffItemData(int itemConfigId, double endCdTimeStamp, double totalCdTime)
	{
		ItemConfigIdInternal = itemConfigId;
		TotalCdTime = totalCdTime;
		SetEndCdTimeStamp(endCdTimeStamp);
	}

	public void SetEndCdTimeStamp(double endCdTimeStamp)
	{
		EndCdTimeStampInternal = endCdTimeStamp / (double)TimeUtil.Instance.InverseMillisecond;
		StartCdTimeStampInternal = TimeUtil.Instance.GetServerTime();
		StartCdWorldTime = Time.Instance.WorldTimeSeconds;
	}

	public void SetTotalCdTime(double totalCdTime)
	{
		TotalCdTime = totalCdTime;
	}

	public double GetBuffItemRemainCdTime()
	{
		return Math.Max(EndCdTimeStampInternal - (Time.Instance.WorldTimeSeconds - StartCdWorldTime + StartCdTimeStampInternal), 0.0);
	}

	public double GetBuffItemTotalCdTime()
	{
		return TotalCdTime;
	}
}
