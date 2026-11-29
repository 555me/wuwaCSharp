using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelCharacterMoveAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCharacterMoveAction _003C_003E4__this;

		private VisualNovelScene _003Cscene_003E5__2;

		private IVisualNovelRoleConfig _003Crole_003E5__3;

		private VisualNovelCharacter _003Ccharacter_003E5__4;

		private int _003CpreviousTransformVersion_003E5__5;

		private UCurveFloat _003Ccurve_003E5__6;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UCurveFloat?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0454: Unknown result type (might be due to invalid IL or missing references)
			//IL_045b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0470: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0494: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCharacterMoveAction visualNovelCharacterMoveAction = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<UCurveFloat> val2;
				UCurveFloat result;
				switch (num)
				{
				default:
					if (!visualNovelCharacterMoveAction.IsReleased && !visualNovelCharacterMoveAction.Context.IsStopped && visualNovelCharacterMoveAction.Context.IsReady)
					{
						_003Cscene_003E5__2 = visualNovelCharacterMoveAction.Context.Scene;
						val3 = visualNovelCharacterMoveAction.Context.WaitUntilResumedAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00bc;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bc;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022d;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01bc:
					result = val2.GetResult();
					_003Ccurve_003E5__6 = result;
					val3 = visualNovelCharacterMoveAction.Context.WaitUntilResumedAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_022d;
					IL_00bc:
					val.GetResult();
					if (visualNovelCharacterMoveAction.CanContinue(_003Cscene_003E5__2))
					{
						_003Crole_003E5__3 = visualNovelCharacterMoveAction.Performance.RoleConfig;
						if (_003Crole_003E5__3 != null)
						{
							visualNovelCharacterMoveAction.Context.View.SetAvatarConfig(visualNovelCharacterMoveAction.Performance.WhoId, _003Crole_003E5__3);
						}
						_003Ccharacter_003E5__4 = _003Cscene_003E5__2.GetCharacter(visualNovelCharacterMoveAction.Performance.WhoId);
						if (_003Ccharacter_003E5__4 != null && !_003Ccharacter_003E5__4.IsExiting)
						{
							_003CpreviousTransformVersion_003E5__5 = _003Ccharacter_003E5__4.TransformVersion;
							val2 = VisualNovelPerformanceUtility.LoadCustomCurveAsync(visualNovelCharacterMoveAction.Performance.EaseCurve).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CExecuteCoreAsync_003Ed__6>(ref val2, ref this);
								return;
							}
							goto IL_01bc;
						}
					}
					goto end_IL_000e;
					IL_022d:
					val.GetResult();
					if (visualNovelCharacterMoveAction.CanContinue(_003Cscene_003E5__2) && _003Cscene_003E5__2.GetCharacter(visualNovelCharacterMoveAction.Performance.WhoId) == _003Ccharacter_003E5__4 && !_003Ccharacter_003E5__4.IsExiting && _003Ccharacter_003E5__4.TransformVersion == _003CpreviousTransformVersion_003E5__5)
					{
						visualNovelCharacterMoveAction.Character = _003Ccharacter_003E5__4;
						IVisualNovelRoleConfig val4 = _003Crole_003E5__3;
						int? num2 = ((val4 != null) ? val4.CustomLayer : ((int?)null));
						if (num2.HasValue)
						{
							int valueOrDefault = num2.GetValueOrDefault();
							_003Cscene_003E5__2.SetCharacterCustomLayer(_003Ccharacter_003E5__4, valueOrDefault);
						}
						VisualNovelCharacter visualNovelCharacter = _003Ccharacter_003E5__4;
						IVisualNovelRoleConfig val5 = _003Crole_003E5__3;
						int? animationId = ((val5 != null) ? val5.Expression : ((int?)null));
						IVisualNovelRoleConfig val6 = _003Crole_003E5__3;
						Nullable visualEffect = ((val6 != null) ? val6.VisualEffect : ((Nullable)null));
						IVisualNovelRoleConfig val7 = _003Crole_003E5__3;
						visualNovelCharacter.Modify(null, null, null, animationId, visualEffect, (val7 != null) ? val7.HidePortrait : ((bool?)null));
						VisualNovelCharacterState state = _003Ccharacter_003E5__4.GetState();
						if (state != null)
						{
							IVisualNovelPortraitTransform transform = visualNovelCharacterMoveAction.Performance.Transform;
							state.Transform = VisualNovelTransform.Merge(_003Ccharacter_003E5__4.GetTransform(), (transform != null) ? transform.PosX : ((int?)null), (transform != null) ? transform.PosY : ((int?)null), (transform != null) ? transform.Scale : ((float?)null));
							float duration = (visualNovelCharacterMoveAction.IsCompletionRequested ? 0f : VisualNovelPerformanceUtility.ResolveDuration(visualNovelCharacterMoveAction.Performance.Duration.GetValueOrDefault(), visualNovelCharacterMoveAction.Context.PlaybackMode));
							LTweenEase ease = VisualNovelPerformanceUtility.ResolveEase(visualNovelCharacterMoveAction.Performance.EaseCurve);
							VisualNovelCharacterMoveParameters parameters = new VisualNovelCharacterMoveParameters(state, duration, ease, _003Ccurve_003E5__6);
							UniTask val8 = _003Ccharacter_003E5__4.MoveAsync(parameters);
							visualNovelCharacterMoveAction.TransformVersion = _003Ccharacter_003E5__4.TransformVersion;
							val = val8.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
								return;
							}
							break;
						}
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscene_003E5__2 = null;
				_003Crole_003E5__3 = null;
				_003Ccharacter_003E5__4 = null;
				_003Ccurve_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscene_003E5__2 = null;
			_003Crole_003E5__3 = null;
			_003Ccharacter_003E5__4 = null;
			_003Ccurve_003E5__6 = null;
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

	private readonly IVisualNovelPerformanceMove Performance;

	private VisualNovelCharacter? Character;

	private int? TransformVersion;

	private bool IsCompletionRequested;

	private bool IsReleased;

	public VisualNovelCharacterMoveAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceMove)performance;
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

	private bool CanContinue(VisualNovelScene scene)
	{
		if (!IsReleased && !Context.IsStopped && Context.IsReady)
		{
			return Context.Scene == scene;
		}
		return false;
	}

	private void FinishPerformance()
	{
		if (Character != null && TransformVersion.HasValue)
		{
			Character.FinishMove(TransformVersion.Value);
		}
	}
}
