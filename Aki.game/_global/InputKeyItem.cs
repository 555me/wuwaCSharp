using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InputKeyItem : UiPanelBase
{
	private class EChildType
	{
		public const int KeyTexture = 0;

		public const int LongPressItem = 1;

		public const int CircleLongPressItem = 2;

		public const int SquareLongPressItem = 3;

		public const int DescriptionText = 4;

		public const int TextArrowTexture = 5;

		public const int UpArrowTexture = 6;

		public const int DownArrowTexture = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InputKeyItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InputKeyItem inputKeyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					inputKeyItem.LongPressProgressBar = new PcAndGamepadProgressBar();
					UniTask val = inputKeyItem.LongPressProgressBar.Init(inputKeyItem.GetItem(3), inputKeyItem.GetItem(2));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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

	private string? KeyName;

	private string? CurrentDisplayKeyName;

	private string? CurrentKeyIconPath;

	private float? LongPressTime;

	private float? DelayLongPressTime;

	private bool IsShowLongPressWhenPress;

	private bool IsShowLongPressWhenRelease;

	private bool IsShowTextArrowWhenPress;

	private bool IsShowTextArrowWhenRelease;

	private PcAndGamepadProgressBar? LongPressProgressBar;

	private TimerHandle? LongPressTimerId;

	private float CurrentPressTime;

	private bool IsEnable;

	private TimerHandle? DelayPressTimerHandle;

	private bool IsLongPressDisable;

	public readonly string? UniqueId;

	public InputKeyItem(string? uniqueId = null)
	{
		UniqueId = uniqueId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (!EventSystem.Instance.Has(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey)))
		{
			EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		}
	}

	protected override void OnAfterHide()
	{
		if (EventSystem.Instance.Has(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey)))
		{
			EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		}
	}

	protected override void OnBeforeDestroy()
	{
		LongPressProgressBar = null;
		DeactivateLongPress();
	}

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		if (IsLongPressDisable || !LongPressTime.HasValue || LongPressTime <= 0f || string.IsNullOrEmpty(KeyName))
		{
			return;
		}
		string text = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
		if (KeyName != text)
		{
			return;
		}
		if (bPress)
		{
			if (DelayLongPressTime.HasValue && DelayLongPressTime > 0f)
			{
				DelayPressTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					Press();
				}), DelayLongPressTime.Value, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				Press();
			}
		}
		else
		{
			Release();
		}
	}

	private void Press()
	{
		if (IsShowLongPressWhenPress)
		{
			ActivateLongPress();
		}
		SetLongPressProgressVisible(IsShowLongPressWhenPress);
		SetTextArrowVisible(IsShowTextArrowWhenPress);
	}

	private void Release()
	{
		DeactivateLongPress();
		SetLongPressProgressVisible(IsShowLongPressWhenRelease);
		SetTextArrowVisible(IsShowTextArrowWhenRelease);
	}

	private void RemoveDelayPressTimer()
	{
		if (DelayPressTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(DelayPressTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayPressTimerHandle);
		}
	}

	public void Refresh(InputKeyItemData data)
	{
		KeyName = data.KeyName;
		IsLongPressDisable = data.IsLongPressDisable == true;
		LongPressTime = data.LongPressTime;
		DelayLongPressTime = data.DelayPressTime;
		IsShowLongPressWhenPress = data.IsShowLongPressWhenPress == true;
		IsShowLongPressWhenRelease = data.IsShowLongPressWhenRelease == true;
		IsShowTextArrowWhenPress = data.IsShowTextArrowWhenPress == true;
		IsShowTextArrowWhenRelease = data.IsShowTextArrowWhenRelease == true;
		bool valueOrDefault = data.IsLongPressProcessVisible == true;
		bool valueOrDefault2 = data.IsTextArrowVisible == true;
		bool valueOrDefault3 = data.IsUpArrowVisible == true;
		bool valueOrDefault4 = data.IsDownArrowVisible == true;
		string descriptionId = data.DescriptionId;
		SetKeyTexture(KeyName);
		SetTextArrowVisible(valueOrDefault2);
		SetUpArrowVisible(valueOrDefault3);
		SetDownArrowVisible(valueOrDefault4);
		SetDescription(descriptionId, data.DescriptionText);
		DeactivateLongPress();
		SetLongPressProgressVisible(valueOrDefault);
		if (valueOrDefault)
		{
			SetLongPressPercent(0f);
		}
	}

	public void SetLongPressDisable(bool bDisable)
	{
		IsLongPressDisable = bDisable;
	}

	public void SetKeyTexture(string keyName)
	{
		string keyIconPath = InputSettings.Instance.GetKeyIconPath(keyName);
		if (CurrentDisplayKeyName == keyName && CurrentKeyIconPath == keyIconPath)
		{
			return;
		}
		CurrentDisplayKeyName = keyName;
		CurrentKeyIconPath = keyIconPath;
		UUITexture keyTexture = GetTexture(0);
		if (!string.IsNullOrEmpty(keyIconPath))
		{
			SetTextureByPath(keyIconPath, keyTexture, null, (bool _) =>
			{
				UUITexture val2 = keyTexture;
				if (val2 != null)
				{
					((UUITextureBase)val2).SetSizeFromTexture();
				}
				UUITexture val3 = keyTexture;
				if (val3 != null)
				{
					((UUIItem)val3).SetUIActive(true);
				}
			});
		}
		else
		{
			UUITexture val = keyTexture;
			if (val != null)
			{
				((UUIItem)val).SetUIActive(false);
			}
		}
	}

	public void SetLongPressTime(float time)
	{
		LongPressTime = time;
	}

	public void SetLongPressPercent(float percent)
	{
		LongPressProgressBar?.SetPercent(Math.Min(percent, 1f));
	}

	public void SetLongPressProgressVisible(bool bVisible)
	{
		LongPressProgressBar?.SetProgressVisible(bVisible);
	}

	public void SetTextArrowVisible(bool bVisible)
	{
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(bVisible);
		}
	}

	public void SetUpArrowVisible(bool bVisible)
	{
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(bVisible);
		}
	}

	public void SetDownArrowVisible(bool bVisible)
	{
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(bVisible);
		}
	}

	public void SetDescription(string? descriptionId, string? text = null)
	{
		UUIText text2 = GetText(4);
		if (text != null)
		{
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(!string.IsNullOrEmpty(text));
			}
		}
		else if (!string.IsNullOrEmpty(descriptionId))
		{
			LguiUtil.Instance.SetLocalTextNew(text2, descriptionId);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
		}
		else if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
	}

	private void ActivateLongPress()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		CurrentPressTime = 0f;
		LongPressTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnLongPressRefresh, 20f, 1f, (Stat)null, (string)null, true);
	}

	public void DeactivateLongPress()
	{
		if (LongPressTimerId != null && TimerSystem.GameplayTimeInstance.Has(LongPressTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(LongPressTimerId);
			LongPressTimerId = null;
		}
		CurrentPressTime = 0f;
		RemoveDelayPressTimer();
	}

	public void ResetLongPress()
	{
		DeactivateLongPress();
		SetLongPressPercent(0f);
		SetLongPressProgressVisible(bVisible: false);
	}

	private void OnLongPressRefresh(float _)
	{
		if (LongPressTime.HasValue && !(LongPressTime <= 0f))
		{
			float longPressPercent = CurrentPressTime / LongPressTime.Value;
			SetLongPressPercent(longPressPercent);
			CurrentPressTime += 20f;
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

	public string? GetKeyName()
	{
		return KeyName;
	}
}
