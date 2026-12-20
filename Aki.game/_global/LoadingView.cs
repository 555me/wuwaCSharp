using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LoadingView : LoadingViewBase
{
	[StaticVariableRuleIgnore]
	public static class EChildType
	{
		public const int Progress = 0;

		public const int Tips = 1;

		public const int Title = 2;

		public const int BgTexture = 3;

		public const int NextButton = 4;

		public const int ProgressText = 5;

		public const int TypeSprite = 6;

		public const int Layout = 7;

		public const int MoveHandle = 8;

		public const int MoveHandleFollowTarget = 9;
	}

	private float FillWidth;

	public LoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUILayoutBase));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(ChangeShowTips));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FillWidth = GetItem(9).Width;
		base.OnStart();
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(ShowData.GetTipCount() > 1);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(1f);
		}
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		InitContent();
	}

	private void InitContent()
	{
		UUILayoutBase layout = GetLayoutBase(7);
		UUILayoutBase val = layout;
		if (val != null)
		{
			UUIItem rootComponent = ((ULGUIBehaviour)val).GetRootComponent();
			if (rootComponent != null)
			{
				rootComponent.SetAlpha(0f);
			}
		}
		UUILayoutBase val2 = layout;
		if (val2 == null)
		{
			return;
		}
		((ULGUIBehaviour)val2).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			UUILayoutBase val3 = layout;
			if (val3 != null)
			{
				((FScriptDelegate)((ULGUIBehaviour)val3).OnLateUpdate).Unbind();
			}
			UUILayoutBase val4 = layout;
			if (val4 != null)
			{
				UUIItem rootComponent2 = ((ULGUIBehaviour)val4).GetRootComponent();
				if (rootComponent2 != null)
				{
					rootComponent2.SetAlpha(1f);
				}
			}
		}));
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
		UUIItem item = GetItem(8);
		if (item != null && ((UnrealObject)item).IsValid())
		{
			item.SetAnchorOffsetX(anchorOffsetX);
		}
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(5, value);
	}

	protected override void UpdateBgUi(string path)
	{
		SetTextureByPath(path, GetTexture(3), ViewInfo.Name);
	}
}
