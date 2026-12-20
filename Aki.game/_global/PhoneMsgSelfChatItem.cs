using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneMsgSelfChatItem : SyncGridProxyAbstract<PhoneMsgChatData>, IPhoneMsgChatItem
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass29_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass29_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.TryLoadDynamicDialogNodeAsync(obj.path);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed>(ref val2, ref this);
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

		public PhoneMsgSelfChatItem _003C_003E4__this;

		public string path;

		[AsyncStateMachine(typeof(_003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed))]
		internal UniTask _003CTryLoadDynamicDialogNode_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayChatContentAnimationAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem phoneMsgSelfChatItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phoneMsgSelfChatItem.PlayChatContentAnimationAsync(afterAnswer: false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayChatContentAnimationAsync_003Ed__41>(ref val2, ref this);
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
	private struct _003CPlayChatContentAnimationAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		public bool afterAnswer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem phoneMsgSelfChatItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fe;
					}
					phoneMsgSelfChatItem.GetItem(5).SetUIActive(false);
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					val2 = phoneMsgSelfChatItem.LevelSequencePlayer.PlaySequenceAsync(phoneMsgSelfChatItem.GetChatContentSequenceName(afterAnswer), stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayChatContentAnimationAsync_003Ed__42>(ref val, ref this);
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
				val2 = phoneMsgSelfChatItem.PlayRedDotAnimationAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayChatContentAnimationAsync_003Ed__42>(ref val, ref this);
					return;
				}
				goto IL_00fe;
				IL_00fe:
				val.GetResult();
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
	private struct _003CPlayEmojiOptionAnimationAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem phoneMsgSelfChatItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = phoneMsgSelfChatItem.LevelSequencePlayer.PlaySequenceAsync("Reply_Emote_Out", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEmojiOptionAnimationAsync_003Ed__49>(ref val2, ref this);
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
	private struct _003CPlayOptionHideAnimationAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem phoneMsgSelfChatItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				}
				UniTask val2;
				if (phoneMsgSelfChatItem.PhoneMsgChatData.ContentType == EChatMsgType.TextOption)
				{
					val2 = phoneMsgSelfChatItem.PlayTextOptionAnimationAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayOptionHideAnimationAsync_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_007d;
				}
				if (phoneMsgSelfChatItem.PhoneMsgChatData.ContentType == EChatMsgType.EmojiOption)
				{
					val2 = phoneMsgSelfChatItem.PlayEmojiOptionAnimationAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayOptionHideAnimationAsync_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_00e9;
				}
				goto end_IL_000e;
				IL_00e9:
				val.GetResult();
				goto end_IL_000e;
				IL_007d:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayRedDotAnimationAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem phoneMsgSelfChatItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				PhoneMsgChatData? phoneMsgChatData = phoneMsgSelfChatItem.PhoneMsgChatData;
				if (phoneMsgChatData != null && phoneMsgChatData.IsSendError)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = phoneMsgSelfChatItem.LevelSequencePlayer.PlaySequenceAsync("Red_Tips", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRedDotAnimationAsync_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				goto end_IL_000e;
				IL_00a0:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTextOptionAnimationAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem phoneMsgSelfChatItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = phoneMsgSelfChatItem.LevelSequencePlayer.PlaySequenceAsync("Reply_Out", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTextOptionAnimationAsync_003Ed__47>(ref val2, ref this);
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
	private struct _003CPlayVoicePlayingAnimationAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Expected Obj, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0182;
				}
				CS_0024_003C_003E8__locals11.LevelSequencePlayer.PlaySequencePurely("Voice_Play_Loop");
				float voiceDuration = CS_0024_003C_003E8__locals11.PhoneMsgChatData.VoiceDuration;
				if (voiceDuration >= 20f && voiceDuration <= 180000f)
				{
					CS_0024_003C_003E8__locals11.VoiceCustomPromise = new CustomPromise<bool>();
					TTimerAction val2 = (float delta) =>
					{
						CS_0024_003C_003E8__locals11.VoiceCustomPromise?.SetResult(true);
						CS_0024_003C_003E8__locals11.VoiceCustomPromise = null;
						CS_0024_003C_003E8__locals11.VoiceHandle = null;
						CS_0024_003C_003E8__locals11.StopVoicePlayingAnimation();
					};
					CS_0024_003C_003E8__locals11.VoiceHandle = TimerSystem.GameplayTimeInstance.Delay(val2, voiceDuration, (Stat)null, (string)null, true, 1f);
					val = CS_0024_003C_003E8__locals11.VoiceCustomPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayVoicePlayingAnimationAsync_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_0182;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ShortMessageId", CS_0024_003C_003E8__locals11.PhoneMsgChatData.ShortMessageId);
				ref(string, object) reference = ref buffer[1];
				ITalkItem? talkItem = CS_0024_003C_003E8__locals11.PhoneMsgChatData.TalkItem;
				reference = ("TalkItemId", (talkItem != null) ? talkItem.Id : (-1));
				buffer[2] = ("VoiceDuration", voiceDuration);
				instance.Error((ELogModule)319, (ELogAuthor)44, "[PhoneMsgSelfChatItem] 语音时长超出定时器合理范围", (ReadOnlySpan<(string, object)>)buffer);
				goto end_IL_000e;
				IL_0182:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowVoiceTextPanel_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowVoiceTextPanel_003Ed__58>(ref val, ref this);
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
	private struct _003CTryLoadDynamicDialogNodeAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgSelfChatItem _003C_003E4__this;

		public string path;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgSelfChatItem phoneMsgSelfChatItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00de;
				}
				UUIItem item = phoneMsgSelfChatItem.GetItem(21);
				if (string.IsNullOrEmpty(path))
				{
					item.SetUIActive(false);
					phoneMsgSelfChatItem.DynamicDialogActorPath = string.Empty;
				}
				else
				{
					item.SetUIActive(true);
					if (phoneMsgSelfChatItem.DynamicDialogActorPath != path)
					{
						phoneMsgSelfChatItem.DynamicDialogActorPath = path;
						phoneMsgSelfChatItem.DestroyDynamicDialogActor();
						val = LguiUtil.Instance.LoadPrefabByAsync(path, item, null, (EResourceLoadPriority)100).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CTryLoadDynamicDialogNodeAsync_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_00de;
					}
				}
				goto end_IL_000e;
				IL_00de:
				AActor result = val.GetResult();
				phoneMsgSelfChatItem.DynamicDialogActor = result;
				if (phoneMsgSelfChatItem.DynamicDialogActor != null && ((UnrealObject)phoneMsgSelfChatItem.DynamicDialogActor).IsValid())
				{
					TArray<UActorComponent> val2 = phoneMsgSelfChatItem.DynamicDialogActor.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					if (val2 != null && val2.Num() > 0)
					{
						UActorComponent val3 = val2.Get(0);
						UUIItem uiItem = (UUIItem)(object)((val3 is UUIItem) ? val3 : null);
						phoneMsgSelfChatItem.DialogSequencePlayer = new LevelSequencePlayer(uiItem);
						phoneMsgSelfChatItem.DialogSequencePlayer.PlayLevelSequenceByName("Idle");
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

	protected PhoneMsgChatData? PhoneMsgChatData;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private AActor? DynamicDialogActor;

	private LevelSequencePlayer? DialogSequencePlayer;

	private readonly List<string> PhraseDataList = new List<string>();

	private readonly List<int> EmojiDataList = new List<int>();

	private bool IsUnPlayStart = true;

	private GenericLayout<PhoneMsgPhraseItem, string>? PhraseLayout;

	private GenericLayout<PhoneMsgEmojiItem, int>? EmojiLayout;

	private float TextOptionAnimItemAlpha;

	private float TextOptionAnimItemAnchorOffsetY;

	private float EmojiOptionAnimItemAlpha;

	private float EmojiOptionAnimItemStretchBottom;

	private TimerHandle? VoiceHandle;

	private CustomPromise<bool>? VoiceCustomPromise;

	protected PhoneMsgLinkButton? LinkButton;

	public Action<int, int>? OnOptionItemClickDelegate;

	public Action<int>? OnItemClickDelegate;

	private string DynamicDialogActorPath = string.Empty;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUITexture)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIScrollViewWithScrollbarComponent)),
			(14, typeof(UUILayoutBase)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIScrollViewWithScrollbarComponent)),
			(18, typeof(UUILayoutBase)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIText)),
			(26, typeof(UUIButtonComponent)),
			(27, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action(OnBtnPicClick)),
			(26, new Action(OnBtnSelfClick))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LinkButton = new PhoneMsgLinkButton();
		UUIText? text = GetText(4);
		UUIText text2 = GetText(2);
		text.bGameRichText = true;
		text.richText = true;
		text2.bGameRichText = true;
		text2.richText = true;
		EmojiLayout = new GenericLayout<PhoneMsgEmojiItem, int>(GetLayoutBase(18), CreatePhoneMsgEmojiItem);
		PhraseLayout = new GenericLayout<PhoneMsgPhraseItem, string>(GetLayoutBase(14), CreatePhoneMsgPhraseItem);
		UUIItem item = GetItem(20);
		TextOptionAnimItemAlpha = item.Alpha;
		TextOptionAnimItemAnchorOffsetY = item.GetAnchorOffsetY();
		UUIItem item2 = GetItem(16);
		EmojiOptionAnimItemAlpha = item2.Alpha;
		EmojiOptionAnimItemStretchBottom = item2.GetStretchBottom();
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatDialogShowAfterChange);
		EventSystem.Instance.Add(EEventName.OnNameChange, (Action)RefreshSpeakerName);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		LinkButton.CreateByActor(((UActorComponent)GetItem(27)).GetOwner());
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshChatDialogShowAfterChange);
		EventSystem.Instance.Remove(EEventName.OnNameChange, (Action)RefreshSpeakerName);
	}

	public override void Refresh(PhoneMsgChatData data)
	{
		PhoneMsgChatData = data;
		IsUnPlayStart = true;
		UpdateOptionData();
		RefreshDisplayItem();
		ResetTextOptionAnimItem();
		ResetEmojiOptionAnimItem();
		RefreshTimeText();
		RefreshSpeakerInfo();
		RefreshChatContent();
		RefreshChatDialogShow();
	}

	private void UpdateOptionData()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (PhoneMsgChatData == null || PhoneMsgChatData.TalkItem == null)
		{
			return;
		}
		List<ITalkOption> options = PhoneMsgChatData.TalkItem.Options;
		if (options == null || options.Count == 0)
		{
			return;
		}
		PhraseDataList.Clear();
		EmojiDataList.Clear();
		int count = options.Count;
		for (int i = 0; i < count; i++)
		{
			ITalkOption val = options[i];
			if (val.TypeParams == null)
			{
				if (val.TidTalkOption.Length > 0)
				{
					string item = PublicUtil.Instance.GetFlowConfigLocalText(val.TidTalkOption) ?? "";
					PhraseDataList.Add(item);
				}
			}
			else if ((int)val.TypeParams.Type == 5)
			{
				int valueOrDefault = ((ITalkOptionPhoneMessageEmoji)val.TypeParams).EmojiId.GetValueOrDefault();
				EmojiDataList.Add(valueOrDefault);
			}
		}
	}

	private void RefreshTimeText()
	{
		((UUIItem)GetText(0)).SetUIActive(false);
	}

	private void RefreshSpeakerInfo()
	{
		GetText(2).SetText(PhoneMsgChatData.SpeakerName, true);
		UUIText text = GetText(11);
		if (text != null)
		{
			text.SetText(PhoneMsgChatData.SpeakerName, true);
		}
		UUITexture texture = GetTexture(1);
		int speakerIcon = PhoneMsgChatData.SpeakerIcon;
		if (speakerIcon != 0)
		{
			PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(speakerIcon, needLog: false);
			if (playerHeadData != null)
			{
				SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), texture);
			}
		}
		else
		{
			string speakerHeadIconPath = PhoneMsgChatData.SpeakerHeadIconPath;
			if (StringUtils.IsEmpty(speakerHeadIconPath))
			{
				((UUIItem)texture).SetUIActive(false);
			}
			else
			{
				SetTextureShowUntilLoaded(speakerHeadIconPath, texture);
			}
		}
	}

	private void RefreshSpeakerName()
	{
		string text = FunctionModel.Instance.GetPlayerName() ?? "";
		if (!string.IsNullOrEmpty(text) && PhoneMsgChatData != null)
		{
			PhoneMsgChatData.SpeakerName = text;
			GetText(2).SetText(text, true);
			UUIText text2 = GetText(11);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
	}

	public void RefreshChatDialogShow()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		int currentUsingChatDialogId = PhoneMsgModel.Instance.CurrentUsingChatDialogId;
		Nullable chatDialogConfig = PhoneMsgConfig.Instance.GetChatDialogConfig(currentUsingChatDialogId);
		if (chatDialogConfig.HasValue)
		{
			ChatDialog value = chatDialogConfig.Value;
			string bgPath = value.BgPath;
			SetSpriteByPath(bgPath, GetSprite(10), setSize: false);
			UUIText? text = GetText(4);
			value = chatDialogConfig.Value;
			((UUIItem)text).SetColor(FColor.FromHex(value.TextColor));
			UUIItem? item = GetItem(22);
			value = chatDialogConfig.Value;
			item.SetColor(FColor.FromHex(value.TextColor));
			value = chatDialogConfig.Value;
			TryLoadDynamicDialogNode(value.SpineItemPath);
			bool isUsingDefaultChatBg = PhoneMsgModel.Instance.IsUsingDefaultChatBg;
			((UUIItem)GetText(2)).SetUIActive(isUsingDefaultChatBg);
			UUIText? text2 = GetText(11);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(!isUsingDefaultChatBg);
			}
		}
	}

	public void RefreshChatDialogShowAfterChange()
	{
		RefreshChatDialogShow();
	}

	private void TryLoadDynamicDialogNode(string? path)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass29_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.path = path;
		UiAsyncTask task = new UiAsyncTask("PhoneMsgSelfChatItem.TryLoadDynamicDialogNode", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass29_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass29_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass29_0._003C_003CTryLoadDynamicDialogNode_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	[AsyncStateMachine(typeof(_003CTryLoadDynamicDialogNodeAsync_003Ed__30))]
	private UniTask TryLoadDynamicDialogNodeAsync(string? path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryLoadDynamicDialogNodeAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryLoadDynamicDialogNodeAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyDynamicDialogActor()
	{
		if (DynamicDialogActor != null && ((UnrealObject)DynamicDialogActor).IsValid())
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(DynamicDialogActor, true);
			DynamicDialogActor = null;
		}
	}

	private void RefreshDisplayItem()
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		EChatMsgType contentType = PhoneMsgChatData.ContentType;
		GetItem(12).SetUIActive(contentType == EChatMsgType.TextOption);
		GetItem(16).SetUIActive(contentType == EChatMsgType.EmojiOption);
		GetItem(7).SetUIActive(false);
		GetItem(5).SetUIActive(PhoneMsgChatData.IsSendError);
		((UUIItem)GetTexture(6)).SetUIActive(contentType == EChatMsgType.Emoji);
		if (contentType == EChatMsgType.Attachment)
		{
			Nullable config = ConfigPhoneMessageAttachmentById.GetConfig(PhoneMsgChatData.ContentNum, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PhoneMessageAttachment valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Type;
			}
			string text = (string)obj;
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(text == "Image" || text == "Spine");
			GetItem(27).SetUIActive(text == "InformationView" || text == "CoordinateTeleport");
		}
		else
		{
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
			GetItem(27).SetUIActive(false);
		}
		bool flag = contentType == EChatMsgType.Voice;
		GetItem(3).SetUIActive((contentType == EChatMsgType.Text) | flag);
		((UUISelectableComponent)GetButton(26)).SetSelfInteractive(contentType != EChatMsgType.Text);
		GetItem(22).SetUIActive(flag);
		GetItem(23).SetUIActive(flag);
		GetItem(24).SetUIActive(false);
		((UUIItem)GetText(25)).SetUIActive(flag);
	}

	private void RefreshChatContent()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		switch (PhoneMsgChatData.ContentType)
		{
		case EChatMsgType.Text:
			GetText(4).SetText(PhoneMsgChatData.ContentStr, true);
			break;
		case EChatMsgType.Emoji:
		{
			int contentNum = PhoneMsgChatData.ContentNum;
			string emojiTexturePathByEmojiId = PhoneMsgModel.Instance.GetEmojiTexturePathByEmojiId(contentNum);
			if (!string.IsNullOrEmpty(emojiTexturePathByEmojiId))
			{
				SetTextureByPath(emojiTexturePathByEmojiId, GetTexture(6));
			}
			break;
		}
		case EChatMsgType.Attachment:
		{
			Nullable config = ConfigPhoneMessageAttachmentById.GetConfig(PhoneMsgChatData.ContentNum, true);
			if (!config.HasValue)
			{
				break;
			}
			PhoneMessageAttachment value = config.Value;
			bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
			switch (value.Type)
			{
			case "Image":
			case "Spine":
			{
				((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(true);
				string thumbnailMaleVariant = value.ThumbnailMaleVariant;
				if (string.IsNullOrEmpty(thumbnailMaleVariant))
				{
					thumbnailMaleVariant = value.Thumbnail;
				}
				else
				{
					thumbnailMaleVariant = (flag ? value.ThumbnailMaleVariant : value.Thumbnail);
				}
				SetTextureByPath(thumbnailMaleVariant, GetTexture(9));
				break;
			}
			case "InformationView":
			{
				GetItem(27).SetUIActive(true);
				string text3 = null;
				int num3 = 0;
				int num4 = 0;
				num3 = value.Id;
				if (value.InformationViewIdMaleVariant == 0)
				{
					text3 = $"PhoneMessageAttachment_{num3}_InformationViewHyperlinkText";
					num4 = value.InformationViewId;
				}
				else if (flag)
				{
					text3 = $"PhoneMessageAttachment_{num3}_InformationViewHyperlinkTextMaleVariant";
					num4 = value.InformationViewIdMaleVariant;
				}
				else
				{
					text3 = $"PhoneMessageAttachment_{num3}_InformationViewHyperlinkText";
					num4 = value.InformationViewId;
				}
				LinkButton.RefreshContent(text3, num4, PhoneMsgChatData);
				break;
			}
			case "CoordinateTeleport":
				GetItem(27).SetUIActive(true);
				LinkButton.RefreshCoordinateContent(PhoneMsgChatData);
				break;
			}
			break;
		}
		case EChatMsgType.TextOption:
			PhraseLayout.RefreshByData(PhraseDataList);
			break;
		case EChatMsgType.EmojiOption:
			EmojiLayout.RefreshByData(EmojiDataList);
			break;
		case EChatMsgType.Voice:
		{
			UUIText? text = GetText(4);
			UUIText text2 = GetText(25);
			int val = (int)Math.Round(PhoneMsgChatData.VoiceDuration / 1000f, MidpointRounding.AwayFromZero);
			val = Math.Max(val, 1);
			int num = ConfigCommonParamById.GetIntConfig("OneSecondToSpace") ?? 1;
			int val2 = ConfigCommonParamById.GetIntConfig("MaxTimeLength") ?? 40;
			StringBuilder stringBuilder = new StringBuilder();
			if (val > 1)
			{
				int num2 = Math.Min(val - 1, val2);
				stringBuilder.Append(' ', num2 * num);
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
			handler.AppendFormatted(val);
			handler.AppendLiteral("″");
			stringBuilder2.Append(ref handler);
			text.SetText(stringBuilder.ToString(), true);
			text2.SetText(PhoneMsgChatData.ContentStr, true);
			break;
		}
		case EChatMsgType.Task:
		case EChatMsgType.Birthday:
		case EChatMsgType.Reward:
		case EChatMsgType.Tips:
			break;
		}
	}

	private PhoneMsgEmojiItem CreatePhoneMsgEmojiItem()
	{
		return new PhoneMsgEmojiItem
		{
			OnClickDelegate = OnOptionItemClickInternal
		};
	}

	private PhoneMsgPhraseItem CreatePhoneMsgPhraseItem()
	{
		return new PhoneMsgPhraseItem
		{
			OnClickDelegate = OnOptionItemClickInternal
		};
	}

	private void OnOptionItemClickInternal(int selectedIndex)
	{
		OnOptionItemClickDelegate?.Invoke(GridIndex, selectedIndex);
	}

	private void ResetTextOptionAnimItem()
	{
		UUIItem? item = GetItem(20);
		item.SetAlpha(TextOptionAnimItemAlpha);
		item.SetAnchorOffsetY(TextOptionAnimItemAnchorOffsetY);
	}

	private void ResetEmojiOptionAnimItem()
	{
		UUIItem? item = GetItem(16);
		item.SetAlpha(EmojiOptionAnimItemAlpha);
		item.SetStretchBottom(EmojiOptionAnimItemStretchBottom);
	}

	public string GetChatContentSequenceName(bool afterAnswer = false)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		switch (PhoneMsgChatData.ContentType)
		{
		case EChatMsgType.Text:
			if (!afterAnswer)
			{
				return "Send_Text";
			}
			return "Send_Text_NoHead";
		case EChatMsgType.Emoji:
			if (!afterAnswer)
			{
				return "Emote_In";
			}
			return "Emote_In_NoHead";
		case EChatMsgType.Attachment:
		{
			Nullable config = ConfigPhoneMessageAttachmentById.GetConfig(PhoneMsgChatData.ContentNum, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PhoneMessageAttachment valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Type;
			}
			if ((string?)obj == "InformationView")
			{
				if (!afterAnswer)
				{
					return "Info_In";
				}
				return "Info_In_NoHead";
			}
			if (!afterAnswer)
			{
				return "Pic_In";
			}
			return "Pic_In_NoHead";
		}
		case EChatMsgType.TextOption:
			return "Reply_In";
		case EChatMsgType.EmojiOption:
			if (!afterAnswer)
			{
				return "Reply_Emote_In";
			}
			return "Reply_Emote_In";
		case EChatMsgType.Voice:
			if (!afterAnswer)
			{
				return "Send_Text";
			}
			return "Send_Text_NoHead";
		default:
			return "";
		}
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (DialogSequencePlayer != null && eventName == "Sequence_bubble_In" && IsUnPlayStart)
		{
			IsUnPlayStart = false;
			DialogSequencePlayer.StopCurrentSequence();
			DialogSequencePlayer.PlayLevelSequenceByName("Start");
		}
	}

	[AsyncStateMachine(typeof(_003CPlayChatContentAnimationAsync_003Ed__41))]
	public UniTask PlayChatContentAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayChatContentAnimationAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayChatContentAnimationAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayChatContentAnimationAsync_003Ed__42))]
	public UniTask PlayChatContentAnimationAsync(bool afterAnswer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayChatContentAnimationAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.afterAnswer = afterAnswer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayChatContentAnimationAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopChatContentAnimation()
	{
		StopChatContentAnimation(afterAnswer: false);
	}

	public void StopChatContentAnimation(bool afterAnswer)
	{
		string chatContentSequenceName = GetChatContentSequenceName(afterAnswer);
		if (!StringUtils.IsEmpty(chatContentSequenceName))
		{
			LevelSequencePlayer.StopSequenceByKey(chatContentSequenceName, needEvent: false, toLastFrame: true);
			StopRedDotAnimation();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayRedDotAnimationAsync_003Ed__45))]
	public UniTask PlayRedDotAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRedDotAnimationAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRedDotAnimationAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopRedDotAnimation()
	{
		PhoneMsgChatData? phoneMsgChatData = PhoneMsgChatData;
		if (phoneMsgChatData != null && phoneMsgChatData.IsSendError)
		{
			LevelSequencePlayer.StopSequenceByKey("Red_Tips", needEvent: false, toLastFrame: true);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTextOptionAnimationAsync_003Ed__47))]
	public UniTask PlayTextOptionAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTextOptionAnimationAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTextOptionAnimationAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopTextOptionAnimation()
	{
		LevelSequencePlayer.StopSequenceByKey("Reply_Out", needEvent: false, toLastFrame: true);
	}

	[AsyncStateMachine(typeof(_003CPlayEmojiOptionAnimationAsync_003Ed__49))]
	public UniTask PlayEmojiOptionAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEmojiOptionAnimationAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEmojiOptionAnimationAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopEmojiOptionAnimation()
	{
		LevelSequencePlayer.StopSequenceByKey("Reply_Emote_Out", needEvent: false, toLastFrame: true);
	}

	[AsyncStateMachine(typeof(_003CPlayOptionHideAnimationAsync_003Ed__51))]
	public UniTask PlayOptionHideAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayOptionHideAnimationAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayOptionHideAnimationAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopOptionHideAnimation()
	{
		if (PhoneMsgChatData.ContentType == EChatMsgType.TextOption)
		{
			StopTextOptionAnimation();
		}
		else if (PhoneMsgChatData.ContentType == EChatMsgType.EmojiOption)
		{
			StopEmojiOptionAnimation();
		}
	}

	private void OnBtnPicClick()
	{
		if (PhoneMsgChatData != null)
		{
			int contentNum = PhoneMsgChatData.ContentNum;
			if (contentNum > 0)
			{
				PhoneMsgController.Instance.OpenAttachmentImgView(contentNum);
			}
		}
	}

	private void OnBtnSelfClick()
	{
		OnItemClickDelegate?.Invoke(GridIndex);
	}

	[AsyncStateMachine(typeof(_003CPlayVoicePlayingAnimationAsync_003Ed__55))]
	public UniTask PlayVoicePlayingAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayVoicePlayingAnimationAsync_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayVoicePlayingAnimationAsync_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SkipVoicePlayingAnimation()
	{
		if (VoiceCustomPromise != null)
		{
			VoiceCustomPromise.SetResult(false);
			VoiceCustomPromise = null;
		}
		StopVoicePlayingAnimation();
		if (VoiceHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(VoiceHandle);
			VoiceHandle = null;
		}
	}

	public void StopVoicePlayingAnimation()
	{
		LevelSequencePlayer.StopSequenceByKey("Voice_Play_Loop", needEvent: false, toLastFrame: true);
	}

	[AsyncStateMachine(typeof(_003CShowVoiceTextPanel_003Ed__58))]
	public UniTask ShowVoiceTextPanel(Action? afterShow = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CShowVoiceTextPanel_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowVoiceTextPanel_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
