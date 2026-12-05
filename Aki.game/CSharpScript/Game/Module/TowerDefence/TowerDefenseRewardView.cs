using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRewardView : UiTickViewBase
{
	private class EComponent
	{
		public const int CaptionItem = 0;

		public const int MenuScroll = 1;

		public const int MenuItem = 2;

		public const int LeftTimeItem = 3;

		public const int LeftTimeTxt = 4;

		public const int RewardScroll = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRewardView towerDefenseRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefenseRewardView.Data = towerDefenseRewardView.OpenParam as IActivityRewardViewData;
					towerDefenseRewardView.Caption = new PopupCaptionItem();
					UniTask val = towerDefenseRewardView.Caption.CreateThenShowByActorAsync(((UActorComponent)towerDefenseRewardView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				towerDefenseRewardView.Caption.SetCloseCallBack(towerDefenseRewardView.OnClickBackBtn);
				towerDefenseRewardView.Caption.SetHelpBtnActive(state: false);
				if (towerDefenseRewardView.Data != null && !string.IsNullOrEmpty(towerDefenseRewardView.Data.TitleTextId))
				{
					towerDefenseRewardView.Caption.SetTitleLocalText(towerDefenseRewardView.Data.TitleTextId);
				}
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

	private IActivityRewardViewData? Data;

	private PopupCaptionItem? Caption;

	private GenericScrollViewNew<TowerDefenseRewardMenuItem, TowerDefenseRewardMenuItemData>? MenuLayout;

	private LoopScrollView<TowerDefenseRewardItem, IActivityRewardData>? RewardLayout;

	private int SelectedTabIndex;

	private float LeftTimeAccumulator;

	private bool LeftTimeActive;

	public TowerDefenseRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUILoopScrollViewComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		MenuLayout = new GenericScrollViewNew<TowerDefenseRewardMenuItem, TowerDefenseRewardMenuItemData>(GetScrollViewWithScrollbar(1), InitMenuItem);
		RewardLayout = new LoopScrollView<TowerDefenseRewardItem, IActivityRewardData>(GetLoopScrollViewComponent(5), TWeakObjectPtr<AUIBaseActor>.op_Implicit(GetLoopScrollViewComponent(5).TemplateGrid), InitRewardItem, isAsync: true);
		EventSystem.Instance.Add<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, OnRefreshByData);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, OnRefreshByData);
	}

	protected override void OnBeforeShow()
	{
		if (Data != null)
		{
			Refresh();
			LeftTimeActive = RefreshLeftTime();
			LeftTimeAccumulator = 0f;
		}
	}

	protected override void OnTick(float delta)
	{
		if (LeftTimeActive)
		{
			LeftTimeAccumulator += delta;
			if (!(LeftTimeAccumulator < 1f))
			{
				LeftTimeAccumulator = 0f;
				LeftTimeActive = RefreshLeftTime();
			}
		}
	}

	private TowerDefenseRewardMenuItem InitMenuItem()
	{
		return new TowerDefenseRewardMenuItem
		{
			OnClick = SelectTab
		};
	}

	private TowerDefenseRewardItem InitRewardItem()
	{
		return new TowerDefenseRewardItem();
	}

	private void OnRefreshByData(IActivityRewardViewData data)
	{
		if (Data == null || !(data.Source != Data.Source))
		{
			Data = data;
			RefreshMenuRedDots();
			RefreshRewardListByTabIndex(SelectedTabIndex);
		}
	}

	private void Refresh()
	{
		List<IActivityRewardDataPage> dataPageList = Data.DataPageList;
		if (SelectedTabIndex >= dataPageList.Count)
		{
			SelectedTabIndex = 0;
		}
		List<TowerDefenseRewardMenuItemData> list = new List<TowerDefenseRewardMenuItemData>();
		for (int i = 0; i < dataPageList.Count; i++)
		{
			list.Add(new TowerDefenseRewardMenuItemData
			{
				Page = dataPageList[i],
				Index = i,
				IsSelected = (i == SelectedTabIndex),
				HasRedDot = CheckPageHasRedDot(dataPageList[i])
			});
		}
		MenuLayout?.RefreshByData(list);
		RefreshRewardListByTabIndex(SelectedTabIndex);
	}

	private void RefreshMenuRedDots()
	{
		List<IActivityRewardDataPage> dataPageList = Data.DataPageList;
		for (int i = 0; i < dataPageList.Count; i++)
		{
			(MenuLayout?.GetScrollItemByIndex(i))?.SetRedDot(CheckPageHasRedDot(dataPageList[i]));
		}
	}

	private void SelectTab(int index)
	{
		if (index != SelectedTabIndex)
		{
			int selectedTabIndex = SelectedTabIndex;
			SelectedTabIndex = index;
			MenuLayout?.GetScrollItemByIndex(selectedTabIndex)?.SetSelected(isSelected: false);
			MenuLayout?.GetScrollItemByIndex(index)?.SetSelected(isSelected: true);
			RefreshRewardListByTabIndex(index);
		}
	}

	private void RefreshRewardListByTabIndex(int index)
	{
		if (index < 0 || index >= Data.DataPageList.Count)
		{
			RewardLayout?.RefreshByData(new List<IActivityRewardData>());
			return;
		}
		IActivityRewardDataPage activityRewardDataPage = Data.DataPageList[index];
		RewardLayout?.RefreshByData(activityRewardDataPage.DataList, keepContentPosition: false, null, playGridAnim: true);
	}

	private bool CheckPageHasRedDot(IActivityRewardDataPage page)
	{
		foreach (IActivityRewardData data in page.DataList)
		{
			if (data.RewardState == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		return false;
	}

	private bool RefreshLeftTime()
	{
		UUIItem item = GetItem(3);
		UUIText text = GetText(4);
		if (item == null || text == null)
		{
			return false;
		}
		ParsedTowerDefenseMsg orCreateParsedTowerDefenseMsg = TowerDefenseModel.Instance.GetOrCreateParsedTowerDefenseMsg();
		if (orCreateParsedTowerDefenseMsg == null)
		{
			item.SetUIActive(false);
			return false;
		}
		var (flag, text2, num) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(orCreateParsedTowerDefenseMsg);
		if (!flag || num <= 0)
		{
			item.SetUIActive(false);
			return false;
		}
		item.SetUIActive(true);
		text.SetText(text2, true);
		return true;
	}
}
