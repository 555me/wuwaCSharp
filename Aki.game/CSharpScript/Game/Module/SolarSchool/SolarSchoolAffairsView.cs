using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAffairsView(UiViewInfo viewInfo) : SolarSchoolHideHudViewBase(viewInfo)
{
	private class EComponents
	{
		public const int TxtType = 0;

		public const int TexHead = 1;

		public const int TxtDetails = 2;

		public const int SvOption = 3;

		public const int OptionItem = 4;
	}

	private GenericScrollViewNew<SolarSchoolAffairsOptionItem, int>? OptionScroll;

	private ISolarSchoolAffairsViewHandler? Handler;

	private bool ChoiceInteractable = true;

	private TimerHandle? ChoiceTimer;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<SolarSchoolAffairsOptionItem> gridProxyCreateFunction = CreateOptionItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		OptionScroll = new GenericScrollViewNew<SolarSchoolAffairsOptionItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		Handler = OpenParam as ISolarSchoolAffairsViewHandler;
		if (Handler == null)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Affairs] 界面缺少玩法回调口，流程无法推进", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Handler.OnViewReady(this);
		}
	}

	public void ShowAffairs(SolarSchoolAffairs affairs, IReadOnlyList<int> optionIds)
	{
		ChoiceInteractable = true;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), affairs.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), affairs.Content);
		TrySetTextureByPath(affairs.RoleIcon, GetTexture(1));
		OptionScroll.RefreshByData(optionIds, null, playGridAnim: true);
	}

	private SolarSchoolAffairsOptionItem CreateOptionItem()
	{
		return new SolarSchoolAffairsOptionItem
		{
			OnClickChoiceBack = OnChoiceItemClicked,
			CanSelectFunc = () => ChoiceInteractable
		};
	}

	private void OnChoiceItemClicked(int gridIndex, int optionId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		ChoiceInteractable = false;
		OptionScroll?.SelectGridProxy(gridIndex);
		int paramInt = SolarSchoolConfig.Instance.GetParamInt(SolarSchoolGamePlayModel.Instance.GetActivityId(), "AffairsChoiceHoldDuration");
		Handler?.OnChoiceSelected(optionId);
		ClearChoiceTimer();
		ChoiceTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			ChoiceTimer = null;
			Handler?.OnFinished();
		}), (float)paramInt, (Stat)null, (string)null, true, 1f);
	}

	private void ClearChoiceTimer()
	{
		if (ChoiceTimer != null)
		{
			ChoiceTimer.Remove();
			ChoiceTimer = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearChoiceTimer();
		Handler?.OnViewClosed();
		Handler = null;
	}
}
