using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel.Action;

public sealed class VisualNovelCharacterExitAction : VisualNovelAction
{
	private sealed class CharacterExit
	{
		public readonly VisualNovelCharacter Character;

		public int? VisibilityVersion;

		public bool HasFinishedOwnHide;

		public CharacterExit(VisualNovelCharacter character)
		{
			Character = character;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteCoreAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCharacterExitAction _003C_003E4__this;

		private VisualNovelScene _003Cscene_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCharacterExitAction visualNovelCharacterExitAction = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!visualNovelCharacterExitAction.IsReleased && !visualNovelCharacterExitAction.Context.IsStopped && visualNovelCharacterExitAction.Context.IsReady)
					{
						_003Cscene_003E5__2 = visualNovelCharacterExitAction.Context.Scene;
						val2 = visualNovelCharacterExitAction.Context.WaitUntilResumedAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_00b5;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00b5:
					val.GetResult();
					if (visualNovelCharacterExitAction.CanContinue(_003Cscene_003E5__2))
					{
						if (visualNovelCharacterExitAction.Performance.AllExit == true)
						{
							List<VisualNovelCharacter> list = new List<VisualNovelCharacter>(_003Cscene_003E5__2.GetCharacters());
							UniTask[] array = new UniTask[list.Count];
							for (int i = 0; i < list.Count; i++)
							{
								array[i] = visualNovelCharacterExitAction.ExitCharacterAsync(_003Cscene_003E5__2, list[i]);
							}
							val2 = UniTask.WhenAll(array);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
								return;
							}
							goto IL_0195;
						}
						VisualNovelCharacter character = _003Cscene_003E5__2.GetCharacter(visualNovelCharacterExitAction.Performance.WhoId);
						if (character != null)
						{
							val2 = visualNovelCharacterExitAction.ExitCharacterAsync(_003Cscene_003E5__2, character);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteCoreAsync_003Ed__6>(ref val, ref this);
								return;
							}
							break;
						}
					}
					goto end_IL_000e;
					IL_0195:
					val.GetResult();
					goto end_IL_000e;
				}
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExitCharacterAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelCharacterExitAction _003C_003E4__this;

		public VisualNovelScene scene;

		public VisualNovelCharacter character;

		private CharacterExit _003Cexit_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelCharacterExitAction visualNovelCharacterExitAction = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				}
				if ((uint)(num - 1) <= 1u)
				{
					goto IL_0155;
				}
				UniTask val2;
				float duration2 = default;
				if (visualNovelCharacterExitAction.CanContinue(scene) && character.CharacterId.HasValue && scene.GetCharacter(character.CharacterId.Value) == character)
				{
					if (!character.BeginExit())
					{
						val2 = character.WaitForExitAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitCharacterAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_00da;
					}
					_003Cexit_003E5__2 = new CharacterExit(character);
					visualNovelCharacterExitAction.CharacterExits.Add(_003Cexit_003E5__2);
					float duration = visualNovelCharacterExitAction.Performance.FadeOutTime ?? visualNovelCharacterExitAction.Context.CharacterExitDuration;
					duration2 = (visualNovelCharacterExitAction.IsCompletionRequested ? 0f : VisualNovelPerformanceUtility.ResolveDuration(duration, visualNovelCharacterExitAction.Context.PlaybackMode));
					goto IL_0155;
				}
				goto end_IL_000e;
				IL_0155:
				try
				{
					if (num != 1)
					{
						if (num == 2)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02a6;
						}
						UniTask val3 = character.HideAsync(duration2);
						_003Cexit_003E5__2.VisibilityVersion = character.VisibilityVersion;
						if (visualNovelCharacterExitAction.IsCompletionRequested || visualNovelCharacterExitAction.IsReleased)
						{
							FinishPerformance(_003Cexit_003E5__2);
						}
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitCharacterAsync_003Ed__7>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val.GetResult();
					int num2 = (_003Cexit_003E5__2.HasFinishedOwnHide ? (_003Cexit_003E5__2.VisibilityVersion.Value + 1) : _003Cexit_003E5__2.VisibilityVersion.Value);
					if (character.VisibilityVersion == num2)
					{
						val2 = scene.RemoveCharacterAsync(character);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExitCharacterAsync_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_02a6;
					}
					goto end_IL_0155;
					IL_02a6:
					val.GetResult();
					end_IL_0155:;
				}
				finally
				{
					if (num < 0)
					{
						character.EndExit();
					}
				}
				goto end_IL_000e;
				IL_00da:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cexit_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cexit_003E5__2 = null;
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

	private readonly IVisualNovelPerformanceExit Performance;

	private readonly List<CharacterExit> CharacterExits = new List<CharacterExit>();

	private bool IsCompletionRequested;

	private bool IsReleased;

	public VisualNovelCharacterExitAction(VisualNovelContext context, IVisualNovelPerformanceBase performance)
		: base(context)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		Performance = (IVisualNovelPerformanceExit)performance;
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

	[AsyncStateMachine(typeof(_003CExitCharacterAsync_003Ed__7))]
	private UniTask ExitCharacterAsync(VisualNovelScene scene, VisualNovelCharacter character)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExitCharacterAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.scene = scene;
		obj.character = character;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExitCharacterAsync_003Ed__7>(ref obj);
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
		foreach (CharacterExit characterExit in CharacterExits)
		{
			FinishPerformance(characterExit);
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

	private static void FinishPerformance(CharacterExit exit)
	{
		if (exit.VisibilityVersion.HasValue && !exit.HasFinishedOwnHide && exit.Character.VisibilityVersion == exit.VisibilityVersion.Value)
		{
			exit.HasFinishedOwnHide = true;
			exit.Character.FinishHide(exit.VisibilityVersion.Value);
		}
	}
}
