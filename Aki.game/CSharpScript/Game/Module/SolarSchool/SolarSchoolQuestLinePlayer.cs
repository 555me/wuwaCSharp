using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

internal sealed class SolarSchoolQuestLinePlayer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ESolarSchoolQuestLineMask mask;

		public SolarSchoolQuestLinePlayer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestLinePlayer solarSchoolQuestLinePlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (mask != ESolarSchoolQuestLineMask.None)
				{
					solarSchoolQuestLinePlayer.Hide();
					solarSchoolQuestLinePlayer.Stop();
					UniTask val2 = solarSchoolQuestLinePlayer.Sequence.PlaySequenceAsync("Mission_In", new CustomPromise<bool>());
					solarSchoolQuestLinePlayer.ApplyMask(mask);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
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

	private readonly LevelSequencePlayer Sequence;

	private readonly UUIItem Panel;

	private readonly UUIItem Top;

	private readonly UUIItem Middle;

	private readonly UUIItem Bottom;

	public SolarSchoolQuestLinePlayer(UUIItem root, UUIItem panel, UUIItem top, UUIItem middle, UUIItem bottom)
	{
		Sequence = new LevelSequencePlayer(root);
		Panel = panel;
		Top = top;
		Middle = middle;
		Bottom = bottom;
		Panel.SetAlpha(0f);
		Panel.SetUIActive(true);
		Top.SetUIActive(true);
		Middle.SetUIActive(true);
		Bottom.SetUIActive(true);
	}

	public void Hide()
	{
		Panel.SetAlpha(0f);
	}

	private void ApplyMask(ESolarSchoolQuestLineMask mask)
	{
		Top.SetAlpha(((mask & ESolarSchoolQuestLineMask.Top) != 0) ? 1f : 0f);
		Middle.SetAlpha(((mask & ESolarSchoolQuestLineMask.Middle) != 0) ? 1f : 0f);
		Bottom.SetAlpha(((mask & ESolarSchoolQuestLineMask.Bottom) != 0) ? 1f : 0f);
		Panel.SetAlpha((mask != ESolarSchoolQuestLineMask.None) ? 1f : 0f);
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__8))]
	public UniTask PlayAsync(ESolarSchoolQuestLineMask mask)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mask = mask;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Stop()
	{
		Sequence.StopPlayingSequence(needEvent: false, toLastFrame: false);
	}

	public void Clear()
	{
		Stop();
		Sequence.Clear();
	}
}
