using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchComicView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int BtnNext = 0;

		public const int BtnSkip = 1;

		public const int BtnClose = 2;

		public const int ItemNextPanel = 3;
	}

	private readonly Dictionary<EUiViewName, EUiViewName> NextViewMap = new Dictionary<EUiViewName, EUiViewName>
	{
		{
			EUiViewName.FloroRanchComicView,
			EUiViewName.FloroRanchComicView2
		},
		{
			EUiViewName.FloroRanchComicView2,
			EUiViewName.FloroRanchComicView3
		},
		{
			EUiViewName.FloroRanchComicView3,
			EUiViewName.FloroRanchComicView4
		},
		{
			EUiViewName.FloroRanchComicView4,
			EUiViewName.FloroRanchMainView
		}
	};

	protected TimerHandle TimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnNextBtnClick));
		num++;
		span2[num] = (1, new Action(OnSkipBtnClick));
		num++;
		span2[num] = (2, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((UUISelectableComponent)button2).SetSelfInteractive(false);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnAfterShow()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		if (ViewInfo.Name == EUiViewName.FloroRanchComicView4)
		{
			FloroRanchController.Instance.RequestComicRead();
		}
		FloroRanchActivity floroRanchParamConfig = FloroRanchModel.Instance.GetActivityData().GetFloroRanchParamConfig();
		int comicIntervalTime = floroRanchParamConfig.ComicIntervalTime;
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}), (float)comicIntervalTime, (Stat)null, (string)null, true, 1f);
	}

	protected void OnNextBtnClick()
	{
		if (NextViewMap.TryGetValue(ViewInfo.Name, out var value))
		{
			UiManager.Instance.CloseAndOpenView(ViewInfo.Name, value);
		}
		else
		{
			Log.Instance.Error((ELogModule)248, (ELogAuthor)72, "弗洛洛漫画缺少下一个界面的声明", new ReadOnlySpan<(string, object)>(("viewName", (object)ViewInfo.Name)));
		}
	}

	protected void OnSkipBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FloroRanchSkipComic);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			FloroRanchController.Instance.RequestComicRead();
			OnCloseBtnClick();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected void OnCloseBtnClick()
	{
		UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.FloroRanchMainView);
	}
}
