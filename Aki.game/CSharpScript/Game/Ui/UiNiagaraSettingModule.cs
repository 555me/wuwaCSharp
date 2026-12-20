using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiNiagaraSettingModule : UiResourceLoadModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetNiagaraByPathAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiNiagaraSettingModule _003C_003E4__this;

		public UUINiagara uiNiagara;

		public string path;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiNiagaraSettingModule uiNiagaraSettingModule = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				}
				UiNiagaraSettingModule uiNiagaraSettingModule2 = _003C_003E4__this;
				UUINiagara uiNiagara = this.uiNiagara;
				string path = this.path;
				if (GlobalData.World != null && uiNiagara != null && ((UnrealObject)uiNiagara).IsValid())
				{
					uiNiagaraSettingModule.CancelResource((UObject)(object)uiNiagara);
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					int resourceId = ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string loadedPath) =>
					{
						customPromise.SetResult(true);
						uiNiagaraSettingModule2.DeleteResourceHandle((UObject)(object)uiNiagara);
						if (((UnrealObject)uiNiagara).IsValid())
						{
							if (niagara == null || !((UnrealObject)niagara).IsValid())
							{
								Log.Instance.Error((ELogModule)209, (ELogAuthor)38, "设置NiagaraSystem失败，Niagara资源加载失败，资源路径：" + path, default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								uiNiagara.SetNiagaraSystem(niagara);
							}
						}
					}), 100, "js_undefined");
					uiNiagaraSettingModule.SetResourceId((UObject)(object)uiNiagara, resourceId);
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetNiagaraByPathAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_010a;
				}
				goto end_IL_000e;
				IL_010a:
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

	public void SetNiagaraByPath(string path, UUINiagara? uiNiagara, Action<bool>? callback = null)
	{
		if (GlobalData.World == null || uiNiagara == null || !((UnrealObject)uiNiagara).IsValid())
		{
			return;
		}
		CancelResource((UObject)(object)uiNiagara);
		int resourceId = ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string loadedPath) =>
		{
			DeleteResourceHandle((UObject)(object)uiNiagara);
			if (((UnrealObject)uiNiagara).IsValid())
			{
				if (niagara == null || !((UnrealObject)niagara).IsValid())
				{
					Log.Instance.Error((ELogModule)209, (ELogAuthor)38, "设置NiagaraSystem失败，Niagara资源加载失败，资源路径：" + path, default(ReadOnlySpan<(string, object)>));
					callback?.Invoke(obj: false);
				}
				else
				{
					uiNiagara.SetNiagaraSystem(niagara);
					callback?.Invoke(obj: true);
				}
			}
		}), 100, "js_undefined");
		SetResourceId((UObject)(object)uiNiagara, resourceId);
	}

	[AsyncStateMachine(typeof(_003CSetNiagaraByPathAsync_003Ed__1))]
	public UniTask SetNiagaraByPathAsync(string path, UUINiagara uiNiagara)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSetNiagaraByPathAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.uiNiagara = uiNiagara;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetNiagaraByPathAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
