using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class KeyBaseComponent : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KeyBaseComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KeyBaseComponent keyBaseComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010a;
					}
					if (!keyBaseComponent.IsNeedLongPress)
					{
						goto IL_009a;
					}
					keyBaseComponent.PcAndGamepad = new PcAndGamepadProgressBar();
					val2 = keyBaseComponent.PcAndGamepad.Init(keyBaseComponent.GetSquareItem(), keyBaseComponent.GetCircleItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_009a;
				IL_009a:
				if (keyBaseComponent.KeyName != null && keyBaseComponent.KeyName.Length > 0)
				{
					val2 = keyBaseComponent.SetKeyIconAsync(keyBaseComponent.KeyName);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_010a;
				}
				goto IL_0111;
				IL_010a:
				val.GetResult();
				goto IL_0111;
				IL_0111:
				keyBaseComponent.SetLongPressItemVisible(keyBaseComponent.IsNeedLongPress);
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
	private struct _003CSetKeyIconAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KeyBaseComponent _003C_003E4__this;

		public string keyName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Expected Obj, but got Unknown
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KeyBaseComponent keyBaseComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0160;
				}
				UUITexture keyTexture = keyBaseComponent.GetKeyTexture();
				if (keyTexture != null && !StringUtils.IsEmpty(keyName))
				{
					InputKey key = InputSettings.Instance.GetKey(keyName);
					if (key != null)
					{
						string keyIconPath = key.GetKeyIconPath();
						if (!StringUtils.IsEmpty(keyIconPath) && !(keyIconPath == keyBaseComponent.KeyIconPath))
						{
							keyBaseComponent.KeyIconPath = keyIconPath;
							if (keyIconPath == "0")
							{
								Log.Instance.Error((ELogModule)150, (ELogAuthor)10, "读取到图片路径为0的情况", new ReadOnlySpan<(string, object)>(("keyName", (object)keyName)));
							}
							UniTaskCompletionSource promise = new UniTaskCompletionSource();
							keyBaseComponent.SetKeyIconVisible(bVisible: false);
							keyBaseComponent.SetTextureByPath(keyIconPath, keyTexture, null, (bool isSuccess) =>
							{
								((UUITextureBase)keyTexture).SetSizeFromTexture();
								promise.TrySetResult();
							});
							UniTask task = promise.Task;
							val = task.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetKeyIconAsync_003Ed__18>(ref val, ref this);
								return;
							}
							goto IL_0160;
						}
					}
				}
				goto end_IL_000e;
				IL_0160:
				val.GetResult();
				if (!keyBaseComponent.IsDestroyOrDestroying)
				{
					keyBaseComponent.SetKeyIconVisible(bVisible: true);
				}
				end_IL_000e:;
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

	private bool IsForceSetText;

	private HotKeyTypeBase? HotKeyType;

	private PcAndGamepadProgressBar? PcAndGamepad;

	private string? KeyName;

	private bool IsNeedLongPress;

	private string KeyIconPath = "";

	protected abstract UUIText GetNameText();

	protected abstract UUITexture GetKeyTexture();

	protected abstract UUIItem GetLongPressItem();

	protected abstract UUIItem GetCircleItem();

	protected abstract UUIItem GetSquareItem();

	protected abstract UUITexture GetLongPressTipTexture();

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetKeyName(string? keyName)
	{
		KeyName = keyName;
	}

	public void SetIsNeedLongPress(bool value)
	{
		IsNeedLongPress = value;
	}

	public void RefreshKeyIcon(string? keyName)
	{
		SetKeyName(keyName);
		SetKeyIcon(keyName);
	}

	public void RefreshNameText(string textId)
	{
		if (StringUtils.IsEmpty(textId))
		{
			SetNameTextVisible(bVisible: false);
			return;
		}
		if (textId == "Hide")
		{
			SetNameTextVisible(bVisible: false);
			return;
		}
		string hotKeyText = UiNavigationConfig.Instance.GetHotKeyText(textId);
		if (hotKeyText == null)
		{
			SetNameTextVisible(bVisible: false);
			return;
		}
		SetNameTextById(hotKeyText);
		SetNameTextVisible(bVisible: true);
	}

	private void SetKeyIcon(string? keyName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetKeyIconAsync(keyName);
	}

	[AsyncStateMachine(typeof(_003CSetKeyIconAsync_003Ed__18))]
	private UniTask SetKeyIconAsync(string? keyName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetKeyIconAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyName = keyName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetKeyIconAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetKeyIconVisible(bool bVisible)
	{
		UUITexture keyTexture = GetKeyTexture();
		if (keyTexture != null)
		{
			((UUIItem)keyTexture).SetUIActive(bVisible);
		}
	}

	public void SetNameTextById(string keyTextId)
	{
		if (!IsForceSetText)
		{
			UUIText nameText = GetNameText();
			if (nameText != null)
			{
				LguiUtil.Instance.SetLocalTextNew(nameText, keyTextId);
			}
		}
	}

	public void SetNameText(string keyText)
	{
		UUIText nameText = GetNameText();
		if (nameText != null)
		{
			nameText.SetText(keyText, true);
		}
	}

	public void SetNameTextForce(bool value)
	{
		IsForceSetText = value;
	}

	public bool GetIsForceSetText()
	{
		return IsForceSetText;
	}

	public void SetNameTextVisible(bool bVisible)
	{
		UUIText nameText = GetNameText();
		if (nameText != null)
		{
			((UUIItem)nameText).SetUIActive(bVisible);
		}
	}

	private void SetLongPressItemVisible(bool bVisible)
	{
		UUIItem longPressItem = GetLongPressItem();
		if (longPressItem != null && longPressItem.bIsUIActive != bVisible)
		{
			longPressItem.SetUIActive(bVisible);
		}
	}

	public void SetLongPressState(float percent)
	{
		SetLongPressPercent(percent);
		SetLongPressTipTextureActive(percent == 0f);
	}

	public void SetLongPressItemAlpha(float alpha)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(alpha);
		}
	}

	private void SetLongPressPercent(float percent)
	{
		if (PcAndGamepad != null)
		{
			PcAndGamepad.SetProgressPercent(percent);
		}
	}

	private void SetLongPressTipTextureActive(bool active)
	{
		UUITexture longPressTipTexture = GetLongPressTipTexture();
		if (longPressTipTexture != null)
		{
			((UUIItem)longPressTipTexture).SetUIActive(active);
		}
	}

	public void SetHotKeyType(HotKeyTypeBase hotKeyType)
	{
		HotKeyType = hotKeyType;
	}

	public void RefreshPcAndGamepad()
	{
		if (IsNeedLongPress)
		{
			PcAndGamepad?.RefreshProgressVisible();
		}
	}

	public override void SetActive(bool value)
	{
		base.SetActive(value);
		HotKeyType?.KeyItemNotifySetActive(value);
	}
}
