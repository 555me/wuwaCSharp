#define KURO_PUSH_SDK
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Launcher.HotPatchPushSdk;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Controller(0)]
public class KuroPushController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFirstLaunchInitPush_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KuroPushController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroPushController kuroPushController = _003C_003E4__this;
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
						goto IL_00ca;
					}
					val2 = kuroPushController.TryGetAndroidPushPermission();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFirstLaunchInitPush_003Ed__5>(ref val, ref this);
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
				val2 = kuroPushController.InitPushByNotiPermissionState();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFirstLaunchInitPush_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_00ca;
				IL_00ca:
				val.GetResult();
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
	private struct _003CGetPushNotiPermissionEnableState_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public KuroPushController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroPushController kuroPushController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				UniTaskCompletionSource<bool> utcs;
				if (kuroPushController.IfCanUsePush())
				{
					utcs = new UniTaskCompletionSource<bool>();
					UKuroPushObject pushObject = UKuroPushSdkStaticLibrary.GetPushObject();
					if (pushObject != null)
					{
						pushObject.AllowedNotificationsDelegate.Add((Action<bool>)PassCallback);
					}
					UKuroPushSdkStaticLibrary.AreNotificationEnable();
					val = utcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CGetPushNotiPermissionEnableState_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				}
				result = false;
				goto end_IL_000e;
				IL_00b7:
				result = val.GetResult();
				end_IL_000e:
				void PassCallback(bool flag)
				{
					UKuroPushObject pushObject2 = UKuroPushSdkStaticLibrary.GetPushObject();
					if (pushObject2 != null)
					{
						pushObject2.AllowedNotificationsDelegate.Remove((Action<bool>)PassCallback);
					}
					utcs.TrySetResult(flag);
				}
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
	private struct _003CInitPushByNotiPermissionState_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KuroPushController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroPushController kuroPushController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (kuroPushController.IfCanUsePush())
				{
					val = kuroPushController.GetPushNotiPermissionEnableState().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitPushByNotiPermissionState_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
				if (val.GetResult())
				{
					kuroPushController.TurnOnPush(checkPermissionState: false);
				}
				else
				{
					kuroPushController.TurnOffPush();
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
	private struct _003CRequestAndroidPermissions_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<string>> _003C_003Et__builder;

		public TArray<string> permissions;

		private Awaiter<List<string>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			List<string> result;
			try
			{
				UniTaskCompletionSource<List<string>> utcs;
				UAndroidPermissionCallbackProxy permissionProxy;
				Awaiter<List<string>> val;
				if (num != 0)
				{
					utcs = new UniTaskCompletionSource<List<string>>();
					permissionProxy = UAndroidPermissionFunctionLibrary.AcquirePermissions(ref permissions);
					permissionProxy.OnPermissionsGrantedDynamicDelegate.Add((FAndroidPermissionDynamicDelegate_ScriptDelegate)PassCallback);
					val = utcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<string>>, _003CRequestAndroidPermissions_003Ed__7>(ref val, ref this);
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
				void PassCallback(in TArray<string>? passPermissions, in TArray<bool>? grantResults)
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Expected Obj, but got Unknown
					//IL_002e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0033: Unknown result type (might be due to invalid IL or missing references)
					permissionProxy.OnPermissionsGrantedDynamicDelegate.Remove((FAndroidPermissionDynamicDelegate_ScriptDelegate)PassCallback);
					List<string> list = new List<string>();
					if (passPermissions != null && grantResults != null)
					{
						int num2 = 0;
						Enumerator<string> enumerator = passPermissions.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								if (!grantResults.Get(num2) && !string.IsNullOrEmpty(current))
								{
									list.Add(current);
								}
								num2++;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					utcs.TrySetResult(list);
				}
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
	private struct _003CTryGetAndroidPushPermission_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KuroPushController _003C_003E4__this;

		private Awaiter<List<string>> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroPushController kuroPushController = _003C_003E4__this;
			try
			{
				Awaiter<List<string>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a1;
				}
				if (!LauncherStorageLib.Instance.GetGlobal<bool>((ELauncherStorageGlobalKey)4, false))
				{
					LauncherStorageLib.Instance.SetGlobal<bool>((ELauncherStorageGlobalKey)4, true);
					Log.Instance.Info((ELogModule)233, (ELogAuthor)28, "KuroPush:检查安卓初次权限", default(ReadOnlySpan<(string, object)>));
					if (!UAndroidPermissionFunctionLibrary.CheckPermission("android.permission.POST_NOTIFICATIONS"))
					{
						Log.Instance.Info((ELogModule)233, (ELogAuthor)28, "KuroPush:安卓没有推送权限，尝试获取", default(ReadOnlySpan<(string, object)>));
						TArray<string> val3 = new TArray<string>();
						val3.Add("android.permission.POST_NOTIFICATIONS");
						val = kuroPushController.RequestAndroidPermissions(val3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<string>>, _003CTryGetAndroidPushPermission_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00f3;
					}
				}
				goto end_IL_000e;
				IL_00f3:
				if (val.GetResult().Count <= 0)
				{
					Log.Instance.Info((ELogModule)233, (ELogAuthor)28, "KuroPush:安卓推送权限获取成功", default(ReadOnlySpan<(string, object)>));
					UniTask val4 = kuroPushController.TurnOnPush(checkPermissionState: false);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryGetAndroidPushPermission_003Ed__6>(ref val2, ref this);
						return;
					}
					goto IL_01a1;
				}
				Log.Instance.Info((ELogModule)233, (ELogAuthor)28, "KuroPush:安卓推送权限获取失败", default(ReadOnlySpan<(string, object)>));
				kuroPushController.TurnOffPush();
				goto end_IL_000e;
				IL_01a1:
				val2.GetResult();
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
	private struct _003CTurnOnPush_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KuroPushController _003C_003E4__this;

		public bool checkPermissionState;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KuroPushController kuroPushController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				HotPatchPushSdk.TurnOnPush();
				kuroPushController.RefreshSettingByPushMode();
				if (checkPermissionState)
				{
					val = kuroPushController.GetPushNotiPermissionEnableState().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTurnOnPush_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_0080:
				if (!val.GetResult())
				{
					ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.OpenPushNotification)
					{
						FunctionMap = { [1] = kuroPushController.OpenNotification },
						IsEscViewTriggerCallBack = false
					};
					ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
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

	private const string SELFDEFINESN = "push";

	private bool ListenerState;

	private Action<string, string>? OnPushNotifyCall;

	private static KuroPushController? _Instance;

	public static KuroPushController Instance => _Instance;

	public bool IfCanUsePush()
	{
		bool flag = Info.Instance.IsMobilePlatform();
		return UKuroStaticLibrary.IsModuleLoaded("KuroPushSdk") & flag;
	}

	protected override bool OnInit()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (UKuroLauncherLibrary.IsFirstIntoLauncher())
		{
			InitListener();
			BindCurrentLanguageTag();
			FirstLaunchInitPush();
		}
		BindCurrentLanguageTag();
		RefreshSettingByPushMode();
		Log.Instance.Info((ELogModule)233, (ELogAuthor)28, "current push clientId", new ReadOnlySpan<(string, object)>(("clientId", (object)GetClientId())));
		return true;
	}

	[AsyncStateMachine(typeof(_003CFirstLaunchInitPush_003Ed__5))]
	private UniTask FirstLaunchInitPush()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFirstLaunchInitPush_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFirstLaunchInitPush_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryGetAndroidPushPermission_003Ed__6))]
	private UniTask TryGetAndroidPushPermission()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryGetAndroidPushPermission_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryGetAndroidPushPermission_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestAndroidPermissions_003Ed__7))]
	private UniTask<List<string>> RequestAndroidPermissions(TArray<string> permissions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestAndroidPermissions_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<string>>.Create();
		obj.permissions = permissions;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestAndroidPermissions_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[Conditional("KURO_PUSH_SDK")]
	public void BindCurrentLanguageTag()
	{
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		Log.Instance.Info((ELogModule)233, (ELogAuthor)28, "current push Language Tag", new ReadOnlySpan<(string, object)>(("Tag", (object)packageLanguage)));
		UKuroPushSdkStaticLibrary.SetTag(packageLanguage, "push");
	}

	private void RefreshSettingByPushMode()
	{
		int pushState = (GetPushState() ? 1 : 0);
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "刷新推送状态", new ReadOnlySpan<(string, object)>(("result", (object)pushState)));
		EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, EFunction.PushMode);
	}

	[AsyncStateMachine(typeof(_003CInitPushByNotiPermissionState_003Ed__10))]
	private UniTask InitPushByNotiPermissionState()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPushByNotiPermissionState_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPushByNotiPermissionState_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[Conditional("KURO_PUSH_SDK")]
	private void InitListener()
	{
		if (!ListenerState)
		{
			UKuroPushObject pushObject = UKuroPushSdkStaticLibrary.GetPushObject();
			if (pushObject != null)
			{
				pushObject.PushSdkMessageBluePrintDelegate.Add((Action<string, string>)PushCallBack);
			}
		}
		ListenerState = true;
	}

	[Conditional("KURO_PUSH_SDK")]
	public void RemovePushDelegate()
	{
		if (ListenerState)
		{
			UKuroPushObject pushObject = UKuroPushSdkStaticLibrary.GetPushObject();
			if (pushObject != null && ((UnrealObject)pushObject).IsValid())
			{
				pushObject.PushSdkMessageBluePrintDelegate.Remove((Action<string, string>)PushCallBack);
			}
			ListenerState = false;
		}
	}

	public void SetPushNotifyCall(Action<string, string> callBack)
	{
		OnPushNotifyCall = callBack;
	}

	private void PushCallBack(string functionName, string result)
	{
		OnPushNotifyCall?.Invoke(functionName, result);
	}

	public void SendLocalPush(string title, string desc, string exData)
	{
		HotPatchPushSdk.SendLocalPush(title, desc, exData);
	}

	public void OpenNotification()
	{
		if (IfCanUsePush())
		{
			UKuroPushSdkStaticLibrary.OpenNotification();
		}
	}

	[AsyncStateMachine(typeof(_003CGetPushNotiPermissionEnableState_003Ed__17))]
	public UniTask<bool> GetPushNotiPermissionEnableState()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetPushNotiPermissionEnableState_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetPushNotiPermissionEnableState_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public string GetClientId()
	{
		if (!IfCanUsePush())
		{
			return "";
		}
		return UKuroPushSdkStaticLibrary.GetClientId();
	}

	[AsyncStateMachine(typeof(_003CTurnOnPush_003Ed__19))]
	public UniTask TurnOnPush(bool checkPermissionState = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTurnOnPush_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.checkPermissionState = checkPermissionState;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTurnOnPush_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TurnOffPush()
	{
		HotPatchPushSdk.TurnOffPush();
		RefreshSettingByPushMode();
	}

	public bool GetPushState()
	{
		return LauncherStorageLib.Instance.GetGlobal<bool>((ELauncherStorageGlobalKey)3, false);
	}

	protected override bool OnClear()
	{
		RemovePushDelegate();
		return true;
	}

	public static KuroPushController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new KuroPushController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static KuroPushController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
