using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UidShow;

public class UidView : UiViewBase
{
	private class EUidViewComponent
	{
		public const int UidText = 0;

		public const int RecallTextItem = 1;
	}

	public UidView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnPreparePhotoScreenShot, OnRefreshUidViewShowState);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPreparePhotoScreenShot, (Delegate)new Action<bool>(OnRefreshUidViewShowState));
	}

	protected override void OnStart()
	{
		string text = "";
		if (FeatureRestrictionTemplate.TemplateForPioneerClient.Check())
		{
			text = " " + TextConfig.Instance.GetTextById("BetaVersionTip");
		}
		LguiUtil.Instance.SetLocalText(GetText(0), "FriendMyUid", new _003C_003Ez__ReadOnlySingleElementList<object>(FunctionModel.Instance.PlayerId + text));
		RefreshRecallItem();
	}

	private void RefreshRecallItem()
	{
		bool uIActive = RecallQuestModel.Instance.IsInRecallInstance();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnRefreshUidViewShowState(bool state)
	{
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(state);
		}
	}
}
