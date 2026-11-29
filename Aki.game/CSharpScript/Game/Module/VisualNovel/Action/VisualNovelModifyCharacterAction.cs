using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelModifyCharacterAction : VisualNovelAction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelModifyCharacterAction _003C_003E4__this;

		private VisualNovelScene _003Cscene_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelModifyCharacterAction visualNovelModifyCharacterAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				if (!visualNovelModifyCharacterAction.IsReleased && !visualNovelModifyCharacterAction.Context.IsStopped && visualNovelModifyCharacterAction.Context.IsReady)
				{
					_003Cscene_003E5__2 = visualNovelModifyCharacterAction.Context.Scene;
					UniTask val2 = visualNovelModifyCharacterAction.Context.WaitUntilResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				goto end_IL_000e;
				IL_00a9:
				val.GetResult();
				if (!visualNovelModifyCharacterAction.IsReleased && !visualNovelModifyCharacterAction.Context.IsStopped && visualNovelModifyCharacterAction.Context.IsReady && visualNovelModifyCharacterAction.Context.Scene == _003Cscene_003E5__2)
				{
					IVisualNovelRoleConfig roleConfig = visualNovelModifyCharacterAction.Performance.RoleConfig;
					if (roleConfig != null)
					{
						visualNovelModifyCharacterAction.Context.View.SetAvatarConfig(visualNovelModifyCharacterAction.Performance.WhoId, roleConfig);
					}
					VisualNovelCharacter character = _003Cscene_003E5__2.GetCharacter(visualNovelModifyCharacterAction.Performance.WhoId);
					if (character != null && !character.IsExiting)
					{
						int? num2 = ((roleConfig != null) ? roleConfig.CustomLayer : ((int?)null));
						if (num2.HasValue)
						{
							int valueOrDefault = num2.GetValueOrDefault();
							_003Cscene_003E5__2.SetCharacterCustomLayer(character, valueOrDefault);
						}
						IVisualNovelPortraitTransform transform = visualNovelModifyCharacterAction.Performance.Transform;
						character.Modify((transform != null) ? transform.PosX : ((int?)null), (transform != null) ? transform.PosY : ((int?)null), (transform != null) ? transform.Scale : ((float?)null), (roleConfig != null) ? roleConfig.Expression : ((int?)null), (roleConfig != null) ? roleConfig.VisualEffect : ((Nullable)null), (roleConfig != null) ? roleConfig.HidePortrait : ((bool?)null));
					}
				}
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

	private readonly IVisualNovelPerformanceModifyRole Performance;

	private bool IsReleased;

	public VisualNovelModifyCharacterAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceModifyRole)performance;
	}

	[AsyncStateMachine(typeof(_003CExecuteCoreAsync_003Ed__3))]
	protected override UniTask ExecuteCoreAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteCoreAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteCoreAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal override void Release()
	{
		IsReleased = true;
	}
}
