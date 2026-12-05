using System.Collections.Generic;
using Aki.Protocol;

public class PayShopTabData
{
	public int ShopId;

	public int TabId;

	public int Sort;

	public string Name = "";

	public int Logic;

	public bool Enable = true;

	public string SpriteBgPath = "";

	public string TextureBgPath = "";

	public long BeginTime;

	public long EndTime;

	public List<int> MoneyList = new List<int>();

	public void Phrase(PayShopTabConfigInfo info)
	{
		ShopId = info.ShopId;
		TabId = info.TabId;
		Sort = info.Sort;
		Name = info.Name;
		Logic = info.Logic;
		Enable = info.Enable;
		SpriteBgPath = info.TabSelectSpritePath;
		TextureBgPath = info.TabContentPath;
		BeginTime = info.BeginTime;
		EndTime = info.EndTime;
		MoneyList = new List<int>((IEnumerable<int>)info.Money);
	}
}
