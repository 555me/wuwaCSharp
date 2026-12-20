using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InputMultiKeyItem(bool bListenPlatformChanged = true, bool bListenKeyChanged = true, string? uniqueId = null) : UiPanelBase
{
	private class EChildType
	{
		public const int AddText = 0;

		public const int KeyItem1 = 1;

		public const int KeyItem2 = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InputMultiKeyItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InputMultiKeyItem inputMultiKeyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					inputMultiKeyItem.OneInputKeyItem = new InputKeyItem((inputMultiKeyItem.uniqueId != null) ? (inputMultiKeyItem.uniqueId + "_1") : null);
					inputMultiKeyItem.TwoInputKeyItem = new InputKeyItem((inputMultiKeyItem.uniqueId != null) ? (inputMultiKeyItem.uniqueId + "_2") : null);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						inputMultiKeyItem.OneInputKeyItem.CreateByActorAsync(((UActorComponent)inputMultiKeyItem.GetItem(1)).GetOwner(), true),
						inputMultiKeyItem.TwoInputKeyItem.CreateByActorAsync(((UActorComponent)inputMultiKeyItem.GetItem(2)).GetOwner(), true)
					});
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

	private InputKeyItem? OneInputKeyItem;

	private InputKeyItem? TwoInputKeyItem;

	private InputKeyDisplayData? InputKeyDisplayData;

	private InputActionOrAxisKeyItem? ActionOrAxisKeyItem;

	private bool HideMainKey;

	private bool IsEnable;

	private int KeyLength;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		InputKeyDisplayData = new InputKeyDisplayData();
	}

	protected override void OnBeforeDestroy()
	{
		InputKeyDisplayData?.Reset();
		OneInputKeyItem = null;
		TwoInputKeyItem = null;
	}

	protected override void OnBeforeShow()
	{
		if (bListenPlatformChanged)
		{
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		}
		if (bListenKeyChanged)
		{
			InputActionKeyChangeBatch.AddDisplayListener(OnActionKeyChanged);
			EventSystem.Instance.Add(EEventName.OnActionKeysChangedBatch, (Delegate)new Action<InputActionKeysChangedBatch>(OnActionKeysChangedBatch));
			EventSystem.Instance.Add(EEventName.OnAxisKeyChanged, (Delegate)new Action<string>(OnAxisKeyChanged));
		}
		if (ActionOrAxisKeyItem != null)
		{
			RefreshByActionOrAxisInternal(ActionOrAxisKeyItem);
		}
	}

	protected override void OnAfterHide()
	{
		if (bListenPlatformChanged)
		{
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		}
		if (bListenKeyChanged)
		{
			InputActionKeyChangeBatch.RemoveDisplayListener(OnActionKeyChanged);
			EventSystem.Instance.Remove(EEventName.OnActionKeysChangedBatch, (Delegate)new Action<InputActionKeysChangedBatch>(OnActionKeysChangedBatch));
			EventSystem.Instance.Remove(EEventName.OnAxisKeyChanged, (Delegate)new Action<string>(OnAxisKeyChanged));
		}
	}

	private void InputControllerChange(EInputControllerType eInputControllerType, EInputControllerType inputControllerType)
	{
		if (ActionOrAxisKeyItem != null)
		{
			RefreshByActionOrAxisInternal(ActionOrAxisKeyItem);
		}
	}

	private void OnActionKeysChangedBatch(InputActionKeysChangedBatch batch)
	{
		string actionName = ActionOrAxisKeyItem?.ActionOrAxisName;
		if (batch.Contains(actionName))
		{
			OnActionKeyChanged(actionName);
		}
	}

	private void OnActionKeyChanged(string actionName)
	{
		if (ActionOrAxisKeyItem != null && !(ActionOrAxisKeyItem.ActionOrAxisName != actionName))
		{
			RefreshByActionOrAxisInternal(ActionOrAxisKeyItem);
		}
	}

	private void OnAxisKeyChanged(string axisName)
	{
		if (ActionOrAxisKeyItem != null && !(ActionOrAxisKeyItem.ActionOrAxisName != axisName))
		{
			RefreshByActionOrAxisInternal(ActionOrAxisKeyItem);
		}
	}

	public void RefreshByKeyList(InputKeyItemData singleInputKeyItemData, InputKeyItemData? doubleInputKeyItem = null)
	{
		RefreshByKeyListInternal(singleInputKeyItemData, doubleInputKeyItem);
		ActionOrAxisKeyItem = null;
	}

	private void RefreshByKeyListInternal(InputKeyItemData singleInputKeyItemData, InputKeyItemData? doubleInputKeyItem = null, string? linkString = null)
	{
		if (singleInputKeyItemData != null)
		{
			OneInputKeyItem?.Refresh(singleInputKeyItemData);
			OneInputKeyItem?.SetActive(visibility: true);
			KeyLength = 1;
		}
		UUIText text = GetText(0);
		if (doubleInputKeyItem != null)
		{
			TwoInputKeyItem?.Refresh(doubleInputKeyItem);
			TwoInputKeyItem?.SetActive(visibility: true);
			text.SetText(linkString ?? "+", true);
			((UUIItem)text).SetUIActive(true);
			KeyLength = 2;
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
			TwoInputKeyItem?.SetActive(visibility: false);
		}
	}

	public void RefreshByKey(InputKeyItemData inputKeyItemData)
	{
		RefreshByKeyInternal(inputKeyItemData);
		ActionOrAxisKeyItem = null;
	}

	private void RefreshByKeyInternal(InputKeyItemData inputKeyItemData)
	{
		OneInputKeyItem?.Refresh(inputKeyItemData);
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		TwoInputKeyItem?.SetActive(visibility: false);
		KeyLength = 1;
	}

	public void RefreshByActionOrAxis(InputActionOrAxisKeyItem actionOrAxisKeyItem, bool hideMainKey = false)
	{
		ActionOrAxisKeyItem = actionOrAxisKeyItem;
		HideMainKey = hideMainKey;
		RefreshByActionOrAxisInternal(actionOrAxisKeyItem);
	}

	private void RefreshByActionOrAxisInternal(InputActionOrAxisKeyItem actionOrAxisKeyItem)
	{
		if (InputKeyDisplayData == null || RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return;
		}
		string actionOrAxisName = actionOrAxisKeyItem.ActionOrAxisName;
		InputKeyDisplayData.Reset();
		bool flag = InputSettingsManager.Instance.GetActionKeyDisplayData(InputKeyDisplayData, actionOrAxisName);
		if (!flag)
		{
			flag = InputSettingsManager.Instance.GetAxisKeyDisplayData(InputKeyDisplayData, actionOrAxisName);
		}
		if (!flag)
		{
			OneInputKeyItem?.SetActive(visibility: false);
			TwoInputKeyItem?.SetActive(visibility: false);
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			KeyLength = 0;
			return;
		}
		int valueOrDefault = actionOrAxisKeyItem.Index.GetValueOrDefault();
		string[] displayKeyNameList = InputKeyDisplayData.GetDisplayKeyNameList(valueOrDefault);
		if (displayKeyNameList == null || displayKeyNameList.Length == 0 || (HideMainKey && displayKeyNameList.Length == 1))
		{
			OneInputKeyItem?.SetActive(visibility: false);
			TwoInputKeyItem?.SetActive(visibility: false);
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			KeyLength = 0;
		}
		else if (displayKeyNameList.Length == 1)
		{
			KeyLength = 1;
			InputKeyItemData singleInputKeyItemData = new InputKeyItemData
			{
				KeyName = displayKeyNameList[0],
				IsLongPressDisable = actionOrAxisKeyItem.IsLongPressDisable,
				LongPressTime = actionOrAxisKeyItem.LongPressTime,
				DelayPressTime = actionOrAxisKeyItem.DelayPressTime,
				IsLongPressProcessVisible = actionOrAxisKeyItem.IsLongPressProcessVisible,
				IsShowLongPressWhenPress = actionOrAxisKeyItem.IsShowLongPressWhenPress,
				IsShowLongPressWhenRelease = actionOrAxisKeyItem.IsShowLongPressWhenRelease,
				IsTextArrowVisible = actionOrAxisKeyItem.IsTextArrowVisible,
				IsUpArrowVisible = actionOrAxisKeyItem.IsUpArrowVisible,
				IsDownArrowVisible = actionOrAxisKeyItem.IsDownArrowVisible,
				IsShowTextArrowWhenPress = actionOrAxisKeyItem.IsShowTextArrowWhenPress,
				IsShowTextArrowWhenRelease = actionOrAxisKeyItem.IsShowTextArrowWhenRelease,
				DescriptionId = actionOrAxisKeyItem.DescriptionId,
				DescriptionText = actionOrAxisKeyItem.DescriptionText
			};
			RefreshByKeyListInternal(singleInputKeyItemData);
		}
		else if (displayKeyNameList.Length == 2)
		{
			KeyLength = 2;
			InputKeyItemData singleInputKeyItemData2 = new InputKeyItemData
			{
				KeyName = displayKeyNameList[0]
			};
			InputKeyItemData inputKeyItemData = new InputKeyItemData
			{
				KeyName = displayKeyNameList[1],
				LongPressTime = actionOrAxisKeyItem.LongPressTime,
				IsLongPressProcessVisible = actionOrAxisKeyItem.IsLongPressProcessVisible,
				IsShowLongPressWhenPress = actionOrAxisKeyItem.IsShowLongPressWhenPress,
				IsShowLongPressWhenRelease = actionOrAxisKeyItem.IsShowLongPressWhenRelease,
				IsTextArrowVisible = actionOrAxisKeyItem.IsTextArrowVisible,
				IsUpArrowVisible = actionOrAxisKeyItem.IsUpArrowVisible,
				IsDownArrowVisible = actionOrAxisKeyItem.IsDownArrowVisible,
				IsShowTextArrowWhenPress = actionOrAxisKeyItem.IsShowTextArrowWhenPress,
				IsShowTextArrowWhenRelease = actionOrAxisKeyItem.IsShowTextArrowWhenRelease,
				DescriptionId = actionOrAxisKeyItem.DescriptionId,
				DescriptionText = actionOrAxisKeyItem.DescriptionText
			};
			if (HideMainKey)
			{
				RefreshByKeyListInternal(inputKeyItemData);
			}
			else
			{
				RefreshByKeyListInternal(singleInputKeyItemData2, inputKeyItemData, actionOrAxisKeyItem.LinkString);
			}
		}
	}

	public void SetEnable(bool bEnable, bool bForce = false)
	{
		if (IsEnable != bEnable || bForce)
		{
			if (bEnable)
			{
				RootItem.SetAlpha(1f);
			}
			else
			{
				RootItem.SetAlpha(0.2f);
			}
			IsEnable = bEnable;
		}
	}

	public void SetLongPressDisable(bool bDisable)
	{
		if (ActionOrAxisKeyItem != null)
		{
			ActionOrAxisKeyItem.IsLongPressDisable = bDisable;
		}
		OneInputKeyItem?.SetLongPressDisable(bDisable);
		TwoInputKeyItem?.SetLongPressDisable(bDisable);
	}

	public void SetLongPressTime(float time)
	{
		OneInputKeyItem?.SetLongPressTime(time);
		TwoInputKeyItem?.SetLongPressTime(time);
		if (ActionOrAxisKeyItem != null)
		{
			ActionOrAxisKeyItem.LongPressTime = time;
		}
	}

	public void ResetLongPress()
	{
		OneInputKeyItem?.ResetLongPress();
		TwoInputKeyItem?.ResetLongPress();
	}

	public void SetDisableBySingleKeyList(IReadOnlyList<string> keyNameList)
	{
		if (KeyLength != 1)
		{
			SetEnable(bEnable: true);
			return;
		}
		string text = OneInputKeyItem?.GetKeyName();
		if (string.IsNullOrEmpty(text))
		{
			SetEnable(bEnable: true);
			return;
		}
		bool flag = false;
		for (int i = 0; i < keyNameList.Count; i++)
		{
			if (keyNameList[i] == text)
			{
				flag = true;
				break;
			}
		}
		SetEnable(!flag);
	}

	public int GetKeyLength()
	{
		return KeyLength;
	}
}
