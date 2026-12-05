using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace KuroSimpleCombat.KscAction;

public class KscActionBuffLayoutUpdate : KscActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunContent_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionBuffLayoutUpdate _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionBuffLayoutUpdate kscActionBuffLayoutUpdate = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010f;
				}
				int? logicProxy = kscActionBuffLayoutUpdate.KscCtrl.CurSubModel.GetLogicProxy(kscActionBuffLayoutUpdate.EntityId);
				if (logicProxy.HasValue)
				{
					kscActionBuffLayoutUpdate.ModifyBuffLayoutAsync(logicProxy.Value);
					UniTaskCompletionSource? promiseInternal = kscActionBuffLayoutUpdate.PromiseInternal;
					UniTask val2 = ((promiseInternal != null) ? promiseInternal.Task : UniTask.CompletedTask);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunContent_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_010f;
				}
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", kscActionBuffLayoutUpdate.EntityId);
				buffer[1] = ("Params", kscActionBuffLayoutUpdate.Params);
				kscActionBuffLayoutUpdate.Warn(KscLog.EModule.Skill, "刷新buff Layer时时找不到Id", buffer);
				kscActionBuffLayoutUpdate.SetResult();
				goto end_IL_000e;
				IL_010f:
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

	public SimpleCombatEntityBuffLayerCountNotify Params;

	public KscActionBuffLayoutUpdate(SimpleCombatEntityBuffLayerCountNotify params_)
		: base(params_.EntityId)
	{
		Params = params_;
	}

	[AsyncStateMachine(typeof(_003CRunContent_003Ed__2))]
	protected override UniTask RunContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunContent_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunContent_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ModifyBuffLayoutAsync(int kscEntityId)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		int buffId = Params.BuffId;
		int layerCount = Params.LayerCount;
		if (!KscCtrl.CurSubModel.KscEntities.TryGetValue(kscEntityId, out KscEntityHandle kscEntityHandle) || !kscEntityHandle.Valid)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", kscEntityId);
			buffer[1] = ("Params", Params);
			Warn(KscLog.EModule.Skill, "刷新buff Layout时失败", buffer);
			SetResult();
			return;
		}
		Nullable config = ConfigKSCBuffById.GetConfig(buffId, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			KSCBuff valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.AssetPath;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			Warn(KscLog.EModule.Skill, $"Buff Layout时 {buffId}安全加载路径非法", ("Params", (object)Params));
			SetResult();
			return;
		}
		LoadAssetParams<UKSC_DA_Buff> loadAssetParams = new LoadAssetParams<UKSC_DA_Buff>
		{
			Context = (UObject?)(object)KscEnv.Instance.KscWorld,
			Id = buffId,
			Path = text
		};
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		loadAssetParams.NativeContainer = ((kscWorld != null) ? kscWorld.LoadedBuffDa : null);
		loadAssetParams.Callback = (UKSC_DA_Buff resultAsset) =>
		{
			if (!KscCtrl.WorldInit)
			{
				Warn(KscLog.EModule.Load, "战斗实体加载失败，KSC世界已清理", default(ReadOnlySpan<(string, object)>));
				SetResult();
			}
			else
			{
				kscEntityHandle.KscEntity.UpdateBuffWithStackNumSelf(resultAsset, layerCount);
				SetResult();
			}
		};
		loadAssetParams.FailCallback = (string error) =>
		{
			Warn(KscLog.EModule.Skill, $"添加buff Layout时失败,未查到资产,BuffId:{buffId}", ("Params", (object)Params));
			SetResult();
		};
		loadAssetParams.KscWorldHandle = KscEnv.Instance.KscWorldHandle;
		KscUtil.AsyncLoadKscAsset<UKSC_DA_Buff>(loadAssetParams);
	}
}
