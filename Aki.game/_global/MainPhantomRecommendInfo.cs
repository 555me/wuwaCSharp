using Aki.Protocol;

public class MainPhantomRecommendInfo
{
	private int Usage;

	private int MonsterId;

	private int FetterGroupId;

	public int GetUsage()
	{
		return Usage;
	}

	public string GetUsageText()
	{
		double num = (double)(Usage - Usage % 10) / 100.0;
		if (Usage != 0)
		{
			return num.ToString("F1") + "%";
		}
		return "";
	}

	public int GetMonsterId()
	{
		return MonsterId;
	}

	public int GetFetterGroupId()
	{
		return FetterGroupId;
	}

	public void Phrase(MainPhantomRecommendInfo data)
	{
		Usage = data.Usage;
		MonsterId = data.MonsterId;
		FetterGroupId = data.FetterGroupId;
	}
}
