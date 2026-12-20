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
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhoneMsgOtherChatItem : SyncGridProxyAbstract<PhoneMsgChatData>, IPhoneMsgChatItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayChatContentAnimationAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgOtherChatItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgOtherChatItem phoneMsgOtherChatItem = _003C_003E4__this;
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
						goto IL_00f8;
					}
					phoneMsgOtherChatItem.GetItem(5).SetUIActive(false);
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					val2 = phoneMsgOtherChatItem.LevelSequencePlayer.PlaySequenceAsync(phoneMsgOtherChatItem.GetChatContentSequenceName(), stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayChatContentAnimationAsync_003Ed__30>(ref val, ref this);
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
				val2 = phoneMsgOtherChatItem.PlayRedDotAnimationAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayChatContentAnimationAsync_003Ed__30>(ref val, ref this);
					return;
				}
				goto IL_00f8;
				IL_00f8:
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
	private struct _003CPlayInputtingAnimationAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgOtherChatItem _003C_003E4__this;

		public float delayTime;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected Obj, but got Unknown
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgOtherChatItem CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.GetItem(7).SetUIActive(true);
					CS_0024_003C_003E8__locals9.HideAllItemsExceptInputtingItem();
					CS_0024_003C_003E8__locals9.LevelSequencePlayer.PlaySequencePurely("Send_Text_1");
					CS_0024_003C_003E8__locals9.InputPromise = new CustomPromise<bool>();
					TTimerAction val = (float delta) =>
					{
						CS_0024_003C_003E8__locals9.InputPromise.SetResult(true);
						CS_0024_003C_003E8__locals9.InputPromise = null;
						CS_0024_003C_003E8__locals9.InputHandle = null;
					};
					CS_0024_003C_003E8__locals9.InputHandle = TimerSystem.GameplayTimeInstance.Delay(val, delayTime, (Stat)null, (string)null, true, 1f);
					val2 = CS_0024_003C_003E8__locals9.InputPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayInputtingAnimationAsync_003Ed__26>(ref val2, ref this);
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
	private struct _003CPlayRedDotAnimationAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgOtherChatItem _003C_003E4__this;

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
			PhoneMsgOtherChatItem phoneMsgOtherChatItem = _003C_003E4__this;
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
				PhoneMsgChatData? phoneMsgChatData = phoneMsgOtherChatItem.PhoneMsgChatData;
				if (phoneMsgChatData != null && phoneMsgChatData.IsSendError)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = phoneMsgOtherChatItem.LevelSequencePlayer.PlaySequenceAsync("Red_Tips", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRedDotAnimationAsync_003Ed__32>(ref val, ref this);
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
	private struct _003CPlayVoicePlayingAnimationAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgOtherChatItem _003C_003E4__this;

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
			PhoneMsgOtherChatItem CS_0024_003C_003E8__locals11 = _003C_003E4__this;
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
					CS_0024_003C_003E8__locals11.VoicePlayPromise = new CustomPromise<bool>();
					TTimerAction val2 = (float delta) =>
					{
						CS_0024_003C_003E8__locals11.VoicePlayPromise?.SetResult(true);
						CS_0024_003C_003E8__locals11.VoicePlayPromise = null;
						CS_0024_003C_003E8__locals11.VoiceHandle = null;
						CS_0024_003C_003E8__locals11.StopVoicePlayingAnimation();
					};
					CS_0024_003C_003E8__locals11.VoiceHandle = TimerSystem.GameplayTimeInstance.Delay(val2, voiceDuration, (Stat)null, (string)null, true, 1f);
					val = CS_0024_003C_003E8__locals11.VoicePlayPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayVoicePlayingAnimationAsync_003Ed__34>(ref val, ref this);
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
				instance.Error((ELogModule)319, (ELogAuthor)44, "[PhoneMsgOtherChatItem] 语音时长超出定时器合理范围", (ReadOnlySpan<(string, object)>)buffer);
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
	private struct _003CShowVoiceTextPanel_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgOtherChatItem _003C_003E4__this;

		public Action afterShow;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgOtherChatItem phoneMsgOtherChatItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (!phoneMsgOtherChatItem.PhoneMsgChatData.IsVoicePlayed)
				{
					phoneMsgOtherChatItem.GetItem(15).SetUIActive(true);
					phoneMsgOtherChatItem.GetItem(14).SetUIActive(true);
					UUISprite? sprite = phoneMsgOtherChatItem.GetSprite(12);
					if (sprite != null)
					{
						((UUIItem)sprite).SetUIActive(false);
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = phoneMsgOtherChatItem.LevelSequencePlayer.PlaySequenceAsync("Voice_LoadText", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowVoiceTextPanel_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_00c9;
				}
				goto end_IL_000e;
				IL_00c9:
				val.GetResult();
				phoneMsgOtherChatItem.GetItem(15).SetUIActive(false);
				((UUIItem)phoneMsgOtherChatItem.GetText(16)).SetUIActive(true);
				afterShow?.Invoke();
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

	private TimerHandle? InputHandle;

	private TimerHandle? VoiceHandle;

	private CustomPromise<bool>? InputPromise;

	private CustomPromise<bool>? VoicePlayPromise;

	protected PhoneMsgLinkButton? LinkButton;

	public int ItemIndex = -1;

	public Action<int>? OnItemClickDelegate;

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
			(12, typeof(UUISprite)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action(OnBtnPicClick)),
			(17, new Action(OnBtnSelfClick))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LinkButton = new PhoneMsgLinkButton();
		UUIText? text = GetText(4);
		UUIText text2 = GetText(2);
		UUIText text3 = GetText(11);
		text.bGameRichText = true;
		text.richText = true;
		text2.bGameRichText = true;
		text2.richText = true;
		text3.bGameRichText = true;
		text3.richText = true;
		EventSystem.Instance.Add(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshSpeakerNameTextColor);
		LinkButton.CreateByActor(((UActorComponent)GetItem(18)).GetOwner());
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnPhoneMsgChatShowChange, (Action)RefreshSpeakerNameTextColor);
	}

	public override void Refresh(PhoneMsgChatData data)
	{
		PhoneMsgChatData = data;
		RefreshDisplayItem();
		RefreshTimeText();
		RefreshSpeakerInfo();
		RefreshChatContent();
	}

	public void RefreshVoiceStatus()
	{
		RefreshVoiceDisplayItem();
	}

	private void RefreshVoiceDisplayItem()
	{
		if (PhoneMsgChatData == null)
		{
			return;
		}
		UUIItem item = GetItem(13);
		if (item == null)
		{
			return;
		}
		bool flag = PhoneMsgChatData.ContentType == EChatMsgType.Voice;
		item.SetUIActive(flag);
		if (flag)
		{
			UUISprite? sprite = GetSprite(12);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(!PhoneMsgChatData.IsVoicePlayed);
			}
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(PhoneMsgChatData.IsVoicePlayed);
			}
			UUIItem? item3 = GetItem(15);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(16);
			if (item4 != null)
			{
				item4.SetUIActive(PhoneMsgChatData.IsVoicePlayed);
			}
		}
	}

	public string GetChatContent()
	{
		return PhoneMsgChatData.ContentStr;
	}

	public int GetChatContentNum()
	{
		return PhoneMsgChatData.ContentStr.Length;
	}

	public EPhoneMsgScrollWaitTimeType GetScrollWaitTimeType()
	{
		return PhoneMsgChatData.ScrollWaitTimeType;
	}

	public float GetScrollWaitTime()
	{
		return PhoneMsgChatData.ScrollWaitTime;
	}

	public bool IsVoiceAndAutoPlay()
	{
		if (PhoneMsgChatData.ContentType == EChatMsgType.Voice)
		{
			return !PhoneMsgChatData.IsVoicePlayed;
		}
		return false;
	}

	public Nullable GetPushCondition()
	{
		return PhoneMsgChatData.PushCondition;
	}

	public void RefreshDisplayItem()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		EChatMsgType contentType = PhoneMsgChatData.ContentType;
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
			GetItem(18).SetUIActive(text == "InformationView" || text == "CoordinateTeleport");
		}
		else
		{
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
			GetItem(18).SetUIActive(false);
		}
		bool flag = contentType == EChatMsgType.Voice;
		bool isVoicePlayed = PhoneMsgChatData.IsVoicePlayed;
		GetItem(13).SetUIActive(flag);
		GetItem(3).SetUIActive((contentType == EChatMsgType.Text) | flag);
		((UUIItem)GetSprite(12)).SetUIActive(flag && !isVoicePlayed);
		GetItem(14).SetUIActive(flag & isVoicePlayed);
		GetItem(15).SetUIActive(false);
		GetItem(16).SetUIActive(flag & isVoicePlayed);
		((UUISelectableComponent)GetButton(17)).SetSelfInteractive(contentType != EChatMsgType.Text);
	}

	private void RefreshTimeText()
	{
		((UUIItem)GetText(0)).SetUIActive(false);
	}

	private void RefreshSpeakerInfo()
	{
		GetText(2).SetText(PhoneMsgChatData.SpeakerName, true);
		GetText(11).SetText(PhoneMsgChatData.SpeakerName, true);
		RefreshSpeakerNameTextColor();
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

	private void RefreshChatContent()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		EChatMsgType contentType = PhoneMsgChatData.ContentType;
		bool uIActive = contentType == EChatMsgType.Voice;
		GetItem(13).SetUIActive(uIActive);
		switch (contentType)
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
				GetItem(18).SetUIActive(true);
				int num3 = 0;
				int num4 = 0;
				num3 = value.Id;
				string text3 = null;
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
				GetItem(18).SetUIActive(true);
				LinkButton.RefreshCoordinateContent(PhoneMsgChatData);
				break;
			}
			break;
		}
		case EChatMsgType.Voice:
			if (VoicePlayPromise == null)
			{
				UUIText? text = GetText(4);
				UUIText text2 = GetText(16);
				int val = (int)Math.Round(PhoneMsgChatData.VoiceDuration / 1000f, MidpointRounding.AwayFromZero);
				val = Math.Max(val, 1);
				int num = ConfigCommonParamById.GetIntConfig("OneSecondToSpace") ?? 1;
				int val2 = ConfigCommonParamById.GetIntConfig("MaxTimeLength") ?? 40;
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1, 1, stringBuilder2);
				handler.AppendFormatted(val);
				handler.AppendLiteral("″");
				stringBuilder2.Append(ref handler);
				if (val > 1)
				{
					int num2 = Math.Min(val - 1, val2);
					stringBuilder.Append(' ', num2 * num);
				}
				text.SetText(stringBuilder.ToString(), true);
				text2.SetText(PhoneMsgChatData.ContentStr, true);
			}
			break;
		}
	}

	private void HideAllItemsExceptInputtingItem()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetTexture(6)).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
		GetItem(18).SetUIActive(false);
		GetItem(5).SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003CPlayInputtingAnimationAsync_003Ed__26))]
	public UniTask PlayInputtingAnimationAsync(float delayTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayInputtingAnimationAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.delayTime = delayTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayInputtingAnimationAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SkipInputtingAnimationTask()
	{
		if (InputPromise != null)
		{
			InputPromise.SetResult(false);
			InputPromise = null;
		}
		StopInputtingAnimation();
		if (InputHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(InputHandle);
			InputHandle = null;
		}
	}

	public void StopInputtingAnimation()
	{
		LevelSequencePlayer.StopSequenceByKey("Send_Text_1", needEvent: false, toLastFrame: true);
	}

	private string GetChatContentSequenceName()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		switch (PhoneMsgChatData.ContentType)
		{
		case EChatMsgType.Text:
			return "Send_Text_2";
		case EChatMsgType.Emoji:
			return "Emote_In";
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
				return "Info_In";
			}
			return "Pic_In";
		}
		case EChatMsgType.Voice:
			return "Send_Text_2";
		default:
			return "";
		}
	}

	[AsyncStateMachine(typeof(_003CPlayChatContentAnimationAsync_003Ed__30))]
	public UniTask PlayChatContentAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayChatContentAnimationAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayChatContentAnimationAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopChatContentAnimation()
	{
		string chatContentSequenceName = GetChatContentSequenceName();
		if (!StringUtils.IsEmpty(chatContentSequenceName))
		{
			LevelSequencePlayer.StopSequenceByKey(chatContentSequenceName, needEvent: false, toLastFrame: true);
			StopRedDotAnimation();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayRedDotAnimationAsync_003Ed__32))]
	public UniTask PlayRedDotAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRedDotAnimationAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRedDotAnimationAsync_003Ed__32>(ref obj);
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

	[AsyncStateMachine(typeof(_003CPlayVoicePlayingAnimationAsync_003Ed__34))]
	public UniTask PlayVoicePlayingAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayVoicePlayingAnimationAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayVoicePlayingAnimationAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryPlayVoiceTxtInAnimation()
	{
		((UUIItem)GetSprite(12)).SetUIActive(false);
		GetItem(14).SetUIActive(true);
		GetItem(15).SetUIActive(true);
		LevelSequencePlayer.StopSequenceByKey("Voice_LoadText", needEvent: false, toLastFrame: true);
	}

	public void SkipVoicePlayingAnimation()
	{
		if (VoicePlayPromise != null)
		{
			VoicePlayPromise.SetResult(false);
			VoicePlayPromise = null;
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
		RefreshVoiceDisplayItem();
	}

	private void RefreshSpeakerNameTextColor()
	{
		((UUIItem)GetText(2)).SetUIActive(PhoneMsgModel.Instance.IsUsingDefaultChatBg);
		((UUIItem)GetText(11)).SetUIActive(!PhoneMsgModel.Instance.IsUsingDefaultChatBg);
	}

	[AsyncStateMachine(typeof(_003CShowVoiceTextPanel_003Ed__41))]
	public UniTask ShowVoiceTextPanel(Action? afterShow = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowVoiceTextPanel_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.afterShow = afterShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowVoiceTextPanel_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
