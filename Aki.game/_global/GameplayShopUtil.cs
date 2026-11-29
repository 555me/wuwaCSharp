using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GameplayShopUtil
{
	public static void SetText(UUIText text, GameplayShopTextData textData)
	{
		if (text != null && textData != null)
		{
			if (!string.IsNullOrEmpty(textData.Content))
			{
				text.SetText(textData.Content, true);
			}
			else if (textData.Data != null)
			{
				SetTextByData(text, textData.Data);
			}
		}
	}

	public static void SetTextByData(UUIText text, TableTextArgNew data)
	{
		if (text != null)
		{
			string textKey = data.TextKey;
			if (!string.IsNullOrEmpty(textKey))
			{
				LguiUtil.Instance.SetLocalTextNew(text, textKey, data.Params);
			}
		}
	}

	public static void OpenExchangePopView(PayShopGoods goodsData)
	{
		CommonGameplayShopExchangePopViewProxy commonGameplayShopExchangePopViewProxy = new CommonGameplayShopExchangePopViewProxy();
		commonGameplayShopExchangePopViewProxy.UpdateFromPayShopGoods(goodsData);
		UiManager.Instance.OpenView(EUiViewName.GameplayExchangePopView, commonGameplayShopExchangePopViewProxy);
	}
}
