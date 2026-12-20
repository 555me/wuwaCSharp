using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoOverviewView(UiViewInfo info) : SolarSchoolHideHudViewBase(info)
{
	private class EComponent
	{
		public const int Caption = 0;

		public const int PlayerTab = 1;

		public const int FriendTab = 2;

		public const int TabContent = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolInfoOverviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolInfoOverviewView solarSchoolInfoOverviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolInfoOverviewView.LoadTabConfig();
					solarSchoolInfoOverviewView.TabViewComponent = new TabViewComponent<UiDynamicTab>(solarSchoolInfoOverviewView.GetItem(3));
					solarSchoolInfoOverviewView.Caption = new SolarSchoolCaptionItem();
					solarSchoolInfoOverviewView.Caption.SetNavCallbacks(null, solarSchoolInfoOverviewView.CloseSelf);
					solarSchoolInfoOverviewView.PlayerTabItem = solarSchoolInfoOverviewView.CreateTabItem(0);
					solarSchoolInfoOverviewView.FriendTabItem = solarSchoolInfoOverviewView.CreateTabItem(1);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						solarSchoolInfoOverviewView.Caption.CreateThenShowByActorAsync(((UActorComponent)solarSchoolInfoOverviewView.GetItem(0)).GetOwner()),
						solarSchoolInfoOverviewView.PlayerTabItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolInfoOverviewView.GetItem(1)).GetOwner()),
						solarSchoolInfoOverviewView.FriendTabItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolInfoOverviewView.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				solarSchoolInfoOverviewView.Caption.SetCloseVisible(visible: true);
				solarSchoolInfoOverviewView.Caption.SetTipCostVisible(visible: true);
				solarSchoolInfoOverviewView.PlayerTabItem.SetRedDotVisible(visible: false);
				UUIItem? item = solarSchoolInfoOverviewView.GetItem(3);
				if (item != null)
				{
					item.SetUIActive(false);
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

	private readonly List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private SolarSchoolCaptionItem? Caption;

	private SolarSchoolInfoOverviewTabItem? PlayerTabItem;

	private SolarSchoolInfoOverviewTabItem? FriendTabItem;

	private Nullable PlayerTabData;

	private Nullable FriendTabData;

	private int CurrentTabIndex = -1;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		FriendTabItem?.SetRedDotVisible(SolarSchoolGamePlayModel.Instance.HasAnyFavorLevelUpPending());
	}

	protected override void OnStart()
	{
		EUiTabViewName? eUiTabViewName = (OpenParam as SolarSchoolInfoOverviewViewParam)?.TargetTabViewName;
		if (eUiTabViewName.HasValue && eUiTabViewName.Value == EUiTabViewName.SolarSchoolInfoFriendTabView)
		{
			FriendTabItem?.SetToggleState((EToggleState)1, bFire: true);
		}
		else
		{
			PlayerTabItem?.SetToggleState((EToggleState)1, bFire: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
	}

	private SolarSchoolInfoOverviewTabItem CreateTabItem(int index)
	{
		SolarSchoolInfoOverviewTabItem solarSchoolInfoOverviewTabItem = new SolarSchoolInfoOverviewTabItem();
		solarSchoolInfoOverviewTabItem.GridIndex = index;
		solarSchoolInfoOverviewTabItem.SetSelectedCallBack(OnSelectTab);
		solarSchoolInfoOverviewTabItem.SetCanExecuteChange((int tabIndex, bool _) => tabIndex != CurrentTabIndex);
		return solarSchoolInfoOverviewTabItem;
	}

	private void LoadTabConfig()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		TabDataList.Clear();
		TabDataList.AddRange(DynamicTabConfig.Instance.GetViewTabList(EUiViewName.SolarSchoolInfoOverviewView));
		foreach (UiDynamicTab tabData in TabDataList)
		{
			UiDynamicTab current = tabData;
			EUiTabViewName eUiTabViewName = (EUiTabViewName)current.ChildViewName;
			if (eUiTabViewName == EUiTabViewName.SolarSchoolInfoPlayerTabView)
			{
				PlayerTabData = current;
			}
			else if (eUiTabViewName == EUiTabViewName.SolarSchoolInfoFriendTabView)
			{
				FriendTabData = current;
			}
		}
	}

	private void OnSelectTab(int tabIndex)
	{
		if (tabIndex != CurrentTabIndex)
		{
			CurrentTabIndex = tabIndex;
			if (tabIndex == 0)
			{
				FriendTabItem?.SetToggleState((EToggleState)0);
				ShowTabView(PlayerTabData, EUiTabViewName.SolarSchoolInfoPlayerTabView, PlayerTabItem);
			}
			else
			{
				PlayerTabItem?.SetToggleState((EToggleState)0);
				ShowTabView(FriendTabData, EUiTabViewName.SolarSchoolInfoFriendTabView, FriendTabItem);
			}
		}
	}

	private void ShowTabView(Nullable tabData, EUiTabViewName tabViewName, SolarSchoolInfoOverviewTabItem? tabItem)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (!tabData.HasValue)
		{
			TabViewComponent?.HideCurrentTabView();
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 角色总览缺少动态页签配置", new ReadOnlySpan<(string, object)>(("tabViewName", (object)tabViewName)));
		}
		else
		{
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			TabViewComponent?.ToggleCallBack(tabData.Value, tabViewName, tabItem, OpenParam);
		}
	}
}
