using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SilentAreaInfoSubItem : UiPanelBase
{
	private enum EChildComponent
	{
		Title,
		Describe
	}

	private EInformationViewType CurrentShowType;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void SetCurrentShowType(EInformationViewType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentShowType = type;
	}

	public void Initialize(AActor actor, IInformationSubTitle config)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(CreateByActorAsync(actor), (Action)(() =>
		{
			UpdateItem(config);
		})));
	}

	public void UpdateItem(IInformationSubTitle config)
	{
		bool flag = UpdateTitleText(config.TidTitle);
		UpdateDescribeText(config.TidContent, flag ? 32 : 36);
	}

	private bool UpdateTitleText(string title)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		string text2 = (((int)CurrentShowType != 0) ? ConfigMultiTextLang.GetLocalTextNew(title, (string)null) : PublicUtil.Instance.GetConfigTextByKey(title));
		if (string.IsNullOrWhiteSpace(text2))
		{
			if (text != null)
			{
				UUIItem parentAsUIItem = ((UUIItem)text).GetParentAsUIItem();
				if (parentAsUIItem != null)
				{
					parentAsUIItem.SetUIActive(false);
				}
			}
			return false;
		}
		if (text != null)
		{
			text.SetText(text2, true);
		}
		if (text != null)
		{
			UUIItem parentAsUIItem2 = ((UUIItem)text).GetParentAsUIItem();
			if (parentAsUIItem2 != null)
			{
				parentAsUIItem2.SetUIActive(true);
			}
		}
		return true;
	}

	private void UpdateDescribeText(string title, int fontSize)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		string text2 = (((int)CurrentShowType != 0) ? ConfigMultiTextLang.GetLocalTextNew(title, (string)null) : PublicUtil.Instance.GetConfigTextByKey(title));
		if (string.IsNullOrWhiteSpace(text2))
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		if (text != null)
		{
			text.SetText(text2, true);
		}
		if (text != null)
		{
			text.SetFontSize((float)fontSize);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
	}
}
