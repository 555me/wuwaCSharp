using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceShopTabData : CommonTabData
{
	private readonly string RealTitleId;

	private readonly EUiTabViewName TabViewName;

	public PhantomArenaEntranceShopTabData(string icon, CommonTabTitleData? titleData, string realTitleId, EUiTabViewName tabViewName)
		: base(icon, titleData)
	{
		RealTitleId = realTitleId;
		TabViewName = tabViewName;
	}

	public string GetRealTitle()
	{
		return RealTitleId;
	}

	public EUiTabViewName GetTabViewName()
	{
		return TabViewName;
	}
}
