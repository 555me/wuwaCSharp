using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.OperationRestrict;
using CSharpScript.Game.Module.Dialogue;
using CSharpScript.Game.Module.VisualNovel.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelPlayer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteActionAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelPlayer _003C_003E4__this;

		public VisualNovelAction action;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelPlayer visualNovelPlayer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					visualNovelPlayer.CurrentAction = action;
					action.SetPlaybackRate(visualNovelPlayer.Context.PlaybackRate);
					action.SetPaused(visualNovelPlayer.Context.IsPaused);
					UniTask val = action.ExecuteAsync();
					if (visualNovelPlayer.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
					{
						action.TryComplete();
					}
					val2 = val.SuppressCancellationThrow().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteActionAsync_003Ed__28>(ref val2, ref this);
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
				action.Release();
				if (visualNovelPlayer.CurrentAction == action)
				{
					visualNovelPlayer.CurrentAction = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VisualNovelPlayer _003C_003E4__this;

		private IReadOnlyList<ActionInfo> _003CplaybackActions_003E5__2;

		private int _003Cindex_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelPlayer visualNovelPlayer = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0057;
				}
				if (!visualNovelPlayer.Context.IsPrepared)
				{
					visualNovelPlayer.Fail("视觉小说尚未完成预加载");
					result = false;
				}
				else
				{
					if (visualNovelPlayer.Context.IsReady)
					{
						visualNovelPlayer.BindViewEvents();
						goto IL_0057;
					}
					visualNovelPlayer.Fail("视觉小说界面没有绑定 Scene 和 View");
					result = false;
				}
				goto end_IL_000e;
				IL_0057:
				try
				{
					Awaiter val;
					UniTask val2;
					ActionInfo val3;
					ActionParams val4;
					ShowTalk val5;
					ActionParams val6;
					PlayMovie val7;
					switch (num)
					{
					default:
						_003CplaybackActions_003E5__2 = visualNovelPlayer.Context.Script.GetPlaybackActions();
						_003Cindex_003E5__3 = 0;
						goto IL_026f;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00eb;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0182;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0256;
						}
						IL_026f:
						if (_003Cindex_003E5__3 >= _003CplaybackActions_003E5__2.Count || visualNovelPlayer.ErrorMessage != null || visualNovelPlayer.Context.IsStopped)
						{
							break;
						}
						val2 = visualNovelPlayer.Context.WaitUntilAutoAdvanceResumedAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_00eb;
						IL_00eb:
						val.GetResult();
						if (visualNovelPlayer.Context.IsStopped)
						{
							break;
						}
						val3 = _003CplaybackActions_003E5__2[_003Cindex_003E5__3];
						val4 = val3.Params;
						val5 = (ShowTalk)(object)((val4 is ShowTalk) ? val4 : null);
						if (val5 != null)
						{
							val2 = visualNovelPlayer.PlayDialogueAsync(val5);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_0182;
						}
						val6 = val3.Params;
						val7 = (PlayMovie)(object)((val6 is PlayMovie) ? val6 : null);
						if (val7 != null && !string.IsNullOrEmpty(val7.VideoName))
						{
							bool remainViewWhenEnd = ((_003Cindex_003E5__3 + 1 < _003CplaybackActions_003E5__2.Count) ? (_003CplaybackActions_003E5__2[_003Cindex_003E5__3 + 1].Params is PlayMovie) : visualNovelPlayer.Context.RemainLastMovieView);
							val2 = visualNovelPlayer.PlayMovieAsync(val7, remainViewWhenEnd);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_0256;
						}
						goto IL_025d;
						IL_0182:
						val.GetResult();
						goto IL_025d;
						IL_025d:
						_003Cindex_003E5__3++;
						goto IL_026f;
						IL_0256:
						val.GetResult();
						goto IL_025d;
					}
					int num2;
					if (visualNovelPlayer.ErrorMessage == null)
					{
						num2 = ((!visualNovelPlayer.Context.IsStopped) ? 1 : 0);
						if (num2 != 0)
						{
							visualNovelPlayer.Context.ReadRecord.Commit(visualNovelPlayer.Context.SyncReadRecord);
						}
					}
					else
					{
						num2 = 0;
					}
					result = (byte)num2 != 0;
				}
				finally
				{
					if (num < 0)
					{
						visualNovelPlayer.Context.ReadRecord.DiscardPending();
						visualNovelPlayer.UnbindViewEvents();
						visualNovelPlayer.StopPendingOperations();
						visualNovelPlayer.Context.Assets.Clear();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CPlayDialogueAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelPlayer _003C_003E4__this;

		public ShowTalk showTalk;

		private VisualNovelItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelPlayer visualNovelPlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				bool currentItemWasRead;
				int? readPlotKeyId;
				DialogueItem dialogueItem;
				VisualNovelAction visualNovelAction;
				switch (num)
				{
				default:
					dialogueItem = visualNovelPlayer.Context.Script.Select(showTalk);
					_003Citem_003E5__2 = ((dialogueItem == null) ? null : visualNovelPlayer.Context.GetItem(dialogueItem));
					goto IL_0404;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0174;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01db;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03b0;
					}
					IL_017b:
					val2 = visualNovelPlayer.Context.WaitUntilAutoAdvanceResumedAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDialogueAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01db;
					IL_00c3:
					val.GetResult();
					if (visualNovelPlayer.Context.IsReady)
					{
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							visualNovelPlayer.Context.Scene.PrepareAsync(_003Citem_003E5__2),
							visualNovelPlayer.Context.View.PrepareAsync(_003Citem_003E5__2)
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDialogueAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_0174;
					}
					goto IL_017b;
					IL_0174:
					val.GetResult();
					goto IL_017b;
					IL_0404:
					if (_003Citem_003E5__2 != null && visualNovelPlayer.ErrorMessage == null && !visualNovelPlayer.Context.IsStopped)
					{
						val2 = visualNovelPlayer.Context.Assets.PreloadAsync(_003Citem_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDialogueAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_00c3;
					}
					break;
					IL_03b0:
					val.GetResult();
					if (visualNovelPlayer.ErrorMessage == null && !visualNovelPlayer.Context.IsStopped)
					{
						visualNovelPlayer.Context.Script.RecordDialogue(_003Citem_003E5__2.Id);
						visualNovelPlayer.RecordPlotKey(_003Citem_003E5__2);
					}
					_003Citem_003E5__2 = visualNovelPlayer.Context.NextItem;
					goto IL_0404;
					IL_01db:
					val.GetResult();
					if (visualNovelPlayer.Context.IsStopped)
					{
						break;
					}
					visualNovelPlayer.Context.Script.Select(_003Citem_003E5__2.Id);
					visualNovelPlayer.Context.CurrentItem = _003Citem_003E5__2;
					currentItemWasRead = visualNovelPlayer.CurrentItemWasRead;
					readPlotKeyId = _003Citem_003E5__2.ReadPlotKeyId;
					visualNovelPlayer.CurrentItemWasRead = readPlotKeyId.HasValue && readPlotKeyId.GetValueOrDefault() > 0 && visualNovelPlayer.Context.ReadRecord.IsRead(_003Citem_003E5__2.ReadPlotKeyId.Value);
					if (visualNovelPlayer.Context.PlaybackMode == EVisualNovelPlaybackMode.FastForward)
					{
						if (currentItemWasRead && !visualNovelPlayer.CurrentItemWasRead)
						{
							visualNovelPlayer.StopFastForward();
						}
						else
						{
							visualNovelPlayer.SetPlaybackRate(visualNovelPlayer.GetFastForwardRate());
						}
					}
					dialogueItem = visualNovelPlayer.Context.Script.GetNextItem(_003Citem_003E5__2.Id);
					visualNovelPlayer.Context.NextItem = ((dialogueItem == null) ? null : visualNovelPlayer.Context.GetItem(dialogueItem));
					visualNovelAction = visualNovelPlayer.Context.ActionCenter.Create(visualNovelPlayer.Context, _003Citem_003E5__2);
					if (visualNovelAction == null)
					{
						visualNovelPlayer.Fail($"视觉小说不支持节点类型: id={_003Citem_003E5__2.Id};type={_003Citem_003E5__2.Type}");
						break;
					}
					val2 = visualNovelPlayer.ExecuteActionAsync(visualNovelAction);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDialogueAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_03b0;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CPlayMovieAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisualNovelPlayer _003C_003E4__this;

		public PlayMovie movie;

		public bool remainViewWhenEnd;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelPlayer visualNovelPlayer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visualNovelPlayer.CurrentItemWasRead = false;
					visualNovelPlayer.StopFastForward();
					VisualNovelMovieAction action = new VisualNovelMovieAction(visualNovelPlayer.Context, movie, remainViewWhenEnd);
					UniTask val = visualNovelPlayer.ExecuteActionAsync(action);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMovieAsync_003Ed__27>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public VisualNovelPlayer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelPlayer visualNovelPlayer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0239;
				}
				IReadOnlyList<ActionInfo> playbackActions = visualNovelPlayer.Context.Script.GetPlaybackActions();
				if (playbackActions.Count != 0)
				{
					IEnumerator<ActionInfo> enumerator = playbackActions.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ActionParams val2 = enumerator.Current.Params;
							ShowTalk val3 = (ShowTalk)(object)((val2 is ShowTalk) ? val2 : null);
							if (val3 == null)
							{
								continue;
							}
							HashSet<int> hashSet = new HashSet<int>();
							IEnumerator<DialogueItem> enumerator2 = visualNovelPlayer.Context.Script.GetItems(val3).GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									DialogueItem current = enumerator2.Current;
									if (visualNovelPlayer.Context.GetItem(current) == null)
									{
										visualNovelPlayer.Fail($"视觉小说不支持 TalkItem: id={current.Id};type={current.Config.Type}");
										result = false;
									}
									else
									{
										if (hashSet.Add(current.Id))
										{
											continue;
										}
										visualNovelPlayer.Fail($"视觉小说存在重复的 TalkItem Id: {current.Id}");
										result = false;
									}
									goto end_IL_000e;
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator2?.Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					ActionParams val4 = playbackActions[0].Params;
					ShowTalk val5 = (ShowTalk)(object)((val4 is ShowTalk) ? val4 : null);
					if (val5 != null)
					{
						IReadOnlyList<DialogueItem> items = visualNovelPlayer.Context.Script.GetItems(val5);
						VisualNovelItem visualNovelItem = ((items.Count > 0) ? visualNovelPlayer.Context.GetItem(items[0]) : null);
						if (visualNovelItem != null)
						{
							UniTask val6 = visualNovelPlayer.Context.Assets.PreloadAsync(visualNovelItem);
							val = val6.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareAsync_003Ed__23>(ref val, ref this);
								return;
							}
							goto IL_0239;
						}
					}
					goto IL_0240;
				}
				visualNovelPlayer.Fail("视觉小说剧本没有可播放内容");
				result = false;
				goto end_IL_000e;
				IL_0239:
				val.GetResult();
				goto IL_0240;
				IL_0240:
				if (visualNovelPlayer.Context.IsStopped)
				{
					result = false;
				}
				else
				{
					SetPlotMode? plotMode = visualNovelPlayer.Context.Script.GetPlotMode();
					IVisualNovelConfig val7 = ((plotMode != null) ? plotMode.VisualNovelConfig : null);
					List<string> list = ((val7 != null) ? val7.InitialAudioEvents : null);
					if (list != null)
					{
						float valueOrDefault = ((val7 != null) ? val7.EndFadeOutTime : ((float?)null)).GetValueOrDefault();
						List<string>.Enumerator enumerator3 = list.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								string current2 = enumerator3.Current;
								visualNovelPlayer.Context.Audio.PlayEvent(current2, valueOrDefault, completeByDuration: false);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					visualNovelPlayer.Context.IsPrepared = true;
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CShowChoicesAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public VisualNovelPlayer _003C_003E4__this;

		public VisualNovelItem item;

		private VisualNovelChoiceData _003CchoiceData_003E5__2;

		private UniTaskCompletionSource<int> _003Cpromise_003E5__3;

		private int _003CoptionIndex_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisualNovelPlayer visualNovelPlayer = _003C_003E4__this;
			int result2;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<int> val2;
				int result;
				switch (num)
				{
				default:
					val3 = visualNovelPlayer.Context.WaitUntilAutoAdvanceResumedAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowChoicesAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0084;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0236;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029d;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_029d:
					result = val2.GetResult();
					_003CoptionIndex_003E5__4 = result;
					if (visualNovelPlayer.ChoicePromise == _003Cpromise_003E5__3)
					{
						visualNovelPlayer.ChoicePromise = null;
					}
					val3 = visualNovelPlayer.Context.WaitUntilResumedAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowChoicesAsync_003Ed__29>(ref val, ref this);
						return;
					}
					break;
					IL_0084:
					val.GetResult();
					if (visualNovelPlayer.Context.IsStopped)
					{
						result2 = -1;
					}
					else
					{
						_003CchoiceData_003E5__2 = visualNovelPlayer.CreateChoiceData(item);
						if (_003CchoiceData_003E5__2.Options.Count == 0)
						{
							visualNovelPlayer.Fail($"TalkItem {item.Id} 没有可显示的选项");
							result2 = -1;
						}
						else if (visualNovelPlayer.Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
						{
							result2 = visualNovelPlayer.SelectFirstAvailableOption(item, _003CchoiceData_003E5__2.Options, skipSelected: true);
						}
						else
						{
							if (item.OptionInteractionType != (Nullable)0)
							{
								visualNovelPlayer.StopUltraFastForward("choice");
								visualNovelPlayer.StopFastForward();
								if (visualNovelPlayer.Context.PlaybackRate != 1f)
								{
									visualNovelPlayer.SetPlaybackRate(1f);
								}
								_003Cpromise_003E5__3 = new UniTaskCompletionSource<int>();
								visualNovelPlayer.ChoicePromise = _003Cpromise_003E5__3;
								visualNovelPlayer.PendingChoiceData = _003CchoiceData_003E5__2;
								val3 = visualNovelPlayer.Context.View.ShowChoicesAsync(_003CchoiceData_003E5__2);
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowChoicesAsync_003Ed__29>(ref val, ref this);
									return;
								}
								goto IL_0236;
							}
							result2 = visualNovelPlayer.SelectFirstAvailableOption(item, _003CchoiceData_003E5__2.Options, skipSelected: false);
						}
					}
					goto end_IL_000e;
					IL_0236:
					val.GetResult();
					val2 = _003Cpromise_003E5__3.Task.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CShowChoicesAsync_003Ed__29>(ref val2, ref this);
						return;
					}
					goto IL_029d;
				}
				val.GetResult();
				visualNovelPlayer.Context.View.HideChoices();
				visualNovelPlayer.PendingChoiceData = null;
				if (visualNovelPlayer.Context.IsStopped)
				{
					result2 = -1;
				}
				else if (_003CoptionIndex_003E5__4 < 0 && visualNovelPlayer.ErrorMessage != null)
				{
					result2 = -1;
				}
				else if (_003CoptionIndex_003E5__4 < 0 || _003CoptionIndex_003E5__4 >= _003CchoiceData_003E5__2.Options.Count)
				{
					visualNovelPlayer.Fail($"TalkItem {item.Id} 的选项下标无效: {_003CoptionIndex_003E5__4}");
					result2 = -1;
				}
				else
				{
					VisualNovelChoiceOption visualNovelChoiceOption = _003CchoiceData_003E5__2.Options[_003CoptionIndex_003E5__4];
					visualNovelPlayer.ConfirmChoice(item, visualNovelChoiceOption);
					result2 = visualNovelChoiceOption.SourceIndex;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CchoiceData_003E5__2 = null;
				_003Cpromise_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CchoiceData_003E5__2 = null;
			_003Cpromise_003E5__3 = null;
			_003C_003Et__builder.SetResult(result2);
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

	private EVisualNovelPlaybackMode PlaybackModeBeforeFastForward;

	private UniTaskCompletionSource<int>? ChoicePromise;

	private VisualNovelChoiceData? PendingChoiceData;

	private VisualNovelAction? CurrentAction;

	private IVisualNovelView? BoundView;

	private List<string>? InputTagsBeforeLock;

	private bool InputWasLocked;

	private VisualNovelAudioEvent? CharacterVoice;

	private int VoiceAvgTalkerId;

	private bool CurrentItemWasRead;

	private bool FastForwardStoppedUntilRelease;

	public VisualNovelContext Context { get; }

	public string? ErrorMessage { get; private set; }

	public bool UltraFastForwardBlocked { get; set; }

	public VisualNovelPlayer(VisualNovelContext context)
	{
		Context = context;
		Context.BindPlayer(this);
	}

	[AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__23))]
	public UniTask<bool> PrepareAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__24))]
	public UniTask<bool> PlayAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDialogueAsync_003Ed__25))]
	private UniTask PlayDialogueAsync(ShowTalk showTalk)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDialogueAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.showTalk = showTalk;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDialogueAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecordPlotKey(VisualNovelItem item)
	{
		int? plotKeyId = item.PlotKeyId;
		if (plotKeyId.HasValue)
		{
			Context.ReadRecord.Record(plotKeyId.Value);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayMovieAsync_003Ed__27))]
	private UniTask PlayMovieAsync(PlayMovie movie, bool remainViewWhenEnd)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMovieAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.movie = movie;
		obj.remainViewWhenEnd = remainViewWhenEnd;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMovieAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteActionAsync_003Ed__28))]
	private UniTask ExecuteActionAsync(VisualNovelAction action)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteActionAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.action = action;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteActionAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowChoicesAsync_003Ed__29))]
	public UniTask<int> ShowChoicesAsync(VisualNovelItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowChoicesAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowChoicesAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void NotifyChoiceCommitted()
	{
		if (PendingChoiceData != null)
		{
			PendingChoiceData = null;
			CurrentItemWasRead = false;
			FastForwardStoppedUntilRelease = false;
		}
	}

	private VisualNovelChoiceData CreateChoiceData(VisualNovelItem item)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		List<VisualNovelChoiceOption> list = new List<VisualNovelChoiceOption>();
		foreach (VisualNovelOption option in item.Options)
		{
			if (!option.Hidden)
			{
				bool flag = IsConditionMet(option);
				if (flag || !option.HideWhenConditionUnmet)
				{
					bool isRead = ((int)item.OptionGroupType == 1 || option.ReadMarkEnabled) && option.PlotOptionId.HasValue && Context.ReadRecord.Contains(option.PlotOptionId.Value);
					bool isLocked = !flag;
					EVisualNovelChoiceState choiceState = GetChoiceState(isLocked, isRead);
					string optionTextKey = GetOptionTextKey(option, isLocked);
					string optionConditionText = GetOptionConditionText(option, isLocked);
					VisualNovelChoiceOption item2 = new VisualNovelChoiceOption(option.SourceIndex, option.PlotOptionId, choiceState, optionTextKey, optionConditionText, option.ConfirmBoxId);
					list.Add(item2);
				}
			}
		}
		return new VisualNovelChoiceData(item.QuestionTextKey, list, item.OptionGroupType);
	}

	private bool IsConditionMet(VisualNovelOption option)
	{
		if (option.Condition != null)
		{
			return Context.ConfigCenter.IsOptionConditionMet(option.Condition);
		}
		return true;
	}

	private static EVisualNovelChoiceState GetChoiceState(bool isLocked, bool isRead)
	{
		if (isLocked)
		{
			return EVisualNovelChoiceState.Locked;
		}
		if (isRead)
		{
			return EVisualNovelChoiceState.Selected;
		}
		return EVisualNovelChoiceState.Unselected;
	}

	private static string GetOptionTextKey(VisualNovelOption option, bool isLocked)
	{
		if (isLocked && !string.IsNullOrEmpty(option.TextKeyWhenConditionUnmet))
		{
			return option.TextKeyWhenConditionUnmet;
		}
		if (!string.IsNullOrEmpty(option.TextKey))
		{
			return option.TextKey;
		}
		if (option.TextId.HasValue)
		{
			return $"[TextId: {option.TextId.Value}]";
		}
		return string.Empty;
	}

	private string GetOptionConditionText(VisualNovelOption option, bool isLocked)
	{
		if (option.Condition == null)
		{
			return string.Empty;
		}
		if (isLocked && option.HideConditionTextWhenUnmet)
		{
			return string.Empty;
		}
		string optionConditionText = Context.ConfigCenter.GetOptionConditionText(option.Condition);
		if (!string.IsNullOrEmpty(optionConditionText))
		{
			return optionConditionText;
		}
		if (!isLocked || !option.HasLockTip)
		{
			return string.Empty;
		}
		return ConfigMultiTextLang.GetLocalTextNew(option.LockTipTextKey, (string)null) ?? string.Empty;
	}

	private int SelectFirstAvailableOption(VisualNovelItem item, IReadOnlyList<VisualNovelChoiceOption> options, bool skipSelected)
	{
		foreach (VisualNovelChoiceOption option in options)
		{
			if (option.State != EVisualNovelChoiceState.Locked && (!skipSelected || !HasSelectedOption(option)))
			{
				ConfirmChoice(item, option);
				return option.SourceIndex;
			}
		}
		string errorMessage = (skipSelected ? $"TalkItem {item.Id} 没有尚未选择的可用选项" : $"TalkItem {item.Id} 没有可自动选择的选项");
		Fail(errorMessage);
		return -1;
	}

	private bool HasSelectedOption(VisualNovelChoiceOption option)
	{
		if (option.PlotOptionId.HasValue)
		{
			return Context.ReadRecord.Contains(option.PlotOptionId.Value);
		}
		return false;
	}

	public void ContinueDialogue()
	{
		if (!Context.IsStopped)
		{
			ApplyJump(Context.Script.GetCurrentJump());
		}
	}

	private bool ApplyJump(DialogueJump? jump)
	{
		if (!jump.HasValue)
		{
			return false;
		}
		if (jump.Value.EndsDialogue)
		{
			Context.Script.Jump(jump.Value);
			Context.NextItem = null;
			return true;
		}
		DialogueItem dialogueItem = Context.Script.Jump(jump.Value);
		if (dialogueItem == null)
		{
			Fail($"找不到目标 TalkItem: {jump.Value.TargetId}");
			return true;
		}
		Context.NextItem = Context.GetItem(dialogueItem);
		if (Context.NextItem == null)
		{
			Fail($"找不到可播放的目标 TalkItem: {dialogueItem.Id}");
		}
		return true;
	}

	private void ConfirmChoice(VisualNovelItem item, VisualNovelChoiceOption option)
	{
		option.PlotOptionId?.ToString();
		int? plotOptionId = option.PlotOptionId;
		if (plotOptionId.HasValue)
		{
			Context.ReadRecord.Record(plotOptionId.Value);
		}
		if (!ApplyJump(Context.Script.SelectOption(option.SourceIndex)?.Jump))
		{
			ContinueDialogue();
		}
	}

	public void Fail(string errorMessage)
	{
		ErrorMessage = errorMessage;
		Context.NextItem = null;
		Log.Instance.Error((ELogModule)353, (ELogAuthor)44, errorMessage, default(ReadOnlySpan<(string, object)>));
	}

	public void Stop()
	{
		if (!Context.IsStopped)
		{
			Context.Audio.StopVoice();
			UnbindViewEvents();
			Context.Stop();
			SetScenePaused(paused: true);
			StopPendingOperations();
			Context.CancelExecutingActions();
		}
	}

	public void Pause()
	{
		if (Context.IsReady)
		{
			EndFastForward();
			if (Context.Pause())
			{
				CurrentAction?.SetPaused(paused: true);
				SetScenePaused(paused: true);
				Context.View.SetPaused(paused: true);
			}
		}
	}

	public void Resume()
	{
		if (Context.IsPaused && Context.IsReady)
		{
			SetScenePaused(paused: false);
			Context.View.SetPaused(paused: false);
			CurrentAction?.SetPaused(paused: false);
			Context.Resume();
			TryCompleteCurrentActionForSkip();
		}
	}

	public void SetDialogueVisible(bool visible)
	{
		Context.DialogueVisible = visible;
		Context.View.SetDialogueVisible(visible);
	}

	public void SetAutoButtonVisible(bool visible)
	{
		Context.AutoButtonVisible = visible;
		Context.View.SetAutoButtonVisible(visible);
		Context.View.SetPlaybackMode(Context.PlaybackMode);
	}

	public void SetReviewButtonVisible(bool visible)
	{
		Context.ReviewButtonVisible = visible;
		Context.View.SetReviewButtonVisible(visible);
	}

	public void SetMenuButtonVisible(bool visible)
	{
		Context.MenuButtonVisible = visible;
		Context.View.SetMenuButtonVisible(visible);
	}

	public void SetAccelerateButtonVisible(bool visible)
	{
		visible = visible && Context.FastForwardEnabled;
		Context.AccelerateButtonVisible = visible;
		Context.View.SetAccelerateButtonVisible(visible);
	}

	public void SetHideUiButtonVisible(bool visible)
	{
		Context.HideUiButtonVisible = visible;
		Context.View.SetHideUiButtonVisible(visible);
	}

	public void SetUltraFastForwardButtonVisible(bool visible)
	{
		Context.UltraFastForwardButtonVisible = visible;
		Context.View.SetUltraFastForwardButtonVisible(visible);
	}

	private void BindViewEvents()
	{
		UnbindViewEvents();
		IVisualNovelView visualNovelView = (BoundView = Context.View);
		visualNovelView.ContinueRequested += OnContinue;
		visualNovelView.ChoiceSelected += OnChoiceSelected;
		visualNovelView.AutoPlayRequested += ToggleAutoPlay;
		visualNovelView.FastForwardStarted += StartFastForward;
		visualNovelView.FastForwardEnded += EndFastForward;
		visualNovelView.UltraFastForwardRequested += StartUltraFastForward;
		visualNovelView.SetPlaybackMode(Context.PlaybackMode);
	}

	private void UnbindViewEvents()
	{
		IVisualNovelView boundView = BoundView;
		if (boundView != null)
		{
			BoundView = null;
			boundView.ContinueRequested -= OnContinue;
			boundView.ChoiceSelected -= OnChoiceSelected;
			boundView.AutoPlayRequested -= ToggleAutoPlay;
			boundView.FastForwardStarted -= StartFastForward;
			boundView.FastForwardEnded -= EndFastForward;
			boundView.UltraFastForwardRequested -= StartUltraFastForward;
		}
	}

	private void OnContinue()
	{
		if (!Context.IsPaused && !Context.IsInputLocked)
		{
			CurrentAction?.TryComplete();
		}
	}

	private void OnChoiceSelected(int optionIndex)
	{
		if (!Context.IsPaused && !Context.IsInputLocked)
		{
			UniTaskCompletionSource<int>? choicePromise = ChoicePromise;
			ChoicePromise = null;
			choicePromise?.TrySetResult(optionIndex);
		}
	}

	private void ToggleAutoPlay()
	{
		if (!Context.IsPaused && !Context.IsInputLocked)
		{
			EVisualNovelPlaybackMode playbackMode = ((Context.PlaybackMode != EVisualNovelPlaybackMode.Auto) ? EVisualNovelPlaybackMode.Auto : EVisualNovelPlaybackMode.Manual);
			SetPlaybackMode(playbackMode);
		}
	}

	private void StartFastForward()
	{
		if (!Context.FastForwardEnabled || FastForwardStoppedUntilRelease)
		{
			RejectFastForward(FastForwardStoppedUntilRelease ? "stoppedUntilRelease" : "disabled");
			return;
		}
		if (Context.IsPaused || Context.IsInputLocked || PendingChoiceData != null)
		{
			VisualNovelPlayer visualNovelPlayer = this;
			string reason;
			if (PendingChoiceData != null)
			{
				reason = "choicePending";
			}
			else
			{
				reason = (Context.IsPaused ? "paused" : "inputLocked");
			}
			visualNovelPlayer.RejectFastForward(reason);
			return;
		}
		EVisualNovelPlaybackMode playbackMode = Context.PlaybackMode;
		if ((uint)(playbackMode - 2) <= 1u)
		{
			RejectFastForward("alreadyFast");
			return;
		}
		PlaybackModeBeforeFastForward = Context.PlaybackMode;
		SetPlaybackMode(EVisualNovelPlaybackMode.FastForward);
	}

	private void EndFastForward()
	{
		FastForwardStoppedUntilRelease = false;
		if (!Context.IsInputLocked && Context.PlaybackMode == EVisualNovelPlaybackMode.FastForward)
		{
			SetPlaybackMode(PlaybackModeBeforeFastForward);
		}
	}

	private void RejectFastForward(string reason)
	{
	}

	private void StopFastForward()
	{
		if (!Context.IsInputLocked && Context.PlaybackMode == EVisualNovelPlaybackMode.FastForward)
		{
			FastForwardStoppedUntilRelease = true;
			SetPlaybackMode(PlaybackModeBeforeFastForward);
		}
	}

	private void StartUltraFastForward()
	{
		if (!Context.IsPaused && !Context.IsInputLocked && !UltraFastForwardBlocked)
		{
			SetPlaybackMode(EVisualNovelPlaybackMode.UltraFastForward);
		}
	}

	public void SetPlaybackMode(EVisualNovelPlaybackMode playbackMode)
	{
		if (!Context.IsPaused && (playbackMode != EVisualNovelPlaybackMode.FastForward || Context.FastForwardEnabled) && (PendingChoiceData == null || (playbackMode != EVisualNovelPlaybackMode.FastForward && playbackMode != EVisualNovelPlaybackMode.UltraFastForward && playbackMode != EVisualNovelPlaybackMode.Skip)))
		{
			Context.SetPlaybackMode(playbackMode);
			Context.Audio.SetVoiceEnabled(playbackMode != EVisualNovelPlaybackMode.UltraFastForward);
			Context.View.SetPlaybackMode(playbackMode);
			SetInputLocked(playbackMode == EVisualNovelPlaybackMode.UltraFastForward);
			SetPlaybackRate(playbackMode switch
			{
				EVisualNovelPlaybackMode.FastForward => GetFastForwardRate(), 
				EVisualNovelPlaybackMode.UltraFastForward => Context.UltraFastForwardRate, 
				_ => 1f, 
			});
			TryCompleteCurrentActionForSkip();
		}
	}

	private float GetFastForwardRate()
	{
		if (!CurrentItemWasRead)
		{
			return Context.FastForwardRate;
		}
		return Context.ReadFastForwardRate;
	}

	public void StopUltraFastForward(string reason)
	{
		if (Context.PlaybackMode == EVisualNovelPlaybackMode.UltraFastForward)
		{
			SetPlaybackMode(EVisualNovelPlaybackMode.Manual);
		}
	}

	public void SetPlaybackRate(float playbackRate)
	{
		if (PendingChoiceData != null && playbackRate > 1f)
		{
			return;
		}
		Context.SetPlaybackRate(playbackRate);
		if (Context.IsReady)
		{
			foreach (VisualNovelCharacter character in Context.Scene.GetCharacters())
			{
				character.SetPlaybackRate(Context.PlaybackRate);
			}
			Context.Scene.GetBackground()?.SetPlaybackRate(Context.PlaybackRate);
			Context.View.SetPlaybackRate(Context.PlaybackRate);
		}
		Context.Effects.SetPlaybackRate(Context.PlaybackRate);
		CurrentAction?.SetPlaybackRate(Context.PlaybackRate);
	}

	internal void PrepareCharacter(VisualNovelCharacter character)
	{
		character.SetPlaybackRate(Context.PlaybackRate);
		character.SetPaused(Context.IsPaused);
		character.SetTemporarilyHidden(Context.AreCharactersTemporarilyHidden);
		int avgTalkerId = character.GetAvgTalkerId();
		character.SetSpeaking(avgTalkerId != 0 && avgTalkerId == Context.CurrentAvgTalkerId);
		if (avgTalkerId == VoiceAvgTalkerId)
		{
			VisualNovelAudioEvent? characterVoice = CharacterVoice;
			if (characterVoice != null && !characterVoice.IsCompleted)
			{
				character.SetVoice(CharacterVoice);
			}
		}
	}

	internal void RefreshCharacterSpeakingState()
	{
		foreach (VisualNovelCharacter character in Context.Scene.GetCharacters())
		{
			if (character.CharacterId.HasValue)
			{
				int avgTalkerId = character.GetAvgTalkerId();
				character.SetSpeaking(avgTalkerId != 0 && avgTalkerId == Context.CurrentAvgTalkerId);
			}
		}
	}

	internal void SetCharacterVoice(int avgTalkerId, VisualNovelAudioEvent voice)
	{
		CharacterVoice = voice;
		VoiceAvgTalkerId = avgTalkerId;
		if (avgTalkerId == 0)
		{
			return;
		}
		foreach (VisualNovelCharacter character in Context.Scene.GetCharacters())
		{
			if (character.CharacterId.HasValue && character.GetAvgTalkerId() == avgTalkerId)
			{
				character.SetVoice(voice);
			}
		}
	}

	private void SetScenePaused(bool paused)
	{
		Context.Effects.SetPaused(paused);
		if (!Context.IsReady)
		{
			return;
		}
		foreach (VisualNovelCharacter character in Context.Scene.GetCharacters())
		{
			character.SetPaused(paused);
		}
		Context.Scene.GetBackground()?.SetPaused(paused);
	}

	private void TryCompleteCurrentActionForSkip()
	{
		if (!Context.IsPaused && Context.PlaybackMode == EVisualNovelPlaybackMode.Skip)
		{
			CurrentAction?.TryComplete();
		}
	}

	private void StopPendingOperations()
	{
		SetInputLocked(locked: false);
		ChoicePromise?.TrySetResult(-1);
		ChoicePromise = null;
		PendingChoiceData = null;
		VisualNovelAction? currentAction = CurrentAction;
		CurrentAction = null;
		currentAction?.Release();
	}

	private void SetInputLocked(bool locked)
	{
		if (Context.IsInputLocked != locked)
		{
			Context.SetInputLocked(locked);
			if (Context.IsReady)
			{
				Context.View.SetInputLocked(locked);
			}
			if (locked)
			{
				LockPlayerInput();
			}
			else
			{
				RestorePlayerInput();
			}
		}
	}

	private void LockPlayerInput()
	{
		LevelEventLockInputState instance = LevelEventLockInputState.Instance;
		InputWasLocked = instance.RealLockInput;
		InputTagsBeforeLock = (InputWasLocked ? new List<string>(instance.InputTagNames) : null);
		OperationRestrictUtils.Instance.SetInputDisableAll();
		InputDistributeController.Instance.RefreshInputTag();
	}

	private void RestorePlayerInput()
	{
		LevelEventLockInputState instance = LevelEventLockInputState.Instance;
		if (!instance.RealLockInput || instance.InputTagNames.Count != 0)
		{
			InputTagsBeforeLock = null;
			InputWasLocked = false;
			return;
		}
		if (InputWasLocked)
		{
			instance.Lock(InputTagsBeforeLock ?? new List<string>());
		}
		else
		{
			OperationRestrictUtils.Instance.SetInputUnlock();
		}
		InputTagsBeforeLock = null;
		InputWasLocked = false;
		InputDistributeController.Instance.RefreshInputTag();
	}
}
