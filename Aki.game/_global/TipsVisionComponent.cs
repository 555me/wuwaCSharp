using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Phantom.Vision.View;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TipsVisionComponent : TipsBaseSubComponent
{
	private class ETipsVisionNode
	{
		public const int CostText = 0;

		public const int TxtUpgrade = 1;

		public const int BtnLock = 2;

		public const int PanelProperty = 3;

		public const int PanelPropertyItem = 4;

		public const int PanelPath = 5;

		public const int PanelLimitTime = 6;

		public const int TxtLimitTime = 7;

		public const int PanelEquip = 8;

		public const int TextureEquipIcon = 9;

		public const int TxtEquip = 10;

		public const int SuitElementItem = 11;

		public const int DetailVerticalScroller = 12;

		public const int PnlEchoStack = 13;

		public const int TextNum = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TipsVisionComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TipsVisionComponent tipsVisionComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tipsVisionComponent.VisionFetterSuitItem = new VisionFetterSuitItem(tipsVisionComponent.GetItem(11));
					UniTask val = tipsVisionComponent.VisionFetterSuitItem.Init();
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

	private TipsVisionData? Data;

	private TipsLockButton? TipsLockButton;

	private GenericLayoutNew<TipsAttributeItem>? TipsAttributePanel;

	private GenericLayoutNew<VisionDetailDescItem>? Layout;

	private TipsGetWayPanel? TipsGetWayPanel;

	private VisionFetterSuitItem? VisionFetterSuitItem;

	public TipsVisionComponent(UUIItem rootUiItem)
		: base(rootUiItem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByResourceIdAsync("UiItem_TipsVision", rootUiItem);
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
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

	protected override void OnStart()
	{
		UUIItem item = GetItem(2);
		TipsLockButton = new TipsLockButton(item);
		TipsAttributePanel = new GenericLayoutNew<TipsAttributeItem>((UUILayoutBase)(object)GetVerticalLayout(3), CreateAttributeItem);
		Layout = new GenericLayoutNew<VisionDetailDescItem>((UUILayoutBase)(object)GetVerticalLayout(12), CreateInfoItem);
		UUIItem item2 = GetItem(5);
		TipsGetWayPanel = new TipsGetWayPanel(item2);
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data = null;
			ItemTipsModel.Instance.SetCurrentItemTipsData(null);
		}
	}

	public override void Refresh(ItemTipsData data)
	{
		TipsVisionData tipsVisionData = (TipsVisionData)data;
		Action action = () =>
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			TipsVisionData data2 = Data;
			GetText(0).SetText(data2.Cost.ToString(), true);
			((UUIItem)GetText(1)).SetUIActive(data2.UpgradeLevel != null);
			GetText(1).SetText(data2.UpgradeLevel, true);
			if (data2.IncId > 0)
			{
				TipsLockButton.Refresh(data2.IncId, data2.CanClickLockButton);
				TipsLockButton.SetDeprecateToggleVisible(data2.CanDeprecate());
			}
			TipsLockButton?.SetUiActive(data2.IncId > 0);
			TipsAttributePanel.RebuildLayoutByDataNew(data2.AttributeData);
			PhantomBattleData dataBase = data2.VisionDetailInfoComponentData.DataBase;
			if (dataBase != null && dataBase.GetFetterGroupId() > 0)
			{
				VisionFetterSuitItem.Update(dataBase.GetFetterGroupConfig());
				VisionFetterSuitItem.SetUiActive(visibility: true);
			}
			else
			{
				VisionFetterSuitItem.SetUiActive(visibility: false);
			}
			DescLayout(data2.VisionDetailInfoComponentData);
			RefreshGetWayPanel(data2.GetWayData);
			RefreshLimitTimePanel(data2.LimitTimeTxt);
			RefreshEquipPanel(data2);
			bool canStack = data2.CanStack;
			bool flag = canStack && data2.SelectedCount > 0;
			UUIText text = GetText(14);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(canStack);
			}
			if ((text != null) & canStack)
			{
				if (flag)
				{
					string item = $"{data2.SelectedCount}/{data2.StackCount}";
					LguiUtil.Instance.SetLocalTextNew(text, "PhantomStack_AmountPickedTips", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(text, "PhantomStack_AmountTips", new _003C_003Ez__ReadOnlySingleElementList<object>(data2.StackCount));
				}
			}
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		};
		Data = tipsVisionData;
		ItemTipsModel.Instance.SetCurrentItemTipsData(tipsVisionData);
		if (InAsyncLoading())
		{
			OperationMap["Refresh"] = action;
		}
		else
		{
			action();
		}
	}

	private ILayoutItem<VisionDetailDescItem> CreateInfoItem(object data, UUIItem uiItem, int index)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		VisionDetailDescItem descItem = new VisionDetailDescItem(uiItem);
		UniTaskExtensions.ContinueWith(descItem.Init(), (Action)(() =>
		{
			descItem.Update((VisionDetailDesc)data);
			descItem.SetActive(visibility: true);
		}));
		return new LayoutItem<VisionDetailDescItem>
		{
			Key = index,
			Value = descItem
		};
	}

	private ILayoutItem<TipsAttributeItem> CreateAttributeItem(object data, UUIItem uiItem, int index)
	{
		TipsAttributeItem value = new TipsAttributeItem(uiItem, (ITipsAttributeItemData)data);
		return new LayoutItem<TipsAttributeItem>
		{
			Key = index,
			Value = value
		};
	}

	private void DescLayout(VisionDetailInfoComponentData data)
	{
		Layout.RebuildLayoutByDataNew(data.DescData);
	}

	private void RefreshGetWayPanel(IGetWayItemData[] getWayData)
	{
		GetItem(5).SetUIActive(getWayData != null && getWayData.Length != 0);
		if (getWayData != null)
		{
			TipsGetWayPanel.Refresh(getWayData);
		}
	}

	private void RefreshLimitTimePanel(string limitTimeTxt)
	{
		GetItem(6).SetUIActive(limitTimeTxt != null);
		if (!string.IsNullOrEmpty(limitTimeTxt))
		{
			GetText(7).ShowTextNew(limitTimeTxt);
		}
	}

	private void RefreshEquipPanel(TipsVisionData data)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		int? equippedId = data.EquippedId;
		bool isEquip = data.IsEquip;
		RoleDataBase roleDataBase = null;
		if (equippedId.HasValue)
		{
			roleDataBase = RoleModel.Instance.GetRoleDataById(equippedId.Value);
			if (roleDataBase == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("roleId", equippedId);
				buffer[1] = ("visionId", data.IncId);
				buffer[2] = ("visionConfigId", data.ConfigId);
				instance.Warn((ELogModule)53, (ELogAuthor)28, "找不到装备角色但是认为被装备中", (ReadOnlySpan<(string, object)>)buffer);
				GetItem(8).SetUIActive(false);
				return;
			}
		}
		GetItem(8).SetUIActive(isEquip);
		if (roleDataBase != null)
		{
			RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(roleDataBase.GetRoleSkinId());
			if (isEquip && roleSkinData != null)
			{
				RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
				SetRoleSkinIcon(roleSkinConfig.RoleHeadIcon, GetTexture(9), roleSkinData.GetItemId());
				LguiUtil.Instance.SetLocalTextNew(GetText(10), "VisionEquipping", new _003C_003Ez__ReadOnlySingleElementList<object>(roleDataBase.GetName()));
			}
		}
	}

	public override void SetLockButtonShow(bool isShow)
	{
		Action action = () =>
		{
			GetItem(2).SetUIActive(isShow);
		};
		if (InAsyncLoading())
		{
			OperationMap["SetLockButtonShow"] = action;
		}
		else
		{
			action();
		}
	}
}
