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

public class SurvivorsTabMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePages_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTabMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTabMainView survivorsTabMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					survivorsTabMainView.RolePage = new SurvivorsRoleDetailTabView();
					survivorsTabMainView.PageList.Add(survivorsTabMainView.RolePage);
					list.Add(survivorsTabMainView.RolePage.CreateByResourceIdAsync("UiItem_SurvivorsRoleDetail", survivorsTabMainView.GetItem(1)));
					survivorsTabMainView.WeaponPage = new SurvivorsWeaponDetailTabView();
					survivorsTabMainView.PageList.Add(survivorsTabMainView.WeaponPage);
					list.Add(survivorsTabMainView.WeaponPage.CreateByResourceIdAsync("UiItem_SurvivorsWeaponDetail", survivorsTabMainView.GetItem(1)));
					survivorsTabMainView.ItemPage = new SurvivorsItemDetailTabView();
					survivorsTabMainView.PageList.Add(survivorsTabMainView.ItemPage);
					list.Add(survivorsTabMainView.ItemPage.CreateByResourceIdAsync("UiItem_SurvivorsItemDetail", survivorsTabMainView.GetItem(1)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePages_003Ed__20>(ref val2, ref this);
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
				survivorsTabMainView.LevelSequencePlayerList = new List<LevelSequencePlayer>();
				survivorsTabMainView.LevelSequencePlayerList.Add(new LevelSequencePlayer(survivorsTabMainView.RolePage.GetRootItem()));
				survivorsTabMainView.LevelSequencePlayerList.Add(new LevelSequencePlayer(survivorsTabMainView.WeaponPage.GetRootItem()));
				survivorsTabMainView.LevelSequencePlayerList.Add(new LevelSequencePlayer(survivorsTabMainView.ItemPage.GetRootItem()));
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
	private struct _003CCreateTabs_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTabMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTabMainView CS_0024_003C_003E8__locals21 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals21.RoleTab = new SurvivorsTabMainTabItem();
					CS_0024_003C_003E8__locals21.RoleTab.SetSelectedCallBack(CS_0024_003C_003E8__locals21.OnClickRoleTab);
					CS_0024_003C_003E8__locals21.RoleTab.SetCanExecuteChange((int index, bool force) => force || CS_0024_003C_003E8__locals21.CurrentSelectTab != ETabType.Role);
					list.Add(CS_0024_003C_003E8__locals21.RoleTab.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(4)).GetOwner()));
					CS_0024_003C_003E8__locals21.ItemTab = new SurvivorsTabMainTabItem();
					CS_0024_003C_003E8__locals21.ItemTab.SetSelectedCallBack(CS_0024_003C_003E8__locals21.OnClickItemTab);
					CS_0024_003C_003E8__locals21.ItemTab.SetCanExecuteChange((int index, bool force) => force || CS_0024_003C_003E8__locals21.CurrentSelectTab != ETabType.Item);
					list.Add(CS_0024_003C_003E8__locals21.ItemTab.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(5)).GetOwner()));
					CS_0024_003C_003E8__locals21.WeaponTabComponent = new TabComponent<SurvivorsTabMainTabItem>(CS_0024_003C_003E8__locals21.GetItem(2), CS_0024_003C_003E8__locals21.CreateWeaponCommonTab, CS_0024_003C_003E8__locals21.OnClickWeaponTab, null);
					CS_0024_003C_003E8__locals21.CachedWeaponGridDataList = SurvivorsRogueModel.Instance.GainData.GetWeaponGridDataList();
					list.Add(CS_0024_003C_003E8__locals21.WeaponTabComponent.RefreshTabItemByLengthAsync(CS_0024_003C_003E8__locals21.CachedWeaponGridDataList.Count));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTabs_003Ed__21>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTabMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTabMainView survivorsTabMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>
					{
						survivorsTabMainView.CreateTabs(),
						survivorsTabMainView.CreatePages()
					};
					survivorsTabMainView.CaptionComp = new PopupCaptionItem(survivorsTabMainView.GetItem(0));
					list.Add(survivorsTabMainView.CaptionComp.CreateThenShowByActorAsync(((UActorComponent)survivorsTabMainView.GetItem(0)).GetOwner()));
					list.Add(SurvivorsRogueController.Instance.RequestWeaponInfoUpdate());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	private const int TAB_STEP_LEFT = -1;

	private const int TAB_STEP_RIGHT = 1;

	private List<ISurvivorsWeaponGridData>? CachedWeaponGridDataList;

	private readonly List<UiPanelBase> PageList = new List<UiPanelBase>();

	private int CurrentShowPageIndex = -1;

	private PopupCaptionItem? CaptionComp;

	private SurvivorsRoleDetailTabView? RolePage;

	private SurvivorsWeaponDetailTabView? WeaponPage;

	private SurvivorsItemDetailTabView? ItemPage;

	private List<LevelSequencePlayer>? LevelSequencePlayerList;

	private ETabType? CurrentSelectTab;

	private SurvivorsTabMainTabItem? RoleTab;

	private SurvivorsTabMainTabItem? ItemTab;

	private TabComponent<SurvivorsTabMainTabItem>? WeaponTabComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(GoRight)),
			(7, new Action(GoLeft))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshCaption();
		RefreshTabs();
		RefreshDefaultSelectedTab();
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayerList != null)
		{
			foreach (LevelSequencePlayer levelSequencePlayer in LevelSequencePlayerList)
			{
				levelSequencePlayer.Clear();
			}
		}
		LevelSequencePlayerList = null;
	}

	private void RefreshDefaultSelectedTab()
	{
		if (!(OpenParam is SurvivorsTabMainViewData { SkipTabType: var skipTabType } survivorsTabMainViewData))
		{
			RoleTab?.SetForceSwitch((EToggleState)1, bFire: true);
			return;
		}
		switch (skipTabType)
		{
		case ETabType.Weapon:
		{
			int? num = null;
			if (survivorsTabMainViewData.SkipWeaponId.HasValue)
			{
				for (int i = 0; i < CachedWeaponGridDataList?.Count; i++)
				{
					if (CachedWeaponGridDataList[i].WeaponData?.ConfigId == survivorsTabMainViewData.SkipWeaponId.Value)
					{
						num = i;
						break;
					}
				}
			}
			if (!num.HasValue || num == -1)
			{
				num = survivorsTabMainViewData.SkipTabIndex;
			}
			WeaponTabComponent?.GetTabItemByIndex(num.GetValueOrDefault())?.SetForceSwitch((EToggleState)1, bFire: true);
			break;
		}
		case ETabType.Item:
			ItemTab?.SetForceSwitch((EToggleState)1, bFire: true);
			break;
		default:
			RoleTab?.SetForceSwitch((EToggleState)1, bFire: true);
			break;
		}
	}

	[AsyncStateMachine(typeof(_003CCreatePages_003Ed__20))]
	private UniTask CreatePages()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePages_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePages_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTabs_003Ed__21))]
	private UniTask CreateTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTabs_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTabs_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshTabs()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, SurvivorsTabMainTabItem> tabItemMap = WeaponTabComponent.GetTabItemMap();
		if (CachedWeaponGridDataList != null)
		{
			for (int i = 0; i < CachedWeaponGridDataList.Count; i++)
			{
				ISurvivorsWeaponGridData survivorsWeaponGridData = CachedWeaponGridDataList[i];
				SurvivorsTabMainTabItem survivorsTabMainTabItem = (tabItemMap.ContainsKey(i) ? tabItemMap[i] : null);
				if (survivorsWeaponGridData.IsDisable)
				{
					survivorsTabMainTabItem?.RefreshTabState(ETabState.None);
					continue;
				}
				if (survivorsWeaponGridData.IsLock)
				{
					survivorsTabMainTabItem?.RefreshTabState(ETabState.Lock);
					survivorsTabMainTabItem?.RefreshUnlockWave(survivorsWeaponGridData.UnlockBatch.GetValueOrDefault());
					continue;
				}
				Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(survivorsWeaponGridData.WeaponData.ConfigId);
				if (survivorsTabMainTabItem != null)
				{
					SurvivorsWeapon value = survivorsWeapon.Value;
					survivorsTabMainTabItem.RefreshInfo(value.Icon, survivorsWeaponGridData.WeaponData.Data.Level);
				}
				survivorsTabMainTabItem?.RefreshTabState(ETabState.Normal);
			}
		}
		RoleTab?.SetTextById("SurvivorCharacterAttributeInterface_Name");
		RoleTab?.RefreshTabState(ETabState.Normal);
		ItemTab?.SetTextById("Text_Prop_Text");
		ItemTab?.RefreshTabState(ETabState.Normal);
	}

	private SurvivorsTabMainTabItem CreateWeaponCommonTab(UUIItem? item, int? index)
	{
		return new SurvivorsTabMainTabItem();
	}

	private void RefreshCaption()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		CaptionComp?.SetCloseCallBack(OnClickClose);
		CaptionComp?.SetHelpCallBack(() =>
		{
			SurvivorsRogueController.Instance.OpenRogueHelp();
		});
		Nullable val = SurvivorsRogueModel.Instance.ActivityData?.LocalConfig;
		if (val.HasValue)
		{
			PopupCaptionItem? captionComp = CaptionComp;
			if (captionComp != null)
			{
				Activity value = val.Value;
				captionComp.SetTitleLocalText(value.Title);
			}
		}
	}

	private void RefreshSelectedPage(int index)
	{
		if (index != CurrentShowPageIndex)
		{
			int currentShowPageIndex = CurrentShowPageIndex;
			if (currentShowPageIndex >= 0)
			{
				PageList[currentShowPageIndex].SetUiActive(visibility: false);
			}
			CurrentShowPageIndex = index;
			PageList[index].SetUiActive(visibility: true);
			LevelSequencePlayer levelSequencePlayer = LevelSequencePlayerList?[index];
			levelSequencePlayer?.StopCurrentSequence();
			levelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	private void RefreshSelectedTab(ETabType type)
	{
		if (CurrentSelectTab.HasValue && CurrentSelectTab != type)
		{
			switch (CurrentSelectTab)
			{
			case ETabType.Role:
				RoleTab?.SetForceSwitch((EToggleState)0);
				break;
			case ETabType.Item:
				ItemTab?.SetForceSwitch((EToggleState)0);
				break;
			case ETabType.Weapon:
				WeaponTabComponent?.ResetSelectIndex();
				break;
			}
		}
		CurrentSelectTab = type;
	}

	private void GoLeft()
	{
		OnClickChangeBtn(-1);
	}

	private void GoRight()
	{
		OnClickChangeBtn(1);
	}

	private void OnClickChangeBtn(int step)
	{
		ETabType? currentSelectTab = CurrentSelectTab;
		if (currentSelectTab == ETabType.Role)
		{
			HandleRoleSwitch(step);
		}
		else if (currentSelectTab == ETabType.Item)
		{
			HandleItemSwitch(step);
		}
		else
		{
			HandleWeaponSwitch(step);
		}
	}

	private void HandleRoleSwitch(int step)
	{
		switch (step)
		{
		case -1:
			ItemTab?.SetForceSwitch((EToggleState)1, bFire: true);
			break;
		case 1:
			if (GetLastUnlockWeaponTabIndex() == -1)
			{
				ItemTab?.SetForceSwitch((EToggleState)1, bFire: true);
			}
			else
			{
				WeaponTabComponent?.SelectToggleByIndex(0);
			}
			break;
		}
	}

	private void HandleItemSwitch(int step)
	{
		switch (step)
		{
		case 1:
			RoleTab?.SetForceSwitch((EToggleState)1, bFire: true);
			break;
		case -1:
		{
			int lastUnlockWeaponTabIndex = GetLastUnlockWeaponTabIndex();
			if (lastUnlockWeaponTabIndex == -1)
			{
				RoleTab?.SetForceSwitch((EToggleState)1, bFire: true);
			}
			else
			{
				WeaponTabComponent?.SelectToggleByIndex(lastUnlockWeaponTabIndex);
			}
			break;
		}
		}
	}

	private void HandleWeaponSwitch(int step)
	{
		int selectedIndex = WeaponTabComponent.GetSelectedIndex();
		int lastUnlockWeaponTabIndex = GetLastUnlockWeaponTabIndex();
		if (selectedIndex == 0 && step == -1)
		{
			WeaponTabComponent?.ResetSelectIndex();
			RoleTab?.SetForceSwitch((EToggleState)1, bFire: true);
		}
		else if (selectedIndex >= lastUnlockWeaponTabIndex && step == 1)
		{
			WeaponTabComponent?.ResetSelectIndex();
			ItemTab?.SetForceSwitch((EToggleState)1, bFire: true);
		}
		else
		{
			WeaponTabComponent?.SelectToggleByIndex(selectedIndex + step);
		}
	}

	private int GetLastUnlockWeaponTabIndex()
	{
		int result = -1;
		if (CachedWeaponGridDataList != null)
		{
			for (int i = 0; i < CachedWeaponGridDataList.Count; i++)
			{
				ISurvivorsWeaponGridData survivorsWeaponGridData = CachedWeaponGridDataList[i];
				if (!survivorsWeaponGridData.IsLock && !survivorsWeaponGridData.IsDisable)
				{
					result = i;
				}
			}
		}
		return result;
	}

	private void OnClickRoleTab(int gridIndex)
	{
		RefreshSelectedTab(ETabType.Role);
		RefreshSelectedPage(0);
	}

	private void OnClickItemTab(int gridIndex)
	{
		RefreshSelectedTab(ETabType.Item);
		RefreshSelectedPage(2);
	}

	private void OnClickWeaponTab(int index)
	{
		RefreshSelectedTab(ETabType.Weapon);
		RefreshSelectedPage(1);
		WeaponPage?.RefreshByData(CachedWeaponGridDataList[index].WeaponData);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length <= 1)
		{
			return null;
		}
		string text = configParams[0];
		string name = configParams[1];
		switch (text)
		{
		case "WeaponPage":
		{
			UUIItem val3 = WeaponPage?.GetGuideUiItem(name);
			if (val3 == null)
			{
				return null;
			}
			return new UUIItem[2] { val3, val3 };
		}
		case "RolePage":
		{
			UUIItem val2 = RolePage?.GetGuideUiItem(name);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		case "ItemPage":
		{
			UUIItem val = ItemPage?.GetGuideUiItem(name);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		default:
			return null;
		}
	}
}
