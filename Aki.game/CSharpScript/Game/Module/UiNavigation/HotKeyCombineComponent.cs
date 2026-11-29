using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class HotKeyCombineComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotKeyCombineComponent _003C_003E4__this;

		public AActor rootActor;

		private IReadOnlyList<string> _003CkeyNameList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyCombineComponent hotKeyCombineComponent = _003C_003E4__this;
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
						goto IL_0107;
					}
					_003CkeyNameList_003E5__2 = hotKeyCombineComponent.GetKeyNameList();
					val2 = hotKeyCombineComponent.CreateCurComponent(ListExtensions.GetValueOrDefault<string>(_003CkeyNameList_003E5__2, 0, string.Empty), rootActor);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				if (_003CkeyNameList_003E5__2.Count > 1)
				{
					val2 = hotKeyCombineComponent.CreateDynamicComponent(_003CkeyNameList_003E5__2[1]);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyNameList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyNameList_003E5__2 = null;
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
	private struct _003CCreateCurComponent_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotKeyCombineComponent _003C_003E4__this;

		public string keyName;

		public AActor rootActor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyCombineComponent hotKeyCombineComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					hotKeyCombineComponent.CurComponent = new IconKeyComponent();
					hotKeyCombineComponent.CurComponent.SetIsNeedLongPress(hotKeyCombineComponent.IsLongPress);
					hotKeyCombineComponent.CurComponent.SetKeyName(keyName);
					UniTask val = hotKeyCombineComponent.CurComponent.CreateThenShowByActorAsync(rootActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCurComponent_003Ed__22>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDynamicComponent_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotKeyCombineComponent _003C_003E4__this;

		public string keyName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyCombineComponent hotKeyCombineComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					hotKeyCombineComponent.DynamicKeyComponent = new DynamicKeyComponent();
					hotKeyCombineComponent.DynamicKeyComponent.SetIsNeedLongPress(hotKeyCombineComponent.IsLongPress);
					hotKeyCombineComponent.DynamicKeyComponent.SetKeyName(keyName);
					UniTask val = hotKeyCombineComponent.DynamicKeyComponent.CreateThenShowByResourceIdAsync("UiItem_HotKeyDynCombine", hotKeyCombineComponent.CurComponent?.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDynamicComponent_003Ed__23>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDynamicKeyIconAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<string> keyNameList;

		public HotKeyCombineComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyCombineComponent hotKeyCombineComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (keyNameList.Count > 1)
				{
					if (hotKeyCombineComponent.DynamicKeyComponent == null)
					{
						UniTask val2 = hotKeyCombineComponent.CreateDynamicComponent(keyNameList[1]);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDynamicKeyIconAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
					goto IL_0094;
				}
				hotKeyCombineComponent.DynamicKeyComponent?.SetActive(visibility: false);
				goto end_IL_000e;
				IL_0094:
				hotKeyCombineComponent.DynamicKeyComponent?.SetActive(visibility: true);
				hotKeyCombineComponent.DynamicKeyComponent?.RefreshKeyIcon(keyNameList[1]);
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
				goto IL_0094;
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

	protected IconKeyComponent? CurComponent;

	protected DynamicKeyComponent? DynamicKeyComponent;

	protected bool IsLongPress;

	protected bool NeedRefreshKeyName = true;

	protected Nullable Config;

	[AsyncStateMachine(typeof(_003CBeforeStartAsync_003Ed__5))]
	public UniTask BeforeStartAsync(AActor rootActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetConfig(HotKeyMap config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void SetIsNeedLongPress(bool value)
	{
		IsLongPress = value;
	}

	public void SetNeedRefreshKeyName(bool value)
	{
		NeedRefreshKeyName = value;
	}

	public void RefreshKeyIcon()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<string> keyNameList = GetKeyNameList();
		CurComponent?.RefreshKeyIcon((keyNameList.Count > 0) ? keyNameList[0] : null);
		CurComponent?.SetActive(true);
		UniTaskExtensions.Forget(RefreshDynamicKeyIconAsync(keyNameList));
	}

	public void RefreshKeyIconWithoutActive()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<string> keyNameList = GetKeyNameList();
		CurComponent?.RefreshKeyIcon(ListExtensions.GetValueOrDefault<string>(keyNameList, 0, string.Empty));
		UniTaskExtensions.Forget(RefreshDynamicKeyIconAsync(keyNameList));
	}

	public void SetVisible(bool value)
	{
		CurComponent?.SetActive(value);
		if (DynamicKeyComponent != null)
		{
			DynamicKeyComponent.SetActive(value);
		}
	}

	public void RefreshNameText(string textId)
	{
		DynamicKeyComponent? dynamicKeyComponent = DynamicKeyComponent;
		if (dynamicKeyComponent != null && dynamicKeyComponent.IsShowOrShowing)
		{
			DynamicKeyComponent?.RefreshNameText(textId);
			CurComponent?.RefreshNameText("");
		}
		else
		{
			CurComponent?.RefreshNameText(textId);
		}
	}

	public bool GetIsForceSetText()
	{
		return CurComponent?.GetIsForceSetText() ?? false;
	}

	public void RefreshPcAndGamepad()
	{
		CurComponent?.RefreshPcAndGamepad();
		if (DynamicKeyComponent != null)
		{
			DynamicKeyComponent.RefreshPcAndGamepad();
		}
	}

	public void SetNameText(string keyText)
	{
		DynamicKeyComponent? dynamicKeyComponent = DynamicKeyComponent;
		if (dynamicKeyComponent != null && dynamicKeyComponent.IsShowOrShowing)
		{
			DynamicKeyComponent?.SetNameText(keyText);
			CurComponent?.SetNameText("");
		}
		else
		{
			CurComponent?.SetNameText(keyText);
		}
	}

	public void SetNameTextForce(bool value)
	{
		CurComponent?.SetNameTextForce(value);
	}

	public void SetHotKeyType(HotKeyTypeBase hotKeyType)
	{
		CurComponent?.SetHotKeyType(hotKeyType);
	}

	public AActor? GetRootActor()
	{
		return CurComponent?.GetRootActor();
	}

	public void SetLongPressState(float percent)
	{
		CurComponent?.SetLongPressState(percent);
		if (DynamicKeyComponent != null)
		{
			DynamicKeyComponent.SetLongPressState(percent);
		}
	}

	public void SetLongPressItemAlpha(float alpha)
	{
		CurComponent?.SetLongPressItemAlpha(alpha);
		if (DynamicKeyComponent != null)
		{
			DynamicKeyComponent.SetLongPressItemAlpha(alpha);
		}
	}

	private IReadOnlyList<string> GetKeyNameList()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!NeedRefreshKeyName)
		{
			return new _003C_003Ez__ReadOnlySingleElementList<string>("");
		}
		if (!Config.HasValue)
		{
			return new _003C_003Ez__ReadOnlySingleElementList<string>("");
		}
		return UiNavigationUtil.GetKeyNameListByConfig(Config.Value);
	}

	[AsyncStateMachine(typeof(_003CCreateCurComponent_003Ed__22))]
	private UniTask CreateCurComponent(string keyName, AActor rootActor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCurComponent_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyName = keyName;
		obj.rootActor = rootActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCurComponent_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDynamicComponent_003Ed__23))]
	private UniTask CreateDynamicComponent(string keyName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDynamicComponent_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyName = keyName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDynamicComponent_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshDynamicKeyIconAsync_003Ed__24))]
	private UniTask RefreshDynamicKeyIconAsync(IReadOnlyList<string> keyNameList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDynamicKeyIconAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyNameList = keyNameList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDynamicKeyIconAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
