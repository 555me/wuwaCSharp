using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelCharacterPortraitEffectAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCharacterPortraitEffectAction _003C_003E4__this;

		private VisualNovelScene _003Cscene_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Invalid comparison between Unknown and I4
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCharacterPortraitEffectAction visualNovelCharacterPortraitEffectAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01eb;
				}
				if (!visualNovelCharacterPortraitEffectAction.IsReleased && !visualNovelCharacterPortraitEffectAction.Context.IsStopped && visualNovelCharacterPortraitEffectAction.Context.IsReady)
				{
					_003Cscene_003E5__2 = visualNovelCharacterPortraitEffectAction.Context.Scene;
					UniTask val2 = visualNovelCharacterPortraitEffectAction.Context.WaitUntilResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_01eb:
				val.GetResult();
				goto end_IL_000e;
				IL_0165:
				float num2;
				float distance = num2;
				VisualNovelCharacter character;
				UniTask val3 = character.PlayEffectAsync(visualNovelCharacterPortraitEffectAction.Performance.EffectType, distance);
				visualNovelCharacterPortraitEffectAction.EffectVersion = character.EffectVersion;
				if (visualNovelCharacterPortraitEffectAction.IsCompletionRequested)
				{
					visualNovelCharacterPortraitEffectAction.FinishPerformance();
				}
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_01eb;
				IL_00b3:
				val.GetResult();
				if (!visualNovelCharacterPortraitEffectAction.IsReleased && !visualNovelCharacterPortraitEffectAction.Context.IsStopped && visualNovelCharacterPortraitEffectAction.Context.IsReady && visualNovelCharacterPortraitEffectAction.Context.Scene == _003Cscene_003E5__2)
				{
					character = _003Cscene_003E5__2.GetCharacter(visualNovelCharacterPortraitEffectAction.Performance.WhoId);
					if (character != null && !character.IsExiting)
					{
						visualNovelCharacterPortraitEffectAction.Character = character;
						Nullable amplitude = visualNovelCharacterPortraitEffectAction.Performance.Amplitude;
						if (!amplitude.HasValue)
						{
							goto IL_015e;
						}
						EVisualNovelAmplitude valueOrDefault = amplitude.GetValueOrDefault();
						if ((int)valueOrDefault != 0)
						{
							if ((int)valueOrDefault != 2)
							{
								goto IL_015e;
							}
							num2 = 36f;
						}
						else
						{
							num2 = 12f;
						}
						goto IL_0165;
					}
				}
				goto end_IL_000e;
				IL_015e:
				num2 = 24f;
				goto IL_0165;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscene_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscene_003E5__2 = null;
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

	private readonly IVisualNovelPerformancePortraitEffect Performance;

	private VisualNovelCharacter? Character;

	private int? EffectVersion;

	private bool IsCompletionRequested;

	private bool IsReleased;

	public VisualNovelCharacterPortraitEffectAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformancePortraitEffect)performance;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__6))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool TryComplete()
	{
		if (!IsExecuting)
		{
			return false;
		}
		IsCompletionRequested = true;
		FinishPerformance();
		return true;
	}

	internal override void Release()
	{
		IsReleased = true;
		if (IsExecuting)
		{
			FinishPerformance();
		}
	}

	private void FinishPerformance()
	{
		if (Character != null && EffectVersion.HasValue)
		{
			Character.FinishEffect(EffectVersion.Value);
		}
	}
}
