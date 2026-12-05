using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class BlackScreenTransitionView : BlackScreenViewBase
{
	private static class ECompDefine
	{
		public const int BlackTexture = 0;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	private string ShowAnimType = "None";

	private string HideAnimType = "None";

	private readonly BlackScreenViewData ViewData = new BlackScreenViewData();

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnCloseEvent);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.ShowWithOutAnim, ShowWithOutAnimDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Show, ShowDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.HideWithOutAnim, HideWithOutAnimDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Hide, HideDelegate);
		((UUIItem)GetTexture(0)).SetAlpha(1f);
		LguiUtil.Instance.SetActorIsPermanent((AActor?)(object)RootActor, isPermanent: true, hasChild: true);
		ViewData.TriggerCurrentStateDelegate();
	}

	protected override void OnBeforeDestroy()
	{
		ResetPromiseData();
		LevelSequencePlayer?.Clear();
	}

	private void OnCloseEvent(string sequenceName)
	{
		if (sequenceName == ShowAnimType)
		{
			Log.Instance.Info((ELogModule)215, (ELogAuthor)10, "开始动画结束", new ReadOnlySpan<(string, object)>(("动画名称", (object)sequenceName)));
			FinishShowPromise();
		}
		else if (sequenceName == HideAnimType)
		{
			Log.Instance.Info((ELogModule)215, (ELogAuthor)10, "关闭动画结束", new ReadOnlySpan<(string, object)>(("动画名称", (object)sequenceName)));
			FinishHidePromise();
			((UUIItem)GetTexture(0)).SetAlpha(1f);
			SetUiActive(visibility: false);
		}
	}

	private void ShowWithOutAnimDelegate()
	{
		Log.Instance.Info((ELogModule)215, (ELogAuthor)10, "开始显示黑屏", default(ReadOnlySpan<(string, object)>));
		SetUiActive(visibility: true);
		FinishShowPromise();
	}

	private void ShowDelegate()
	{
		Log.Instance.Info((ELogModule)215, (ELogAuthor)10, "开始显示黑屏", new ReadOnlySpan<(string, object)>(("动画名称", (object)ShowAnimType)));
		SetUiActive(visibility: true);
		LevelSequencePlayer?.PlayLevelSequenceByName(ShowAnimType);
	}

	private void HideWithOutAnimDelegate()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
		Log.Instance.Info((ELogModule)215, (ELogAuthor)10, "开始隐藏黑屏", default(ReadOnlySpan<(string, object)>));
		((UUIItem)GetTexture(0)).SetAlpha(1f);
		SetUiActive(visibility: false);
		FinishHidePromise();
	}

	private void HideDelegate()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: true, toLastFrame: true);
		Log.Instance.Info((ELogModule)215, (ELogAuthor)10, "开始隐藏黑屏", new ReadOnlySpan<(string, object)>(("动画名称", (object)HideAnimType)));
		LevelSequencePlayer?.PlayLevelSequenceByName(HideAnimType);
	}

	private void ApplyColor(string colorType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		FColor color = ((colorType == "White") ? ColorUtils.ColorWhile : ColorUtils.ColorBlack);
		((UUIItem)GetTexture(0)).SetColor(color);
	}

	public override void ShowTemp(string showAnimType, string colorType)
	{
		CreateShowPromise();
		string showAnimType2 = ShowAnimType;
		ShowAnimType = showAnimType;
		ApplyColor(colorType);
		bool flag = showAnimType != "None";
		if (!ViewData.SwitchState((!flag) ? BlackScreenViewData.EState.ShowWithOutAnim : BlackScreenViewData.EState.Show))
		{
			ShowAnimType = showAnimType2;
		}
	}

	public override void HideTemp(string hideAnimType)
	{
		CreateHidePromise();
		string hideAnimType2 = HideAnimType;
		HideAnimType = hideAnimType;
		bool flag = hideAnimType != "None";
		if (!ViewData.SwitchState(flag ? BlackScreenViewData.EState.Hide : BlackScreenViewData.EState.HideWithOutAnim))
		{
			HideAnimType = hideAnimType2;
		}
	}

	public override void CompleteShowImmediately()
	{
		if (!(ShowAnimType == "None"))
		{
			CustomPromise? showPromise = ShowPromise;
			if (showPromise != null && showPromise.IsPending && LevelSequencePlayer != null)
			{
				Log.Instance.Info((ELogModule)215, (ELogAuthor)5, "无动画打开请求,立即完成显示动画", new ReadOnlySpan<(string, object)>(("动画名称", (object)ShowAnimType)));
				LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
				((UUIItem)GetTexture(0)).SetAlpha(1f);
			}
		}
	}
}
