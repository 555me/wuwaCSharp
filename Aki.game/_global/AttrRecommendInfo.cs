using Aki.Protocol;

public class AttrRecommendInfo
{
	private int AttrId;

	private int Usage;

	private int AddType;

	public int GetAttrId()
	{
		return AttrId;
	}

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

	public int GetAddType()
	{
		return AddType;
	}

	public void Phrase(PhantomAttrRecommendInfo data)
	{
		AttrId = data.AttrType;
		Usage = data.Usage;
		AddType = data.AddType;
	}
}
