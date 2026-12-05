using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.KuroSimpleCombat;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace KuroSimpleCombat.KscAction;

public class KscActionBuffModifyLocal : KscActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunContent_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionBuffModifyLocal _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionBuffModifyLocal kscActionBuffModifyLocal = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kscActionBuffModifyLocal.ModifyBuffAsync(kscActionBuffModifyLocal.KscEntityId);
					UniTaskCompletionSource? promiseInternal = kscActionBuffModifyLocal.PromiseInternal;
					UniTask val = ((promiseInternal != null) ? promiseInternal.Task : UniTask.CompletedTask);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunContent_003Ed__4>(ref val2, ref this);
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

	public int KscEntityId;

	public bool IsAdd;

	public int BuffId;

	public KscActionBuffModifyLocal(long creatureId, int kscEntityId, bool isAdd, int buffId)
		: base(creatureId)
	{
		KscEntityId = kscEntityId;
		IsAdd = isAdd;
		BuffId = buffId;
	}

	[AsyncStateMachine(typeof(_003CRunContent_003Ed__4))]
	protected override UniTask RunContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunContent_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunContent_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ModifyBuffAsync(int kscEntityId)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		bool isAdd = IsAdd;
		int buffId = BuffId;
		if (!KscCtrl.CurSubModel.KscEntities.TryGetValue(kscEntityId, out KscEntityHandle kscEntityHandle) || !kscEntityHandle.Valid)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", kscEntityId);
			buffer[1] = ("buffId", BuffId);
			Warn(KscLog.EModule.Skill, "刷新buff时失败", buffer);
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
			Error(KscLog.EModule.Skill, "Buff路径非法", ("buffId", (object)buffId));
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
				UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
				if (kscWorld2 != null)
				{
					UKSC_BuffId buffData = kscWorld2.BuffData;
					if (buffData != null)
					{
						buffData.AddBuffDA((long)buffId, resultAsset);
					}
				}
				if (isAdd)
				{
					kscEntityHandle.KscEntity.ApplyBuffSelf(resultAsset);
				}
				else
				{
					kscEntityHandle.KscEntity.RemoveBuffSelf(resultAsset);
				}
				SetResult();
			}
		};
		loadAssetParams.FailCallback = (string error) =>
		{
			Warn(KscLog.EModule.Skill, $"添加buff失败,未查到资产,BuffId:{buffId}", default(ReadOnlySpan<(string, object)>));
			SetResult();
		};
		loadAssetParams.KscWorldHandle = KscEnv.Instance.KscWorldHandle;
		KscUtil.AsyncLoadKscAsset<UKSC_DA_Buff>(loadAssetParams);
	}
}
