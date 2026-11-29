using System.Collections.Generic;
using Aki.Protocol;

public class ResonantChainOptionLimitInfo
{
	public int LimitNum;

	public List<ResonantChainOptionLimitItemInfo> ItemInfos = new List<ResonantChainOptionLimitItemInfo>();

	public ResonantChainOptionLimitInfo(int limitNum, ResonantChainOptionalLimitResponse response)
	{
		LimitNum = limitNum;
		foreach (ResonantChainOptionalLimitInfo info in response.Infos)
		{
			ItemInfos.Add(new ResonantChainOptionLimitItemInfo(info.ItemId, info.Count));
		}
	}
}
