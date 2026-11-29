using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.BubbleBarrier;
using AkiClient.Game.Aki.GamePlay.Bubble;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using CSharpScript.Game.LevelEntityAbility;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

internal sealed class PlayerManifestBubbleColorConfigAbility : PlayerManifestAbilityBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadConfigAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int version;

		public PlayerManifestBubbleColorConfigAbility _003C_003E4__this;

		public Entity entity;

		public int sessionId;

		private Awaiter _003C_003Eu__1;

		private Awaiter<PDA_BubbleBarrierConfig_C?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayerManifestBubbleColorConfigAbility playerManifestBubbleColorConfigAbility = _003C_003E4__this;
			try
			{
				Awaiter<PDA_BubbleBarrierConfig_C> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d3;
					}
					YieldAwaitable val2 = UniTask.Yield();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadConfigAsync_003Ed__3>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = BubbleBarrierConfigProvider.LoadAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PDA_BubbleBarrierConfig_C>, _003CLoadConfigAsync_003Ed__3>(ref val, ref this);
					return;
				}
				goto IL_00d3;
				IL_00d3:
				PDA_BubbleBarrierConfig_C result = val.GetResult();
				if (version == playerManifestBubbleColorConfigAbility._loadVersion && ((ObjectBase)entity).Valid)
				{
					ConsciousnessManifestContext consciousnessManifestContext = playerManifestBubbleColorConfigAbility.Component?.Context;
					if (consciousnessManifestContext != null && consciousnessManifestContext.IsActive && consciousnessManifestContext.SessionId == sessionId)
					{
						if (result == null)
						{
							playerManifestBubbleColorConfigAbility.Component.RequestExit(EConsciousnessManifestExitReason.InvalidState);
						}
						else
						{
							consciousnessManifestContext.UniversalBubbleColor = TEnumAsByte<BPE_BubbleColor>.op_Implicit(result.UniversalBubbleColor);
							consciousnessManifestContext.BlockBubbleColor = TEnumAsByte<BPE_BubbleColor>.op_Implicit(result.BlockBubbleColor);
							ConsciousnessManifestBubbleColorUtils.Instance.Refresh(entity, consciousnessManifestContext);
						}
					}
				}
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

	private int _loadVersion;

	public PlayerManifestBubbleColorConfigAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(LoadConfigAsync(entity, ++_loadVersion, Component.Context.SessionId));
	}

	[AsyncStateMachine(typeof(_003CLoadConfigAsync_003Ed__3))]
	private UniTask LoadConfigAsync(Entity entity, int version, int sessionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadConfigAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entity = entity;
		obj.version = version;
		obj.sessionId = sessionId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadConfigAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnDeactivated(Entity entity)
	{
		_loadVersion++;
		Component.Context.UniversalBubbleColor = null;
		Component.Context.BlockBubbleColor = null;
	}
}
