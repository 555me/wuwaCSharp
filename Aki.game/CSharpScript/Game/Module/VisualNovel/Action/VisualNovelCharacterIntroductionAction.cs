using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelCharacterIntroductionAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCharacterIntroductionAction _003C_003E4__this;

		private VisualNovelDelayAction _003CdisplayDuration_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCharacterIntroductionAction visualNovelCharacterIntroductionAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a7;
				}
				if (visualNovelCharacterIntroductionAction.CharacterId <= 0)
				{
					Log.Instance.Error((ELogModule)353, (ELogAuthor)44, "角色介绍配置缺少有效角色 Id", default(ReadOnlySpan<(string, object)>));
				}
				else if (!visualNovelCharacterIntroductionAction.Context.View.ShowCharacterIntroduction(visualNovelCharacterIntroductionAction.CharacterId))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("view", visualNovelCharacterIntroductionAction.Context.View.GetType().Name);
					buffer[1] = ("characterId", visualNovelCharacterIntroductionAction.CharacterId);
					instance.Error((ELogModule)353, (ELogAuthor)44, "当前视觉小说界面不支持角色介绍表现", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					float duration = VisualNovelPerformanceUtility.ResolveDuration(visualNovelCharacterIntroductionAction.Duration, visualNovelCharacterIntroductionAction.Context.PlaybackMode);
					if (!visualNovelCharacterIntroductionAction.CompleteRequested)
					{
						_003CdisplayDuration_003E5__2 = new VisualNovelDelayAction(visualNovelCharacterIntroductionAction.Context, duration);
						visualNovelCharacterIntroductionAction.DisplayDuration = _003CdisplayDuration_003E5__2;
						_003CdisplayDuration_003E5__2.SetPlaybackRate(visualNovelCharacterIntroductionAction.PlaybackRate);
						_003CdisplayDuration_003E5__2.SetPaused(visualNovelCharacterIntroductionAction.IsPaused);
						UniTask val2 = _003CdisplayDuration_003E5__2.ExecuteAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_01a7;
					}
					visualNovelCharacterIntroductionAction.Context.View.HideCharacterIntroduction();
				}
				goto end_IL_000e;
				IL_01a7:
				val.GetResult();
				_003CdisplayDuration_003E5__2.Release();
				visualNovelCharacterIntroductionAction.DisplayDuration = null;
				visualNovelCharacterIntroductionAction.Context.View.HideCharacterIntroduction();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdisplayDuration_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdisplayDuration_003E5__2 = null;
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

	private readonly int CharacterId;

	private readonly float Duration;

	private VisualNovelDelayAction? DisplayDuration;

	private bool CompleteRequested;

	public VisualNovelCharacterIntroductionAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		IVisualNovelPerformanceRoleIntroduction val = (IVisualNovelPerformanceRoleIntroduction)performance;
		IVisualNovelRoleIntroductionSolarSchool roleIntroductionConfig = val.RoleIntroductionConfig;
		CharacterId = ((roleIntroductionConfig != null) ? roleIntroductionConfig.IntroductionId : 0);
		IVisualNovelRoleIntroductionSolarSchool roleIntroductionConfig2 = val.RoleIntroductionConfig;
		Duration = ((roleIntroductionConfig2 != null) ? roleIntroductionConfig2.Duration : ((float?)null)) ?? context.CharacterIntroductionDuration;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__5))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetPlaybackRate(float playbackRate)
	{
		base.SetPlaybackRate(playbackRate);
		DisplayDuration?.SetPlaybackRate(playbackRate);
	}

	public override void SetPaused(bool paused)
	{
		base.SetPaused(paused);
		DisplayDuration?.SetPaused(paused);
	}

	public override bool TryComplete()
	{
		if (!IsExecuting)
		{
			return false;
		}
		CompleteRequested = true;
		VisualNovelDelayAction? displayDuration = DisplayDuration;
		if (displayDuration != null && displayDuration.TryComplete())
		{
			return true;
		}
		Context.View.HideCharacterIntroduction();
		return true;
	}

	internal override void Release()
	{
		CompleteRequested = true;
		DisplayDuration?.Release();
		DisplayDuration = null;
		Context.View.HideCharacterIntroduction();
	}
}
