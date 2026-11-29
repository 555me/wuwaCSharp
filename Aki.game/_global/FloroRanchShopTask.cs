using Aki.Protocol;
using CSharpScript.Game.Ui;

public class FloroRanchShopTask : FloroRanchDailyTaskBase
{
	private readonly FloroRanchShop ShopData;

	public FloroRanchShopTask(FloroRanchShop data)
	{
		ShopData = data;
	}

	protected override void OnExecute()
	{
		FloroRanchShopViewParam floroRanchShopViewParam = new FloroRanchShopViewParam
		{
			ShopData = ShopData,
			CloseCallback = () =>
			{
				Complete();
			}
		};
		FloroRanchGamePlayModel.Instance.OpenAndRecordView(EUiViewName.FloroRanchShopView, floroRanchShopViewParam);
	}
}
