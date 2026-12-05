using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRecoverySlotItem : UiPanelBase
{
	private enum EComponent
	{
		ChooseTransition,
		EmptyItem,
		Icon,
		QualitySprite,
		AddVisionButton,
		RemoveVisionButton,
		VisionElementItem,
		CostPanel,
		CostText,
		PanelLock,
		PanelDeprecate
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRecoverySlotItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRecoverySlotItem visionRecoverySlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRecoverySlotItem.VisionElementItem = new VisionFetterSuitItem(visionRecoverySlotItem.GetItem(6));
					UniTask val = visionRecoverySlotItem.VisionElementItem.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private PhantomItemData? VisionData;

	private VisionFetterSuitItem? VisionElementItem;

	private readonly Action<bool, PhantomItemData?>? ClickCallBack;

	private readonly bool ShowRemoveBtn;

	public VisionRecoverySlotItem(Action<bool, PhantomItemData?>? callBack = null, bool showRemoveBtn = true)
	{
		ClickCallBack = callBack;
		ShowRemoveBtn = showRemoveBtn;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(0, typeof(UUISpriteTransition)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickAddButton)),
			(5, new Action(OnClickRemoveButton))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshUi(VisionData);
		bool enable = ClickCallBack != null;
		((ULGUIBehaviour)GetUiSpriteTransition(0)).SetEnable(enable);
		GetItem(7).SetUIActive(false);
		OnAddEvent();
	}

	protected override void OnBeforeDestroy()
	{
		OnRemoveEvent();
	}

	private void OnAddEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnFuncValueChange);
	}

	private void OnRemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnFuncValueChange));
	}

	public void RefreshUi(PhantomItemData? data)
	{
		VisionData = data;
		if (data == null)
		{
			RefreshEmpty();
		}
		else
		{
			RefreshByData(data);
		}
	}

	public void RefreshEmpty()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		GetItem(1).SetUIActive(true);
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
		VisionElementItem.SetUiActive(visibility: false);
		GetItem(7).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(10).SetUIActive(false);
	}

	public void RefreshByData(PhantomItemData data)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		UUITexture icon = GetTexture(2);
		UUISprite qualitySprite = GetSprite(3);
		string phantomQualityBgSprite = PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(data.GetQuality());
		SetSpriteByPath(phantomQualityBgSprite, qualitySprite, setSize: false, null, (bool _) =>
		{
			((UUIItem)qualitySprite).SetUIActive(true);
		});
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(data.GetUniqueId());
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(phantomBattleData.GetConfigId(useSkin: true));
		SetTextureByPath(itemConfigData.IconMiddle, icon, null, (bool _) =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			((UUIItem)icon).SetUIActive(true);
			GetItem(1).SetUIActive(false);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(ShowRemoveBtn);
			Nullable fetterGroupConfig = data.GetFetterGroupConfig();
			if (fetterGroupConfig.HasValue)
			{
				VisionElementItem.Update(fetterGroupConfig);
			}
			VisionElementItem.SetUiActive(!ShowRemoveBtn && fetterGroupConfig.HasValue);
		});
		PhantomItem value = data.GetConfig().As<PhantomItem>().Value;
		int rarity = value.Rarity;
		PhantomRarity value2 = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
		int cost = value2.Cost;
		GetItem(7).SetUIActive(true);
		GetText(8).SetText(cost.ToString(), true);
		RefreshLockAndDeprecate();
	}

	private void RefreshLockAndDeprecate()
	{
		AttributeItemData attributeItemData = ((VisionData != null) ? InventoryModel.Instance.GetAttributeItemData(VisionData.GetUniqueId()) : null);
		if (attributeItemData == null)
		{
			GetItem(9).SetUIActive(false);
			GetItem(10).SetUIActive(false);
		}
		else
		{
			GetItem(9).SetUIActive(attributeItemData.GetIsLock());
			GetItem(10).SetUIActive(attributeItemData.GetIsDeprecated());
		}
	}

	private void OnClickAddButton()
	{
		if (ClickCallBack != null)
		{
			ClickCallBack(arg1: true, VisionData);
		}
	}

	private void OnClickRemoveButton()
	{
		if (ClickCallBack != null)
		{
			ClickCallBack(arg1: false, VisionData);
		}
	}

	private void OnFuncValueChange(int uniqueId)
	{
		if (VisionData != null && VisionData.GetUniqueId() == uniqueId)
		{
			RefreshLockAndDeprecate();
		}
	}
}
