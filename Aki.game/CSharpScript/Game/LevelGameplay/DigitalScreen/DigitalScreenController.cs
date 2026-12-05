using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.DigitalScreen;

[Controller(0)]
public class DigitalScreenController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public int? viewId;

		public CustomPromise<object?> promise;

		internal void _003COpenDigitalScreenById_003Eb__0(bool succeed, int id)
		{
			viewId = id;
			promise.SetResult((object)null);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenDigitalScreenById_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int index;

		public bool isPlot;

		public object param;

		private _003C_003Ec__DisplayClass0_0 _003C_003E8__1;

		private Awaiter<object?> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				}
				Awaiter<int?> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e3;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass0_0();
				Nullable dataConfig = DigitalScreenModel.Instance.GetDataConfig(index);
				EUiViewName eUiViewName;
				if (DigitalScreenModel.Instance.InitDigitalScreen(index))
				{
					eUiViewName = EUiViewName.DigitalScreenaView;
					DigitalScreen valueOrDefault;
					if (dataConfig.HasValue)
					{
						valueOrDefault = dataConfig.GetValueOrDefault();
						if (valueOrDefault.Prefab == 0)
						{
							eUiViewName = EUiViewName.DigitalScreenaView;
							goto IL_009f;
						}
					}
					if (dataConfig.HasValue)
					{
						valueOrDefault = dataConfig.GetValueOrDefault();
						if (valueOrDefault.Prefab == 1)
						{
							eUiViewName = EUiViewName.DigitalScreenbView;
						}
					}
					goto IL_009f;
				}
				result = false;
				goto end_IL_0007;
				IL_0166:
				val.GetResult();
				goto IL_01f9;
				IL_01e3:
				int? result2 = val2.GetResult();
				_003C_003E8__1.viewId = result2;
				goto IL_01f9;
				IL_009f:
				if (!UiManager.Instance.IsViewOpen(eUiViewName))
				{
					_003C_003E8__1.viewId = null;
					if (isPlot)
					{
						_003C_003E8__1.promise = new CustomPromise<object>();
						UiManager.Instance.OpenViewByPlot(eUiViewName, param, (bool succeed, int id) =>
						{
							_003C_003E8__1.viewId = id;
							_003C_003E8__1.promise.SetResult((object)null);
						});
						val = _003C_003E8__1.promise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003COpenDigitalScreenById_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_0166;
					}
					val2 = UiManager.Instance.OpenViewAsync(eUiViewName, param).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenDigitalScreenById_003Ed__0>(ref val2, ref this);
						return;
					}
					goto IL_01e3;
				}
				result = true;
				goto end_IL_0007;
				IL_01f9:
				result = _003C_003E8__1.viewId.HasValue;
				end_IL_0007:;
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

	private static DigitalScreenController? _Instance;

	public static DigitalScreenController Instance => _Instance;

	[AsyncStateMachine(typeof(_003COpenDigitalScreenById_003Ed__0))]
	public UniTask<bool> OpenDigitalScreenById(int index, object? param = null, bool isPlot = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenDigitalScreenById_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.index = index;
		obj.param = param;
		obj.isPlot = isPlot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenDigitalScreenById_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static DigitalScreenController GetOrCreateInstance()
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
		_Instance = new DigitalScreenController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DigitalScreenController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
