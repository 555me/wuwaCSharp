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

public class FurnitureDetailTipItem : UiPanelBase, IItemTipsUiProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseSequence_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureDetailTipItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureDetailTipItem furnitureDetailTipItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = furnitureDetailTipItem.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequence_003Ed__5>(ref val2, ref this);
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

	protected int FurnitureId;

	private LevelSequencePlayer? LevelSequencePlayer;

	public Action? TipViewCloseDelegate;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText)),
			(12, typeof(UUISprite)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickJumpButton)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequence_003Ed__5))]
	public UniTask PlayCloseSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequence_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequence_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(ItemTipsData data)
	{
		if (data is TipsFurnitureData tipsFurnitureData)
		{
			RefreshByFurnitureId(tipsFurnitureData.ConfigId, showBottomEmptyItem: false);
		}
	}

	public void RefreshByFurnitureId(int id, bool showBottomEmptyItem)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		FurnitureId = id;
		Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(id);
		if (!furnitureConfig.HasValue)
		{
			return;
		}
		Furniture value = furnitureConfig.Value;
		SetTextureByPath(value.Icon, GetTexture(2));
		value = furnitureConfig.Value;
		int tagId = value.TagId;
		Nullable furnitureTagConfig = FurnitureConfig.Instance.GetFurnitureTagConfig(tagId);
		if (furnitureTagConfig.HasValue)
		{
			FurnitureDiyTag value2 = furnitureTagConfig.Value;
			SetSpriteByPath(value2.OccupiedIcon, GetSprite(3), setSize: false);
		}
		UUIText? text = GetText(4);
		value = furnitureConfig.Value;
		text.SetText(value.Atmosphere.ToString(), true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text2 = GetText(5);
		value = furnitureConfig.Value;
		instance.SetLocalTextNew(text2, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text3 = GetText(6);
		value = furnitureConfig.Value;
		instance2.SetLocalTextNew(text3, value.AttributesDescription);
		FurnitureConfig instance3 = FurnitureConfig.Instance;
		value = furnitureConfig.Value;
		Nullable furnitureQualityConfig = instance3.GetFurnitureQualityConfig(value.QualityId);
		if (furnitureQualityConfig.HasValue)
		{
			UUISprite? sprite = GetSprite(0);
			FurnitureQualityConfig value3 = furnitureQualityConfig.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value3.TipBgColor));
			UUISprite? sprite2 = GetSprite(1);
			value3 = furnitureQualityConfig.Value;
			((UUIItem)sprite2).SetColor(FColor.FromHex(value3.TipLineColor));
		}
		value = furnitureConfig.Value;
		EFurnitureSourceType sourceType = (EFurnitureSourceType)value.SourceType;
		FurnitureModel instance4 = FurnitureModel.Instance;
		value = furnitureConfig.Value;
		bool isFurnitureUnlockById = instance4.GetIsFurnitureUnlockById(value.Id);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(!isFurnitureUnlockById);
		GetItem(13).SetUIActive(!isFurnitureUnlockById);
		GetItem(14).SetUIActive(isFurnitureUnlockById & showBottomEmptyItem);
		((UUIItem)GetTexture(2)).SetAlpha(isFurnitureUnlockById ? 1f : 0.5f);
		if (!isFurnitureUnlockById)
		{
			GetItem(8).SetUIActive(sourceType == EFurnitureSourceType.Gift);
			UUISprite sprite3 = GetSprite(10);
			string textStringId = "";
			string[] array = null;
			string resourceId = "";
			bool flag = false;
			bool flag2 = false;
			switch (sourceType)
			{
			case EFurnitureSourceType.Gift:
				textStringId = "DIY_Furniture_Obtain_PresentState";
				value = furnitureConfig.Value;
				SetTextureByPath(value.RoleIconPath, GetTexture(9));
				flag2 = true;
				break;
			case EFurnitureSourceType.Shop:
				textStringId = "DIY_Furniture_Obtain_ShopState";
				flag = true;
				resourceId = "SP_FuncIconShop";
				flag2 = true;
				break;
			case EFurnitureSourceType.Atmosphere:
			{
				textStringId = "DIY_Dic_AtmoLockedState";
				flag = true;
				resourceId = "SP_FurnitureInfoIconEmpty";
				string[] array2 = new string[1];
				value = furnitureConfig.Value;
				array2[0] = value.GetWayId.ToString();
				array = array2;
				break;
			}
			}
			((UUIItem)sprite3).SetUIActive(flag);
			UUIButtonComponent? button = GetButton(7);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetRaycastTarget(flag2);
			}
			UUISprite? sprite4 = GetSprite(12);
			if (sprite4 != null)
			{
				((UUIItem)sprite4).SetUIActive(flag2);
			}
			if (flag)
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
				SetSpriteByPath(resourcePath, sprite3, setSize: false);
			}
			if (array != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(11), textStringId, array);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(11), textStringId);
			}
		}
	}

	private void OnClickJumpButton()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(FurnitureId);
		if (!furnitureConfig.HasValue)
		{
			return;
		}
		Furniture value = furnitureConfig.Value;
		switch ((EFurnitureSourceType)value.SourceType)
		{
		case EFurnitureSourceType.Shop:
		{
			FurnitureController instance = FurnitureController.Instance;
			value = furnitureConfig.Value;
			instance.OpenFurnitureShopViewAsync(value.GetWayId);
			break;
		}
		case EFurnitureSourceType.Gift:
			if (UiManager.Instance.IsViewOpen(EUiViewName.SpringManorQuestView))
			{
				TipViewCloseDelegate?.Invoke();
			}
			else
			{
				FurnitureController.Instance.TryJumpToFurnitureGift(furnitureConfig.Value);
			}
			break;
		}
	}
}
