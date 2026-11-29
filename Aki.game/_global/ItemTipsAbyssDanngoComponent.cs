using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemTipsAbyssDanngoComponent : TipsBaseSubComponent
{
	private enum EComponent
	{
		LockToggle,
		BaseAttributeLayout,
		BaseAttributeItem,
		TagPropVertical,
		TagPropItem,
		DescItem,
		DescText,
		ConfirmBtnItem,
		InActiveRedItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemTipsAbyssDanngoComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemTipsAbyssDanngoComponent itemTipsAbyssDanngoComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					itemTipsAbyssDanngoComponent.InActiveRedItem = new InActiveRedItem();
					list.Add(itemTipsAbyssDanngoComponent.InActiveRedItem.CreateThenShowByActorAsync(((UActorComponent)itemTipsAbyssDanngoComponent.GetItem(8)).GetOwner()));
					itemTipsAbyssDanngoComponent.ConfirmBtnItem = new ButtonItem();
					list.Add(itemTipsAbyssDanngoComponent.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)itemTipsAbyssDanngoComponent.GetItem(7)).GetOwner()));
					itemTipsAbyssDanngoComponent.ConfirmBtnItem.SetFunction(itemTipsAbyssDanngoComponent.OnConfirmBtnClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private TipsAbyssDangoData? CurrentData;

	private InActiveRedItem? InActiveRedItem;

	private ButtonItem? ConfirmBtnItem;

	private GenericLayout<RoleAttributeItem, RoleAttributeSt>? AttributeScroller;

	private GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>? TagScroller;

	public ItemTipsAbyssDanngoComponent(UUIItem rootUiItem)
		: base(rootUiItem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_TipsChipInfo", rootUiItem));
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, RefreshFuncState);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(RefreshFuncState));
	}

	private void RefreshFuncState(int incId)
	{
		RefreshView(CurrentData);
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

	private void OnConfirmBtnClick(int _)
	{
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<RoleAttributeItem> gridProxyCreateFunction = CreateItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		AttributeScroller = new GenericLayout<RoleAttributeItem, RoleAttributeSt>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(3);
		Func<DangoAbyssTagItem> gridProxyCreateFunction2 = CreateTagItem;
		AActor owner2 = ((UActorComponent)GetItem(4)).GetOwner();
		TagScroller = new GenericLayout<DangoAbyssTagItem, DangoAbyssDefine.DangoAbyssTagData>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
	}

	private DangoAbyssTagItem CreateTagItem()
	{
		return new DangoAbyssTagItem();
	}

	private RoleAttributeItem CreateItem()
	{
		return new RoleAttributeItem();
	}

	public override void Refresh(ItemTipsData data)
	{
		Action action = () =>
		{
			RefreshView((TipsAbyssDangoData)data);
		};
		if (InAsyncLoading())
		{
			OperationMap["Refresh"] = action;
		}
		else
		{
			action();
		}
	}

	private void RefreshView(TipsAbyssDangoData data)
	{
		CurrentData = data;
		AttrListScrollData[] pluginShowAttributeList = DangoAbyssModel.Instance.GetPluginShowAttributeList(data.ConfigId);
		RefreshAttribute(pluginShowAttributeList);
		DangoAbyssDefine.DangoAbyssTagData[] pluginShowTagDataList = DangoAbyssModel.Instance.GetPluginShowTagDataList(data.ConfigId);
		RefreshTag(pluginShowTagDataList);
		ItemConfig dangoItemConfig = DangoAbyssModel.Instance.GetDangoItemConfig(data.ConfigId);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), dangoItemConfig.BgDescription);
		RefreshInActiveRedItem(data);
		RefreshConfirmBtn(data);
		RefreshLockToggle(data);
	}

	private void RefreshLockToggle(TipsAbyssDangoData data)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(DangoAbyssModel.Instance.GetDangoItemLockState(data.IncId) ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	private void RefreshConfirmBtn(TipsAbyssDangoData data)
	{
		int dangoItemBelongId = DangoAbyssModel.Instance.GetDangoItemBelongId(data.IncId);
		bool buttonAllowEventBubbleUp = dangoItemBelongId == 0 || data.DangoId == dangoItemBelongId;
		ConfirmBtnItem?.SetButtonAllowEventBubbleUp(buttonAllowEventBubbleUp);
	}

	private void RefreshInActiveRedItem(TipsAbyssDangoData data)
	{
		int dangoItemBelongId = DangoAbyssModel.Instance.GetDangoItemBelongId(data.IncId);
		if (dangoItemBelongId == 0)
		{
			InActiveRedItem?.SetActive(visibility: false);
			return;
		}
		bool active = data.DangoId != dangoItemBelongId;
		InActiveRedItem?.SetActive(active);
	}

	private void RefreshAttribute(AttrListScrollData[] data)
	{
		List<RoleAttributeSt> list = new List<RoleAttributeSt>();
		if (data != null)
		{
			foreach (AttrListScrollData data2 in data)
			{
				RoleAttributeSt roleAttributeSt = new RoleAttributeSt();
				roleAttributeSt.Data = data2;
				roleAttributeSt.NeedCheckBg = false;
				list.Add(roleAttributeSt);
			}
		}
		AttributeScroller.RefreshByData(list);
	}

	private void RefreshTag(DangoAbyssDefine.DangoAbyssTagData[] data)
	{
		TagScroller.RefreshByData(data);
	}
}
