using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FullScreenNiagaraItem : BattleChildView
{
	private enum EChildType
	{
		PoisonScreenNiagara
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNiagara_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FullScreenNiagaraItem _003C_003E4__this;

		public string niagaraPath;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FullScreenNiagaraItem fullScreenNiagaraItem = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ec;
				}
				FullScreenNiagaraItem fullScreenNiagaraItem2 = _003C_003E4__this;
				if (string.IsNullOrEmpty(niagaraPath))
				{
					result = false;
				}
				else
				{
					if (!(fullScreenNiagaraItem.NiagaraPath == niagaraPath))
					{
						fullScreenNiagaraItem.NiagaraPath = niagaraPath;
						CustomPromise<bool> customPromise = new CustomPromise<bool>();
						ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(niagaraPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string _) =>
						{
							if (niagaraSystem == null || fullScreenNiagaraItem2.RootItem == null)
							{
								customPromise.SetResult(false);
							}
							else
							{
								fullScreenNiagaraItem2.FullScreenNiagara = fullScreenNiagaraItem2.GetUiNiagara(0);
								if (fullScreenNiagaraItem2.FullScreenNiagara == null)
								{
									customPromise.SetResult(false);
								}
								else
								{
									fullScreenNiagaraItem2.FullScreenNiagara.SetNiagaraSystem((UNiagaraSystem)null);
									fullScreenNiagaraItem2.FullScreenNiagara.SetNiagaraSystem(niagaraSystem);
									customPromise.SetResult(true);
								}
							}
						}), 100, "js_undefined");
						val = customPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadNiagara_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_00ec;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00ec:
				val.GetResult();
				result = true;
				end_IL_000e:;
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

	private string? NiagaraPath;

	private UUINiagara? FullScreenNiagara;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	public override void Reset()
	{
		UUINiagara? fullScreenNiagara = FullScreenNiagara;
		if (fullScreenNiagara != null)
		{
			fullScreenNiagara.SetNiagaraSystem((UNiagaraSystem)null);
		}
		NiagaraPath = null;
		FullScreenNiagara = null;
		base.Reset();
	}

	[AsyncStateMachine(typeof(_003CLoadNiagara_003Ed__5))]
	public UniTask<bool> LoadNiagara(string? niagaraPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNiagara_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.niagaraPath = niagaraPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNiagara_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetNiagaraFloatValue(string key, float value)
	{
		UUINiagara? fullScreenNiagara = FullScreenNiagara;
		if (fullScreenNiagara != null)
		{
			fullScreenNiagara.SetNiagaraVarFloat(key, value);
		}
	}

	public void SetVisible(bool bVisible)
	{
		UUINiagara uiNiagara = GetUiNiagara(0);
		if (bVisible)
		{
			uiNiagara.ActivateSystem(true);
		}
		else
		{
			FullScreenNiagara.SetNiagaraSystem((UNiagaraSystem)null);
			FullScreenNiagara.DeactivateSystem();
		}
		SetActive(bVisible);
	}
}
