using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SevenHillsStageTaskView : UiViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int TextureImage = 1;

		public const int SpriteRomeNum = 2;

		public const int TextName = 3;

		public const int TextProgress = 4;

		public const int LayoutTask = 5;

		public const int ItemTask = 6;

		public const int BtnArrrowRight = 7;

		public const int BtnArrrowLeft = 8;

		public const int LayoutPageDot = 9;

		public const int ItemPageDot = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SevenHillsStageTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SevenHillsStageTaskView CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0160;
				}
				if (CS_0024_003C_003E8__locals20.OpenParam is object[] array && array.Length >= 2)
				{
					ActivityLongShanData activityLongShanData = array[0] as ActivityLongShanData;
					int valueOrDefault = (array[1] as int?).GetValueOrDefault();
					if (activityLongShanData != null && valueOrDefault != 0)
					{
						CS_0024_003C_003E8__locals20.ActivityBaseData = activityLongShanData;
						CS_0024_003C_003E8__locals20.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals20.GetItem(0));
						CS_0024_003C_003E8__locals20.CaptionItem.SetCloseCallBack(() =>
						{
							CS_0024_003C_003E8__locals20.CloseMe();
						});
						CS_0024_003C_003E8__locals20.CaptionItem.SetTitle(CS_0024_003C_003E8__locals20.ActivityBaseData.GetTitle());
						CS_0024_003C_003E8__locals20.RefreshTitleIcon();
						List<int> list = new List<int>(CS_0024_003C_003E8__locals20.ActivityBaseData.StageIds);
						CS_0024_003C_003E8__locals20.CurrentIndex = list.IndexOf(valueOrDefault);
						CS_0024_003C_003E8__locals20.NextSelectedIndex = CS_0024_003C_003E8__locals20.CurrentIndex;
						CS_0024_003C_003E8__locals20.PageDotLayout = new GenericLayout<PageDot<int>, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals20.GetHorizontalLayout(9), CS_0024_003C_003E8__locals20.InitPageDot);
						UniTask val2 = CS_0024_003C_003E8__locals20.PageDotLayout.RefreshByDataAsync(list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0160;
					}
				}
				goto end_IL_000e;
				IL_0160:
				val.GetResult();
				CS_0024_003C_003E8__locals20.TaskLayout = new GenericLayout<LongShanTaskItem, LongShanTaskInfo>((UUILayoutBase)(object)CS_0024_003C_003E8__locals20.GetVerticalLayout(5), CS_0024_003C_003E8__locals20.CreateTaskItem);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected ActivityLongShanData? ActivityBaseData;

	protected GenericLayout<LongShanTaskItem, LongShanTaskInfo>? TaskLayout;

	protected GenericLayout<PageDot<int>, int>? PageDotLayout;

	protected PopupCaptionItem? CaptionItem;

	protected int CurrentIndex;

	protected int NextSelectedIndex;

	protected virtual bool IsRefreshNow => true;

	public SevenHillsStageTaskView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickPre));
		num++;
		span2[num] = (7, new Action(OnClickNext));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void RefreshTitleIcon()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("SevenHillsIconPath");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			CaptionItem?.SetTitleIcon(stringConfig);
		}
	}

	protected override void OnBeforeShow()
	{
		ActivityController.Instance.CheckIsActivityClose(null, ActivityBaseData.Id);
		RefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshTasks);
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected void RefreshView()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		PageDotLayout.GetLayoutItemByIndex(CurrentIndex).UpdateShow(show: false);
		CurrentIndex = NextSelectedIndex;
		PageDotLayout.GetLayoutItemByIndex(CurrentIndex).UpdateShow(show: true);
		int num = ActivityBaseData.StageIds[CurrentIndex];
		LongShanStage value = ConfigLongShanStageById.GetConfig(num, true).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value.TitleDetail);
		SetSpriteByPath(value.RomeNumSprite, GetSprite(2), setSize: false);
		SetTextureByPath(value.Picture, GetTexture(1));
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(CurrentIndex > 0);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(CurrentIndex < ActivityBaseData.StageIds.Length - 1);
		RefreshTasks();
		ActivityBaseData.SaveNewStageFlag(num);
	}

	private void RefreshTasks()
	{
		ActivityLongShanData? activityBaseData = ActivityBaseData;
		int id = activityBaseData.StageIds[CurrentIndex];
		int progress = activityBaseData.GetProgress(id);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "LongShanStage_ProgressPercentage", new _003C_003Ez__ReadOnlySingleElementList<object>(progress));
		List<LongShanTaskInfo> list = new List<LongShanTaskInfo>((IEnumerable<LongShanTaskInfo>)activityBaseData.GetStageInfoByIdIncludeLock(id).Tasks);
		list.Sort(ActivityBaseData.TaskSort);
		TaskLayout.RefreshByData(list, null, playGridAnim: true);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshTasks));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void OnRefreshTasks(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			RefreshTasks();
		}
	}

	private void OnClickPre()
	{
		NextSelectedIndex = CurrentIndex - 1;
		PlaySequence("SwitchLeft");
		if (IsRefreshNow)
		{
			RefreshView();
		}
	}

	private void OnClickNext()
	{
		int stageId = ActivityBaseData.StageIds[CurrentIndex + 1];
		if (ActivityBaseData.IsStageUnlock(stageId))
		{
			NextSelectedIndex = CurrentIndex + 1;
			PlaySequence("SwitchRight");
			if (IsRefreshNow)
			{
				RefreshView();
			}
		}
		else
		{
			ActivityLongShanController.Instance.ShowUnlockTip(stageId);
		}
	}

	private LongShanTaskItem CreateTaskItem()
	{
		return new LongShanTaskItem();
	}

	private PageDot<int> InitPageDot()
	{
		return new PageDot<int>();
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Enter" && !IsRefreshNow)
		{
			RefreshView();
		}
	}
}
