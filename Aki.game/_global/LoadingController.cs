using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class LoadingController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseLoadingView_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoadingController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoadingController loadingController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					loadingController.SetProgress(100, NormalLoadingViewGlobalData.FinishEndPromise, 2);
					if (NormalLoadingViewGlobalData.FinishPromise == null)
					{
						goto IL_009d;
					}
					UniTask promise = NormalLoadingViewGlobalData.FinishPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCloseLoadingView_003Ed__22>(ref val, ref this);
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
				goto IL_009d;
				IL_009d:
				LoadingModel.Instance.SetIsLoading(isLoading: false);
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
	private struct _003CGameModeCloseLoading_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoadingController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoadingController loadingController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = loadingController.CloseLoadingView();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGameModeCloseLoading_003Ed__20>(ref val2, ref this);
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
				LoginModel.Instance.CleanCreateData();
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
	private struct _003CGameModeOpenLoading_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoadingController _003C_003E4__this;

		public Action<bool> openCallback;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoadingController loadingController = _003C_003E4__this;
			try
			{
				UniTask promise;
				Awaiter val;
				Awaiter<bool> val2;
				switch (num)
				{
				default:
					if (NormalLoadingViewGlobalData.FirstProgressPromise != null)
					{
						Log.Instance.Info((ELogModule)127, (ELogAuthor)8, "Loading界面正在打开中", default(ReadOnlySpan<(string, object)>));
						promise = NormalLoadingViewGlobalData.FirstProgressPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGameModeOpenLoading_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_00a1;
					}
					if (LoadingModel.Instance.GetIsLoginToWorld())
					{
						Log.Instance.Info((ELogModule)127, (ELogAuthor)64, "预备请求Loading配置", default(ReadOnlySpan<(string, object)>));
						UiLoginSceneManager.Instance.Destroy();
						Log.Instance.Info((ELogModule)127, (ELogAuthor)64, "请求Loading配置", default(ReadOnlySpan<(string, object)>));
						val2 = loadingController.RequestLoadingConfigAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CGameModeOpenLoading_003Ed__19>(ref val2, ref this);
							return;
						}
						goto IL_0172;
					}
					goto IL_0196;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0172;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0172:
					val2.GetResult();
					Log.Instance.Info((ELogModule)127, (ELogAuthor)64, "结束请求Loading配置", default(ReadOnlySpan<(string, object)>));
					goto IL_0196;
					IL_0196:
					loadingController.OpenLoadingView(null, openCallback);
					promise = NormalLoadingViewGlobalData.FirstProgressPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGameModeOpenLoading_003Ed__19>(ref val, ref this);
						return;
					}
					break;
					IL_00a1:
					val.GetResult();
					BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
					goto end_IL_000e;
				}
				val.GetResult();
				BlackScreenController.Instance.RemoveBlackScreen("None", "LeaveScene");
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
	private struct _003CHandleRoleBuffChangeInLoading_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private List<EntityHandle> _003Croles_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				List<EntityHandle>.Enumerator enumerator;
				if (num != 0)
				{
					_003Croles_003E5__2 = SceneTeamModel.Instance.GetTeamEntities();
					enumerator = _003Croles_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							EntityHandle current = enumerator.Current;
							if (current.Valid)
							{
								CharacterBuffComponent component = ((Entity)current.Entity).GetComponent<CharacterBuffComponent>();
								component?.AddBuff(3072L, new AddBuffParam
								{
									InstigatorId = component.CreatureDataId,
									Reason = "HandleRoleBuffChangeInLoading"
								});
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (NormalLoadingViewGlobalData.FinishPromise == null)
					{
						goto IL_00fd;
					}
					UniTask promise = NormalLoadingViewGlobalData.FinishPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleRoleBuffChangeInLoading_003Ed__18>(ref val, ref this);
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
				goto IL_00fd;
				IL_00fd:
				enumerator = _003Croles_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						EntityHandle current2 = enumerator.Current;
						if (current2.Valid)
						{
							((Entity)current2.Entity).GetComponent<CharacterBuffComponent>()?.RemoveBuff(3072L, -1, "HandleRoleBuffChangeInLoading");
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Croles_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Croles_003E5__2 = null;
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
	private struct _003CRequestLoadingConfigAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					LoadingLevelAreaRequest val = new LoadingLevelAreaRequest();
					val2 = Net.Instance.CallAsync((ERequestMessageId)24984, (IMessage)(object)val, LoadingConfig.Instance.LoadingConfigRequestTimeoutMs).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestLoadingConfigAsync_003Ed__31>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LoadingLevelAreaResponse val3 = (LoadingLevelAreaResponse)val2.GetResult();
				if (val3 == null)
				{
					Log.Instance.Error((ELogModule)127, (ELogAuthor)64, "RequestLoadingConfigAsync无有效返回", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					LoadingModel.Instance.SetLoadingConfig((IList<LoadingAreaConfig>)val3.LimitConfigs);
					result = true;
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

	private static LoadingController? _Instance;

	public static LoadingController Instance => _Instance;

	protected override bool OnInit()
	{
		LoadingModel.Instance.Speed = 25;
		return true;
	}

	protected override bool OnClear()
	{
		UNavigationSystemV1.SetGameLoadingFlag((UObject)(object)GlobalData.GameInstance, false);
		return true;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)113, (Action<IMessage, CallbackStatus>)OnPushDataCompleteNotify);
		Net.Instance.Register((ENotifyMessageId)21195, (Action<IMessage, CallbackStatus>)OnServerConfigVersionInfoNotify);
	}

	private void OnPushDataCompleteNotify(IMessage? msg, CallbackStatus? status)
	{
		EventSystem.Instance.Emit(EEventName.OnLoadingNetDataDone);
	}

	private void OnServerConfigVersionInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ServerConfigVersionInfoNotify val = (ServerConfigVersionInfoNotify)msg;
		if (val != null)
		{
			LoginModel.Instance.ServerUniverseEditorVersion = val.UniverseEditor;
			string configVersion = BaseConfigController.Instance.GetConfigVersion("UniverseEditorVersion");
			if (LoginModel.IsConfigVersionMismatch(configVersion, val.UniverseEditor))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ClientUniverseEditor", configVersion);
				buffer[1] = ("ServerUniverseEditor", val.UniverseEditor);
				instance.Error((ELogModule)57, (ELogAuthor)122, "客户端与服务端配置版本不一致", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)113);
		Net.Instance.UnRegister((ENotifyMessageId)21195);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
		EventSystem.Instance.Remove(EEventName.OnInstanceChange, (Delegate)new Action<int, int>(OnInstanceChange));
	}

	private void OnWorldDone()
	{
		UpdateUidViewShow();
	}

	private void OnWorldDoneAndCloseLoading()
	{
		OnLoadingEnd();
	}

	private void OnBeforeLoadMap()
	{
		OnLoadingStart();
	}

	private void OnTeleportStart(bool b)
	{
		OnLoadingStart();
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		OnLoadingEnd();
	}

	private void OnInstanceChange(int lastInsId, int newInsId)
	{
		LoadingModel.Instance.LastInstanceId = lastInsId;
	}

	private void OnLoadingStart()
	{
		UNavigationSystemV1.SetGameLoadingFlag((UObject)(object)GlobalData.GameInstance, true);
	}

	private void OnLoadingEnd()
	{
		UNavigationSystemV1.SetGameLoadingFlag((UObject)(object)GlobalData.GameInstance, false);
		LoadingModel.Instance.LastInstanceId = 0;
	}

	public void UpdateUidViewShow()
	{
		bool isShowUidView = LoadingModel.Instance.IsShowUidView;
		if (UiManager.Instance.IsViewOpen(EUiViewName.UidView) != isShowUidView)
		{
			if (isShowUidView)
			{
				UiManager.Instance.OpenView(EUiViewName.UidView);
			}
			else
			{
				UiManager.Instance.CloseView(EUiViewName.UidView);
			}
		}
		if ((!KuroApplication.IsBuildShipping() || !(KuroApplication.GetAppReleaseType() == "Product")) && !(UKuroLauncherLibrary.GetAppInternalUseType() == "Marketing"))
		{
			if (!UiManager.Instance.IsViewOpen(EUiViewName.MView))
			{
				UiManager.Instance.OpenView(EUiViewName.MView);
			}
			if (!UiManager.Instance.IsViewOpen(EUiViewName.BcView) && BaseConfigController.Instance.GetRptIsOpen())
			{
				UiManager.Instance.OpenView(EUiViewName.BcView);
			}
		}
	}

	private void OnChangeTeam()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (LoadingModel.Instance.IsLoadingView)
		{
			HandleRoleBuffChangeInLoading();
		}
	}

	[AsyncStateMachine(typeof(_003CHandleRoleBuffChangeInLoading_003Ed__18))]
	private UniTask HandleRoleBuffChangeInLoading()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleRoleBuffChangeInLoading_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleRoleBuffChangeInLoading_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGameModeOpenLoading_003Ed__19))]
	public UniTask GameModeOpenLoading(Action<bool>? openCallback = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CGameModeOpenLoading_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.openCallback = openCallback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGameModeOpenLoading_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGameModeCloseLoading_003Ed__20))]
	public UniTask GameModeCloseLoading()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGameModeCloseLoading_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGameModeCloseLoading_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenLoadingView(Action<bool>? loadCallback = null, Action<bool>? finishCallback = null)
	{
		NormalLoadingViewGlobalData.CreateFirstProgressPromise();
		NormalLoadingViewGlobalData.CreateFinishPromisePromise();
		SetProgress(10, null, 1, reset: true, smooth: false);
		LoadingModel.Instance.SetIsLoading(isLoading: true);
		EUiViewName openLoadingViewName = LoadingModel.Instance.GetOpenLoadingViewName();
		UiManager.Instance.OpenView(openLoadingViewName, null, (bool result, int _) =>
		{
			loadCallback?.Invoke(result);
			SetProgress(10, () =>
			{
				NormalLoadingViewGlobalData.FinishFirstProgressPromise();
				finishCallback?.Invoke(obj: true);
			}, 1, reset: false, smooth: false);
		});
	}

	[AsyncStateMachine(typeof(_003CCloseLoadingView_003Ed__22))]
	public UniTask CloseLoadingView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseLoadingView_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseLoadingView_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenFadeLoadingView(TOpenViewCallBack? finishCallback = null)
	{
		UiManager.Instance.OpenView(EUiViewName.FadeLoadingView, null, finishCallback);
	}

	public void CloseFadeLoadingView(Action<bool>? finishCallback = null)
	{
		UiManager.Instance.CloseView(EUiViewName.FadeLoadingView, finishCallback);
	}

	public void OpenVideoCenterView(TOpenViewCallBack? finishCallback = null, string? textKey = null)
	{
		UiManager.Instance.OpenView(EUiViewName.PlotTransitionView, textKey, finishCallback);
	}

	public void CloseVideoCenterView(Action<bool>? finishCallback = null)
	{
		UiManager.Instance.CloseView(EUiViewName.PlotTransitionView, finishCallback);
	}

	public void OpenSpecialTransitionView(ISpecialTransitionViewParams @params, TOpenViewCallBack? finishCallback)
	{
		UiManager.Instance.OpenView(EUiViewName.SpecialTransitionView, @params, finishCallback);
	}

	public void CloseSpecialTransitionView(Action<bool>? finishCallback)
	{
		UiManager.Instance.CloseView(EUiViewName.SpecialTransitionView, finishCallback);
	}

	public void SetProgress(int progress, Action? reachHandle = null, int speedRate = 1, bool reset = false, bool smooth = true)
	{
		Log.Instance.Info((ELogModule)127, (ELogAuthor)16, "SetProgress", new ReadOnlySpan<(string, object)>(("progress", (object)progress)));
		LoadingModel instance = LoadingModel.Instance;
		if (reachHandle != null)
		{
			instance.ReachHandleQueue.Push((progress, reachHandle));
		}
		if (reset)
		{
			instance.CurrentProgress = 0f;
			instance.ReachHandleQueue.Clear();
		}
		instance.SpeedRate = speedRate;
		instance.NextProgress = progress;
		instance.NextProgress = Math.Min(instance.NextProgress, 100);
		if (!smooth)
		{
			instance.CurrentProgress = progress;
		}
	}

	public void AddProgress(float progress, int maxProgress)
	{
		LoadingModel instance = LoadingModel.Instance;
		instance.NextProgress = (int)Math.Min((float)instance.NextProgress + progress, maxProgress);
		instance.NextProgress = Math.Min(instance.NextProgress, 100);
		while (instance.ReachHandleQueue.Size > 0)
		{
			(int, Action) front = instance.ReachHandleQueue.Front;
			if (!((float)front.Item1 > instance.CurrentProgress))
			{
				instance.ReachHandleQueue.Pop();
				front.Item2();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("progress", progress);
				buffer[1] = ("maxProgress", maxProgress);
				instance2.Info((ELogModule)127, (ELogAuthor)16, "AddProgress", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			break;
		}
	}

	[AsyncStateMachine(typeof(_003CRequestLoadingConfigAsync_003Ed__31))]
	public UniTask<bool> RequestLoadingConfigAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestLoadingConfigAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestLoadingConfigAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static LoadingController GetOrCreateInstance()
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
		_Instance = new LoadingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LoadingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
