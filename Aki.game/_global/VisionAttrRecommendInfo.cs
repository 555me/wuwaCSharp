using System.Collections.Generic;

public class VisionAttrRecommendInfo
{
	private readonly List<AttrRecommendInfo> MainAttrRecommendInfo;

	private readonly List<AttrRecommendInfo> SubAttrRecommendInfo;

	private readonly List<AttrRecommendInfo> OfficialMainAttrRecommendInfo;

	private readonly List<AttrRecommendInfo> OfficialSubAttrRecommendInfo;

	private readonly List<AttrRecommendInfo> UsageMainAttrRecommendInfo;

	private readonly List<AttrRecommendInfo> UsageSubAttrRecommendInfo;

	public VisionAttrRecommendInfo()
	{
		MainAttrRecommendInfo = new List<AttrRecommendInfo>();
		SubAttrRecommendInfo = new List<AttrRecommendInfo>();
		OfficialMainAttrRecommendInfo = new List<AttrRecommendInfo>();
		OfficialSubAttrRecommendInfo = new List<AttrRecommendInfo>();
		UsageMainAttrRecommendInfo = new List<AttrRecommendInfo>();
		UsageSubAttrRecommendInfo = new List<AttrRecommendInfo>();
	}

	public List<AttrRecommendInfo> GetMainAttrRecommendInfo()
	{
		return MainAttrRecommendInfo;
	}

	public List<AttrRecommendInfo> GetSubAttrRecommendInfo()
	{
		return SubAttrRecommendInfo;
	}

	public List<AttrRecommendInfo> GetOfficialMainAttrRecommendInfo()
	{
		return OfficialMainAttrRecommendInfo;
	}

	public List<AttrRecommendInfo> GetOfficialSubAttrRecommendInfo()
	{
		return OfficialSubAttrRecommendInfo;
	}

	public List<AttrRecommendInfo> GetUsageMainAttrRecommendInfo()
	{
		return UsageMainAttrRecommendInfo;
	}

	public List<AttrRecommendInfo> GetUsageSubAttrRecommendInfo()
	{
		return UsageSubAttrRecommendInfo;
	}

	public void BuildPlanLists()
	{
		OfficialMainAttrRecommendInfo.Clear();
		OfficialSubAttrRecommendInfo.Clear();
		UsageMainAttrRecommendInfo.Clear();
		UsageSubAttrRecommendInfo.Clear();
		foreach (AttrRecommendInfo item in MainAttrRecommendInfo)
		{
			if (item.GetUsage() == 0)
			{
				OfficialMainAttrRecommendInfo.Add(item);
			}
			else
			{
				UsageMainAttrRecommendInfo.Add(item);
			}
		}
		foreach (AttrRecommendInfo item2 in SubAttrRecommendInfo)
		{
			if (item2.GetUsage() == 0)
			{
				OfficialSubAttrRecommendInfo.Add(item2);
			}
			else
			{
				UsageSubAttrRecommendInfo.Add(item2);
			}
		}
	}
}
