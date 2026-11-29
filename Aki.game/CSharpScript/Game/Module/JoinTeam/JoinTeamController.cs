using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.JoinTeam;

[Controller(0)]
public class JoinTeamController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenJoinTeamView_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int roleDescriptionId;

		public bool isTrial;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				}
				JoinTeamModel.Instance.SetRoleDescriptionId(roleDescriptionId);
				if (!UiManager.Instance.IsViewShow(EUiViewName.JoinTeamView))
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.JoinTeamView, isTrial).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenJoinTeamView_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00ad;
				}
				result = false;
				goto end_IL_0007;
				IL_00ad:
				result = val.GetResult().HasValue;
				end_IL_0007:;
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

	private static JoinTeamController? _Instance;

	public static JoinTeamController Instance => _Instance;

	protected override void OnAddEvents()
	{
	}

	protected override void OnRemoveEvents()
	{
	}

	[AsyncStateMachine(typeof(_003COpenJoinTeamView_003Ed__2))]
	public UniTask<bool> OpenJoinTeamView(int roleDescriptionId, bool isTrial = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenJoinTeamView_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.roleDescriptionId = roleDescriptionId;
		obj.isTrial = isTrial;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenJoinTeamView_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseJoinTeamView()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.JoinTeamView))
		{
			UiManager.Instance.CloseView(EUiViewName.JoinTeamView);
		}
		JoinTeamModel.Instance.SetRoleDescriptionId(null);
	}

	public static JoinTeamController GetOrCreateInstance()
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
		_Instance = new JoinTeamController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static JoinTeamController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
