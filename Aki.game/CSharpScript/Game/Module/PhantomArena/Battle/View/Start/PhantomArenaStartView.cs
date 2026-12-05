using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Start;

public class PhantomArenaStartView : UiViewBase, IUiViewResource
{
	private class EComponentDefine
	{
		public const int TimeText = 0;

		public const int TitleText = 1;
	}

	private const int SHOW_TIME = 2000;

	private TimerHandle Handle;

	private IPhantomArenaStartViewData Data;

	public PhantomArenaStartView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		Data = OpenParam as IPhantomArenaStartViewData;
		int round = PhantomArenaBattleModel.Instance.Round;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.ContentTextId);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PhantomBattle_1030", new _003C_003Ez__ReadOnlySingleElementList<object>(round));
		Log.Instance.Info((ELogModule)269, (ELogAuthor)10, "回合开始", new ReadOnlySpan<(string, object)>(("回合数", (object)round)));
		Handle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			RemoveHandle();
			CloseMe();
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveHandle();
		Data?.Callback?.Invoke();
	}

	private void RemoveHandle()
	{
		if (Handle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Handle);
			Handle = null;
		}
	}

	public string GetExtraResourceId(object? param)
	{
		IPhantomArenaStartViewData obj = param as IPhantomArenaStartViewData;
		if (obj != null && obj.IsOwn)
		{
			return "UiItem_BattleStart1";
		}
		return "UiItem_BattleStart";
	}
}
