using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class MailUnReadDropDownItem : MailDropDownItem
{
	public MailUnReadDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	public override MailData[] GetFilteredMailList()
	{
		List<MailData> unScanMails = MailModel.Instance.GetUnScanMails();
		Log instance = Log.Instance;
		(string, object) reference = ("length", unScanMails?.Count);
		instance.Info((ELogModule)56, (ELogAuthor)28, "邮件界面：获取未读邮件", new ReadOnlySpan<(string, object)>(in reference));
		return unScanMails.ToArray();
	}

	public override string GetTitleText()
	{
		return GetFilteredMailList().Length.ToString();
	}

	protected override void OnShowDropDownItemBase(MailFilter data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		SetMailCount(GetTitleText());
	}
}
