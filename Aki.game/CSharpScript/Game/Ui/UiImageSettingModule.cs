using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiImageSettingModule : UiResourceLoadModule
{
	private abstract class PendingUiTransitionLoad
	{
		public int ResourceId = -1;

		public int[] StateKeys = Array.Empty<int>();

		public int MaxStateKey;

		public bool Cancelled;

		public void CancelLoad()
		{
			if (!Cancelled)
			{
				Cancelled = true;
				if (ResourceId != -1)
				{
					CancelResource();
				}
			}
		}

		protected abstract void CancelResource();
	}

	private sealed class PendingSpriteLoad : PendingUiTransitionLoad
	{
		protected override void CancelResource()
		{
			LguiSpriteManager.Instance.CancelAsyncLoad(ResourceId);
		}
	}

	private sealed class PendingTextureLoad : PendingUiTransitionLoad
	{
		protected override void CancelResource()
		{
			ResourceSystem.Instance.CancelAsyncLoad(ResourceId);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadUiSpriteTransitionAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ULGUISpriteData_BaseObject> _003C_003Et__builder;

		public UiImageSettingModule _003C_003E4__this;

		public UObject transition;

		public int[] stateKeys;

		public int maxStateKey;

		public string path;

		private Awaiter<ULGUISpriteData_BaseObject?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			ULGUISpriteData_BaseObject result;
			try
			{
				Awaiter<ULGUISpriteData_BaseObject> val;
				if (num != 0)
				{
					UiImageSettingModule uiImageSettingModule2 = _003C_003E4__this;
					UObject transition = this.transition;
					uiImageSettingModule.CancelConflictingUiTransitionLoads(transition, stateKeys, maxStateKey);
					UniTaskCompletionSource<ULGUISpriteData_BaseObject?> customPromise = new UniTaskCompletionSource<ULGUISpriteData_BaseObject>();
					PendingSpriteLoad pending = new PendingSpriteLoad
					{
						StateKeys = stateKeys,
						MaxStateKey = maxStateKey
					};
					uiImageSettingModule.AddPendingUiTransitionLoad(transition, pending);
					pending.ResourceId = LguiSpriteManager.Instance.LoadAsync(path, (ULGUISpriteData_BaseObject? spriteData) =>
					{
						uiImageSettingModule2.RemovePendingUiTransitionLoad(transition, pending);
						if (pending.Cancelled)
						{
							customPromise.TrySetResult((ULGUISpriteData_BaseObject)null);
						}
						else
						{
							customPromise.TrySetResult(spriteData);
						}
					}, 102);
					val = customPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULGUISpriteData_BaseObject>, _003CLoadUiSpriteTransitionAsync_003Ed__28>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLoadUiTextureTransitionAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UTexture> _003C_003Et__builder;

		public UiImageSettingModule _003C_003E4__this;

		public UObject transition;

		public int[] stateKeys;

		public int maxStateKey;

		public string path;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			UTexture result;
			try
			{
				Awaiter<UTexture> val;
				if (num != 0)
				{
					UiImageSettingModule uiImageSettingModule2 = _003C_003E4__this;
					UObject transition = this.transition;
					uiImageSettingModule.CancelConflictingUiTransitionLoads(transition, stateKeys, maxStateKey);
					UniTaskCompletionSource<UTexture?> customPromise = new UniTaskCompletionSource<UTexture>();
					PendingTextureLoad pending = new PendingTextureLoad
					{
						StateKeys = stateKeys,
						MaxStateKey = maxStateKey
					};
					uiImageSettingModule.AddPendingUiTransitionLoad(transition, pending);
					pending.ResourceId = ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? texture, string _) =>
					{
						uiImageSettingModule2.RemovePendingUiTransitionLoad(transition, pending);
						if (pending.Cancelled)
						{
							customPromise.TrySetResult((UTexture)null);
						}
						else
						{
							customPromise.TrySetResult(texture);
						}
					}), 102, "js_undefined");
					val = customPromise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CLoadUiTextureTransitionAsync_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CSetExtendToggleSpriteTransitionByPath_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIExtendToggleSpriteTransition uiExtendToggleSpriteTransition;

		public EToggleTransitionState[] stateList;

		public UiImageSettingModule _003C_003E4__this;

		public string path;

		private EToggleTransitionState[] _003Cstates_003E5__2;

		private Awaiter<ULGUISpriteData_BaseObject?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter<ULGUISpriteData_BaseObject> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				}
				if (GlobalData.World != null && uiExtendToggleSpriteTransition != null && ((UnrealObject)uiExtendToggleSpriteTransition).IsValid())
				{
					_003Cstates_003E5__2 = stateList ?? new EToggleTransitionState[1] { (EToggleTransitionState)9 };
					int[] array = uiImageSettingModule.ToToggleStateKeys(_003Cstates_003E5__2);
					ULGUISpriteData_BaseObject val2 = uiImageSettingModule.TryGetSpriteFromAtlasManager(path);
					if (val2 == null)
					{
						val = uiImageSettingModule.LoadUiSpriteTransitionAsync((UObject)(object)uiExtendToggleSpriteTransition, path, array, 9).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULGUISpriteData_BaseObject>, _003CSetExtendToggleSpriteTransitionByPath_003Ed__27>(ref val, ref this);
							return;
						}
						goto IL_0121;
					}
					uiImageSettingModule.CancelConflictingUiTransitionLoads((UObject)(object)uiExtendToggleSpriteTransition, array, 9);
					EToggleTransitionState[] array2 = _003Cstates_003E5__2;
					foreach (EToggleTransitionState state in array2)
					{
						uiImageSettingModule.SetExtendToggleSpriteTransitionBySprite(val2, uiExtendToggleSpriteTransition, state);
					}
				}
				goto end_IL_000e;
				IL_0121:
				ULGUISpriteData_BaseObject result = val.GetResult();
				if (result != null && ((UnrealObject)uiExtendToggleSpriteTransition).IsValid())
				{
					EToggleTransitionState[] array2 = _003Cstates_003E5__2;
					foreach (EToggleTransitionState state2 in array2)
					{
						uiImageSettingModule.SetExtendToggleSpriteTransitionBySprite(result, uiExtendToggleSpriteTransition, state2);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cstates_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cstates_003E5__2 = null;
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
	private struct _003CSetExtendToggleTextureTransitionByPath_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIExtendToggleTextureTransition uiExtendToggleTextureTransition;

		public UiImageSettingModule _003C_003E4__this;

		public string path;

		public EToggleTransitionState state;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Invalid comparison between Unknown and I4
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected I4, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				}
				if (GlobalData.World != null && uiExtendToggleTextureTransition != null && ((UnrealObject)uiExtendToggleTextureTransition).IsValid())
				{
					val = uiImageSettingModule.LoadUiTextureTransitionAsync((UObject)(object)uiExtendToggleTextureTransition, path, new int[1] { (int)state }, 9).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CSetExtendToggleTextureTransitionByPath_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_00ac;
				}
				goto end_IL_000e;
				IL_00ac:
				UTexture result = val.GetResult();
				if (result != null && ((UnrealObject)uiExtendToggleTextureTransition).IsValid())
				{
					if ((int)state == 9)
					{
						uiExtendToggleTextureTransition.SetAllTransitionStateTexture(result);
					}
					else
					{
						uiExtendToggleTextureTransition.SetTargetStateTexture(state, result, false);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetExtendToggleTextureTransitionGroupByPath_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIExtendToggleTextureTransition uiExtendToggleTextureTransition;

		public UiImageSettingModule _003C_003E4__this;

		public string path;

		public EToggleTransitionState[] states;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				}
				if (GlobalData.World != null && uiExtendToggleTextureTransition != null && ((UnrealObject)uiExtendToggleTextureTransition).IsValid())
				{
					val = uiImageSettingModule.LoadUiTextureTransitionAsync((UObject)(object)uiExtendToggleTextureTransition, path, uiImageSettingModule.ToToggleStateKeys(states), 9).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CSetExtendToggleTextureTransitionGroupByPath_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00ac;
				}
				goto end_IL_000e;
				IL_00ac:
				UTexture result = val.GetResult();
				if (result != null && ((UnrealObject)uiExtendToggleTextureTransition).IsValid())
				{
					bool flag = false;
					EToggleTransitionState[] array = states;
					for (int i = 0; i < array.Length; i++)
					{
						if ((int)array[i] == 9)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						uiExtendToggleTextureTransition.SetAllTransitionStateTexture(result);
					}
					else
					{
						array = states;
						foreach (EToggleTransitionState val2 in array)
						{
							uiExtendToggleTextureTransition.SetTargetStateTexture(val2, result, false);
						}
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetItemIconTextureAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiImageSettingModule _003C_003E4__this;

		public UUITexture texture;

		public int itemId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				string itemIcon = uiImageSettingModule.GetItemIcon(texture, itemId);
				if (!string.IsNullOrEmpty(itemIcon))
				{
					UniTask val2 = uiImageSettingModule.SetTextureAsync(itemIcon, texture);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetItemIconTextureAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetSpriteAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiImageSettingModule _003C_003E4__this;

		public UUISprite uiSprite;

		public bool setSize;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected Obj, but got Unknown
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				}
				UiImageSettingModule uiImageSettingModule2 = _003C_003E4__this;
				UUISprite uiSprite = this.uiSprite;
				bool setSize = this.setSize;
				string path = this.path;
				if (GlobalData.World != null && uiSprite != null && ((UnrealObject)uiSprite).IsValid())
				{
					uiImageSettingModule.CancelResource((UObject)(object)uiSprite);
					ULGUISpriteData_BaseObject val2 = uiImageSettingModule.TryGetSpriteFromAtlasManager(path);
					if (val2 == null)
					{
						UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
						int resourceId = LguiSpriteManager.Instance.LoadAsync(path, (ULGUISpriteData_BaseObject? spriteData) =>
						{
							customPromise.TrySetResult();
							uiImageSettingModule2.DeleteResourceHandle((UObject)(object)uiSprite);
							uiImageSettingModule2.SetSpriteBySprite(spriteData, uiSprite, setSize, path);
						}, 102);
						uiImageSettingModule.SetResourceId((UObject)(object)uiSprite, resourceId, LguiSpriteManager.Instance.CancelAsyncLoad);
						UniTask task = customPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetSpriteAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0156;
					}
					uiImageSettingModule.SetSpriteBySprite(val2, uiSprite, setSize, path);
				}
				goto end_IL_000e;
				IL_0156:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetSpriteTransitionByPath_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUISpriteTransition uiSpriteTransition;

		public EUISelectableSelectionState state;

		public UiImageSettingModule _003C_003E4__this;

		public string path;

		private Awaiter<ULGUISpriteData_BaseObject?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected I4, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter<ULGUISpriteData_BaseObject> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				}
				if (GlobalData.World != null && uiSpriteTransition != null && ((UnrealObject)uiSpriteTransition).IsValid())
				{
					int[] array = new int[1] { (int)state };
					ULGUISpriteData_BaseObject val2 = uiImageSettingModule.TryGetSpriteFromAtlasManager(path);
					if (val2 == null)
					{
						val = uiImageSettingModule.LoadUiSpriteTransitionAsync((UObject)(object)uiSpriteTransition, path, array, 5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULGUISpriteData_BaseObject>, _003CSetSpriteTransitionByPath_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_00e6;
					}
					uiImageSettingModule.CancelConflictingUiTransitionLoads((UObject)(object)uiSpriteTransition, array, 5);
					uiImageSettingModule.SetSpriteTransitionBySprite(val2, uiSpriteTransition, state);
				}
				goto end_IL_000e;
				IL_00e6:
				ULGUISpriteData_BaseObject result = val.GetResult();
				if (result != null)
				{
					uiImageSettingModule.SetSpriteTransitionBySprite(result, uiSpriteTransition, state);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetTextureAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiImageSettingModule _003C_003E4__this;

		public UUITexture uiTexture;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				}
				UiImageSettingModule uiImageSettingModule2 = _003C_003E4__this;
				UUITexture uiTexture = this.uiTexture;
				if (GlobalData.World != null && uiTexture != null && ((UnrealObject)uiTexture).IsValid())
				{
					uiImageSettingModule.CancelResource((UObject)(object)uiTexture);
					UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
					int resourceId = ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? image, string path) =>
					{
						customPromise.TrySetResult();
						uiImageSettingModule2.DeleteResourceHandle((UObject)(object)uiTexture);
						if (((UnrealObject)uiTexture).IsValid())
						{
							if (image == null || !((UnrealObject)image).IsValid())
							{
								Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "设置Texture失败，图片加载失败", new ReadOnlySpan<(string, object)>(("图片路径", (object)path)));
							}
							else
							{
								((UUITextureBase)uiTexture).SetTexture(image);
							}
						}
					}), 102, "js_undefined");
					uiImageSettingModule.SetResourceId((UObject)(object)uiTexture, resourceId);
					UniTask task = customPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTextureAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_00fe;
				}
				goto end_IL_000e;
				IL_00fe:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetTextureCustomMaterialAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiImageSettingModule _003C_003E4__this;

		public UUITexture uiTexture;

		public string materialPath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected Obj, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				}
				UiImageSettingModule uiImageSettingModule2 = _003C_003E4__this;
				UUITexture uiTexture = this.uiTexture;
				if (GlobalData.World != null && uiTexture != null && ((UnrealObject)uiTexture).IsValid())
				{
					uiImageSettingModule.CancelResource((UObject)(object)uiTexture);
					UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
					int resourceId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(materialPath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						customPromise.TrySetResult();
						uiImageSettingModule2.DeleteResourceHandle((UObject)(object)uiTexture);
						if (((UnrealObject)uiTexture).IsValid() && material != null && ((UnrealObject)material).IsValid())
						{
							((UUIBatchGeometryRenderable)uiTexture).SetCustomUIMaterial(material);
						}
					}), 100, "js_undefined");
					uiImageSettingModule.SetResourceId((UObject)(object)uiTexture, resourceId);
					UniTask task = customPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetTextureCustomMaterialAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00fe;
				}
				goto end_IL_000e;
				IL_00fe:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetTextureTransitionByPath_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUITextureTransitionComponent uiTextureTransition;

		public UiImageSettingModule _003C_003E4__this;

		public string path;

		public EUISelectableSelectionState state;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Invalid comparison between Unknown and I4
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected I4, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiImageSettingModule uiImageSettingModule = _003C_003E4__this;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				}
				if (GlobalData.World != null && uiTextureTransition != null && ((UnrealObject)uiTextureTransition).IsValid())
				{
					val = uiImageSettingModule.LoadUiTextureTransitionAsync((UObject)(object)uiTextureTransition, path, new int[1] { (int)state }, 5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CSetTextureTransitionByPath_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00ab;
				}
				goto end_IL_000e;
				IL_00ab:
				UTexture result = val.GetResult();
				if (result != null && ((UnrealObject)uiTextureTransition).IsValid())
				{
					if ((int)state == 5)
					{
						uiTextureTransition.SetAllStateTexture(result);
					}
					else
					{
						uiTextureTransition.SetStateTexture(state, result);
					}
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

	private readonly Dictionary<UObject, List<PendingUiTransitionLoad>> PendingUiTransitionLoadMap = new Dictionary<UObject, List<PendingUiTransitionLoad>>();

	private const int ToggleMaxStateKey = 9;

	private const int SelectableMaxStateKey = 5;

	private void SetSpriteBySprite(ULGUISpriteData_BaseObject? sprite, UUISprite uiSprite, bool setSize, string path, Action<bool>? callback = null)
	{
		if (((UnrealObject)uiSprite).IsValid())
		{
			if (sprite == null || !((UnrealObject)sprite).IsValid())
			{
				Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "设置Sprite失败，图片加载失败", new ReadOnlySpan<(string, object)>(("图片路径", (object)path)));
				callback?.Invoke(obj: false);
			}
			else
			{
				((UUISpriteBase)uiSprite).SetSprite(sprite, setSize);
				callback?.Invoke(obj: true);
			}
		}
	}

	private void SetSpriteTransitionBySprite(ULGUISpriteData_BaseObject? sprite, UUISpriteTransition uiSpriteTransition, EUISelectableSelectionState state = (EUISelectableSelectionState)5)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (((UnrealObject)uiSpriteTransition).IsValid())
		{
			if ((int)state == 5)
			{
				uiSpriteTransition.SetAllTransitionSprite(sprite);
			}
			else
			{
				uiSpriteTransition.SetStateSprite(state, sprite);
			}
		}
	}

	public void SetSpriteByPathSync(string path, UUISprite? uiSprite, bool setSize, EUiViewName viewName, Action<bool>? callback = null)
	{
		if (GlobalData.World == null || uiSprite == null || !((UnrealObject)uiSprite).IsValid())
		{
			return;
		}
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo != null && !uiViewInfo.LoadAsync)
		{
			ULGUISpriteData_BaseObject val = TryGetSpriteFromAtlasManager(path);
			if (val == null)
			{
				val = ResourceSystem.Instance.Load<ULGUISpriteData_BaseObject>(path, "js_undefined");
			}
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "设置Sprite失败，图片加载失败", new ReadOnlySpan<(string, object)>(("图片路径", (object)path)));
			}
			else
			{
				((UUISpriteBase)uiSprite).SetSprite(val, setSize);
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "该界面不允许同步加载,Sprite改为异步加载", new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
			SetSpriteByPathAsync(path, uiSprite, setSize, callback);
		}
	}

	public void SetSpriteByPathAsync(string path, UUISprite? uiSprite, bool setSize, Action<bool>? callback = null)
	{
		if (GlobalData.World == null || uiSprite == null || !((UnrealObject)uiSprite).IsValid())
		{
			return;
		}
		CancelResource((UObject)(object)uiSprite);
		ULGUISpriteData_BaseObject val = TryGetSpriteFromAtlasManager(path);
		if (val != null)
		{
			SetSpriteBySprite(val, uiSprite, setSize, path, callback);
			return;
		}
		int resourceId = LguiSpriteManager.Instance.LoadAsync(path, (ULGUISpriteData_BaseObject? spriteData) =>
		{
			DeleteResourceHandle((UObject)(object)uiSprite);
			SetSpriteBySprite(spriteData, uiSprite, setSize, path, callback);
		}, 102);
		SetResourceId((UObject)(object)uiSprite, resourceId, LguiSpriteManager.Instance.CancelAsyncLoad);
	}

	public bool CancelSpriteLoad(UUISprite uiSprite)
	{
		return CancelAndDeleteResource((UObject)(object)uiSprite);
	}

	[AsyncStateMachine(typeof(_003CSetSpriteAsync_003Ed__11))]
	public UniTask SetSpriteAsync(string path, UUISprite? uiSprite, bool setSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSpriteAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiSprite = uiSprite;
		obj.setSize = setSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSpriteAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetSpriteTransitionByPath_003Ed__12))]
	public UniTask SetSpriteTransitionByPath(string path, UUISpriteTransition? uiSpriteTransition, EUISelectableSelectionState state = (EUISelectableSelectionState)5)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetSpriteTransitionByPath_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiSpriteTransition = uiSpriteTransition;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetSpriteTransitionByPath_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetItemQualityIconSync(UUISprite sprite, int itemId, EUiViewName viewName, EQualityIconType type = (EQualityIconType)0, Action<bool>? action = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		SetQualityIconByIdSync(sprite, itemConfigData.QualityId, viewName, type, action);
	}

	public void SetItemQualityIconAsync(UUISprite sprite, int itemId, EQualityIconType type = (EQualityIconType)0, Action<bool>? action = null)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData != null)
		{
			SetQualityIconByIdAsync(sprite, itemConfigData.QualityId, type, action);
			return;
		}
		Log.Instance.Error((ELogModule)209, (ELogAuthor)64, $"GetItemConfigData with {itemId} results in null config data!", default(ReadOnlySpan<(string, object)>));
	}

	private string GetQualityPath(UUISprite sprite, int qualityId, EQualityIconType type)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemQualityById = CommonConfig.Instance.GetItemQualityById(qualityId);
		TArray<FName> componentTags = ((UActorComponent)sprite).ComponentTags;
		if (componentTags.Num() == 0)
		{
			return CommonConfig.Instance.GetItemQualityValueByParam(itemQualityById, type) ?? "";
		}
		string text = ((object)componentTags.Get(0)/*cast due to constrained. prefix*/).ToString();
		string qualityConfigParam = ComponentConfig.Instance.GetQualityConfigParam(text);
		string text2 = null;
		if (qualityConfigParam != null && Enum.TryParse<EQualityIconType>(qualityConfigParam, true, out EQualityIconType result))
		{
			text2 = CommonConfig.Instance.GetItemQualityValueByParam(itemQualityById, result);
		}
		if (text2 == null)
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "配置的表格字段查询到的资源路径不是字符串类型", new ReadOnlySpan<(string, object)>(("配置的表格字段", (object)text)));
			return "";
		}
		return text2;
	}

	public void SetQualityIconByIdSync(UUISprite sprite, int qualityId, EUiViewName viewName, EQualityIconType type = (EQualityIconType)0, Action<bool>? action = null)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		string qualityPath = GetQualityPath(sprite, qualityId, type);
		SetSpriteByPathSync(qualityPath, sprite, setSize: false, viewName, action);
	}

	public void SetQualityIconByIdAsync(UUISprite sprite, int qualityId, EQualityIconType type = (EQualityIconType)0, Action<bool>? action = null)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		string qualityPath = GetQualityPath(sprite, qualityId, type);
		SetSpriteByPathAsync(qualityPath, sprite, setSize: false, action);
	}

	public void SetTextureByPathSync(string path, UUITexture? uiTexture, EUiViewName viewName, Action<bool>? callback = null)
	{
		if (GlobalData.World == null || uiTexture == null || !((UnrealObject)uiTexture).IsValid())
		{
			return;
		}
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo == null || !uiViewInfo.LoadAsync)
		{
			UTexture val = ResourceSystem.Instance.Load<UTexture>(path, "js_undefined");
			if (val != null)
			{
				((UUITextureBase)uiTexture).SetTexture(val);
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "该界面不允许同步加载,Texture改为异步加载", new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
			SetTextureByPathAsync(path, uiTexture, callback);
		}
	}

	public void SetTextureByPathAsync(string path, UUITexture? uiTexture, Action<bool>? callback = null)
	{
		if (GlobalData.World == null || uiTexture == null || !((UnrealObject)uiTexture).IsValid())
		{
			return;
		}
		CancelResource((UObject)(object)uiTexture);
		int resourceId = ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? image, string item) =>
		{
			DeleteResourceHandle((UObject)(object)uiTexture);
			if (((UnrealObject)uiTexture).IsValid())
			{
				if (image == null || !((UnrealObject)image).IsValid())
				{
					Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "设置Texture失败，图片加载失败", new ReadOnlySpan<(string, object)>(("图片路径", (object)item)));
					callback?.Invoke(obj: false);
				}
				else
				{
					((UUITextureBase)uiTexture).SetTexture(image);
					callback?.Invoke(obj: true);
				}
			}
		}), 102, "js_undefined");
		SetResourceId((UObject)(object)uiTexture, resourceId);
	}

	public void SetRenderableMaskTextureByPathAsync(string path, UUIRenderableMask? renderableMask, Action<bool>? callback = null)
	{
		if (GlobalData.World == null || renderableMask == null || !((UnrealObject)renderableMask).IsValid())
		{
			return;
		}
		CancelResource((UObject)(object)renderableMask);
		int resourceId = ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? image, string item) =>
		{
			DeleteResourceHandle((UObject)(object)renderableMask);
			if (((UnrealObject)renderableMask).IsValid())
			{
				if (image == null || !((UnrealObject)image).IsValid())
				{
					Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "设置RenderableMask Texture失败，图片加载失败", new ReadOnlySpan<(string, object)>(("图片路径", (object)item)));
					callback?.Invoke(obj: false);
				}
				else
				{
					renderableMask.SetClipTexture(image);
					callback?.Invoke(obj: true);
				}
			}
		}), 102, "js_undefined");
		SetResourceId((UObject)(object)renderableMask, resourceId);
	}

	[AsyncStateMachine(typeof(_003CSetTextureAsync_003Ed__21))]
	public UniTask SetTextureAsync(string path, UUITexture? uiTexture)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTextureAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiTexture = uiTexture;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTextureAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetTextureTransitionByPath_003Ed__22))]
	public UniTask SetTextureTransitionByPath(string path, UUITextureTransitionComponent? uiTextureTransition, EUISelectableSelectionState state = (EUISelectableSelectionState)5)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTextureTransitionByPath_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiTextureTransition = uiTextureTransition;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTextureTransitionByPath_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetExtendToggleTextureTransitionByPath_003Ed__23))]
	public UniTask SetExtendToggleTextureTransitionByPath(string path, UUIExtendToggleTextureTransition? uiExtendToggleTextureTransition, EToggleTransitionState state = (EToggleTransitionState)9)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetExtendToggleTextureTransitionByPath_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiExtendToggleTextureTransition = uiExtendToggleTextureTransition;
		obj.state = state;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetExtendToggleTextureTransitionByPath_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetExtendToggleTextureTransitionGroupByPath_003Ed__24))]
	public UniTask SetExtendToggleTextureTransitionGroupByPath(string path, UUIExtendToggleTextureTransition? uiExtendToggleTextureTransition, EToggleTransitionState[] states)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetExtendToggleTextureTransitionGroupByPath_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiExtendToggleTextureTransition = uiExtendToggleTextureTransition;
		obj.states = states;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetExtendToggleTextureTransitionGroupByPath_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetTextureCustomMaterialAsync_003Ed__25))]
	public UniTask SetTextureCustomMaterialAsync(string materialPath, UUITexture? uiTexture)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetTextureCustomMaterialAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.materialPath = materialPath;
		obj.uiTexture = uiTexture;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetTextureCustomMaterialAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetExtendToggleSpriteTransitionBySprite(ULGUISpriteData_BaseObject? sprite, UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition, EToggleTransitionState state = (EToggleTransitionState)9)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (uiExtendToggleSpriteTransition != null && ((UnrealObject)uiExtendToggleSpriteTransition).IsValid())
		{
			if ((int)state == 9)
			{
				uiExtendToggleSpriteTransition.SetAllStateSprite(sprite);
			}
			else
			{
				uiExtendToggleSpriteTransition.SetStateSprite(state, sprite, false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSetExtendToggleSpriteTransitionByPath_003Ed__27))]
	public UniTask SetExtendToggleSpriteTransitionByPath(string path, UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition, EToggleTransitionState[] stateList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetExtendToggleSpriteTransitionByPath_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiExtendToggleSpriteTransition = uiExtendToggleSpriteTransition;
		obj.stateList = stateList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetExtendToggleSpriteTransitionByPath_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadUiSpriteTransitionAsync_003Ed__28))]
	private UniTask<ULGUISpriteData_BaseObject?> LoadUiSpriteTransitionAsync(UObject transition, string path, int[] stateKeys, int maxStateKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadUiSpriteTransitionAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ULGUISpriteData_BaseObject>.Create();
		obj._003C_003E4__this = this;
		obj.transition = transition;
		obj.path = path;
		obj.stateKeys = stateKeys;
		obj.maxStateKey = maxStateKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadUiSpriteTransitionAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadUiTextureTransitionAsync_003Ed__29))]
	private UniTask<UTexture?> LoadUiTextureTransitionAsync(UObject transition, string path, int[] stateKeys, int maxStateKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadUiTextureTransitionAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UTexture>.Create();
		obj._003C_003E4__this = this;
		obj.transition = transition;
		obj.path = path;
		obj.stateKeys = stateKeys;
		obj.maxStateKey = maxStateKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadUiTextureTransitionAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int[] ToToggleStateKeys(EToggleTransitionState[] states)
	{
		int[] array = new int[states.Length];
		for (int i = 0; i < states.Length; i++)
		{
			array[i] = (int)states[i];
		}
		return array;
	}

	private bool StatesOverlap(int[] existingStateKeys, int existingMaxStateKey, int[] incomingStateKeys, int incomingMaxStateKey)
	{
		int[] array = existingStateKeys;
		foreach (int num in array)
		{
			if (num == existingMaxStateKey)
			{
				return true;
			}
			foreach (int num2 in incomingStateKeys)
			{
				if (num2 == incomingMaxStateKey || num == num2)
				{
					return true;
				}
			}
		}
		array = incomingStateKeys;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == incomingMaxStateKey)
			{
				return true;
			}
		}
		return false;
	}

	private void CancelConflictingUiTransitionLoads(UObject transition, int[] newStateKeys, int maxStateKey)
	{
		if (!PendingUiTransitionLoadMap.TryGetValue(transition, out List<PendingUiTransitionLoad> value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			PendingUiTransitionLoad pendingUiTransitionLoad = value[num];
			if (StatesOverlap(pendingUiTransitionLoad.StateKeys, pendingUiTransitionLoad.MaxStateKey, newStateKeys, maxStateKey))
			{
				pendingUiTransitionLoad.CancelLoad();
				value.RemoveAt(num);
			}
		}
		if (value.Count == 0)
		{
			PendingUiTransitionLoadMap.Remove(transition);
		}
	}

	private void AddPendingUiTransitionLoad(UObject transition, PendingUiTransitionLoad pending)
	{
		if (!PendingUiTransitionLoadMap.TryGetValue(transition, out List<PendingUiTransitionLoad> value))
		{
			value = new List<PendingUiTransitionLoad>();
			PendingUiTransitionLoadMap[transition] = value;
		}
		value.Add(pending);
	}

	private void RemovePendingUiTransitionLoad(UObject transition, PendingUiTransitionLoad pending)
	{
		if (PendingUiTransitionLoadMap.TryGetValue(transition, out List<PendingUiTransitionLoad> value))
		{
			value.Remove(pending);
			if (value.Count == 0)
			{
				PendingUiTransitionLoadMap.Remove(transition);
			}
		}
	}

	private string GetItemIcon(UUITexture texture, int itemId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (itemId == 0)
		{
			return string.Empty;
		}
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		TArray<FName> componentTags = ((UActorComponent)texture).ComponentTags;
		if (componentTags.Num() == 0)
		{
			return itemConfigData.Icon;
		}
		string tag = ((object)componentTags.Get(0)/*cast due to constrained. prefix*/).ToString();
		string itemConfigParam = ComponentConfig.Instance.GetItemConfigParam(tag);
		return InventoryConfig.Instance.GetItemConfigValueByParam(itemId, itemConfigParam, tag) ?? "";
	}

	public void SetItemIconSync(UUITexture texture, int itemId, EUiViewName viewName, Action<bool>? action = null)
	{
		string itemIcon = GetItemIcon(texture, itemId);
		if (!string.IsNullOrEmpty(itemIcon))
		{
			SetTextureByPathSync(itemIcon, texture, viewName, action);
		}
	}

	public void SetItemIconAsync(UUITexture texture, int itemId, Action<bool>? action = null)
	{
		string itemIcon = GetItemIcon(texture, itemId);
		if (!string.IsNullOrEmpty(itemIcon))
		{
			SetTextureByPathAsync(itemIcon, texture, action);
		}
	}

	[AsyncStateMachine(typeof(_003CSetItemIconTextureAsync_003Ed__38))]
	public UniTask SetItemIconTextureAsync(UUITexture texture, int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetItemIconTextureAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.texture = texture;
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetItemIconTextureAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string GetRoleIcon(string path, UUITexture texture, int roleId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> componentTags = ((UActorComponent)texture).ComponentTags;
		if (componentTags.Num() == 0)
		{
			return path;
		}
		RoleConfig.Instance.GetRoleConfig(roleId);
		string tag = ((object)componentTags.Get(0)/*cast due to constrained. prefix*/).ToString();
		string roleConfigParam = ComponentConfig.Instance.GetRoleConfigParam(tag);
		return RoleConfig.Instance.GetRoleConfigValueByParam(roleId, roleConfigParam, tag) ?? "";
	}

	public void SetRoleIconSync(string path, UUITexture texture, int roleId, EUiViewName viewName, Action<bool>? callback = null)
	{
		string roleIcon = GetRoleIcon(path, texture, roleId);
		SetTextureByPathSync(roleIcon, texture, viewName, callback);
	}

	private string GetRoleSkinIcon(string path, UUITexture texture, int skinId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> componentTags = ((UActorComponent)texture).ComponentTags;
		if (componentTags.Num() == 0)
		{
			return path;
		}
		if (!SkinConfig.Instance.GetRoleSkinConfig(skinId).HasValue)
		{
			return path;
		}
		string tag = ((object)componentTags.Get(0)/*cast due to constrained. prefix*/).ToString();
		string roleSkinConfigParam = ComponentConfig.Instance.GetRoleSkinConfigParam(tag);
		return SkinConfig.Instance.GetRoleSkinConfigValueByParam(skinId, roleSkinConfigParam, tag) ?? "";
	}

	public void SetRoleSkinIconAsync(string path, UUITexture texture, int skinId, Action<bool>? callback = null)
	{
		string roleSkinIcon = GetRoleSkinIcon(path, texture, skinId);
		SetTextureByPathAsync(roleSkinIcon, texture, callback);
	}

	public void SetRoleSkinIconSync(string path, UUITexture texture, int skinId, EUiViewName viewName, Action<bool>? callback = null)
	{
		string roleSkinIcon = GetRoleSkinIcon(path, texture, skinId);
		SetTextureByPathSync(roleSkinIcon, texture, viewName, callback);
	}

	public void SetRoleIconAsync(string path, UUITexture texture, int roleId, Action<bool>? callback = null)
	{
		string roleIcon = GetRoleIcon(path, texture, roleId);
		SetTextureByPathAsync(roleIcon, texture, callback);
	}

	private string GetElementIcon(string path, UUITexture texture, int elementId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> componentTags = ((UActorComponent)texture).ComponentTags;
		if (componentTags.Num() == 0)
		{
			return path;
		}
		ElementInfoConfig.Instance.GetElementInfo(elementId);
		string tag = ((object)componentTags.Get(0)/*cast due to constrained. prefix*/).ToString();
		string elementConfigParam = ComponentConfig.Instance.GetElementConfigParam(tag);
		return ElementInfoConfig.Instance.GetElementInfoValueByParam(elementId, elementConfigParam, tag) ?? "";
	}

	public void SetElementIconSync(string path, UUITexture texture, int elementId, EUiViewName viewName)
	{
		string elementIcon = GetElementIcon(path, texture, elementId);
		SetTextureByPathSync(elementIcon, texture, viewName);
	}

	public void SetElementIcon(string path, UUITexture texture, int elementId)
	{
		string elementIcon = GetElementIcon(path, texture, elementId);
		SetTextureByPathAsync(elementIcon, texture);
	}

	private string GetMonsterIcon(string path, UUITexture texture, int monsterInfoId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> componentTags = ((UActorComponent)texture).ComponentTags;
		if (componentTags.Num() == 0 || monsterInfoId == 0)
		{
			return path;
		}
		MonsterInfoConfig.Instance.GetMonsterInfoConfig(monsterInfoId);
		string tag = ((object)componentTags.Get(0)/*cast due to constrained. prefix*/).ToString();
		string monsterConfigParam = ComponentConfig.Instance.GetMonsterConfigParam(tag);
		return MonsterInfoConfig.Instance.GetMonsterInfoConfigValueByParam(monsterInfoId, monsterConfigParam, tag) ?? "";
	}

	public void SetMonsterIconSync(string path, UUITexture texture, int monsterInfoId, EUiViewName viewName)
	{
		string monsterIcon = GetMonsterIcon(path, texture, monsterInfoId);
		SetTextureByPathSync(monsterIcon, texture, viewName);
	}

	public void SetMonsterIconAsync(string path, UUITexture texture, int monsterInfoId)
	{
		string monsterIcon = GetMonsterIcon(path, texture, monsterInfoId);
		SetTextureByPathAsync(monsterIcon, texture);
	}

	private string GetDungeonEntranceIcon(string path, UUITexture texture, int entranceId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> componentTags = ((UActorComponent)texture).ComponentTags;
		if (componentTags.Num() == 0 || entranceId == 0)
		{
			return path;
		}
		string tag = ((object)componentTags.Get(0)/*cast due to constrained. prefix*/).ToString();
		string dungeonEntranceConfigParam = ComponentConfig.Instance.GetDungeonEntranceConfigParam(tag);
		return InstanceDungeonEntranceConfig.Instance.GetConfigValueByParam(entranceId, dungeonEntranceConfigParam, tag) ?? "";
	}

	public void SetDungeonEntranceIconSync(string path, UUITexture texture, int entranceId, EUiViewName viewName)
	{
		string dungeonEntranceIcon = GetDungeonEntranceIcon(path, texture, entranceId);
		SetTextureByPathSync(dungeonEntranceIcon, texture, viewName);
	}

	public void SetDungeonEntranceIconAsync(string path, UUITexture texture, int entranceId)
	{
		string dungeonEntranceIcon = GetDungeonEntranceIcon(path, texture, entranceId);
		SetTextureByPathAsync(dungeonEntranceIcon, texture);
	}

	public void SetNiagaraTextureAsync(string iconPath, UUINiagara? niagara, string emitterName, string variableName, Action<bool>? callback = null)
	{
		if (GlobalData.World == null || niagara == null || !((UnrealObject)niagara).IsValid())
		{
			return;
		}
		CancelResource((UObject)(object)niagara);
		int resourceId = ResourceSystem.Instance.LoadAsync<UTexture>(iconPath, (Action<UTexture, string>)((UTexture? image, string path) =>
		{
			DeleteResourceHandle((UObject)(object)niagara);
			if (((UnrealObject)niagara).IsValid())
			{
				if (image == null || !((UnrealObject)image).IsValid())
				{
					Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "设置Texture失败，图片加载失败", new ReadOnlySpan<(string, object)>(("图片路径", (object)path)));
					callback?.Invoke(obj: false);
				}
				else
				{
					niagara.SetNiagaraEmitterCustomTexture(emitterName, variableName, image);
					callback?.Invoke(obj: true);
				}
			}
		}), 102, "js_undefined");
		SetResourceId((UObject)(object)niagara, resourceId);
	}

	public void SetNiagaraTextureSync(string iconPath, UUINiagara? niagara, string emitterName, string variableName, EUiViewName viewName, Action<bool>? callback = null)
	{
		if (GlobalData.World != null && niagara != null && ((UnrealObject)niagara).IsValid())
		{
			UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
			if (uiViewInfo == null || uiViewInfo.LoadAsync)
			{
				UTexture val = ResourceSystem.Instance.Load<UTexture>(iconPath, "js_undefined");
				niagara.SetNiagaraEmitterCustomTexture(emitterName, variableName, val);
			}
			else
			{
				Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "该界面不允许同步加载,Texture改为异步加载", new ReadOnlySpan<(string, object)>(("ViewName", (object)viewName)));
				SetNiagaraTextureAsync(iconPath, niagara, emitterName, variableName, callback);
			}
		}
	}

	private ULGUISpriteData_BaseObject? TryGetSpriteFromAtlasManager(string path)
	{
		UUIDynamicSpriteAtlasMgr dynamicSpriteAtlasMgr = ALGUIManagerActor.GetDynamicSpriteAtlasMgr((UObject)(object)GlobalData.World);
		if (dynamicSpriteAtlasMgr == null)
		{
			return null;
		}
		return (ULGUISpriteData_BaseObject?)(object)dynamicSpriteAtlasMgr.GetSpriteData(path);
	}

	public override void Clear()
	{
		foreach (List<PendingUiTransitionLoad> value in PendingUiTransitionLoadMap.Values)
		{
			foreach (PendingUiTransitionLoad item in value)
			{
				item.CancelLoad();
			}
		}
		PendingUiTransitionLoadMap.Clear();
		base.Clear();
	}
}
