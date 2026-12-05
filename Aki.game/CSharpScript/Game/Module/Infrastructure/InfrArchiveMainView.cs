using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrArchiveMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int PanelMenuLayout = 1;

		public const int PanelMenuItem = 2;

		public const int PanelLimitStore = 3;

		public const int BtnStore = 4;

		public const int TextTitle = 5;

		public const int ScrollRoleCard = 6;

		public const int ItemRoleCard = 7;

		public const int ScrollCollectCard = 8;

		public const int ItemCollectCard = 9;

		public const int ItemRedDot = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaption_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrArchiveMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrArchiveMainView infrArchiveMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrArchiveMainView.Caption.CreateThenShowByActorAsync(((UActorComponent)infrArchiveMainView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__14>(ref val2, ref this);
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
	private struct _003CCreateMenuItemLayout_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrArchiveMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrArchiveMainView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals4.MenuItemLayout = new GenericLayout<InfrArchiveMenuItem, IInfrArchiveMenuItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals4.GetVerticalLayout(1), () =>
					{
						InfrArchiveMenuItem infrArchiveMenuItem = new InfrArchiveMenuItem();
						infrArchiveMenuItem.SetToggleClickCb((int index) =>
						{
							CS_0024_003C_003E8__locals4.OnClickMenuItem((InfrastructureDefine.EInfrArchiveTabType)index);
						});
						return infrArchiveMenuItem;
					});
					UniTask val = CS_0024_003C_003E8__locals4.MenuItemLayout.RefreshByDataAsync(new _003C_003Ez__ReadOnlyArray<IInfrArchiveMenuItemData>(new IInfrArchiveMenuItemData[2]
					{
						new IInfrArchiveMenuItemData
						{
							CardType = InfrastructureDefine.EInfrArchiveTabType.RoleCard,
							DesText = "BuildRoadFile_MessagePage"
						},
						new IInfrArchiveMenuItemData
						{
							CardType = InfrastructureDefine.EInfrArchiveTabType.CollectCard,
							DesText = "BuildRoadFile_RecordsPage"
						}
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMenuItemLayout_003Ed__15>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrArchiveMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrArchiveMainView infrArchiveMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					infrArchiveMainView.CreateRoleCardLayout();
					infrArchiveMainView.CreateCollectCardLayout();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						infrArchiveMainView.CreateCaption(),
						infrArchiveMainView.CreateMenuItemLayout()
					});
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

	private PopupCaptionItem Caption = new PopupCaptionItem();

	private GenericLayout<InfrArchiveMenuItem, IInfrArchiveMenuItemData> MenuItemLayout;

	private GenericScrollViewNew<InfrArchiveRoleCardItem, int> RoleCardLayout;

	private GenericScrollViewNew<InfrArchiveCollectCardItem, int> CollectCardLayout;

	private InfrastructureDefine.EInfrArchiveTabType CardType = InfrastructureDefine.EInfrArchiveTabType.RoleCard;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnStore));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.InfrastructureArchiveReadUpdate, (Action)OnArchiveReadUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InfrastructureArchiveReadUpdate, (Action)OnArchiveReadUpdate);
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

	protected override void OnStart()
	{
		RefreshCaption();
		RefreshCardInfo();
		RefreshRedDot();
		MenuItemLayout.GetLayoutItemList()[0].SetToggleSelected((EToggleState)1);
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}

	private void UnBindRedDot()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.InfrArchive);
	}

	private void RefreshCardInfo()
	{
		switch (CardType)
		{
		case InfrastructureDefine.EInfrArchiveTabType.RoleCard:
			RefreshRoleCard();
			break;
		case InfrastructureDefine.EInfrArchiveTabType.CollectCard:
			RefreshCollectCard();
			break;
		}
		RoleCardLayout.SetActive(CardType == InfrastructureDefine.EInfrArchiveTabType.RoleCard);
		CollectCardLayout.SetActive(CardType == InfrastructureDefine.EInfrArchiveTabType.CollectCard);
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__14))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMenuItemLayout_003Ed__15))]
	private UniTask CreateMenuItemLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMenuItemLayout_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMenuItemLayout_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateRoleCardLayout()
	{
		RoleCardLayout = new GenericScrollViewNew<InfrArchiveRoleCardItem, int>(GetScrollViewWithScrollbar(6), () =>
		{
			InfrArchiveRoleCardItem infrArchiveRoleCardItem = new InfrArchiveRoleCardItem();
			infrArchiveRoleCardItem.SetSelectedCallBack(OnClickRoleCard);
			return infrArchiveRoleCardItem;
		});
	}

	private void CreateCollectCardLayout()
	{
		CollectCardLayout = new GenericScrollViewNew<InfrArchiveCollectCardItem, int>(GetScrollViewWithScrollbar(8), () => new InfrArchiveCollectCardItem());
	}

	private void RefreshCaption()
	{
		Caption.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		Caption.SetHelpBtnActive(state: false);
	}

	private void RefreshRoleCard()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<InfrPhoneMessage> infrPhoneMessageConfigList = InfrastructureConfig.Instance.GetInfrPhoneMessageConfigList();
		PhoneMsgModel instance = PhoneMsgModel.Instance;
		List<int> list = new List<int>(infrPhoneMessageConfigList.Count);
		List<int> list2 = new List<int>();
		for (int i = 0; i < infrPhoneMessageConfigList.Count; i++)
		{
			InfrPhoneMessage val = infrPhoneMessageConfigList[i];
			int id = val.Id;
			if (instance.IsPhoneMsgUnlock(id))
			{
				list.Add(id);
			}
			else
			{
				list2.Add(id);
			}
		}
		list.Sort();
		if (list2.Count > 0)
		{
			list2.Sort();
			list.AddRange(list2);
		}
		RoleCardLayout.RefreshByData(list);
	}

	private void RefreshCollectCard()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<InfrArchiveItem> archiveItemIdConfigList = InfrastructureConfig.Instance.GetArchiveItemIdConfigList();
		List<int> list = new List<int>(archiveItemIdConfigList.Count);
		List<int> list2 = new List<int>();
		for (int i = 0; i < archiveItemIdConfigList.Count; i++)
		{
			InfrArchiveItem val = archiveItemIdConfigList[i];
			int id = val.Id;
			Nullable archiveItemConfig = InfrastructureConfig.Instance.GetArchiveItemConfig(id);
			InventoryModel instance = InventoryModel.Instance;
			val = archiveItemConfig.Value;
			if (instance.GetItemCountByConfigId(val.ItemId) > 0)
			{
				list.Add(id);
			}
			else
			{
				list2.Add(id);
			}
		}
		list.Sort();
		if (list2.Count > 0)
		{
			list2.Sort();
			list.AddRange(list2);
		}
		CollectCardLayout.RefreshByData(list);
	}

	private void OnClickBtnStore()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, InfrastructureModel.Instance.GetScoreRewardData(), (bool success, int viewId) =>
		{
			if (success && UiManager.Instance.IsViewShow(EUiViewName.InfrArchiveMainView))
			{
				UiManager.Instance.GetViewByName(EUiViewName.InfrArchiveMainView)?.AddChildViewById(viewId);
			}
		});
	}

	private void OnClickMenuItem(InfrastructureDefine.EInfrArchiveTabType cardType)
	{
		CardType = cardType;
		List<InfrArchiveMenuItem> list = MenuItemLayout?.GetLayoutItemList();
		if (list != null)
		{
			foreach (InfrArchiveMenuItem item in list)
			{
				if (item.CardType != cardType)
				{
					item.SetToggleSelected((EToggleState)0);
				}
			}
		}
		RefreshCardInfo();
	}

	private void OnClickRoleCard(int index)
	{
		InfrArchiveRoleCardItem scrollItemByIndex = RoleCardLayout.GetScrollItemByIndex(index);
		if (PhoneMsgModel.Instance.IsPhoneMsgUnlock(scrollItemByIndex.MsgId))
		{
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(scrollItemByIndex.MsgId);
			PhoneMsgPanelViewData param = new PhoneMsgPanelViewData
			{
				ShortMessage = phoneMsgConfig,
				NeedShowTips = false,
				OpenWay = EPhoneMsgOpenWay.Infrastructure,
				ViewType = EPhoneMsgViewType.Big
			};
			UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewBig, param);
		}
	}

	private void OnArchiveReadUpdate()
	{
		RefreshCollectCard();
	}

	private void RefreshRedDot()
	{
		UUIItem item = GetItem(10);
		RedDotController.Instance.BindRedDot(ERedDotName.InfrArchive, item);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "MenuItem")
		{
			int index = int.Parse(configParams[1]);
			return (MenuItemLayout?.GetLayoutItemByIndex(index))?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
