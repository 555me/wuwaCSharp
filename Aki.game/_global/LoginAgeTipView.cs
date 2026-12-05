using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LoginAgeTipView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public enum ELoginShowType
	{
		AgeTip,
		UserAgreement,
		PrivacyAgreement,
		ChildPrivacyAgreement,
		LoginNotice
	}

	private enum ELoginAgeTipChildCom
	{
		Text1,
		Text2,
		Text3,
		CloseBtn,
		Title
	}

	private readonly Action CloseAgeTipBtnClickCallBack = () =>
	{
		UiLayer.Instance.SetShowNormalMaskLayer(show: false);
		UiManager.Instance.CloseView(EUiViewName.LoginAgeTipView);
	};

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, CloseAgeTipBtnClickCallBack);
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ChildPopView?.PopItem?.OverrideBackBtnCallBack(() =>
		{
			CloseAgeTipBtnClickCallBack();
		});
		ELoginShowType type = (ELoginShowType)OpenParam;
		UpdateShowData(type);
		UpdateTitle(type);
	}

	private void UpdateShowData(ELoginShowType type)
	{
		switch (type)
		{
		case ELoginShowType.AgeTip:
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.SetText(TextConfig.Instance.GetTextById("AgeTip"), true);
			}
			break;
		}
		case ELoginShowType.UserAgreement:
		case ELoginShowType.PrivacyAgreement:
		case ELoginShowType.ChildPrivacyAgreement:
			ShowAgreement(TextConfig.Instance.GetTextById(type.ToString()));
			break;
		case ELoginShowType.LoginNotice:
			if (LoginModel.Instance.LoginNotice != null)
			{
				ShowAgreement(LoginModel.Instance.LoginNotice.content);
			}
			break;
		}
	}

	private void ShowAgreement(string content)
	{
		string text = content;
		for (int i = 0; i < 3; i++)
		{
			int num = text.IndexOf('\n', 6000);
			if (num == -1)
			{
				if (text.Length < 6000)
				{
					UUIText? text2 = GetText(i);
					if (text2 != null)
					{
						((UUIItem)text2).SetUIActive(true);
					}
					UUIText? text3 = GetText(i);
					if (text3 != null)
					{
						text3.SetText(text, true);
					}
				}
				break;
			}
			string text4 = text.Substring(0, num);
			UUIText? text5 = GetText(i);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(true);
			}
			UUIText? text6 = GetText(i);
			if (text6 != null)
			{
				text6.SetText(text4, true);
			}
			text = text.Substring(num + 1);
		}
	}

	private void UpdateTitle(ELoginShowType type)
	{
		string id = null;
		switch (type)
		{
		case ELoginShowType.AgeTip:
			id = "AgeTipTitle";
			break;
		case ELoginShowType.UserAgreement:
			id = "UserTitle";
			break;
		case ELoginShowType.PrivacyAgreement:
			id = "PrivacyTitle";
			break;
		case ELoginShowType.ChildPrivacyAgreement:
			id = "ChildPrivacyTitle";
			break;
		case ELoginShowType.LoginNotice:
			if (LoginModel.Instance.LoginNotice != null)
			{
				UUIText? text = GetText(4);
				if (text != null)
				{
					text.SetText(LoginModel.Instance.LoginNotice.Title, true);
				}
			}
			return;
		}
		string textById = TextConfig.Instance.GetTextById(id);
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(textById, true);
		}
	}
}
