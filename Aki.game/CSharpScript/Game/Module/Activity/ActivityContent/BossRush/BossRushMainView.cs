using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BossRushMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class EComponent
	{
		public const int CaptionItem = 0;

		public const int ContentItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTab_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossRushMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossRushMainView bossRushMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(bossRushMainView.TabItemProxyCreate, bossRushMainView.ToggleCallBack, bossRushMainView.GetCommonData);
					bossRushMainView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(bossRushMainView.GetItem(0), data, bossRushMainView.BackClick);
					bossRushMainView.TabComponent.SetScrollViewVisible(state: false);
					bossRushMainView.TabComponent.NeedCaptionSwitchWithToggle = false;
					bossRushMainView.TabComponent.SetHelpButtonShowState(state: false);
					bossRushMainView.TabComponent.SetTitle(ConfigMultiTextLang.GetLocalTextNew("Activity_100805001_Title", (string)null));
					UniTask val = bossRushMainView.TabComponent.RefreshTabItemByLengthAsync(bossRushMainView.TabDataList.Count);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTab_003Ed__13>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossRushMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossRushMainView bossRushMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					BossRushModel.Instance.CurrentSelectActivityId = (int)bossRushMainView.OpenParam;
					bossRushMainView.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.BossRushMainView);
					UniTask val = bossRushMainView.InitTab();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				bossRushMainView.TabViewComponent = new TabViewComponent<UiDynamicTab>(bossRushMainView.GetItem(1));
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

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	protected TabViewComponent<UiDynamicTab> TabViewComponent;

	protected TabComponentWithCaptionItem<CommonTabItem> TabComponent;

	private int CurrentSelectIndex;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
		BossRushModel.Instance.OnlyOpenRewardView = false;
		BossRushModel.Instance.PlayBackAnimation = false;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiTabViewName>(EEventName.RequestChangeBossRushView, OnRequestChangeBossRushView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiTabViewName>(EEventName.RequestChangeBossRushView, OnRequestChangeBossRushView);
	}

	private void OnRequestChangeBossRushView(EUiTabViewName viewName)
	{
		TabComponent?.SelectToggleByIndex(GetViewIndex(viewName));
		EventSystem.Instance.Emit(EEventName.BossRushSubViewChanged, viewName);
	}

	protected override void OnStart()
	{
		TabComponent?.SelectToggleByIndex(GetViewIndex(BossRushModel.Instance.OnlyOpenRewardView ? EUiTabViewName.BossRushRewardView : EUiTabViewName.BossRushSelectView), bIgnored: true);
	}

	[AsyncStateMachine(typeof(_003CInitTab_003Ed__13))]
	private UniTask InitTab()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTab_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTab_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CurrentSelectIndex = index;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName viewName = (EUiTabViewName)data.ChildViewName;
		CommonTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		TabViewComponent.ToggleCallBack(data, viewName, tabItemByIndex);
	}

	private CommonTabData GetCommonData(int index)
	{
		return new CommonTabData("", null);
	}

	private int GetViewIndex(EUiTabViewName tabName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			if (val.ChildViewName == tabName)
			{
				return i;
			}
		}
		return 0;
	}

	private void BackClick()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectIndex != 0)
		{
			if (CurrentSelectIndex == GetViewIndex(EUiTabViewName.BossRushRewardView))
			{
				BossRushModel.Instance.PlayBackAnimation = true;
				if (BossRushModel.Instance.OnlyOpenRewardView)
				{
					BossRushModel.Instance.OnlyOpenRewardView = false;
					CloseMe();
				}
				else
				{
					OnRequestChangeBossRushView(EUiTabViewName.BossRushSelectView);
				}
			}
			else
			{
				UiDynamicTab val = TabDataList[CurrentSelectIndex - 1];
				EUiTabViewName viewName = (EUiTabViewName)val.ChildViewName;
				BossRushModel.Instance.PlayBackAnimation = true;
				OnRequestChangeBossRushView(viewName);
			}
		}
		else if (GameModeController.Instance.IsInInstance())
		{
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		}
		else
		{
			CloseMe();
		}
	}
}
