using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaResultItemNew : GridProxyAbstract<GachaResult>
{
	private enum EComponent
	{
		QualityBgSprite,
		QualitySprite,
		PreviewBtn,
		AttributeRootItem,
		AttributeTexture,
		NewItemTips,
		ConvertRootItem,
		ConvertItem,
		ItemTexture,
		StarRootItem,
		StarItem,
		QualityNiagara
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaResultItemNew _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaResultItemNew gachaResultItemNew = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					gachaResultItemNew.ConvertItem = new SmallItemGrid();
					UniTask val = gachaResultItemNew.ConvertItem.CreateThenShowByActorAsync(((UActorComponent)gachaResultItemNew.GetItem(7)).GetOwner());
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
				gachaResultItemNew.ConvertItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback callbackParameter) =>
				{
					int itemId = (int)callbackParameter.Data;
					ItemController.Instance.OpenItemTipsByItemId(itemId);
				});
				gachaResultItemNew.ConvertItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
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

	private int ItemId;

	private int TrialId;

	private SmallItemGrid? ConvertItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(11, typeof(UUINiagara))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnPreviewBtnClick)) };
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

	private void OnPreviewBtnClick()
	{
		switch (GachaConfig.Instance.GetItemIdType(ItemId))
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			RoleController instance = RoleController.Instance;
			int trialId = TrialId;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = TrialId;
			instance.OpenRoleMainView(ERoleAgentType.Preview, trialId, list);
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
			if (TrialId > 0)
			{
				WeaponTrialData weaponTrialData = new WeaponTrialData();
				weaponTrialData.SetTrialId(TrialId);
				WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
				weaponPreviewViewParam.WeaponDataList = new WeaponDataBase[1] { weaponTrialData };
				weaponPreviewViewParam.SelectedIndex = 0;
				IWeaponPreviewViewParam param = weaponPreviewViewParam;
				UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
			}
			break;
		}
	}

	public void UpdateQuality(int quality)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < quality - 1; i++)
		{
			LguiUtil.Instance.CopyItem(GetItem(10), (USceneComponent?)(object)GetItem(9));
		}
		Nullable qualityConfig = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(quality);
		if (qualityConfig.HasValue)
		{
			QualityInfo value = qualityConfig.Value;
			string gachaQualityTexture = value.GachaQualityTexture;
			if (!string.IsNullOrEmpty(gachaQualityTexture))
			{
				SetSpriteByPath(gachaQualityTexture, GetSprite(1), setSize: true, EUiViewName.GachaResultView);
			}
			value = qualityConfig.Value;
			string gachaBgTexture = value.GachaBgTexture;
			if (!string.IsNullOrEmpty(gachaBgTexture))
			{
				SetSpriteByPath(gachaBgTexture, GetSprite(0), setSize: true, EUiViewName.GachaResultView);
			}
			string text = null;
			switch (quality)
			{
			case 4:
				text = UiResourceConfig.Instance.GetResourcePath("NS_Fx_LGUI_GachaResultPurple");
				break;
			case 5:
				text = UiResourceConfig.Instance.GetResourcePath("NS_Fx_LGUI_GachaResultGold");
				break;
			}
			UUINiagara uiNiagara = GetUiNiagara(11);
			if (!string.IsNullOrEmpty(text))
			{
				((UUIItem)uiNiagara).SetUIActive(true);
				SetNiagaraSystemByPath(text, uiNiagara);
			}
			else
			{
				((UUIItem)uiNiagara).SetUIActive(false);
			}
		}
	}

	public void Update(GachaResult data)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		int num = (ItemId = data.Proto_GachaReward.ItemId);
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
		if (itemConfigData == null)
		{
			return;
		}
		Nullable gachaTextureInfo = GachaConfig.Instance.GetGachaTextureInfo(num);
		if (!gachaTextureInfo.HasValue)
		{
			return;
		}
		GachaTextureInfo value = gachaTextureInfo.Value;
		TrialId = value.TrialId;
		IReadOnlyList<GachaReward> proto_TransformRewards = data.Proto_TransformRewards;
		if (proto_TransformRewards != null && proto_TransformRewards.Count > 0)
		{
			GetItem(6).SetUIActive(true);
			GachaReward val = proto_TransformRewards[0];
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = val.ItemId,
				QualityId = 0,
				ItemConfigId = val.ItemId,
				BottomText = val.ItemCount.ToString()
			};
			ConvertItem?.Apply(parameters);
			ConvertItem?.SetBottomTextVisible(val.ItemCount > 1);
		}
		else
		{
			ConvertItem?.SetUiActive(visibility: false);
			GetItem(6).SetUIActive(!data.IsNew);
		}
		InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(num);
		int quality = 0;
		object obj = null;
		switch (itemIdType)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			GetItem(3).SetUIActive(true);
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(num);
			if (roleInfoById.HasValue)
			{
				CommonConfig instance2 = CommonConfig.Instance;
				RoleInfo value4 = roleInfoById.Value;
				obj = instance2.GetElementConfig(value4.ElementId);
				if (obj != null)
				{
					ElementInfo val2 = (ElementInfo)obj;
					UUITexture texture = GetTexture(4);
					SetTextureByPath(val2.Icon, texture);
					FColor color = FColor.FromHex(val2.ElementColor);
					((UUIItem)texture).SetColor(color);
				}
				value4 = roleInfoById.Value;
				quality = value4.QualityId;
				GetItem(5).SetUIActive(data.IsNew);
			}
			break;
		}
		default:
		{
			GetItem(3).SetUIActive(true);
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(num);
			if (weaponConfigByItemId.HasValue)
			{
				GachaConfig instance = GachaConfig.Instance;
				WeaponConf value2 = weaponConfigByItemId.Value;
				Nullable gachaWeaponTransformConfig = instance.GetGachaWeaponTransformConfig(value2.WeaponType);
				if (gachaWeaponTransformConfig.HasValue)
				{
					GachaWeaponTransform value3 = gachaWeaponTransformConfig.Value;
					SetTextureByPath(value3.WeaponTypeTexture, GetTexture(4));
				}
				quality = itemConfigData.QualityId;
				GetItem(5).SetUIActive(data.IsNew);
				GetItem(6).SetUIActive(false);
			}
			break;
		}
		}
		UpdateQuality(quality);
		value = gachaTextureInfo.Value;
		SetTextureByPath(value.GachaResultViewTexture, GetTexture(8), EUiViewName.GachaResultView);
	}

	public override void Refresh(GachaResult data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	public void RefreshShare()
	{
		GetItem(5).SetUIActive(false);
		GetItem(6).SetUIActive(false);
	}
}
