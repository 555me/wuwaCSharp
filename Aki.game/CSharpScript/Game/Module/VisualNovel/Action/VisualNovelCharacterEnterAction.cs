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
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0494: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_04af: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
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
				UniTask removal;
				switch (num)
				{
				default:
					if (!visualNovelCharacterEnterAction.IsReleased && !visualNovelCharacterEnterAction.Context.IsStopped && visualNovelCharacterEnterAction.Context.IsReady)
					{
						_003Cscene_003E5__2 = visualNovelCharacterEnterAction.Context.Scene;
						val2 = visualNovelCharacterEnterAction.Context.EnsureResumedAsync();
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
					goto IL_0184;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e7;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0267;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ca;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01e7:
					val.GetResult();
					goto IL_0101;
					IL_02ca:
					val.GetResult();
					goto IL_0101;
					IL_0267:
					val.GetResult();
					val2 = visualNovelCharacterEnterAction.Context.EnsureResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_02ca;
					IL_0184:
					val.GetResult();
					val2 = visualNovelCharacterEnterAction.Context.EnsureResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_01e7;
					IL_00c0:
					val.GetResult();
					_003Crole_003E5__3 = visualNovelCharacterEnterAction.Performance.RoleConfig;
					if (_003Crole_003E5__3 != null)
					{
						visualNovelCharacterEnterAction.Context.View.SetAvatarConfig(visualNovelCharacterEnterAction.Performance.WhoId, _003Crole_003E5__3);
					}
					goto IL_0101;
					IL_02f7:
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
					IL_0101:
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
						goto IL_0184;
					}
					if (visualNovelCharacter != null)
					{
						goto IL_02f7;
					}
					if (_003Cscene_003E5__2.TryGetCharacterRemoval(visualNovelCharacterEnterAction.Performance.WhoId, out removal))
					{
						val = removal.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0267;
					}
					visualNovelCharacter = _003Cscene_003E5__2.CreateCharacter(visualNovelCharacterEnterAction.Performance.WhoId);
					if (visualNovelCharacter != null)
					{
						goto IL_02f7;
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

	private void FinishPerformance()
	{
		if (Character != null && VisibilityVersion.HasValue)
		{
			Character.FinishShow(VisibilityVersion.Value);
		}
	}
}
