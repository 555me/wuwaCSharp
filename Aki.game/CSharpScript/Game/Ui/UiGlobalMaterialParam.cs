using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Ui;

public class UiGlobalMaterialParam : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiGlobalMaterialParam _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiGlobalMaterialParam uiGlobalMaterialParam = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadTypeAsync("BP_CharacterRenderingFunctionLibrary_C", (Action)(() =>
					{
						tcs.TrySetResult();
					}), "Ui");
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__2>(ref val, ref this);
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
				uiGlobalMaterialParam.ResetLguiWidth();
				Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)uiGlobalMaterialParam.AppEnterForeground);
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

	public FName LguiWidth = new FName("LGUIWidth");

	public FName LguiRenderOnScreen = new FName("RenderOnScreenWPO");

	private static UiGlobalMaterialParam? _instance;

	public static UiGlobalMaterialParam Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiGlobalMaterialParam();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__2))]
	public UniTask InitAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh()
	{
		ResetLguiWidth();
	}

	public void Clear()
	{
		Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)AppEnterForeground);
	}

	private void AppEnterForeground()
	{
		ResetLguiWidth();
	}

	private void ResetLguiWidth()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		UMaterialParameterCollection MPC = new UMaterialParameterCollection();
		BP_CharacterRenderingFunctionLibrary_C.StaticClass();
		BP_CharacterRenderingFunctionLibrary_C.GetLGUIMPC((UObject?)(object)UiLayer.Instance.UiRoot, ref MPC);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)UiLayer.Instance.UiRoot), MPC, LguiWidth, UiLayer.Instance.UiRootItem.GetWidth());
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)UiLayer.Instance.UiRoot), MPC, LguiRenderOnScreen, 1f);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiGlobalMaterialParam? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiGlobalMaterialParam()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public UiGlobalMaterialParam()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
