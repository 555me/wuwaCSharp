using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaSelectCardData
{
	protected List<PhantomCardData> SelectCardDataList = new List<PhantomCardData>();

	public int SelectNum;

	private void AddSelectCardData(PhantomBattleHandCardInfo dataInfo)
	{
		PhantomCardData phantomCardData = new PhantomCardData();
		phantomCardData.InitData(dataInfo);
		SelectCardDataList.Add(phantomCardData);
	}

	public void SetSelectCardDataList(IReadOnlyList<PhantomBattleHandCardInfo> dataList)
	{
		SelectCardDataList = new List<PhantomCardData>();
		foreach (PhantomBattleHandCardInfo data in dataList)
		{
			AddSelectCardData(data);
		}
	}

	public List<PhantomCardData> GetSelectCardDataList()
	{
		return SelectCardDataList;
	}
}
