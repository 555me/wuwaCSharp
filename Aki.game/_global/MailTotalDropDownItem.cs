using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MailTotalDropDownItem : MailDropDownItem
{
	public MailTotalDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	public override MailData[] GetFilteredMailList()
	{
		List<MailData> mailList = MailModel.Instance.GetMailList();
		Log instance = Log.Instance;
		(string, object) reference = ("length", mailList?.Count);
		instance.Info((ELogModule)58, (ELogAuthor)28, "邮件界面：获取全部邮件", new ReadOnlySpan<(string, object)>(in reference));
		return mailList.ToArray();
	}

	public override string GetTitleText()
	{
		int mailListLength = MailModel.Instance.GetMailListLength();
		int mailCapacity = MailModel.Instance.GetMailCapacity();
		if (MailModel.Instance.IsMailSpaceNearFull())
		{
			return StringUtils.Format("<color=#c25757>{0}</color>/{1}", new string[2]
			{
				mailListLength.ToString(),
				mailCapacity.ToString()
			});
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Email_Inbox_Number", (string)null);
		if (string.IsNullOrEmpty(localTextNew))
		{
			return $"{mailListLength}/{mailCapacity}";
		}
		return StringUtils.Format(localTextNew, new string[2]
		{
			mailListLength.ToString(),
			mailCapacity.ToString()
		});
	}

	protected override void OnShowDropDownItemBase(MailFilter data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		SetMailCount(GetTitleText());
	}
}
