using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BirthdayChatItem : SyncGridProxyAbstract<PhoneMsgChatData>
{
	private enum EItemBirthdayComponent
	{
		TexCake,
		TxtDesc,
		TxtTitle,
		BtnGoTo,
		SpriteFinish,
		TexBg,
		TexTransitionBg,
		TexTransitionIcon
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Dictionary<string, UTexture> textureMap;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTextureAsyncWithCancel_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UTexture> _003C_003Et__builder;

		public BirthdayChatItem _003C_003E4__this;

		public string path;

		private Awaiter<UTexture?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BirthdayChatItem birthdayChatItem = _003C_003E4__this;
			UTexture result;
			try
			{
				Awaiter<UTexture> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0110;
				}
				BirthdayChatItem birthdayChatItem2 = _003C_003E4__this;
				string path = this.path;
				if (Info.Instance.World != null)
				{
					if (birthdayChatItem.TextureLoadResourceIds.TryGetValue(path, out var value) && value != -1)
					{
						ResourceSystem.Instance.CancelAsyncLoad(value);
					}
					UniTaskCompletionSource<UTexture?> tcs = new UniTaskCompletionSource<UTexture>();
					int num2 = ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? image, string loadedPath) =>
					{
						birthdayChatItem2.TextureLoadResourceIds.Remove(path);
						if (image == null || !((UnrealObject)image).IsValid())
						{
							Log.Instance.Error((ELogModule)206, (ELogAuthor)79, "加载Texture失败", new ReadOnlySpan<(string, object)>(("图片路径", (object)loadedPath)));
							tcs.TrySetResult((UTexture)null);
						}
						else
						{
							tcs.TrySetResult(image);
						}
					}), (EResourceLoadPriority)102, "Ui");
					if (num2 != -1)
					{
						birthdayChatItem.TextureLoadResourceIds[path] = num2;
					}
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UTexture>, _003CLoadTextureAsyncWithCancel_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0110;
				}
				result = null;
				goto end_IL_000e;
				IL_0110:
				result = val.GetResult();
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
	private struct _003CPlayBirthdayAnimationAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BirthdayChatItem _003C_003E4__this;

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
			BirthdayChatItem birthdayChatItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = birthdayChatItem.LevelSequencePlayer.PlaySequenceAsync("In", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayBirthdayAnimationAsync_003Ed__10>(ref val2, ref this);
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
	private struct _003CUpdateBirthdayItemAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhoneMsgChatData data;

		public BirthdayChatItem _003C_003E4__this;

		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		private Nullable _003CbirthdayConfig_003E5__2;

		private UUITextureTransitionComponent _003CbgTransition_003E5__3;

		private UUITextureTransitionComponent _003CiconTransition_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BirthdayChatItem birthdayChatItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0196;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass7_0();
				_003CbirthdayConfig_003E5__2 = ConfigBirthDayByItemId.GetConfig(data.BirthdayCardItemId, true);
				BirthDay value;
				if (_003CbirthdayConfig_003E5__2.HasValue)
				{
					_003CbgTransition_003E5__3 = birthdayChatItem.GetUiTextureTransitionComponent(6);
					_003CiconTransition_003E5__4 = birthdayChatItem.GetUiTextureTransitionComponent(7);
					HashSet<string> hashSet = new HashSet<string>();
					value = _003CbirthdayConfig_003E5__2.Value;
					hashSet.Add(value.PhoneMsgCakeBg);
					value = _003CbirthdayConfig_003E5__2.Value;
					hashSet.Add(value.PhoneMsgHighLightCakeBg);
					value = _003CbirthdayConfig_003E5__2.Value;
					hashSet.Add(value.PhoneMsgCakeIcon);
					_003C_003E8__1.textureMap = new Dictionary<string, UTexture>();
					List<UniTask> list = new List<UniTask>();
					HashSet<string>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							_003C_003Ec__DisplayClass7_0 obj = _003C_003E8__1;
							string path = enumerator.Current;
							list.Add(UniTaskExtensions.ContinueWith<UTexture>(birthdayChatItem.LoadTextureAsyncWithCancel(path), (Action<UTexture>)((UTexture texture) =>
							{
								if (texture != null)
								{
									obj.textureMap[path] = texture;
								}
							})));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateBirthdayItemAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0196;
				}
				goto end_IL_000e;
				IL_0196:
				val.GetResult();
				Dictionary<string, UTexture> dictionary = _003C_003E8__1.textureMap;
				value = _003CbirthdayConfig_003E5__2.Value;
				dictionary.TryGetValue(value.PhoneMsgCakeBg, out UTexture value2);
				Dictionary<string, UTexture> dictionary2 = _003C_003E8__1.textureMap;
				value = _003CbirthdayConfig_003E5__2.Value;
				dictionary2.TryGetValue(value.PhoneMsgHighLightCakeBg, out UTexture value3);
				Dictionary<string, UTexture> dictionary3 = _003C_003E8__1.textureMap;
				value = _003CbirthdayConfig_003E5__2.Value;
				dictionary3.TryGetValue(value.PhoneMsgCakeIcon, out UTexture value4);
				if (value2 != null && ((UnrealObject)_003CbgTransition_003E5__3).IsValid())
				{
					_003CbgTransition_003E5__3.SetStateTexture((EUISelectableSelectionState)0, value2);
					_003CbgTransition_003E5__3.SetStateTexture((EUISelectableSelectionState)2, value2);
					_003CbgTransition_003E5__3.SetStateTexture((EUISelectableSelectionState)3, value2);
				}
				if (value3 != null && ((UnrealObject)_003CbgTransition_003E5__3).IsValid())
				{
					_003CbgTransition_003E5__3.SetStateTexture((EUISelectableSelectionState)1, value3);
				}
				if (value4 != null && ((UnrealObject)_003CiconTransition_003E5__4).IsValid())
				{
					_003CiconTransition_003E5__4.SetStateTexture((EUISelectableSelectionState)0, value4);
					_003CiconTransition_003E5__4.SetStateTexture((EUISelectableSelectionState)2, value4);
					_003CiconTransition_003E5__4.SetStateTexture((EUISelectableSelectionState)3, value4);
					_003CiconTransition_003E5__4.SetStateTexture((EUISelectableSelectionState)1, value4);
				}
				if (value2 != null)
				{
					((UUITextureBase)birthdayChatItem.GetTexture(5)).SetTexture(value2);
				}
				if (value4 != null)
				{
					((UUITextureBase)birthdayChatItem.GetTexture(0)).SetTexture(value4);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CbirthdayConfig_003E5__2 = null;
				_003CbgTransition_003E5__3 = null;
				_003CiconTransition_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CbirthdayConfig_003E5__2 = null;
			_003CbgTransition_003E5__3 = null;
			_003CiconTransition_003E5__4 = null;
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

	private readonly Dictionary<string, int> TextureLoadResourceIds = new Dictionary<string, int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUISprite)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITextureTransitionComponent)),
			(7, typeof(UUITextureTransitionComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnGoToClick)) };
	}

	protected override void OnStart()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(4)).SetUIActive(false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(true);
	}

	public override void Refresh(PhoneMsgChatData data)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		PhoneMsgChatData = data;
		if (ConfigBirthDayByItemId.GetConfig(data.BirthdayCardItemId, true).HasValue)
		{
			UiAsyncTask task = new UiAsyncTask("BirthdayChatItem.UpdateBirthdayItemAs", () =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				return UpdateBirthdayItemAsync(data);
			});
			RunAsyncTask(task);
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateBirthdayItemAsync_003Ed__7))]
	private UniTask UpdateBirthdayItemAsync(PhoneMsgChatData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateBirthdayItemAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateBirthdayItemAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTextureAsyncWithCancel_003Ed__8))]
	private UniTask<UTexture?> LoadTextureAsyncWithCancel(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTextureAsyncWithCancel_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UTexture>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTextureAsyncWithCancel_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnGoToClick()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (PhoneMsgChatData == null)
		{
			return;
		}
		int birthdayCardItemId = PhoneMsgChatData.BirthdayCardItemId;
		if (birthdayCardItemId == 0)
		{
			return;
		}
		BirthdayController.Instance.UseBirthdayItem(birthdayCardItemId);
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(PhoneMsgChatData.ShortMessageId);
		if (phoneMsgConfig.HasValue)
		{
			PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = PhoneMsgModel.Instance.GetPhoneMsgShortMsgDataByShortMsgId(PhoneMsgChatData.ShortMessageId);
			long l_received_time = 0L;
			if (phoneMsgShortMsgDataByShortMsgId != null)
			{
				l_received_time = phoneMsgShortMsgDataByShortMsgId.UnLockTime;
			}
			OnJumpInShortMessageLogEvent onJumpInShortMessageLogEvent = new OnJumpInShortMessageLogEvent();
			onJumpInShortMessageLogEvent.i_id = PhoneMsgChatData.ShortMessageId;
			onJumpInShortMessageLogEvent.i_type = (PhoneMsgChatData.IsGroupChat ? 1 : 2);
			ShortMessage value = phoneMsgConfig.Value;
			onJumpInShortMessageLogEvent.i_role_id = value.WhichChat;
			onJumpInShortMessageLogEvent.l_received_time = l_received_time;
			onJumpInShortMessageLogEvent.i_trigger_type = 2;
			LogReportController.Instance.LogReport(onJumpInShortMessageLogEvent);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayBirthdayAnimationAsync_003Ed__10))]
	public UniTask PlayBirthdayAnimationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayBirthdayAnimationAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayBirthdayAnimationAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopBirthdayAnimation()
	{
		LevelSequencePlayer.StopSequenceByKey("In", needEvent: false, toLastFrame: true);
	}

	protected override void OnBeforeDestroy()
	{
		foreach (KeyValuePair<string, int> textureLoadResourceId in TextureLoadResourceIds)
		{
			if (textureLoadResourceId.Value != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(textureLoadResourceId.Value);
			}
		}
		TextureLoadResourceIds.Clear();
	}
}
