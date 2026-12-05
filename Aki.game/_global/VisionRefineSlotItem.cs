using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRefineSlotItem : UiPanelBase, IGridProxy<VisionRefineSlotItemData>
{
	private enum EComponent
	{
		ChooseTransition,
		EmptyItem,
		Icon,
		QualitySprite,
		AddVisionButton,
		RemoveButton,
		ElementItemUp,
		CostPanel,
		CostText,
		LockItem,
		MarkDeleteItem,
		WarningItem,
		ElementItemDown
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineSlotItem _003C_003E4__this;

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
			VisionRefineSlotItem visionRefineSlotItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineSlotItem.ElementItemUp = new VisionFetterSuitItem(visionRefineSlotItem.GetItem(6));
					UniTask val = visionRefineSlotItem.ElementItemUp.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val2, ref this);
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

	private VisionFetterSuitItem? ElementItemUp;

	private readonly Action<bool, int>? ClickCallBack;

	public Func<int?>? OnGetMainPropItemIdCallback;

	public Func<bool>? OnIsShouldElementItemDownCallback;

	public IScrollViewDelegate<IGridProxy<VisionRefineSlotItemData>, VisionRefineSlotItemData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public VisionRefineSlotItem(Action<bool, int>? callBack = null)
	{
		ClickCallBack = callBack;
	}

	public void Refresh(VisionRefineSlotItemData data, bool isSelected, int gridIndex)
	{
		if (data.ItemData == null)
		{
			RefreshEmpty();
		}
		else
		{
			RefreshByData(data.ItemData, data.IsConfirm, data.Cost);
		}
	}

	public UniTask RefreshAsync(VisionRefineSlotItemData data, bool isSelected, int gridIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data, isSelected, gridIndex);
		return UniTask.CompletedTask;
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object? GetKey(VisionRefineSlotItemData data, int gridIndex)
	{
		return data;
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
			(12, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickAddButton)),
			(5, new Action(OnClickRemoveButton))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		bool enable = ClickCallBack != null;
		((ULGUIBehaviour)GetUiSpriteTransition(0)).SetEnable(enable);
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void RefreshEmpty()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		GetItem(1).SetUIActive(true);
		GetItem(7).SetUIActive(false);
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
		ElementItemUp.SetUiActive(visibility: false);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	public void RefreshByData(PhantomItemData itemData, bool isConfirm, int cost)
	{
		UUITexture icon = GetTexture(2);
		UUISprite qualitySprite = GetSprite(3);
		string phantomQualityBgSprite = PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(itemData.GetQuality());
		SetSpriteByPath(phantomQualityBgSprite, qualitySprite, setSize: false, null, (bool _) =>
		{
			((UUIItem)qualitySprite).SetUIActive(true);
		});
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(itemData.GetUniqueId());
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(phantomBattleData.GetConfigId(useSkin: true));
		SetTextureByPath(itemConfigData.IconMiddle, icon, null, (bool _) =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			((UUIItem)icon).SetUIActive(true);
			GetItem(1).SetUIActive(false);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(!isConfirm);
			Nullable fetterGroupConfig = itemData.GetFetterGroupConfig();
			if (fetterGroupConfig.HasValue)
			{
				ElementItemUp.Update(fetterGroupConfig);
			}
			ElementItemUp.SetUiActive(fetterGroupConfig.HasValue);
			if (OnIsShouldElementItemDownCallback != null && OnIsShouldElementItemDownCallback() && fetterGroupConfig.HasValue)
			{
				GetItem(7).SetUIActive(false);
			}
			else
			{
				GetItem(7).SetUIActive(true);
				GetText(8).SetText(cost.ToString(), true);
			}
			if (OnGetMainPropItemIdCallback == null)
			{
				UUIItem? item = GetItem(11);
				if (item != null)
				{
					item.SetUIActive(false);
				}
			}
			else
			{
				int? num = OnGetMainPropItemIdCallback();
				if (!num.HasValue)
				{
					UUIItem? item2 = GetItem(11);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
				else
				{
					int? num2 = itemData?.GetUniqueId();
					if (num2.HasValue)
					{
						PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(num2.Value);
						if (phantomDataBase != null)
						{
							UUIItem? item3 = GetItem(11);
							if (item3 != null)
							{
								item3.SetUIActive(num == phantomDataBase.GetPhantomFirstMainProp().PhantomPropId);
							}
						}
					}
				}
			}
			if (OnIsShouldElementItemDownCallback != null && OnIsShouldElementItemDownCallback())
			{
				UUIItem? item4 = GetItem(9);
				if (item4 != null)
				{
					item4.SetUIActive(itemData.GetIsLock());
				}
				UUIItem? item5 = GetItem(10);
				if (item5 != null)
				{
					item5.SetUIActive(itemData.GetIsDeprecated());
				}
			}
			else
			{
				UUIItem? item6 = GetItem(9);
				if (item6 != null)
				{
					item6.SetUIActive(false);
				}
				UUIItem? item7 = GetItem(10);
				if (item7 != null)
				{
					item7.SetUIActive(false);
				}
			}
		});
	}

	private void OnClickAddButton()
	{
		if (ClickCallBack != null)
		{
			ClickCallBack(arg1: true, GridIndex);
		}
	}

	private void OnClickRemoveButton()
	{
		if (ClickCallBack != null)
		{
			ClickCallBack(arg1: false, GridIndex);
		}
	}

	public void SetBtnInteractive(bool interActive)
	{
		UUIButtonComponent? button = GetButton(4);
		((UUISelectableComponent)button).SetSelectionState((EUISelectableSelectionState)0);
		((UUISelectableComponent)button).SetSelfInteractive(interActive);
	}
}
