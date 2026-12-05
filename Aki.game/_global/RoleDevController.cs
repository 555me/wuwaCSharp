using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDev.Define;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class RoleDevController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public RoleDevController _003C_003E4__this;

		public int roleId;

		internal void _003CRequestRoleDevelopConfigAndOpenView_003Eb__0()
		{
			_003C_003E4__this.OpenRoleDevelopView(roleId);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestRoleDevelopConfigAndOpenView_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevController _003C_003E4__this;

		public int roleId;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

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
			RoleDevController roleDevController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.roleId = roleId;
					UniTask val = HandBookController.Instance.RoleIllustratedInfoRequest();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestRoleDevelopConfigAndOpenView_003Ed__5>(ref val2, ref this);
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
				roleDevController.RequestRoleDevelopConfig(() =>
				{
					_003C_003E8__1._003C_003E4__this.OpenRoleDevelopView(_003C_003E8__1.roleId);
				});
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private static RoleDevController? _Instance;

	public static RoleDevController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	protected override void OnAddEvents()
	{
	}

	protected override void OnRemoveEvents()
	{
	}

	private void OnLoadingNetDataDone()
	{
		RequestRoleDevelopConfig();
	}

	[AsyncStateMachine(typeof(_003CRequestRoleDevelopConfigAndOpenView_003Ed__5))]
	public UniTask RequestRoleDevelopConfigAndOpenView(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRoleDevelopConfigAndOpenView_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRoleDevelopConfigAndOpenView_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OpenRoleDevelopView(int roleId)
	{
		UiManager.Instance.OpenView(EUiViewName.RoleDevRootView, roleId);
	}

	public void RequestRoleDevelopConfig(Action? callback = null)
	{
		RoleDevelopConfigRequest val = RoleDevelopConfigRequest.Create();
		val.Version = RoleDevModel.Instance.Version;
		Net.Instance.Call((ERequestMessageId)29877, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RoleDevelopConfigResponse val2 = (RoleDevelopConfigResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevelopConfig请求无响应", new ReadOnlySpan<(string, object)>(("response", (object)val2)));
			}
			else
			{
				RoleDevelopConfigs configs = val2.Configs;
				if (configs == null)
				{
					Log.Instance.Error((ELogModule)289, (ELogAuthor)98, "RoleDevelopConfig Configs为空", new ReadOnlySpan<(string, object)>(("response", (object)val2)));
				}
				else
				{
					RoleDevModel.Instance.UpdateRoleDevConfig(configs);
					callback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestRecordRoleMarkOperation(int roleId)
	{
		RoleUpdateDevelopTargetRequest val = RoleUpdateDevelopTargetRequest.Create();
		val.RoleId = roleId;
		val.Source = 2;
		Net.Instance.Call((ERequestMessageId)29614, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			RoleUpdateDevelopTargetResponse val2 = (RoleUpdateDevelopTargetResponse)msg;
			if (val2 == null)
			{
				Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleUpdateDevelopTarget请求无响应", new ReadOnlySpan<(string, object)>(("response", (object)val2)));
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29614);
			}
		}), 0);
	}

	private void HandleRoleUpdateDevelopTargetNotify(RoleUpdateDevelopTargetNotify notify, CallbackStatus? _)
	{
		int roleId = notify.RoleId;
		if (RoleDevModel.Instance != null)
		{
			RoleDevModel.Instance.UpdateDevTargetRoleId(roleId);
		}
		EventSystem.Instance.Emit(EEventName.RoleDevTargetRoleIdChange);
	}

	private void HandleRoleDevelopConfigUpdateNotify(RoleDevelopConfigUpdateNotify notify, CallbackStatus? _)
	{
		RoleDevelopConfigs configs = notify.Configs;
		if (configs == null)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)98, "RoleDevelopConfigUpdateNotify Configs为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			RoleDevModel.Instance.UpdateRoleDevConfig(configs);
		}
	}

	private RoleDevLogEvent? BuildRoleDevLogEvent(int roleId, ERoleDevMainPage mainPage, ERoleDevSubPageButton subPage)
	{
		try
		{
			CSharpScript.Game.Module.RoleUi.RoleDev.Define.ERoleType roleType = GetRoleType(roleId);
			return new RoleDevLogEvent
			{
				i_role_id = roleId,
				i_role_type = (int)roleType,
				i_main_page = (int)mainPage,
				i_sub_page = (int)subPage
			};
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("mainPage", mainPage);
			buffer[2] = ("subPage", subPage);
			instance.ErrorWithStack((ELogModule)289, (ELogAuthor)89, "构建角色培养日志数据失败", ex, (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
	}

	private CSharpScript.Game.Module.RoleUi.RoleDev.Define.ERoleType GetRoleType(int roleId)
	{
		try
		{
			if (RoleModel.Instance.GetRoleDataById(roleId) != null)
			{
				return CSharpScript.Game.Module.RoleUi.RoleDev.Define.ERoleType.Owned;
			}
			return CSharpScript.Game.Module.RoleUi.RoleDev.Define.ERoleType.NotOwned;
		}
		catch (Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("error", ex.ToString());
			instance.Error((ELogModule)289, (ELogAuthor)89, "获取角色类型失败", (ReadOnlySpan<(string, object)>)buffer);
			return CSharpScript.Game.Module.RoleUi.RoleDev.Define.ERoleType.NotOwned;
		}
	}

	public void LogRoleDevPageClick(int roleId, ERoleDevMainPage mainPage)
	{
		RoleDevLogEvent roleDevLogEvent = BuildRoleDevLogEvent(roleId, mainPage, ERoleDevSubPageButton.None);
		if (roleDevLogEvent != null)
		{
			LogReportController.Instance.LogReport(roleDevLogEvent);
		}
	}

	public void LogRoleDevSubPageClick(int roleId, ERoleDevMainPage mainPage, ERoleDevSubPageButton subPage)
	{
		RoleDevLogEvent roleDevLogEvent = BuildRoleDevLogEvent(roleId, mainPage, subPage);
		if (roleDevLogEvent != null)
		{
			LogReportController.Instance.LogReport(roleDevLogEvent);
		}
	}

	public static RoleDevController GetOrCreateInstance()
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
		_Instance = new RoleDevController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleDevController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
