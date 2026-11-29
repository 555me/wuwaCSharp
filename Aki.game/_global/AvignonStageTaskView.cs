using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AvignonStageTaskView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int TxtFinishPercent = 1;

		public const int LayoutTaskContent = 2;

		public const int ItemTask = 3;

		public const int LayoutPageDotContent = 4;

		public const int ItemPageDot = 5;

		public const int BtnArrrowRight = 6;

		public const int BtnArrrowLeft = 7;

		public const int TextureIcon = 8;

		public const int SpriteRoma = 9;

		public const int TxtStageName = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AvignonStageTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AvignonStageTaskView avignonStageTaskView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01aa;
					}
					avignonStageTaskView.PageDotLayout = new GenericLayout<PageDot<int>, int>((UUILayoutBase)(object)avignonStageTaskView.GetHorizontalLayout(4), avignonStageTaskView.InitPageDot);
					avignonStageTaskView.TaskLayout = new GenericLayout<AvignonTaskItem, AvignonTaskData>((UUILayoutBase)(object)avignonStageTaskView.GetVerticalLayout(2), avignonStageTaskView.CreateTaskItem);
					avignonStageTaskView.StageId = (int)avignonStageTaskView.OpenParam;
					avignonStageTaskView.StageIdList = new List<int>(AvignonModel.Instance.GetAvignonAllStagesId());
					avignonStageTaskView.CurrentSelectedIndex = (avignonStageTaskView.StageIdList.Contains(avignonStageTaskView.StageId) ? avignonStageTaskView.StageIdList.IndexOf(avignonStageTaskView.StageId) : 0);
					val2 = avignonStageTaskView.PageDotLayout.RefreshByDataAsync(avignonStageTaskView.StageIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				AvignonStageInfo avignonStageInfo = AvignonModel.Instance.GetAvignonStageInfo(avignonStageTaskView.StageId);
				val2 = avignonStageTaskView.TaskLayout.RefreshByDataAsync(avignonStageInfo.GetTaskList());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_01aa;
				IL_01aa:
				val.GetResult();
				avignonStageTaskView.CaptionItem = new PopupCaptionItem(avignonStageTaskView.GetItem(0));
				string avignonActivityName = AvignonModel.Instance.GetAvignonActivityName();
				avignonStageTaskView.CaptionItem.SetTitle(avignonActivityName);
				avignonStageTaskView.CaptionItem.SetHelpBtnActive(state: false);
				avignonStageTaskView.CaptionItem.SetCloseCallBack(avignonStageTaskView.OnCloseBtnClick);
				avignonStageTaskView.NextSelectedIndex = avignonStageTaskView.CurrentSelectedIndex;
				avignonStageTaskView.RefreshView();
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

	private int StageId;

	private Nullable AvignonStageConf;

	private int CurrentSelectedIndex;

	private List<int> StageIdList = new List<int>();

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<PageDot<int>, int>? PageDotLayout;

	private GenericLayout<AvignonTaskItem, AvignonTaskData>? TaskLayout;

	private int NextSelectedIndex;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickPre));
		num++;
		span2[num] = (6, new Action(OnClickNext));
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

	private PageDot<int> InitPageDot()
	{
		return new PageDot<int>();
	}

	private AvignonTaskItem CreateTaskItem()
	{
		return new AvignonTaskItem();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshTaskLayout);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshTaskLayout));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void RefreshView()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		PageDotLayout.GetLayoutItemByIndex(CurrentSelectedIndex).UpdateShow(show: false);
		CurrentSelectedIndex = NextSelectedIndex;
		PageDotLayout.GetLayoutItemByIndex(CurrentSelectedIndex).UpdateShow(show: true);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(CurrentSelectedIndex > 0);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(CurrentSelectedIndex < StageIdList.Count - 1);
		StageId = StageIdList[CurrentSelectedIndex];
		AvignonStageConf = AvignonConfig.Instance.GetStageConfigById(StageId);
		AvignonStageInfo avignonStageInfo = AvignonModel.Instance.GetAvignonStageInfo(StageId);
		RefreshTaskList(avignonStageInfo.GetTaskList(), playGridAnim: true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(10);
		AvignonStage value = AvignonStageConf.Value;
		instance.SetLocalTextNew(text, value.Title);
		value = AvignonStageConf.Value;
		string path = value.Icon;
		if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female)
		{
			value = AvignonStageConf.Value;
			path = value.FemaleIcon;
		}
		SetTextureByPath(path, GetTexture(8));
		value = AvignonStageConf.Value;
		SetSpriteByPath(value.RomaIcon, GetSprite(9), setSize: false);
		AvignonModel.Instance.SaveNewStageFlag(StageId);
	}

	private void OnRefreshTaskLayout(int activityId)
	{
		if (AvignonModel.Instance.GetAvignonActivityId() == activityId)
		{
			AvignonStageInfo avignonStageInfo = AvignonModel.Instance.GetAvignonStageInfo(StageIdList[CurrentSelectedIndex]);
			RefreshTaskList(avignonStageInfo.GetTaskList());
		}
	}

	private void RefreshTaskList(List<AvignonTaskData> data, bool playGridAnim = false)
	{
		RefreshStageTaskProgress();
		TaskLayout.RefreshByData(data, null, playGridAnim);
	}

	private void RefreshStageTaskProgress()
	{
		AvignonStageInfo avignonStageInfo = AvignonModel.Instance.GetAvignonStageInfo(StageId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BlackCoastTheme_TaskCompleteProgress", new _003C_003Ez__ReadOnlySingleElementList<object>(avignonStageInfo.GetTaskProgress()));
	}

	private void OnClickPre()
	{
		NextSelectedIndex = CurrentSelectedIndex - 1;
		PlaySequence("SwitchLeft");
	}

	private void OnClickNext()
	{
		int num = CurrentSelectedIndex + 1;
		int stageId = StageIdList[num];
		AvignonStageInfo avignonStageInfo = AvignonModel.Instance.GetAvignonStageInfo(stageId);
		if (avignonStageInfo.IsUnlock)
		{
			NextSelectedIndex = num;
			PlaySequence("SwitchRight");
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(avignonStageInfo.GetLockConditionText());
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "PageChange")
		{
			RefreshView();
		}
	}
}
