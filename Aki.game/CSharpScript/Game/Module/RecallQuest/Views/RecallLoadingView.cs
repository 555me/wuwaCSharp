using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RecallQuest.Views;

public class RecallLoadingView : LoadingViewBase
{
	private class EChildType
	{
		public const int Progress = 0;

		public const int Tips = 1;

		public const int Title = 2;

		public const int BgTexture = 3;

		public const int ProgressText = 4;

		public const int MoveHandle = 5;

		public const int MoveHandleFollowTarget = 6;

		public const int ReviewDesc = 7;
	}

	private float FillWidth;

	public RecallLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		int loadingId = RecallQuestModel.Instance.GetLoadingId();
		LoadingModel.Instance.SetSpecifiedLoadingConfigId(loadingId);
		FillWidth = GetItem(6).Width;
		base.OnStart();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(1f);
		}
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
	}

	protected override void UpdateShowTipsUi(string title, string tips)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), tips);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), title);
	}

	protected override void UpdateProgressRate(float rate)
	{
		SetTextureProgressRate(0, rate);
		float anchorOffsetX = FillWidth * rate;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetAnchorOffsetX(anchorOffsetX);
		}
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(4, value);
	}

	protected override void UpdateBgUi(string path)
	{
		SetTextureByPath(path, GetTexture(3), ViewInfo.Name);
	}
}
