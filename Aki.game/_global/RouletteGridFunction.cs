using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class RouletteGridFunction : RouletteGridBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridFunction _003C_003E4__this;

		private bool _003CbindRedDot_003E5__2;

		private Nullable _003CfuncData_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridFunction rouletteGridFunction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0181;
				}
				_003CbindRedDot_003E5__2 = false;
				if (!rouletteGridFunction.IsDataValid() || rouletteGridFunction.Data == null)
				{
					goto IL_01f2;
				}
				_003CfuncData_003E5__3 = RouletteModel.Instance.GetFuncDataByFuncId(rouletteGridFunction.Data.Id);
				FuncMenuWheel value;
				if (_003CfuncData_003E5__3.HasValue)
				{
					RouletteData? data = rouletteGridFunction.Data;
					value = _003CfuncData_003E5__3.Value;
					data.Name = value.FuncName;
					string funcMenuIconPathByConfig = RouletteConfig.Instance.GetFuncMenuIconPathByConfig(_003CfuncData_003E5__3.Value);
					UniTask val2;
					if (funcMenuIconPathByConfig.Contains("Atlas"))
					{
						rouletteGridFunction.IsIconTexture = false;
						val2 = rouletteGridFunction.LoadSpriteIcon(funcMenuIconPathByConfig);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
							return;
						}
						goto IL_0115;
					}
					rouletteGridFunction.IsIconTexture = true;
					val2 = rouletteGridFunction.LoadTextureIcon(funcMenuIconPathByConfig);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__0>(ref val, ref this);
						return;
					}
					goto IL_0181;
				}
				rouletteGridFunction.Data.Id = 0;
				goto end_IL_000e;
				IL_01f2:
				if (!_003CbindRedDot_003E5__2)
				{
					rouletteGridFunction.SetRedDotVisible(bVisible: false);
				}
				goto end_IL_000e;
				IL_0181:
				val.GetResult();
				goto IL_0188;
				IL_0188:
				if (rouletteGridFunction.Data.ShowRedDot)
				{
					value = _003CfuncData_003E5__3.Value;
					_ = value.UnlockCondition;
					FunctionModel instance = FunctionModel.Instance;
					value = _003CfuncData_003E5__3.Value;
					ERedDotName? functionItemRedDotName = instance.GetFunctionItemRedDotName(value.UnlockCondition);
					if (functionItemRedDotName.HasValue)
					{
						_003CbindRedDot_003E5__2 = true;
						rouletteGridFunction.BindRedDot(functionItemRedDotName.Value);
					}
				}
				_003CfuncData_003E5__3 = null;
				goto IL_01f2;
				IL_0115:
				val.GetResult();
				goto IL_0188;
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

	[AsyncStateMachine(typeof(_003CInit_003Ed__0))]
	protected override UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__0 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__0>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnSelect(bool bSelect)
	{
		if (bSelect && IsDataValid() && Data != null)
		{
			RouletteController.Instance.FunctionOpenRequest(Data.Id);
		}
	}
}
