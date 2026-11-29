using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelCharacterEnterAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCharacterEnterAction _003C_003E4__this;

		private VisualNovelScene _003Cscene_003E5__2;

		private IVisualNovelRoleConfig _003Crole_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0502: Unknown result type (might be due to invalid IL or missing references)
			//IL_0509: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04af: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCharacterEnterAction visualNovelCharacterEnterAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				VisualNovelCharacter visualNovelCharacter;
				IVisualNovelRoleConfig val3;
				int? num2;
				IVisualNovelPortraitTransform transform;
				VisualNovelCharacter visualNovelCharacter2;
				float? x;
				float? y;
				float? scale;
				IVisualNovelRoleConfig val4;
				int? animationId;
				IVisualNovelRoleConfig val5;
				Nullable visualEffect;
				IVisualNovelRoleConfig val6;
				float duration;
				float duration2;
				UniTask val7;
				switch (num)
				{
				default:
					if (!visualNovelCharacterEnterAction.IsReleased && !visualNovelCharacterEnterAction.Context.IsStopped && visualNovelCharacterEnterAction.Context.IsReady)
					{
						_003Cscene_003E5__2 = visualNovelCharacterEnterAction.Context.Scene;
						val2 = visualNovelCharacterEnterAction.Context.WaitUntilResumedAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00c0;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0202;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0282;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02e5;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0521:
					if (visualNovelCharacterEnterAction.CanContinue(_003Cscene_003E5__2))
					{
						visualNovelCharacter = _003Cscene_003E5__2.GetCharacter(visualNovelCharacterEnterAction.Performance.WhoId);
						if (visualNovelCharacter != null && visualNovelCharacter.IsExiting)
						{
							val2 = visualNovelCharacter.WaitForExitAsync();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
								return;
							}
							goto IL_019f;
						}
						if (visualNovelCharacter != null)
						{
							goto IL_0312;
						}
						if (_003Cscene_003E5__2.TryGetCharacterRemoval(visualNovelCharacterEnterAction.Performance.WhoId, out var removal))
						{
							val = removal.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
								return;
							}
							goto IL_0282;
						}
						visualNovelCharacter = _003Cscene_003E5__2.CreateCharacter(visualNovelCharacterEnterAction.Performance.WhoId);
						if (visualNovelCharacter != null)
						{
							goto IL_0312;
						}
					}
					goto end_IL_000e;
					IL_0312:
					visualNovelCharacterEnterAction.Character = visualNovelCharacter;
					visualNovelCharacterEnterAction.Context.Player.PrepareCharacter(visualNovelCharacter);
					val3 = _003Crole_003E5__3;
					num2 = ((val3 != null) ? val3.CustomLayer : ((int?)null));
					if (num2.HasValue)
					{
						int valueOrDefault = num2.GetValueOrDefault();
						_003Cscene_003E5__2.SetCharacterCustomLayer(visualNovelCharacter, valueOrDefault);
					}
					transform = visualNovelCharacterEnterAction.Performance.Transform;
					visualNovelCharacter2 = visualNovelCharacter;
					x = ((transform != null) ? transform.PosX : ((int?)null));
					y = ((transform != null) ? transform.PosY : ((int?)null));
					scale = ((transform != null) ? transform.Scale : ((float?)null));
					val4 = _003Crole_003E5__3;
					animationId = ((val4 != null) ? val4.Expression : ((int?)null));
					val5 = _003Crole_003E5__3;
					visualEffect = ((val5 != null) ? val5.VisualEffect : ((Nullable)null));
					val6 = _003Crole_003E5__3;
					visualNovelCharacter2.Modify(x, y, scale, animationId, visualEffect, (val6 != null) ? val6.HidePortrait : ((bool?)null));
					duration = visualNovelCharacterEnterAction.Performance.FadeInTime ?? visualNovelCharacterEnterAction.Context.CharacterEnterDuration;
					duration2 = (visualNovelCharacterEnterAction.IsCompletionRequested ? 0f : VisualNovelPerformanceUtility.ResolveDuration(duration, visualNovelCharacterEnterAction.Context.PlaybackMode));
					val7 = visualNovelCharacter.ShowAsync(duration2);
					visualNovelCharacterEnterAction.VisibilityVersion = visualNovelCharacter.VisibilityVersion;
					val = val7.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_0202:
					val.GetResult();
					goto IL_0521;
					IL_02e5:
					val.GetResult();
					goto IL_0521;
					IL_00c0:
					val.GetResult();
					if (visualNovelCharacterEnterAction.CanContinue(_003Cscene_003E5__2))
					{
						_003Crole_003E5__3 = visualNovelCharacterEnterAction.Performance.RoleConfig;
						if (_003Crole_003E5__3 != null)
						{
							visualNovelCharacterEnterAction.Context.View.SetAvatarConfig(visualNovelCharacterEnterAction.Performance.WhoId, _003Crole_003E5__3);
						}
						goto IL_0521;
					}
					goto end_IL_000e;
					IL_0282:
					val.GetResult();
					val2 = visualNovelCharacterEnterAction.Context.WaitUntilResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_02e5;
					IL_019f:
					val.GetResult();
					val2 = visualNovelCharacterEnterAction.Context.WaitUntilResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0202;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscene_003E5__2 = null;
				_003Crole_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscene_003E5__2 = null;
			_003Crole_003E5__3 = null;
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

	private readonly IVisualNovelPerformanceEnter Performance;

	private VisualNovelCharacter? Character;

	private int? VisibilityVersion;

	private bool IsCompletionRequested;

	private bool IsReleased;

	public VisualNovelCharacterEnterAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceEnter)performance;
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
		if (Character != null && VisibilityVersion.HasValue)
		{
			Character.FinishShow(VisibilityVersion.Value);
		}
	}
}
