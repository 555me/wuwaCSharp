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

public class FurnitureGetWayItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureGetWayItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureGetWayItem furnitureGetWayItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					furnitureGetWayItem.OccupiedItem = new FurnitureGetWayButtonItem();
					furnitureGetWayItem.ShopItem = new FurnitureGetWayButtonItem();
					furnitureGetWayItem.GiftItem = new FurnitureGetWayButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						furnitureGetWayItem.OccupiedItem.CreateByActorAsync(((UActorComponent)furnitureGetWayItem.GetItem(4)).GetOwner()),
						furnitureGetWayItem.ShopItem.CreateByActorAsync(((UActorComponent)furnitureGetWayItem.GetItem(5)).GetOwner()),
						furnitureGetWayItem.GiftItem.CreateByActorAsync(((UActorComponent)furnitureGetWayItem.GetItem(6)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private IFurnitureGetWayViewData? Data;

	private FurnitureGetWayButtonItem? OccupiedItem;

	private FurnitureGetWayButtonItem? ShopItem;

	private FurnitureGetWayButtonItem? GiftItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickConfirmButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(IFurnitureGetWayViewData data)
	{
		Data = data;
		UpdateItemsVisible();
		RefreshFurnitureInfo();
		RefreshOccupiedItem();
		RefreshShopItem();
		RefreshGiftItem();
		RefreshAtmosphereItem();
	}

	public void UpdateItemsVisible()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		IFurnitureGetWayViewData? data = Data;
		bool flag = data != null && data.LockReason == EFurnitureLockReason.Occupied;
		IFurnitureGetWayViewData? data2 = Data;
		bool flag2 = data2 != null && data2.LockReason == EFurnitureLockReason.Shop;
		IFurnitureGetWayViewData? data3 = Data;
		bool flag3 = data3 != null && data3.LockReason == EFurnitureLockReason.Gift;
		bool flag4 = Data?.ConfirmFunction != null;
		bool flag5 = Data?.JumpFunction != null;
		string text = Data?.LockReasonTextId;
		bool flag6 = text != null && !StringUtils.IsEmpty(text);
		OccupiedItem?.SetUiActive(flag);
		ShopItem?.SetUiActive((flag2 & flag5) && !flag6);
		GiftItem?.SetUiActive((flag3 & flag5) && !flag6);
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag & flag4);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!flag & flag6);
		}
	}

	public void RefreshFurnitureInfo()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		IFurnitureGetWayViewData? data = Data;
		object obj;
		Furniture furnitureConfig;
		if (data == null)
		{
			obj = null;
		}
		else
		{
			furnitureConfig = data.FurnitureConfig;
			obj = furnitureConfig.IconBig;
		}
		if (obj == null)
		{
			obj = "";
		}
		string path = (string)obj;
		SetTextureShowUntilLoaded(path, GetTexture(0));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		IFurnitureGetWayViewData? data2 = Data;
		object obj2;
		if (data2 == null)
		{
			obj2 = null;
		}
		else
		{
			furnitureConfig = data2.FurnitureConfig;
			obj2 = furnitureConfig.Name;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		instance.SetLocalTextNew(text, (string?)obj2);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		IFurnitureGetWayViewData? data3 = Data;
		object obj3;
		if (data3 == null)
		{
			obj3 = null;
		}
		else
		{
			furnitureConfig = data3.FurnitureConfig;
			obj3 = furnitureConfig.AttributesDescription;
		}
		if (obj3 == null)
		{
			obj3 = "";
		}
		instance2.SetLocalTextNew(text2, (string?)obj3);
	}

	public void RefreshOccupiedItem()
	{
		IFurnitureGetWayViewData? data = Data;
		if (data != null && data.LockReason == EFurnitureLockReason.Occupied)
		{
			OccupiedItem?.Refresh(new FurnitureGetWayButtonItemData
			{
				NameTextId = Data.LockReasonTextId,
				NameTextParams = Data.LockReasonTextParams,
				JumpFunction = Data.JumpFunction
			});
		}
	}

	public void RefreshShopItem()
	{
		IFurnitureGetWayViewData? data = Data;
		if (data != null && data.LockReason == EFurnitureLockReason.Shop)
		{
			if (Data.JumpFunction != null)
			{
				ShopItem?.Refresh(new FurnitureGetWayButtonItemData
				{
					JumpFunction = Data.JumpFunction
				});
			}
			else
			{
				RefreshLockReasonText();
			}
		}
	}

	public void RefreshGiftItem()
	{
		IFurnitureGetWayViewData? data = Data;
		if (data != null && data.LockReason == EFurnitureLockReason.Gift)
		{
			if (Data.JumpFunction != null)
			{
				GiftItem?.Refresh(new FurnitureGetWayButtonItemData
				{
					JumpFunction = Data.JumpFunction
				});
			}
			else
			{
				RefreshLockReasonText();
			}
		}
	}

	public void RefreshAtmosphereItem()
	{
		IFurnitureGetWayViewData? data = Data;
		if (data != null && data.LockReason == EFurnitureLockReason.Atmosphere)
		{
			RefreshLockReasonText();
		}
	}

	private void RefreshLockReasonText()
	{
		if (Data?.LockReasonTextId != null)
		{
			if (Data.LockReasonTextParams != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(9), Data.LockReasonTextId, Data.LockReasonTextParams);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(9), Data.LockReasonTextId);
			}
		}
	}

	private void OnClickConfirmButton()
	{
		Data?.ConfirmFunction?.Invoke();
	}
}
