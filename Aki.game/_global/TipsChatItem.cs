using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TipsChatItem : SyncGridProxyAbstract<PhoneMsgChatData>
{
	private enum EItemTipsComponent
	{
		PnlWarn,
		TxtWarn,
		TxtTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTipsAnimationAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TipsChatItem _003C_003E4__this;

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
			TipsChatItem tipsChatItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = tipsChatItem.LevelSequencePlayer.PlaySequenceAsync("In", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTipsAnimationAsync_003Ed__6>(ref val2, ref this);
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

	private PhoneMsgChatData? PhoneMsgChatData;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UUIText? text = GetText(1);
		UUIText text2 = GetText(2);
		text.bGameRichText = true;
		text.richText = true;
		text2.bGameRichText = true;
		text2.richText = true;
	}

	public override void Refresh(PhoneMsgChatData data)
	{
		PhoneMsgChatData = data;
		bool flag = true;
		GetItem(0).SetUIActive(flag);
		((UUIItem)GetText(1)).SetUIActive(flag);
		((UUIItem)GetText(2)).SetUIActive(!flag);
		if (flag)
		{
			GetText(1).SetText(PhoneMsgChatData.ContentStr, true);
		}
		else
		{
			GetText(2).SetText(PhoneMsgChatData.ContentStr, true);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTipsAnimationAsync_003Ed__6))]
	public UniTask PlayTipsAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTipsAnimationAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTipsAnimationAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopTipsAnimation()
	{
		LevelSequencePlayer.StopSequenceByKey("In", needEvent: false, toLastFrame: true);
	}
}
