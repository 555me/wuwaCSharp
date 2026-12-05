using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightMainView : UiViewBase
{
	private class EComponent
	{
		public const int ItemCaption = 0;

		public const int LevelScroll = 1;

		public const int ItemLevelList = 2;

		public const int ItemHandBookBtn = 3;

		public const int ItemTalentTreeBtn = 4;

		public const int ItemRewardBtn = 5;

		public const int ItemRankBtn = 6;

		public const int BtnArchive = 7;

		public const int ItemArchive = 8;

		public const int ItemArchived = 9;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public MotorFightMainView _003C_003E4__this;

		public int index;

		internal void _003COnBeforeStartAsync_003Eb__1()
		{
			MotorFightLevelListPanel motorFightLevelListPanel = _003C_003E4__this.ScrollView?.GetScrollItemByIndex(index);
			if (motorFightLevelListPanel != null)
			{
				UUIItem levelNavigationItem = motorFightLevelListPanel.GetLevelNavigationItem();
				if (levelNavigationItem != null)
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(levelNavigationItem, checkDirty: true);
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightMainView _003C_003E4__this;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private List<List<MotorFightLevelData>> _003CtreeList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightMainView motorFightMainView = _003C_003E4__this;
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
						goto IL_0170;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass10_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					MotorFightController.Instance.IsNeedShowMotorFightMainView = false;
					val2 = MotorFightController.Instance.RequestLastSavedLevelData();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				motorFightMainView.MotorFightActivityData = (MotorFightActivityData)motorFightMainView.OpenParam;
				motorFightMainView.CaptionItem = new PopupCaptionItem(motorFightMainView.GetItem(0));
				motorFightMainView.CaptionItem.SetCloseCallBack(motorFightMainView.OnCloseBtnClick);
				motorFightMainView.ScrollView = new GenericScrollViewNew<MotorFightLevelListPanel, List<MotorFightLevelData>>(motorFightMainView.GetScrollViewWithScrollbar(1), motorFightMainView.CreateLevelListPanel, null, isRefreshAsync: true);
				_003CtreeList_003E5__2 = motorFightMainView.MotorFightActivityData.GetLevelTreeList();
				val2 = motorFightMainView.ScrollView.RefreshByDataAsync(_003CtreeList_003E5__2, playGridAnim: true);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0170;
				IL_0170:
				val.GetResult();
				_003C_003E8__1.index = _003CtreeList_003E5__2.FindIndex((List<MotorFightLevelData> list) =>
				{
					foreach (MotorFightLevelData item in list)
					{
						if (!item.IsFinished)
						{
							return true;
						}
					}
					return false;
				});
				_003C_003E8__1.index = ((_003C_003E8__1.index == -1) ? (_003CtreeList_003E5__2.Count - 1) : _003C_003E8__1.index);
				motorFightMainView.ScrollView.LateScrollTo(motorFightMainView.ScrollView.GetItemByIndex(_003C_003E8__1.index), () =>
				{
					MotorFightLevelListPanel motorFightLevelListPanel = _003C_003E8__1._003C_003E4__this.ScrollView?.GetScrollItemByIndex(_003C_003E8__1.index);
					if (motorFightLevelListPanel != null)
					{
						UUIItem levelNavigationItem = motorFightLevelListPanel.GetLevelNavigationItem();
						if (levelNavigationItem != null)
						{
							UiNavigationNewController.Instance.SetNavigationFocusForView(levelNavigationItem, checkDirty: true);
						}
					}
				});
				motorFightMainView.HandBookBtn = new ButtonItem(motorFightMainView.GetItem(3));
				motorFightMainView.HandBookBtn.SetFunction(motorFightMainView.OnHandBookBtnClick);
				motorFightMainView.TalentTreeBtn = new ButtonItem(motorFightMainView.GetItem(4));
				motorFightMainView.TalentTreeBtn.SetFunction(motorFightMainView.OnTalentBtnClick);
				motorFightMainView.RankBtn = new ButtonItem(motorFightMainView.GetItem(6));
				motorFightMainView.RankBtn.SetFunction(motorFightMainView.OnRankBtnClick);
				motorFightMainView.RewardBtn = new ButtonItem(motorFightMainView.GetItem(5));
				motorFightMainView.RewardBtn.SetFunction(motorFightMainView.OnRewardBtnClick);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CtreeList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CtreeList_003E5__2 = null;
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

	private MotorFightActivityData? MotorFightActivityData;

	public GenericScrollViewNew<MotorFightLevelListPanel, List<MotorFightLevelData>>? ScrollView;

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? HandBookBtn;

	private ButtonItem? TalentTreeBtn;

	private ButtonItem? RankBtn;

	private ButtonItem? RewardBtn;

	public MotorFightMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		List<List<MotorFightLevelData>> levelTreeList = MotorFightActivityData.GetLevelTreeList();
		ScrollView?.RefreshByData(levelTreeList);
		HandBookBtn?.SetRedDotVisible(MotorFightActivityData.IsHandBookHasRedDot());
		TalentTreeBtn?.SetRedDotVisible(MotorFightActivityData.IsTalentTreeHasRedDot());
		RewardBtn?.SetRedDotVisible(MotorFightActivityData.IsTaskHasRedDot());
		RewardBtn?.SetLocalTextNew("PrefabTextItem_391372407_Text", MotorFightActivityData.GetFinishedTaskNum(), MotorFightActivityData.GetTotalTaskNum());
		RankBtn?.SetUiActive(MotorFightActivityData.IsEndlessLevelUnlock());
		RankBtn?.SetRedDotVisible(bVisible: false);
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(MotorFightActivityData.HasLastSavedLevelData());
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!MotorFightActivityData.HasLastSavedLevelData());
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(MotorFightActivityData.HasLastSavedLevelData());
		}
	}

	private MotorFightLevelListPanel CreateLevelListPanel()
	{
		return new MotorFightLevelListPanel();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnHandBookBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightHandBookView, MotorFightActivityData);
	}

	private void OnTalentBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightTalentTreeView, MotorFightActivityData);
	}

	private void OnRankBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightRankView, MotorFightActivityData);
	}

	private void OnRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.MotorFightRewardView, MotorFightActivityData);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "sword_first")
		{
			UUIItem val = (ScrollView?.GetGenericLayout()?.GetLayoutItemByIndex(0))?.GuideGetLevelItem(0);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
