using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class KeySettingPanel : UiPanelBase
{
	public class EChildType
	{
		public const int DynamicScrollView = 0;

		public const int TemplateItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KeySettingPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KeySettingPanel keySettingPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					keySettingPanel.KeySettingRowBaseItem = new KeySettingRowBaseItem();
					keySettingPanel.DynamicScrollView = new DynamicScrollView<KeySettingRowContainerItem, KeySettingRowBaseItem, KeySettingRowData>(keySettingPanel.GetUIDynScrollViewComponent(0), keySettingPanel.GetItem(1), keySettingPanel.KeySettingRowBaseItem, keySettingPanel.OnItemCreate);
					UniTask val = keySettingPanel.DynamicScrollView.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private const int SCROLL_TO_OFFSET = 3;

	private DynamicScrollView<KeySettingRowContainerItem, KeySettingRowBaseItem, KeySettingRowData>? DynamicScrollView;

	private KeySettingRowBaseItem? KeySettingRowBaseItem;

	private Action<KeySettingRowData, KeySettingRowKeyItem, KeySettingRowContainerItem>? OnWaitInput;

	private Action<KeySettingRowData?>? OnHoverCallback;

	private Action<KeySettingRowData?>? OnUnHoverCallback;

	private KeySettingRowContainerItem? DetailEnableKeySettingRow;

	private KeySettingRowContainerItem? SelectedKeySettingRow;

	private EInputControllerType InputControllerType;

	private List<KeySettingRowData> KeySettingRowDataList = new List<KeySettingRowData>();

	private int KeySettingScrollingFlag;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDynScrollViewComponent)),
			(1, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		KeySettingRowBaseItem = null;
		DynamicScrollView = null;
		DetailEnableKeySettingRow = null;
		SelectedKeySettingRow = null;
		OnWaitInput = null;
		KeySettingScrollingFlag = 0;
	}

	private KeySettingRowContainerItem OnItemCreate(KeySettingRowData data, UUIItem uiItem, int index)
	{
		KeySettingRowContainerItem keySettingRowContainerItem = new KeySettingRowContainerItem();
		keySettingRowContainerItem.BindOnToggleStateChanged(OnToggleStateChanged);
		keySettingRowContainerItem.BindOnHover(OnHover);
		keySettingRowContainerItem.BindOnUnHover(OnUnHover);
		keySettingRowContainerItem.BindOnWaitInput(OnWaitKeyInput);
		return keySettingRowContainerItem;
	}

	private void OnToggleStateChanged(KeySettingRowContainerItem keySettingRowContainerItem, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 0)
		{
			keySettingRowContainerItem.SetDetailItemVisible(bVisible: false);
			DetailEnableKeySettingRow = null;
		}
		else
		{
			DetailEnableKeySettingRow?.SetDetailItemVisible(bVisible: false);
			DetailEnableKeySettingRow = keySettingRowContainerItem;
			DetailEnableKeySettingRow.SetDetailItemVisible(bVisible: true);
		}
	}

	private void OnHover(KeySettingRowData? keySettingRowData)
	{
		OnHoverCallback?.Invoke(keySettingRowData);
	}

	private void OnUnHover(KeySettingRowData? keySettingRowData)
	{
		OnUnHoverCallback?.Invoke(keySettingRowData);
	}

	private void OnWaitKeyInput(KeySettingRowData keySettingRowData, KeySettingRowKeyItem keySettingRowKeyItem, KeySettingRowContainerItem keySettingRowContainerItem)
	{
		OnWaitInput?.Invoke(keySettingRowData, keySettingRowKeyItem, keySettingRowContainerItem);
	}

	public void SelectKeySettingRow(KeySettingRowContainerItem? keySettingRowContainerItem = null, KeySettingRowData? selectedData = null)
	{
		SelectedKeySettingRow?.SetSelected(bSelected: false);
		SelectedKeySettingRow = keySettingRowContainerItem;
		SelectedKeySettingRow?.SetSelected(bSelected: true, selectedData);
	}

	public void BindOnWaitInput(Action<KeySettingRowData, KeySettingRowKeyItem, KeySettingRowContainerItem> onWaitInput)
	{
		OnWaitInput = onWaitInput;
	}

	public void BindOnHover(Action<KeySettingRowData?> onHoverCallback)
	{
		OnHoverCallback = onHoverCallback;
	}

	public void BindOnUnHover(Action<KeySettingRowData?> onUnHoverCallback)
	{
		OnUnHoverCallback = onUnHoverCallback;
	}

	public void Refresh(List<KeySettingRowData> keySettingRowDataList, EInputControllerType inputControllerType)
	{
		SelectKeySettingRow();
		InputControllerType = inputControllerType;
		foreach (KeySettingRowData keySettingRowData in keySettingRowDataList)
		{
			keySettingRowData.IsExpandDetail = false;
		}
		MenuModel.Instance.KeySettingInputControllerType = inputControllerType;
		DynamicScrollView?.RefreshByData(keySettingRowDataList.ToArray());
		KeySettingRowDataList = keySettingRowDataList;
		DetailEnableKeySettingRow = null;
	}

	public void RefreshRow(KeySettingRowData keySettingRowData)
	{
		int num = FindDisplayRowIndex(keySettingRowData);
		if (num >= 0)
		{
			(DynamicScrollView?.GetScrollItemFromIndex(num))?.Update(KeySettingRowDataList[num], num);
		}
	}

	private int FindDisplayRowIndex(KeySettingRowData data)
	{
		for (int i = 0; i < KeySettingRowDataList.Count; i++)
		{
			KeySettingRowData keySettingRowData = KeySettingRowDataList[i];
			if (keySettingRowData == data || (InputControllerType == EInputControllerType.Gamepad && keySettingRowData.SubRowData == data))
			{
				return i;
			}
		}
		return -1;
	}

	public KeySettingRowContainerItem? GetRowByData(KeySettingRowData data, bool needScrollTo = false)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int num = FindDisplayRowIndex(data);
		if (num < 0)
		{
			return null;
		}
		DynamicScrollView<KeySettingRowContainerItem, KeySettingRowBaseItem, KeySettingRowData> dynamicScrollView = DynamicScrollView;
		if (dynamicScrollView != null)
		{
			if (needScrollTo && KeySettingScrollingFlag == 0)
			{
				KeySettingScrollingFlag = 1;
				UniTaskExtensions.ContinueWith(dynamicScrollView.ScrollToItemIndex(num - 3), (Action)(() =>
				{
					KeySettingScrollingFlag = 2;
				}));
			}
			if (KeySettingScrollingFlag == 1)
			{
				return null;
			}
			KeySettingScrollingFlag = 0;
			dynamicScrollView.AddListenerOnItemClear(num, () =>
			{
				EventSystem.Instance.Emit(EEventName.FinishGuideStepByEvent, "MenuView");
			});
			return dynamicScrollView.GetScrollItemFromIndex(num);
		}
		return null;
	}

	public void StopScroll()
	{
		((UUIScrollViewComponent)GetUIDynScrollViewComponent(0)).StopMovement();
	}
}
