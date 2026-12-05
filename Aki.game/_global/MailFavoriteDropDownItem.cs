using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MailFavoriteDropDownItem : MailDropDownItem
{
	public MailFavoriteDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	public override MailData[] GetFilteredMailList()
	{
		List<MailData> favoriteMails = MailModel.Instance.GetFavoriteMails();
		Log instance = Log.Instance;
		(string, object) reference = ("length", favoriteMails?.Count);
		instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：获取收藏邮件", new ReadOnlySpan<(string, object)>(in reference));
		return favoriteMails.ToArray();
	}

	public override string GetTitleText()
	{
		int favoriteMailCount = MailModel.Instance.GetFavoriteMailCount();
		int favoriteMailCapacity = MailModel.Instance.GetFavoriteMailCapacity();
		if (MailModel.Instance.IsFavoriteMailSpaceNearFull())
		{
			return StringUtils.Format("<color=#c25757>{0}</color>/{1}", new string[2]
			{
				favoriteMailCount.ToString(),
				favoriteMailCapacity.ToString()
			});
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Email_Inbox_Number", (string)null);
		if (string.IsNullOrEmpty(localTextNew))
		{
			return $"{favoriteMailCount}/{favoriteMailCapacity}";
		}
		return StringUtils.Format(localTextNew, new string[2]
		{
			favoriteMailCount.ToString(),
			favoriteMailCapacity.ToString()
		});
	}

	protected override void OnShowDropDownItemBase(MailFilter data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		SetMailCount(GetTitleText());
	}
}
