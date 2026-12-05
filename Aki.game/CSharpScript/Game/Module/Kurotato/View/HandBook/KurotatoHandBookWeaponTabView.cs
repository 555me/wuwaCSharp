using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.Components;
using CSharpScript.Game.Module.Kurotato.View.Overview;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.HandBook;

public class KurotatoHandBookWeaponTabView : UiTabViewBase
{
	private enum EComponent
	{
		LayoutTab,
		ItemTab,
		LayoutWeapon,
		ItemWeapon,
		TextCollected,
		ItemInfoPanel,
		ScrollWeapon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoHandBookWeaponTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoHandBookWeaponTabView kurotatoHandBookWeaponTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoHandBookWeaponTabView.ActivityData = KurotatoActivityController.Instance.GetActivityData();
					kurotatoHandBookWeaponTabView.TabLayout = new GenericLayout<KurotatoHandBookWeaponViewTabItem, EKurotatoCardType>(kurotatoHandBookWeaponTabView.GetLayoutBase(0), kurotatoHandBookWeaponTabView.CreateTabItem);
					UUILoopScrollViewComponent? loopScrollViewComponent = kurotatoHandBookWeaponTabView.GetLoopScrollViewComponent(6);
					AActor owner = ((UActorComponent)kurotatoHandBookWeaponTabView.GetItem(3)).GetOwner();
					kurotatoHandBookWeaponTabView.WeaponLoopScrollView = new LoopScrollView<KurotatoWeaponMediumItemGrid, IKurotatoMediumItemGridData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), kurotatoHandBookWeaponTabView.CreateWeaponItem);
					List<UniTask> list = new List<UniTask>();
					List<EKurotatoCardType> data = new List<EKurotatoCardType>
					{
						EKurotatoCardType.Weapon,
						EKurotatoCardType.Item
					};
					list.Add(kurotatoHandBookWeaponTabView.TabLayout.RefreshByDataAsync(data));
					kurotatoHandBookWeaponTabView.ItemInfoTip = new KurotatoItemInfoTipPanel();
					kurotatoHandBookWeaponTabView.ItemInfoTip.IsOutside = true;
					kurotatoHandBookWeaponTabView.ItemInfoTip.IsInHandBook = true;
					list.Add(kurotatoHandBookWeaponTabView.ItemInfoTip.CreateThenShowByActorAsync(((UActorComponent)kurotatoHandBookWeaponTabView.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				kurotatoHandBookWeaponTabView.OnTabToggleClick(EKurotatoCardType.Weapon);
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

	private KurotatoActivityData ActivityData;

	private EKurotatoCardType TabType = EKurotatoCardType.None;

	private GenericLayout<KurotatoHandBookWeaponViewTabItem, EKurotatoCardType>? TabLayout;

	private LoopScrollView<KurotatoWeaponMediumItemGrid, IKurotatoMediumItemGridData>? WeaponLoopScrollView;

	private List<int> CurrentIdList = new List<int>();

	private KurotatoItemInfoTipPanel? ItemInfoTip;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUILoopScrollViewComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		GetTabBehavior<UiTabSequence>()?.PlaySequence("Switch");
		RefreshCurrentList();
	}

	protected override void OnShowUiTabViewFromView()
	{
		RefreshCurrentList();
	}

	private void RefreshCurrentList()
	{
		if (TabType != EKurotatoCardType.None)
		{
			WeaponLoopScrollView?.RefreshAllGridProxies();
		}
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		ActivityData.ReadKurotatoItemRedDot();
		ActivityData.ReadKurotatoWeaponRedDot();
	}

	private void OnTabToggleClick(EKurotatoCardType tabType)
	{
		if (TabType == EKurotatoCardType.Weapon)
		{
			ActivityData.ReadKurotatoWeaponRedDot();
		}
		if (TabType == EKurotatoCardType.Item)
		{
			ActivityData.ReadKurotatoItemRedDot();
		}
		TabType = tabType;
		TabLayout?.SelectGridProxyByKey((int)tabType);
		List<IKurotatoMediumItemGridData> list = ((tabType == EKurotatoCardType.Weapon) ? ActivityData.GetKurotatoWeaponList() : ActivityData.GetKurotatoItemList());
		CurrentIdList = new List<int>(list.Count);
		foreach (IKurotatoMediumItemGridData item in list)
		{
			CurrentIdList.Add(item.Id);
		}
		WeaponLoopScrollView?.SelectGridProxy(-1);
		WeaponLoopScrollView?.RefreshByData(list, keepContentPosition: false, () =>
		{
			OnGirdItemToggleClick(list[0].Id);
			WeaponLoopScrollView?.ScrollToGridIndex(0);
		}, playGridAnim: true);
		int num;
		int num2;
		if (tabType == EKurotatoCardType.Weapon)
		{
			(num, num2) = ActivityData.GetWeaponUnlockNum();
		}
		else
		{
			(num, num2) = ActivityData.GetItemUnlockNum();
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "Kurotato_Handbook_Collect", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}

	private void OnGirdItemToggleClick(int itemId)
	{
		int gridIndex = CurrentIdList.FindIndex((int id) => id == itemId);
		WeaponLoopScrollView?.SelectGridProxy(gridIndex);
		ItemInfoTip?.Refresh(TabType, itemId, tipShowLeft: true, showBuildInfo: false);
	}

	private KurotatoHandBookWeaponViewTabItem CreateTabItem()
	{
		return new KurotatoHandBookWeaponViewTabItem
		{
			OnToggleCallBack = OnTabToggleClick
		};
	}

	private KurotatoWeaponMediumItemGrid CreateWeaponItem()
	{
		KurotatoWeaponMediumItemGrid item = new KurotatoWeaponMediumItemGrid();
		item.IsShowItemCount = false;
		item.IsShowLock = true;
		item.IsShowNew = true;
		item.BindCallback((EToggleState state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				OnGirdItemToggleClick(item.Data.Id);
			}
		});
		return item;
	}
}
