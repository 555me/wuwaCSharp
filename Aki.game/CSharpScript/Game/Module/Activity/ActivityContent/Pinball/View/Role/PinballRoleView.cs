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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		CaptionItem,
		RoleHeadLoopScrollView,
		RoleHeadItem,
		RoleSelectButton,
		WeaponTabToggle,
		AttributeTabToggle,
		RoleSpineItem,
		ContentRootItem,
		RedDotWeapon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleView pinballRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballRoleView.BuildRoleHeadItemDataList();
					pinballRoleView.SelectDefaultRoleWhenNoSelected();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						pinballRoleView.RoleHeadItemLoopScrollView.RefreshByDataAsync(pinballRoleView.RoleHeadItemDataList),
						pinballRoleView.RoleSpineItem.RefreshRoleAsync(pinballRoleView.Proxy.GetSelectedRoleId())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__14>(ref val2, ref this);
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
				pinballRoleView.RoleHeadItemLoopScrollView.ScrollToGridIndex(pinballRoleView.Proxy.GetSelectedRoleIndex());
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballRoleView _003C_003E4__this;

		private PinballActivityData _003CactivityData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballRoleView pinballRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01dc;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0274;
				}
				pinballRoleView.Proxy = new PinballRoleViewProxy();
				_003CactivityData_003E5__2 = PinballModel.Instance.ActivityData;
				UniTask val2;
				if (_003CactivityData_003E5__2 != null)
				{
					pinballRoleView.Proxy.SetActivityData(_003CactivityData_003E5__2);
					int[] array = pinballRoleView.GetOpenParam()?.FormationRoleIds;
					pinballRoleView.Proxy.BuildRoleDataList((array == null) ? null : new List<int>(array));
					UUILoopScrollViewComponent? loopScrollViewComponent = pinballRoleView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)pinballRoleView.GetItem(2)).GetOwner();
					pinballRoleView.RoleHeadItemLoopScrollView = new LoopScrollView<PinballRoleHeadItem, IPinballRoleHeadItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), pinballRoleView.CreateRoleHeadItem);
					pinballRoleView.RoleSpineItem = new PinballRoleSpineItem();
					pinballRoleView.CaptionItem = new PopupCaptionItem();
					pinballRoleView.TabViewComponent = new TabViewComponent<int>(pinballRoleView.GetItem(7));
					pinballRoleView.TabToggleList.Add(pinballRoleView.GetExtendToggle(5));
					pinballRoleView.TabToggleList.Add(pinballRoleView.GetExtendToggle(4));
					pinballRoleView.TabViewNameList.Add(EUiTabViewName.PinballRoleAttributeTabView);
					pinballRoleView.TabViewNameList.Add(EUiTabViewName.PinballRoleWeaponTabView);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						pinballRoleView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)pinballRoleView.GetItem(0)).GetOwner()),
						pinballRoleView.RoleSpineItem.CreateThenShowByActorAsync(((UActorComponent)pinballRoleView.GetItem(6)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_01dc;
				}
				Log.Instance.Error((ELogModule)327, (ELogAuthor)44, "[PinballRoleView] 不存在的活动数据", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0274:
				val.GetResult();
				pinballRoleView.CaptionItem.SetCloseCallBack(pinballRoleView.OnCloseBtnClick);
				goto end_IL_000e;
				IL_01dc:
				val.GetResult();
				int id = _003CactivityData_003E5__2.Id;
				int roleLevelUpCostItemId = PinballModel.Instance.GetRoleLevelUpCostItemId(id);
				pinballRoleView.CaptionItem.SetCurrencyItemResourceId("UiItem_CostBtn");
				val2 = pinballRoleView.CaptionItem.SetCurrencyItemList(new int[1] { roleLevelUpCostItemId });
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_0274;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactivityData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactivityData_003E5__2 = null;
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

	protected PinballRoleViewProxy? Proxy;

	private EPinballRoleTabIndex SelectedTabIndex = EPinballRoleTabIndex.None;

	private readonly List<IPinballRoleHeadItemData> RoleHeadItemDataList = new List<IPinballRoleHeadItemData>();

	protected PinballRoleSpineItem? RoleSpineItem;

	private LoopScrollView<PinballRoleHeadItem, IPinballRoleHeadItemData>? RoleHeadItemLoopScrollView;

	private PopupCaptionItem? CaptionItem;

	protected TabViewComponent<int>? TabViewComponent;

	private readonly List<UUIExtendToggle> TabToggleList = new List<UUIExtendToggle>();

	private readonly List<EUiTabViewName> TabViewNameList = new List<EUiTabViewName>();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnRoleSelectButtonClick));
		num++;
		span2[num] = (4, (Action<EToggleState>)((EToggleState _) =>
		{
			OnWeaponTabToggleClick();
		}));
		num++;
		span2[num] = (5, (Action<EToggleState>)((EToggleState _) =>
		{
			OnAttributeTabToggleClick();
		}));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (SelectedTabIndex == EPinballRoleTabIndex.None)
		{
			SelectTab(EPinballRoleTabIndex.RoleAttribute);
		}
		else
		{
			UiTabViewBase currentTabView = TabViewComponent.GetCurrentTabView();
			if (currentTabView != null)
			{
				((IPinballRoleTabViewRefresh)currentTabView).RefreshView();
			}
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(PinballModel.Instance.GetWeaponRedDot(Proxy.GetActivityData().Id, Proxy.GetSelectedRoleId()));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__14))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPinballRoleLevelUp, (Delegate)new Action<int, int, int>(OnPinballRoleLevelUp));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPinballRoleLevelUp, (Delegate)new Action<int, int, int>(OnPinballRoleLevelUp));
	}

	private void BuildRoleHeadItemDataList()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy == null)
		{
			return;
		}
		RoleHeadItemDataList.Clear();
		int selectedRoleId = Proxy.GetSelectedRoleId();
		foreach (PinballRoleDataBase roleData in Proxy.GetRoleDataList())
		{
			PinballRoleHeadItemData item = new PinballRoleHeadItemData
			{
				RoleConfig = roleData.GetConfig(),
				IsSelected = (roleData.GetId() == selectedRoleId),
				IsLocked = roleData.IsLocked(),
				IsTrail = false,
				NeedRedDot = true
			};
			RoleHeadItemDataList.Add(item);
		}
	}

	private void SelectDefaultRoleWhenNoSelected()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (Proxy != null && RoleHeadItemDataList.Count != 0 && Proxy.GetSelectedRoleId() == 0)
		{
			int? num = GetOpenParam()?.RoleId;
			int num2;
			if (!num.HasValue)
			{
				PinballRoleConfig roleConfig = RoleHeadItemDataList[0].RoleConfig;
				num2 = roleConfig.Id;
			}
			else
			{
				num2 = num.GetValueOrDefault();
			}
			int selectedRole = num2;
			SetSelectedRole(selectedRole);
		}
	}

	private void SetSelectedRole(int roleId)
	{
		CancelSelectedRole();
		Proxy.SetSelectedRoleDataById(roleId);
		RoleHeadItemDataList[Proxy.GetSelectedRoleIndex()].IsSelected = true;
		PinballController.Instance?.CheckToSetRoleRedDotAsRead(Proxy.GetActivityData().Id, roleId);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(PinballModel.Instance.GetWeaponRedDot(Proxy.GetActivityData().Id, roleId));
		}
	}

	private void CancelSelectedRole()
	{
		if (Proxy != null && Proxy.GetSelectedRoleIndex() >= 0 && Proxy.GetSelectedRoleIndex() < RoleHeadItemDataList.Count)
		{
			RoleHeadItemDataList[Proxy.GetSelectedRoleIndex()].IsSelected = false;
		}
	}

	private void SelectRole(int roleId)
	{
		if (Proxy != null)
		{
			int selectedRoleIndex = Proxy.GetSelectedRoleIndex();
			SetSelectedRole(roleId);
			RoleHeadItemLoopScrollView.RefreshGridProxy(selectedRoleIndex);
			RoleHeadItemLoopScrollView.RefreshGridProxy(Proxy.GetSelectedRoleIndex());
			RoleSpineItem.RefreshRole(Proxy.GetSelectedRoleId());
			UiTabViewBase currentTabView = TabViewComponent.GetCurrentTabView();
			if (currentTabView != null)
			{
				((IPinballRoleTabViewRoleChange)currentTabView).RefreshByRoleChange();
			}
		}
	}

	private void SelectTab(EPinballRoleTabIndex tabIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (tabIndex != SelectedTabIndex)
		{
			EPinballRoleTabIndex selectedTabIndex = SelectedTabIndex;
			SelectedTabIndex = tabIndex;
			if (selectedTabIndex != EPinballRoleTabIndex.None)
			{
				TabToggleList[(int)selectedTabIndex].SetToggleState((EToggleState)0, false, false, false);
			}
			TabToggleList[(int)tabIndex].SetToggleState((EToggleState)1, false, false, false);
			TabViewComponent.ToggleCallBack(Proxy.GetSelectedRoleIndex(), TabViewNameList[(int)tabIndex], null, Proxy);
		}
	}

	private IPinballRoleViewOpenParam? GetOpenParam()
	{
		return OpenParam as IPinballRoleViewOpenParam;
	}

	private void OnRoleSelectButtonClick()
	{
		if (Proxy != null)
		{
			PinballRoleSelectViewOpenData param = new PinballRoleSelectViewOpenData
			{
				ActivityData = Proxy.GetActivityData(),
				SelectedRoleId = Proxy.GetSelectedRoleId(),
				RoleDataList = Proxy.GetRoleDataList(),
				FormationRoleIds = GetOpenParam()?.FormationRoleIds,
				OnSelectConfirm = OnRoleSelectConfirm
			};
			UiManager.Instance.OpenView(EUiViewName.PinballRoleSelectView, param);
		}
	}

	private void OnRoleSelectConfirm(int roleId)
	{
		SetSelectedRole(roleId);
	}

	private PinballRoleHeadItem CreateRoleHeadItem()
	{
		return new PinballRoleHeadItem
		{
			OnSelectCallBack = OnRoleHeadItemSelect
		};
	}

	private void OnRoleHeadItemSelect(IPinballRoleHeadItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PinballRoleConfig roleConfig = data.RoleConfig;
		SelectRole(roleConfig.Id);
	}

	private void OnWeaponTabToggleClick()
	{
		SelectTab(EPinballRoleTabIndex.Weapon);
	}

	private void OnAttributeTabToggleClick()
	{
		SelectTab(EPinballRoleTabIndex.RoleAttribute);
	}

	private void OnPinballRoleLevelUp(int activityId, int roleId, int addLevel)
	{
		if (roleId == Proxy.GetSelectedRoleId())
		{
			UiViewSequence?.PlayOrReplaySequenceByName("LevelUp");
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
