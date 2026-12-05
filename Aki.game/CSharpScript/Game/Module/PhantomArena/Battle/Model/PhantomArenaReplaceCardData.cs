using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaReplaceCardData
{
	private readonly Dictionary<int, PhantomCardData> DataMap = new Dictionary<int, PhantomCardData>();

	public int ReplaceNum;

	public void SetReplaceCardData(PhantomBattleHandCardInfo[] cardInfoList)
	{
		foreach (PhantomBattleHandCardInfo dataInfo in cardInfoList)
		{
			PhantomCardData phantomCardData = new PhantomCardData();
			phantomCardData.InitData(dataInfo);
			DataMap[phantomCardData.CardId] = phantomCardData;
		}
	}

	public List<PhantomCardData> GetReplaceCardDataList()
	{
		return new List<PhantomCardData>(DataMap.Values);
	}

	public void ClearReplaceCardData()
	{
		DataMap.Clear();
	}
}
