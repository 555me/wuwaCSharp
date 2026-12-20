using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

[Model(0)]
public class PhoneMsgModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateShortMessageDisplayData_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ShortMessageDisplayData> _003C_003Et__builder;

		public PhoneMsgShortMsgData shortMsgData;

		public PhoneMsgModel _003C_003E4__this;

		private int _003CshortMsgId_003E5__2;

		private ShortMessageDisplayData _003CdisplayData_003E5__3;

		private Nullable _003CmsgConfig_003E5__4;

		private ShowTalk _003CshowTalk_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Expected Obj, but got Unknown
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Expected Obj, but got Unknown
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgModel phoneMsgModel = _003C_003E4__this;
			ShortMessageDisplayData result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0212;
				}
				_003CshortMsgId_003E5__2 = shortMsgData.ShortMsgId;
				_003CdisplayData_003E5__3 = new ShortMessageDisplayData(_003CshortMsgId_003E5__2);
				_003CdisplayData_003E5__3.ReadIndex = phoneMsgModel.CoverServerProgressToReadIndex(shortMsgData.LatestProgress);
				_003CdisplayData_003E5__3.OptionSelectedMap = new Dictionary<int, int>(shortMsgData.SelectedOptionsDict);
				_003CdisplayData_003E5__3.IsReceivedReward = shortMsgData.IsReceived;
				_003CdisplayData_003E5__3.ChatDataList.Clear();
				_003CmsgConfig_003E5__4 = PhoneMsgConfig.Instance.GetPhoneMsgConfig(_003CshortMsgId_003E5__2);
				if (!_003CmsgConfig_003E5__4.HasValue)
				{
					result = _003CdisplayData_003E5__3;
				}
				else
				{
					ShortMessage value = _003CmsgConfig_003E5__4.Value;
					string[] array = value.FlowParam();
					List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(array[0], int.Parse(array[1]), int.Parse(array[2]));
					if (flowStateActions != null)
					{
						ActionInfo val2 = flowStateActions.Find((ActionInfo action) =>
						{
							//IL_0001: Unknown result type (might be due to invalid IL or missing references)
							//IL_0008: Invalid comparison between Unknown and I4
							return (int)action.Name == 81;
						});
						if (val2 != null)
						{
							SetPlotMode setPlotModeAction = (SetPlotMode)val2.Params;
							phoneMsgModel.ProcessSetPlotMode(setPlotModeAction, _003CdisplayData_003E5__3);
						}
						ActionInfo val3 = flowStateActions.Find((ActionInfo action) =>
						{
							//IL_0001: Unknown result type (might be due to invalid IL or missing references)
							//IL_0008: Invalid comparison between Unknown and I4
							return (int)action.Name == 87;
						});
						if (val3 != null)
						{
							_003CshowTalk_003E5__5 = (ShowTalk)val3.Params;
							_003CdisplayData_003E5__3.InitTalkItemData(_003CshowTalk_003E5__5);
							UniTask val4 = phoneMsgModel.LoadDurationForShowTalkAsync(_003CshortMsgId_003E5__2, _003CshowTalk_003E5__5, _003CdisplayData_003E5__3.AudioDurationMap);
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateShortMessageDisplayData_003Ed__84>(ref val, ref this);
								return;
							}
							goto IL_0212;
						}
						goto IL_023e;
					}
					result = _003CdisplayData_003E5__3;
				}
				goto end_IL_000e;
				IL_0212:
				val.GetResult();
				phoneMsgModel.ProcessShowTalk(_003CshowTalk_003E5__5, _003CmsgConfig_003E5__4.Value, _003CdisplayData_003E5__3);
				_003CshowTalk_003E5__5 = null;
				goto IL_023e;
				IL_023e:
				if (_003CdisplayData_003E5__3.IsJumpToFirstOption && _003CdisplayData_003E5__3.OptionSelectedMap.Count == 0)
				{
					_003CdisplayData_003E5__3.ReadIndex = _003CdisplayData_003E5__3.ChatDataList.Count - 1;
				}
				_003CdisplayData_003E5__3.ReadIndex = MathCommon.Clamp(_003CdisplayData_003E5__3.ReadIndex, -1, _003CdisplayData_003E5__3.ChatDataList.Count - 1);
				List<PhoneMsgChatData>.Enumerator enumerator = _003CdisplayData_003E5__3.ChatDataList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.ShortMessageId = _003CshortMsgId_003E5__2;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				result = _003CdisplayData_003E5__3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdisplayData_003E5__3 = null;
				_003CmsgConfig_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdisplayData_003E5__3 = null;
			_003CmsgConfig_003E5__4 = null;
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
	private struct _003CCreateShortMessageDisplayDataByShortMsgId_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ShortMessageDisplayData> _003C_003Et__builder;

		public PhoneMsgModel _003C_003E4__this;

		public int shortMsgId;

		private Awaiter<ShortMessageDisplayData> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgModel phoneMsgModel = _003C_003E4__this;
			ShortMessageDisplayData result;
			try
			{
				Awaiter<ShortMessageDisplayData> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007e;
				}
				PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = phoneMsgModel.GetPhoneMsgShortMsgDataByShortMsgId(shortMsgId);
				if (phoneMsgShortMsgDataByShortMsgId != null)
				{
					val = phoneMsgModel.CreateShortMessageDisplayData(phoneMsgShortMsgDataByShortMsgId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ShortMessageDisplayData>, _003CCreateShortMessageDisplayDataByShortMsgId_003Ed__83>(ref val, ref this);
						return;
					}
					goto IL_007e;
				}
				result = null;
				goto end_IL_000e;
				IL_007e:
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
	private struct _003CGetLastChatTextByShortMsgId_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public PhoneMsgModel _003C_003E4__this;

		public int shortMsgId;

		public EGetLastChatTextType type;

		private Awaiter<ShortMessageDisplayData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgModel phoneMsgModel = _003C_003E4__this;
			string result2;
			try
			{
				Awaiter<ShortMessageDisplayData> val;
				if (num != 0)
				{
					val = phoneMsgModel.CreateShortMessageDisplayDataByShortMsgId(shortMsgId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ShortMessageDisplayData>, _003CGetLastChatTextByShortMsgId_003Ed__85>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ShortMessageDisplayData result = val.GetResult();
				if (result == null)
				{
					result2 = "";
				}
				else
				{
					result2 = ((result.ReadIndex != -1) ? phoneMsgModel.GetLastChatTextByDisplayData(result, type) : phoneMsgModel.GetLastChatTextByDisplayData(result));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDurationForShowTalkAsync_003Ed__88 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<int, float> audioDurationMap;

		public ShowTalk showTalkAction;

		public PhoneMsgModel _003C_003E4__this;

		public int shortMsgId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Invalid comparison between Unknown and I4
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhoneMsgModel phoneMsgModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				audioDurationMap.Clear();
				List<ITalkItem> talkItems = showTalkAction.TalkItems;
				List<UniTask> list = new List<UniTask>();
				List<ITalkItem>.Enumerator enumerator = talkItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ITalkItem current = enumerator.Current;
						if ((int)current.Type.GetValueOrDefault() == 6)
						{
							ITalkItemPhoneMessage val2 = (ITalkItemPhoneMessage)(object)((current is ITalkItemPhoneMessage) ? current : null);
							if (val2 != null && (int)val2.MessageType.Type == 0)
							{
								list.Add(phoneMsgModel.LoadDurationForTalkItemAsync(shortMsgId, current, audioDurationMap));
							}
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (list.Count > 0)
				{
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDurationForShowTalkAsync_003Ed__88>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				goto end_IL_000e;
				IL_0107:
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
	private struct _003CLoadDurationForTalkItemAsync_003Ed__89 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<int, float> audioDurationMap;

		public ITalkItem talkItem;

		public int shortMsgId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Expected Obj, but got Unknown
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0228;
				}
				Dictionary<int, float> audioDurationMap = this.audioDurationMap;
				ITalkItem talkItem = this.talkItem;
				int shortMsgId = this.shortMsgId;
				Nullable val2 = ((talkItem.PlayVoice == true) ? ConfigPlotAudioById.GetConfig(talkItem.TidTalk, true) : ((Nullable)null));
				if (val2.HasValue)
				{
					string mediaName = PlotAudioModel.Instance.GetExternalSourcesMediaName(val2.Value);
					UniTaskCompletionSource tcs = new UniTaskCompletionSource();
					bool hasReceivedDuration = false;
					AActor val3 = null;
					AudioSystem.Instance.PostEvent("play_external_silence", val3, (Nullable)new PostEventArgs
					{
						ExternalSourceName = "external_silence",
						ExternalSourceMediaName = mediaName,
						CallbackMask = (ECallbackMask)8,
						CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
						{
							//IL_0000: Unknown result type (might be due to invalid IL or missing references)
							//IL_0002: Invalid comparison between Unknown and I4
							//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
							if ((int)callbackType == 3)
							{
								hasReceivedDuration = true;
								UAkDurationCallbackInfo val4 = (UAkDurationCallbackInfo)(object)((callbackInfo is UAkDurationCallbackInfo) ? callbackInfo : null);
								if (val4 != null)
								{
									audioDurationMap[talkItem.Id] = (float)Math.Round(val4.Duration, 1, MidpointRounding.AwayFromZero);
									if (audioDurationMap[talkItem.Id] == 0f)
									{
										Log instance2 = Log.Instance;
										_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
										buffer2[0] = ("ShortMessageId", shortMsgId);
										buffer2[1] = ("语音Id", talkItem.Id);
										instance2.Error((ELogModule)319, (ELogAuthor)44, "[短信语音配置ERROR] 获取到的资源时长为0，请检查", (ReadOnlySpan<(string, object)>)buffer2);
									}
								}
								tcs.TrySetResult();
							}
							else if ((int)callbackType == 0)
							{
								if (!hasReceivedDuration)
								{
									Log instance3 = Log.Instance;
									_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
									buffer3[0] = ("ShortMessageId", shortMsgId);
									buffer3[1] = ("TalkItemId", talkItem.Id);
									buffer3[2] = ("MediaName", mediaName);
									instance3.Warn((ELogModule)319, (ELogAuthor)44, "[短信语音] 探测时长未收到Duration回调即结束", (ReadOnlySpan<(string, object)>)buffer3);
								}
								tcs.TrySetResult();
							}
						},
						OnPostResult = (int _, EAudioPostResult result) =>
						{
							//IL_0000: Unknown result type (might be due to invalid IL or missing references)
							//IL_0092: Unknown result type (might be due to invalid IL or missing references)
							if ((int)result != 0)
							{
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
								buffer2[0] = ("ShortMessageId", shortMsgId);
								buffer2[1] = ("TalkItemId", talkItem.Id);
								buffer2[2] = ("MediaName", mediaName);
								buffer2[3] = ("Result", result);
								instance2.Warn((ELogModule)319, (ELogAuthor)44, "[短信语音] 探测时长PostEvent提交失败", (ReadOnlySpan<(string, object)>)buffer2);
								tcs.TrySetResult();
							}
						}
					});
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDurationForTalkItemAsync_003Ed__89>(ref val, ref this);
						return;
					}
					goto IL_0228;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("ShortMessageId", shortMsgId);
				buffer[1] = ("TalkItemId", talkItem.Id);
				buffer[2] = ("PlayVoice", talkItem.PlayVoice);
				buffer[3] = ("TidTalk", talkItem.TidTalk);
				instance.Error((ELogModule)319, (ELogAuthor)44, "[短信语音配置ERROR] 语音配置缺失或未开启PlayVoice", (ReadOnlySpan<(string, object)>)buffer);
				goto end_IL_0007;
				IL_0228:
				val.GetResult();
				end_IL_0007:;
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

	public HashSet<EDungeonSubType> NormalDungeonSet = new HashSet<EDungeonSubType>();

	public bool IsPhoneChatShowInitDone;

	public int CurrentUsingChatDialogId;

	public int CurrentUsingChatBgId;

	public int CurrentUsingChatThemeId;

	public int CurrentUsingChatCharmId;

	private string EmptyTexturePath = "";

	private readonly HashSet<int> UnlockedDialogIds = new HashSet<int>();

	private readonly HashSet<int> UnlockedBgIds = new HashSet<int>();

	private readonly HashSet<int> UnlockedThemeIds = new HashSet<int>();

	private readonly HashSet<int> UnlockedCharmIds = new HashSet<int>();

	private Dictionary<EPhoneMsgServerRedDotType, HashSet<int>>? LocalRedDotCache;

	private ServerStorageSet? ServerRedDotSet;

	public List<int> CurrentToBeNotifiedMsgArray = new List<int>();

	public List<int> CurrentToBeNotifiedMsgInSmallHeadQueue = new List<int>();

	public int CurrentShowingMsgIdInSmallHead;

	public List<PhoneMsgInputTimeData> MsgInputTimeList = new List<PhoneMsgInputTimeData>();

	private Dictionary<int, HashSet<int>> AllFilterTypeSetDict = new Dictionary<int, HashSet<int>>();

	private Dictionary<int, HashSet<int>> SelectedFilterSetDict = new Dictionary<int, HashSet<int>>();

	private HashSet<int> SelectedFilterIdSet_Internal = new HashSet<int>();

	public List<int> ChatPartnerIdList = new List<int>();

	public Dictionary<int, List<int>> ChatPartnerId2ShortMessagesIdsDict = new Dictionary<int, List<int>>();

	public Dictionary<int, PhoneMsgShortMsgData> Id2ShortMessagesDict = new Dictionary<int, PhoneMsgShortMsgData>();

	private List<int>? UnreceivedPartnerList;

	private List<int>? ReceivedUnreadPartnerList;

	private List<int>? ReceivedReadPartnerList;

	private long LastOpenBigPanelTime;

	private ServerStorageLong? LastOpenBigPanelTimeStorage;

	private long LatestShortMsgTime;

	private static PhoneMsgModel? _Instance;

	public bool IsUsingDefaultChatBg => IsDefaultChatBg(CurrentUsingChatBgId);

	public HashSet<int> SelectedFilterIdSet
	{
		get
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (HashSet<int> value in SelectedFilterSetDict.Values)
			{
				foreach (int item in value)
				{
					hashSet.Add(item);
				}
			}
			return hashSet;
		}
	}

	public static PhoneMsgModel Instance => _Instance;

	public string GetEmptyTexturePath()
	{
		if (string.IsNullOrEmpty(EmptyTexturePath))
		{
			EmptyTexturePath = UiResourceConfig.Instance.GetResourcePath("T_CommonNone_UI");
		}
		return EmptyTexturePath;
	}

	public bool IsDefaultTheme(int id)
	{
		return id == 80891001;
	}

	public void InitFilterSets()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		AllFilterTypeSetDict.Clear();
		SelectedFilterSetDict.Clear();
		IEnumerable<ChatFilterType> allChatFilterTypeConfigList = PhoneMsgConfig.Instance.GetAllChatFilterTypeConfigList();
		IEnumerable<ChatPartnerFilter> allChatPartnerFilterConfigList = PhoneMsgConfig.Instance.GetAllChatPartnerFilterConfigList();
		if (allChatFilterTypeConfigList == null || allChatPartnerFilterConfigList == null)
		{
			return;
		}
		foreach (ChatFilterType item in allChatFilterTypeConfigList)
		{
			ChatFilterType current = item;
			AllFilterTypeSetDict[current.Id] = new HashSet<int>();
			SelectedFilterSetDict[current.Id] = new HashSet<int>();
		}
		foreach (ChatPartnerFilter item2 in allChatPartnerFilterConfigList)
		{
			ChatPartnerFilter current2 = item2;
			foreach (int key in AllFilterTypeSetDict.Keys)
			{
				if (current2.Type == key)
				{
					AllFilterTypeSetDict[key].Add(current2.Id);
					break;
				}
			}
		}
	}

	public void SetSelectedFilterIdSet(HashSet<int> filterIds)
	{
		foreach (HashSet<int> value in SelectedFilterSetDict.Values)
		{
			value.Clear();
		}
		foreach (int filterId in filterIds)
		{
			foreach (KeyValuePair<int, HashSet<int>> item in AllFilterTypeSetDict)
			{
				if (item.Value.Contains(filterId))
				{
					SelectedFilterSetDict[item.Key].Add(filterId);
					break;
				}
			}
		}
		SelectedFilterIdSet_Internal.Clear();
		foreach (int filterId2 in filterIds)
		{
			SelectedFilterIdSet_Internal.Add(filterId2);
		}
		EventSystem.Instance.Emit(EEventName.OnPhoneMsgFilterChanged);
	}

	public void ClearSelectedFilterIdSet()
	{
		foreach (HashSet<int> value in SelectedFilterSetDict.Values)
		{
			value.Clear();
		}
		SelectedFilterIdSet_Internal.Clear();
		EventSystem.Instance.Emit(EEventName.OnPhoneMsgFilterChanged);
	}

	private int GetContentFilterId(EChatMsgType chatMsgType)
	{
		return chatMsgType switch
		{
			EChatMsgType.Task => 3001, 
			EChatMsgType.Reward => 3002, 
			_ => 3003, 
		};
	}

	private bool IsIdPassFilter(int id)
	{
		int num = -1;
		if (AllFilterTypeSetDict.Count == 0 || SelectedFilterSetDict.Count == 0)
		{
			InitFilterSets();
		}
		foreach (KeyValuePair<int, HashSet<int>> item in AllFilterTypeSetDict)
		{
			if (item.Value.Contains(id))
			{
				num = item.Key;
				break;
			}
		}
		if (num == -1)
		{
			return false;
		}
		if (!SelectedFilterSetDict.TryGetValue(num, out HashSet<int> value) || value.Count == 0)
		{
			return true;
		}
		return value.Contains(id);
	}

	public bool IsThisMessageCanShow(int shortMsgId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(shortMsgId);
		if (!phoneMsgConfig.HasValue)
		{
			return false;
		}
		ShortMessage value = phoneMsgConfig.Value;
		int contentFilterId = GetContentFilterId((EChatMsgType)value.FinallPopType);
		return IsIdPassFilter(contentFilterId);
	}

	public bool IsThisChatPartnerCanShow(int chatPartnerId)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Nullable chatPartnerConfig = PhoneMsgConfig.Instance.GetChatPartnerConfig(chatPartnerId);
		if (!chatPartnerConfig.HasValue)
		{
			return false;
		}
		List<PhoneMsgShortMsgData> allPhoneMsgShortMsgDataByChatPartnerId = GetAllPhoneMsgShortMsgDataByChatPartnerId(chatPartnerId);
		if (allPhoneMsgShortMsgDataByChatPartnerId == null)
		{
			return false;
		}
		bool flag = false;
		int count = allPhoneMsgShortMsgDataByChatPartnerId.Count;
		for (int i = 0; i < count; i++)
		{
			PhoneMsgShortMsgData phoneMsgShortMsgData = allPhoneMsgShortMsgDataByChatPartnerId[i];
			if (IsThisMessageCanShow(phoneMsgShortMsgData.ShortMsgId))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		ChatPartner value = chatPartnerConfig.Value;
		int num;
		if (!value.IsGroupChat)
		{
			value = chatPartnerConfig.Value;
			num = value.TypeFilter;
		}
		else
		{
			num = 1003;
		}
		int id = num;
		bool flag2 = IsIdPassFilter(id);
		bool flag3 = false;
		value = chatPartnerConfig.Value;
		if (value.RegionFilterListLength > 0)
		{
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				value = chatPartnerConfig.Value;
				if (num3 >= value.RegionFilterListLength)
				{
					break;
				}
				value = chatPartnerConfig.Value;
				if (IsIdPassFilter(value.RegionFilterList(num2)))
				{
					flag3 = true;
					break;
				}
				num2++;
			}
		}
		return flag2 & flag3;
	}

	protected override bool OnInit()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhoneTipShowList> configList = ConfigPhoneTipShowListAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (PhoneTipShowList item2 in configList)
			{
				PhoneTipShowList current = item2;
				NormalDungeonSet.Add((EDungeonSubType)current.DungeonSubType);
			}
		}
		IReadOnlyList<PhoneInputTime> configList2 = ConfigPhoneInputTimeAll.GetConfigList(true);
		if (configList2 != null)
		{
			foreach (PhoneInputTime item3 in configList2)
			{
				PhoneMsgInputTimeData item = new PhoneMsgInputTimeData(item3);
				MsgInputTimeList.Add(item);
			}
		}
		InitFilterSets();
		return true;
	}

	public void InitChatShow(int dialogId, int bgId, int themeId, int charmId, List<int> unLockDialogIds, List<int> unLockBgIds, List<int> unLockThemeIds, List<int> unLockCharmIds)
	{
		CurrentUsingChatDialogId = dialogId;
		CurrentUsingChatBgId = bgId;
		CurrentUsingChatThemeId = themeId;
		CurrentUsingChatCharmId = charmId;
		SetUnLockChatDialogIds(unLockDialogIds);
		SetUnLockChatBgIds(unLockBgIds);
		SetUnLockChatThemeIds(unLockThemeIds);
		SetUnLockChatCharmIds(unLockCharmIds);
		IsPhoneChatShowInitDone = true;
		InitServerRedDotSetAndLocalRedDotCache();
	}

	public void InitServerRedDotSetAndLocalRedDotCache()
	{
		ServerRedDotSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)46) as ServerStorageSet;
		LocalRedDotCache = new Dictionary<EPhoneMsgServerRedDotType, HashSet<int>>();
		foreach (int item2 in ServerRedDotSet.GetContainer())
		{
			int num = item2 % 10;
			int item = item2 / 10;
			EPhoneMsgServerRedDotType key = (EPhoneMsgServerRedDotType)num;
			if (!LocalRedDotCache.ContainsKey(key))
			{
				LocalRedDotCache[key] = new HashSet<int>();
			}
			LocalRedDotCache[key].Add(item);
		}
		LastOpenBigPanelTimeStorage = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)108) as ServerStorageLong;
		LastOpenBigPanelTime = (LastOpenBigPanelTimeStorage?.Get()).GetValueOrDefault();
		CleanInvalidChatShowRedDot();
	}

	private void CleanInvalidChatShowRedDot()
	{
		if (LocalRedDotCache != null && LocalRedDotCache.TryGetValue(EPhoneMsgServerRedDotType.Preview, out HashSet<int> value) && value.Count > 0)
		{
			foreach (int item in new List<int>(value))
			{
				RemovePhoneMsgRedDot(EPhoneMsgServerRedDotType.Preview, item);
			}
		}
		if (LocalRedDotCache == null || !LocalRedDotCache.TryGetValue(EPhoneMsgServerRedDotType.Decoration, out HashSet<int> value2))
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int item2 in value2)
		{
			if (!UnlockedDialogIds.Contains(item2) && !UnlockedBgIds.Contains(item2) && !UnlockedThemeIds.Contains(item2) && !UnlockedCharmIds.Contains(item2))
			{
				list.Add(item2);
			}
		}
		foreach (int item3 in list)
		{
			RemovePhoneMsgRedDot(EPhoneMsgServerRedDotType.Decoration, item3);
		}
	}

	private int EncodePhoneMsgRedDot(EPhoneMsgServerRedDotType type, int id)
	{
		return (int)(id * 10 + type);
	}

	private void AddPhoneMsgRedDot(EPhoneMsgServerRedDotType type, int id)
	{
		if (LocalRedDotCache == null)
		{
			LocalRedDotCache = new Dictionary<EPhoneMsgServerRedDotType, HashSet<int>>();
		}
		if (!LocalRedDotCache.ContainsKey(type))
		{
			LocalRedDotCache[type] = new HashSet<int>();
		}
		LocalRedDotCache[type].Add(id);
		int value = EncodePhoneMsgRedDot(type, id);
		ServerRedDotSet?.Add(value);
	}

	private void RemovePhoneMsgRedDot(EPhoneMsgServerRedDotType type, int id)
	{
		if (LocalRedDotCache != null)
		{
			if (LocalRedDotCache.TryGetValue(type, out HashSet<int> value))
			{
				value.Remove(id);
			}
			int value2 = EncodePhoneMsgRedDot(type, id);
			ServerRedDotSet?.Remove(value2);
		}
	}

	public void AddVoiceRedDot(int id)
	{
		AddPhoneMsgRedDot(EPhoneMsgServerRedDotType.VoiceOnce, id);
	}

	public bool TryGetVoiceRedDot(int id)
	{
		if (LocalRedDotCache == null || !LocalRedDotCache.TryGetValue(EPhoneMsgServerRedDotType.VoiceOnce, out HashSet<int> value))
		{
			return false;
		}
		return value.Contains(id);
	}

	public bool CheckIsInWhiteList()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (BattleUiControl.Instance.GetMainViewName() != EUiViewName.BattleView)
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			if (config.HasValue)
			{
				HashSet<EDungeonSubType> normalDungeonSet = NormalDungeonSet;
				InstanceDungeon value = config.Value;
				if (normalDungeonSet.Contains((EDungeonSubType)value.InstSubType))
				{
					value = config.Value;
					if (value.InstSubType == 12)
					{
						Nullable config2 = ConfigPhoneTipShowListByDungeonSubType.GetConfig(12, true);
						if (!config2.HasValue)
						{
							return false;
						}
						bool flag = false;
						PhoneTipShowList value2 = config2.Value;
						int[] array = value2.WorldDungeonSubTypeList();
						int num = array.Length;
						for (int i = 0; i < num; i++)
						{
							int num2 = array[i];
							value = config.Value;
							if (num2 == value.WorldDungeonSubType)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							return false;
						}
					}
					goto IL_00cb;
				}
			}
			return false;
		}
		goto IL_00cb;
		IL_00cb:
		return true;
	}

	public void SetUnLockChatDialogIds(IEnumerable<int> unLockIds)
	{
		foreach (int unLockId in unLockIds)
		{
			UnlockedDialogIds.Add(unLockId);
		}
	}

	public void SetUnLockChatBgIds(IEnumerable<int> unLockIds)
	{
		foreach (int unLockId in unLockIds)
		{
			UnlockedBgIds.Add(unLockId);
		}
	}

	public void SetUnLockChatThemeIds(IEnumerable<int> unLockIds)
	{
		foreach (int unLockId in unLockIds)
		{
			UnlockedThemeIds.Add(unLockId);
		}
	}

	public void SetUnLockChatCharmIds(IEnumerable<int> unLockIds)
	{
		foreach (int unLockId in unLockIds)
		{
			UnlockedCharmIds.Add(unLockId);
		}
	}

	public void OnPhoneMsgDialogAndBgAddNotify(ShortMessageItemUpdateNotify message)
	{
		RepeatedField<int> bubbleIds = message.BubbleIds;
		if (bubbleIds != null && bubbleIds.Count > 0)
		{
			SetUnLockChatDialogIds((IEnumerable<int>)bubbleIds);
			foreach (int item in bubbleIds)
			{
				AddPhoneMsgRedDot(EPhoneMsgServerRedDotType.Decoration, item);
			}
		}
		RepeatedField<int> chatBgIds = message.ChatBgIds;
		if (chatBgIds != null && chatBgIds.Count > 0)
		{
			SetUnLockChatBgIds((IEnumerable<int>)chatBgIds);
			foreach (int item2 in chatBgIds)
			{
				AddPhoneMsgRedDot(EPhoneMsgServerRedDotType.Decoration, item2);
			}
		}
		RepeatedField<int> chatThemeIds = message.ChatThemeIds;
		if (chatThemeIds != null && chatThemeIds.Count > 0)
		{
			SetUnLockChatThemeIds((IEnumerable<int>)chatThemeIds);
			foreach (int item3 in chatThemeIds)
			{
				AddPhoneMsgRedDot(EPhoneMsgServerRedDotType.Decoration, item3);
			}
		}
		RepeatedField<int> chatCharmIds = message.ChatCharmIds;
		if (chatCharmIds != null && chatCharmIds.Count > 0)
		{
			SetUnLockChatCharmIds((IEnumerable<int>)chatCharmIds);
			foreach (int item4 in chatCharmIds)
			{
				AddPhoneMsgRedDot(EPhoneMsgServerRedDotType.Decoration, item4);
			}
		}
		EventSystem.Instance.Emit(EEventName.PhoneMsgDialogBgThemeCharmUpdate);
		EventSystem.Instance.Emit(EEventName.PhoneMsgDialogBgThemeCharmRedDotUpdate);
	}

	public bool IsChatDialogUnlocked(int dialogId)
	{
		return UnlockedDialogIds.Contains(dialogId);
	}

	public bool IsChatBgUnlocked(int bgId)
	{
		return UnlockedBgIds.Contains(bgId);
	}

	public bool IsChatThemeUnlocked(int themeId)
	{
		return UnlockedThemeIds.Contains(themeId);
	}

	public bool IsChatCharmUnlocked(int charmId)
	{
		return UnlockedCharmIds.Contains(charmId);
	}

	public bool IsDefaultChatBg(int id)
	{
		return id == 80820001;
	}

	public void OnPhoneMsgUpdateNotify(ShortMessageUpdateNotify message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		ChangeReason reason = message.Reason;
		AddMessages((IReadOnlyList<ShortMessageInfo>)message.Adds, reason);
		RepeatedField<int> removes = message.Removes;
		int count = removes.Count;
		for (int i = 0; i < count; i++)
		{
			int num = removes[i];
			if (Id2ShortMessagesDict.ContainsKey(num))
			{
				Id2ShortMessagesDict.Remove(num);
			}
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(num);
			if (!phoneMsgConfig.HasValue)
			{
				continue;
			}
			Dictionary<int, List<int>> chatPartnerId2ShortMessagesIdsDict = ChatPartnerId2ShortMessagesIdsDict;
			ShortMessage value = phoneMsgConfig.Value;
			if (!chatPartnerId2ShortMessagesIdsDict.ContainsKey(value.WhichChat))
			{
				continue;
			}
			value = phoneMsgConfig.Value;
			int whichChat = value.WhichChat;
			List<int> list = ChatPartnerId2ShortMessagesIdsDict[whichChat];
			int num2 = list.IndexOf(num);
			if (num2 != -1)
			{
				list.RemoveAt(num2);
			}
			if (list.Count == 0)
			{
				ChatPartnerId2ShortMessagesIdsDict.Remove(whichChat);
				int num3 = ChatPartnerIdList.IndexOf(whichChat);
				if (num3 != -1)
				{
					ChatPartnerIdList.RemoveAt(num3);
				}
			}
		}
		if (count > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnPhoneHaveMsgToRemove);
		}
	}

	public void AddMessages(IReadOnlyList<ShortMessageInfo> dataList, Nullable reason = null, bool isNeedShowTips = true, bool isNeedSetLatestShortMsgTime = true)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected I4, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		bool flag = isNeedShowTips;
		long num = 0L;
		int count = dataList.Count;
		for (int i = 0; i < count; i++)
		{
			ShortMessageInfo val = dataList[i];
			int configId = val.ConfigId;
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(configId);
			if (!phoneMsgConfig.HasValue)
			{
				continue;
			}
			PhoneMsgShortMsgData phoneMsgShortMsgData = new PhoneMsgShortMsgData(configId);
			Id2ShortMessagesDict[configId] = phoneMsgShortMsgData;
			phoneMsgShortMsgData.IsRead = val.IsRead;
			phoneMsgShortMsgData.IsReceived = val.IsReceived;
			phoneMsgShortMsgData.LatestProgress = val.LastConfigId;
			phoneMsgShortMsgData.UnLockTime = val.UnlockTime;
			MapField<int, int> options = val.Options;
			_ = options.Count;
			foreach (KeyValuePair<int, int> item in options)
			{
				phoneMsgShortMsgData.SelectedOptionsDict[item.Key] = item.Value;
			}
			Nullable phoneMsgConfig2 = PhoneMsgConfig.Instance.GetPhoneMsgConfig(configId);
			long unLockTime = phoneMsgShortMsgData.UnLockTime;
			ShortMessage value;
			if (!phoneMsgShortMsgData.IsRead && phoneMsgConfig2.HasValue)
			{
				value = phoneMsgConfig2.Value;
				if (value.TipType == 1 && unLockTime > num)
				{
					num = unLockTime;
				}
			}
			value = phoneMsgConfig.Value;
			int whichChat = value.WhichChat;
			if (!ChatPartnerIdList.Contains(whichChat))
			{
				ChatPartnerIdList.Add(whichChat);
			}
			if (ChatPartnerId2ShortMessagesIdsDict.ContainsKey(whichChat))
			{
				List<int> list = ChatPartnerId2ShortMessagesIdsDict[whichChat];
				if (!list.Contains(configId))
				{
					list.Add(configId);
				}
			}
			else
			{
				ChatPartnerId2ShortMessagesIdsDict[whichChat] = new List<int> { configId };
			}
			if (reason.HasValue)
			{
				ChangeReason value2 = reason.Value;
				switch ((int)value2)
				{
				case 0:
					Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "短信通知原因为Proto_None, 请联系后端", default(ReadOnlySpan<(string, object)>));
					flag = false;
					break;
				case 1:
					flag = false;
					break;
				case 4:
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			value = phoneMsgConfig.Value;
			if (value.TipType != 0)
			{
				value = phoneMsgConfig.Value;
				if (value.TipType == 1)
				{
					CurrentToBeNotifiedMsgInSmallHeadQueue.Add(configId);
				}
				else
				{
					CurrentToBeNotifiedMsgArray.Add(configId);
				}
				EventSystem.Instance.Emit(EEventName.OnNewPhoneMsgNeedShowTips);
			}
		}
		if (isNeedSetLatestShortMsgTime)
		{
			SetLatestShortMsgTime(num);
		}
		EventSystem.Instance.Emit(EEventName.OnPhoneMsgAdd, 0);
		SortChatPartnerAndMessages();
	}

	public void SortChatPartnerAndMessages()
	{
		SortAllMessages();
		SortChatPartnerList();
	}

	public void SortAllMessages()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (ChatPartnerId2ShortMessagesIdsDict.Count <= 1)
		{
			return;
		}
		foreach (KeyValuePair<int, List<int>> item in ChatPartnerId2ShortMessagesIdsDict)
		{
			List<int> value = item.Value;
			if (value.Count <= 1)
			{
				continue;
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			Dictionary<int, int> otherMsgIdIndexMap = new Dictionary<int, int>();
			for (int i = 0; i < value.Count; i++)
			{
				int num = value[i];
				if (!Id2ShortMessagesDict.TryGetValue(num, out PhoneMsgShortMsgData value2))
				{
					otherMsgIdIndexMap[num] = list2.Count;
					list2.Add(num);
					continue;
				}
				Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(num);
				if (value2 != null && phoneMsgConfig.HasValue)
				{
					ShortMessage value3 = phoneMsgConfig.Value;
					if (value3.FinallPopType == 6 && !value2.IsReceived)
					{
						list.Add(num);
						continue;
					}
				}
				otherMsgIdIndexMap[num] = list2.Count;
				list2.Add(num);
			}
			list2.Sort((int a, int b) =>
			{
				PhoneMsgShortMsgData phoneMsgShortMsgData = Id2ShortMessagesDict[a];
				PhoneMsgShortMsgData phoneMsgShortMsgData2 = Id2ShortMessagesDict[b];
				if (!phoneMsgShortMsgData.IsRead && phoneMsgShortMsgData2.IsRead)
				{
					return -1;
				}
				if (phoneMsgShortMsgData.IsRead && !phoneMsgShortMsgData2.IsRead)
				{
					return 1;
				}
				long unLockTime = phoneMsgShortMsgData.UnLockTime;
				long unLockTime2 = phoneMsgShortMsgData2.UnLockTime;
				if (unLockTime == unLockTime2)
				{
					otherMsgIdIndexMap.TryGetValue(a, out var value4);
					otherMsgIdIndexMap.TryGetValue(b, out var value5);
					if (value4 == value5)
					{
						return 0;
					}
					if (value4 >= value5)
					{
						return 1;
					}
					return -1;
				}
				return (unLockTime < unLockTime2) ? 1 : (-1);
			});
			value.Clear();
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				value.Add(list[num2]);
			}
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				value.Add(list2[num3]);
			}
		}
	}

	public void SortChatPartnerList()
	{
		UnreceivedPartnerList = new List<int>();
		ReceivedUnreadPartnerList = new List<int>();
		ReceivedReadPartnerList = new List<int>();
		for (int i = 0; i < ChatPartnerIdList.Count; i++)
		{
			int num = ChatPartnerIdList[i];
			if (IsSomeOneHasUnReceivedMsg(num))
			{
				UnreceivedPartnerList.Add(num);
			}
			else if (IsPartnerHasUnreadMsg(num))
			{
				ReceivedUnreadPartnerList.Add(num);
			}
			else
			{
				ReceivedReadPartnerList.Add(num);
			}
		}
		SortReceivedPartnerList();
		ChatPartnerIdList = new List<int>();
		for (int j = 0; j < UnreceivedPartnerList.Count; j++)
		{
			ChatPartnerIdList.Add(UnreceivedPartnerList[j]);
		}
		for (int k = 0; k < ReceivedUnreadPartnerList.Count; k++)
		{
			ChatPartnerIdList.Add(ReceivedUnreadPartnerList[k]);
		}
		for (int l = 0; l < ReceivedReadPartnerList.Count; l++)
		{
			ChatPartnerIdList.Add(ReceivedReadPartnerList[l]);
		}
	}

	private bool IsPartnerHasUnreadMsg(int chatPartnerId)
	{
		List<PhoneMsgShortMsgData> allPhoneMsgShortMsgDataByChatPartnerId = GetAllPhoneMsgShortMsgDataByChatPartnerId(chatPartnerId);
		if (allPhoneMsgShortMsgDataByChatPartnerId == null)
		{
			return false;
		}
		for (int i = 0; i < allPhoneMsgShortMsgDataByChatPartnerId.Count; i++)
		{
			if (!allPhoneMsgShortMsgDataByChatPartnerId[i].IsRead)
			{
				return true;
			}
		}
		return false;
	}

	public void SortReceivedPartnerList()
	{
		if (ReceivedUnreadPartnerList != null && ReceivedUnreadPartnerList.Count > 0)
		{
			ReceivedUnreadPartnerList.Sort((int a, int b) => ComparePartnerByUnlockTime(a, b));
		}
		if (ReceivedReadPartnerList != null && ReceivedReadPartnerList.Count > 0)
		{
			ReceivedReadPartnerList.Sort((int a, int b) => ComparePartnerByUnlockTime(a, b));
		}
	}

	private int ComparePartnerByUnlockTime(int a, int b)
	{
		List<int> list = ChatPartnerId2ShortMessagesIdsDict[a];
		List<int> list2 = ChatPartnerId2ShortMessagesIdsDict[b];
		PhoneMsgShortMsgData phoneMsgShortMsgData = Id2ShortMessagesDict[list[0]];
		PhoneMsgShortMsgData phoneMsgShortMsgData2 = Id2ShortMessagesDict[list2[0]];
		long unLockTime = phoneMsgShortMsgData.UnLockTime;
		long unLockTime2 = phoneMsgShortMsgData2.UnLockTime;
		if (unLockTime == unLockTime2)
		{
			if (list[0] >= list2[0])
			{
				return -1;
			}
			return 1;
		}
		if (unLockTime >= unLockTime2)
		{
			return -1;
		}
		return 1;
	}

	public List<int> GetAllChatPartnerIds()
	{
		return ChatPartnerIdList;
	}

	public List<PhoneMsgShortMsgData>? GetAllPhoneMsgShortMsgDataByChatPartnerId(int chatPartnerId)
	{
		if (ChatPartnerIdList.Contains(chatPartnerId))
		{
			if (!ChatPartnerId2ShortMessagesIdsDict.TryGetValue(chatPartnerId, out List<int> value))
			{
				return null;
			}
			List<PhoneMsgShortMsgData> list = new List<PhoneMsgShortMsgData>();
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				int key = value[i];
				if (Id2ShortMessagesDict.TryGetValue(key, out PhoneMsgShortMsgData value2) && value2 != null)
				{
					list.Add(value2);
				}
			}
			return list;
		}
		return null;
	}

	public PhoneMsgShortMsgData? GetPhoneMsgShortMsgDataByShortMsgId(int shortMsgId)
	{
		if (Id2ShortMessagesDict.TryGetValue(shortMsgId, out PhoneMsgShortMsgData value))
		{
			return value;
		}
		return null;
	}

	public (string, string, string)? GetFirstMsgDataByShortMsgId(int shortMsgId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Invalid comparison between Unknown and I4
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Invalid comparison between Unknown and I4
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Invalid comparison between Unknown and I4
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		if (GetPhoneMsgShortMsgDataByShortMsgId(shortMsgId) == null)
		{
			return null;
		}
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(shortMsgId);
		if (!phoneMsgConfig.HasValue)
		{
			return null;
		}
		ShortMessage value = phoneMsgConfig.Value;
		string[] array = value.FlowParam();
		List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(array[0], int.Parse(array[1]), int.Parse(array[2]));
		if (flowStateActions == null)
		{
			return null;
		}
		if (flowStateActions[0] == null)
		{
			return null;
		}
		int count = flowStateActions.Count;
		for (int i = 0; i < count; i++)
		{
			ActionInfo val = flowStateActions[i];
			if ((int)val.Name != 87)
			{
				continue;
			}
			List<ITalkItem> talkItems = ((ShowTalk)val.Params).TalkItems;
			int count2 = talkItems.Count;
			for (int j = 0; j < count2; j++)
			{
				ITalkItem val2 = talkItems[j];
				if (IsSystemTipMessage(val2))
				{
					continue;
				}
				int? whoId = val2.WhoId;
				Nullable val3 = null;
				if (whoId.HasValue)
				{
					val3 = ConfigSpeakerById.GetConfig(whoId.Value, true);
				}
				if (!val3.HasValue)
				{
					return null;
				}
				PublicUtil instance = PublicUtil.Instance;
				Speaker value2 = val3.Value;
				string item = instance.GetConfigTextByTable(ETableText.SpeakerName, value2.Id) ?? "";
				value2 = ConfigSpeakerById.GetConfig(val2.WhoId.Value, true).Value;
				string headIconAsset = value2.HeadIconAsset;
				string item2 = "";
				ETalkItemType value3 = val2.Type.Value;
				if ((int)value3 != 0)
				{
					if ((int)value3 == 6)
					{
						ITalkItemPhoneMessage val4 = (ITalkItemPhoneMessage)val2;
						EPhoneMessageType type = val4.MessageType.Type;
						if ((int)type != 1)
						{
							if ((int)type == 2)
							{
								Nullable config = ConfigPhoneMessageAttachmentById.GetConfig(((ITalkItemPhoneMessageAttachment)val4.MessageType).AttachmentId, true);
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
								item2 = (((string?)obj == "CoordinateTeleport") ? (TextConfig.Instance.GetMultiText("PhoneSystem_MapCoordinates") ?? "") : (TextConfig.Instance.GetMultiText("ChatBubble_Content_Attachment") ?? ""));
							}
						}
						else
						{
							int emojiId = ((ITalkItemPhoneMessageEmoji)val4.MessageType).EmojiId;
							Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(emojiId);
							if (expressionConfig.HasValue)
							{
								ChatExpression value4 = expressionConfig.Value;
								string name = value4.Name;
								string text = TextConfig.Instance.GetMultiText(name) ?? "";
								item2 = TextConfig.Instance.GetMultiText("ChatBubble_Content_Expression", text);
							}
						}
					}
				}
				else
				{
					item2 = PublicUtil.Instance.GetFlowConfigLocalText(val2.TidTalk) ?? "";
				}
				return (item, headIconAsset, item2);
			}
		}
		return null;
	}

	public bool IsShortMsgRead(int shortMsgId)
	{
		return GetPhoneMsgShortMsgDataByShortMsgId(shortMsgId)?.IsRead ?? false;
	}

	public bool IsSomeOneHasUnReadMsg(int chatPartnerId)
	{
		List<PhoneMsgShortMsgData> allPhoneMsgShortMsgDataByChatPartnerId = GetAllPhoneMsgShortMsgDataByChatPartnerId(chatPartnerId);
		if (allPhoneMsgShortMsgDataByChatPartnerId == null)
		{
			return false;
		}
		int count = allPhoneMsgShortMsgDataByChatPartnerId.Count;
		for (int i = 0; i < count; i++)
		{
			if (!allPhoneMsgShortMsgDataByChatPartnerId[i].IsRead)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsSomeOneHasUnReceivedMsg(int chatPartnerId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		List<PhoneMsgShortMsgData> allPhoneMsgShortMsgDataByChatPartnerId = GetAllPhoneMsgShortMsgDataByChatPartnerId(chatPartnerId);
		if (allPhoneMsgShortMsgDataByChatPartnerId == null)
		{
			return false;
		}
		int count = allPhoneMsgShortMsgDataByChatPartnerId.Count;
		for (int i = 0; i < count; i++)
		{
			PhoneMsgShortMsgData phoneMsgShortMsgData = allPhoneMsgShortMsgDataByChatPartnerId[i];
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(phoneMsgShortMsgData.ShortMsgId);
			if (phoneMsgConfig.HasValue)
			{
				ShortMessage value = phoneMsgConfig.Value;
				if (value.FinallPopType == 6 && !phoneMsgShortMsgData.IsReceived)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsAllPhoneMsgRead()
	{
		foreach (KeyValuePair<int, PhoneMsgShortMsgData> item in Id2ShortMessagesDict)
		{
			if (!item.Value.IsRead)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsHasUnReceivedMsg()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, PhoneMsgShortMsgData> item in Id2ShortMessagesDict)
		{
			PhoneMsgShortMsgData value = item.Value;
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(value.ShortMsgId);
			if (phoneMsgConfig.HasValue)
			{
				ShortMessage value2 = phoneMsgConfig.Value;
				if (value2.FinallPopType == 6 && !value.IsReceived)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsPhoneMsgUnlock(int shortMsgId)
	{
		return Id2ShortMessagesDict.ContainsKey(shortMsgId);
	}

	public void SetShortMsgOptionData(int shortMsgId, int chatIndex, int optIndex)
	{
		PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = GetPhoneMsgShortMsgDataByShortMsgId(shortMsgId);
		if (phoneMsgShortMsgDataByShortMsgId != null)
		{
			phoneMsgShortMsgDataByShortMsgId.SelectedOptionsDict[chatIndex] = optIndex;
			EventSystem.Instance.Emit(EEventName.OnUpdateShortMsgOptionData, shortMsgId);
		}
	}

	public bool GetShortMsgHasAnySelectedOption(int shortMsgId)
	{
		PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = GetPhoneMsgShortMsgDataByShortMsgId(shortMsgId);
		if (phoneMsgShortMsgDataByShortMsgId != null)
		{
			return phoneMsgShortMsgDataByShortMsgId.SelectedOptionsDict.Count > 0;
		}
		return false;
	}

	public void SetShortMsgRewardData(int shortMsgId, bool isReceived)
	{
		PhoneMsgShortMsgData phoneMsgShortMsgDataByShortMsgId = GetPhoneMsgShortMsgDataByShortMsgId(shortMsgId);
		if (phoneMsgShortMsgDataByShortMsgId != null)
		{
			phoneMsgShortMsgDataByShortMsgId.IsReceived = isReceived;
		}
	}

	[AsyncStateMachine(typeof(_003CCreateShortMessageDisplayDataByShortMsgId_003Ed__83))]
	public UniTask<ShortMessageDisplayData?> CreateShortMessageDisplayDataByShortMsgId(int shortMsgId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateShortMessageDisplayDataByShortMsgId_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ShortMessageDisplayData>.Create();
		obj._003C_003E4__this = this;
		obj.shortMsgId = shortMsgId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateShortMessageDisplayDataByShortMsgId_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateShortMessageDisplayData_003Ed__84))]
	public UniTask<ShortMessageDisplayData> CreateShortMessageDisplayData(PhoneMsgShortMsgData shortMsgData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateShortMessageDisplayData_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ShortMessageDisplayData>.Create();
		obj._003C_003E4__this = this;
		obj.shortMsgData = shortMsgData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateShortMessageDisplayData_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetLastChatTextByShortMsgId_003Ed__85))]
	public UniTask<string> GetLastChatTextByShortMsgId(int shortMsgId, EGetLastChatTextType type = EGetLastChatTextType.FromReadIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetLastChatTextByShortMsgId_003Ed__85 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj._003C_003E4__this = this;
		obj.shortMsgId = shortMsgId;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetLastChatTextByShortMsgId_003Ed__85>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public string GetLastChatTextByDisplayData(ShortMessageDisplayData displayData, EGetLastChatTextType type = EGetLastChatTextType.FromReadIndex)
	{
		List<PhoneMsgChatData> chatDataList = displayData.ChatDataList;
		if (chatDataList.Count == 0)
		{
			return "";
		}
		PhoneMsgChatData phoneMsgChatData = null;
		string text = "";
		int num = 0;
		switch (type)
		{
		case EGetLastChatTextType.FromReadIndex:
			num = displayData.ReadIndex;
			break;
		case EGetLastChatTextType.FromLastCanReadIndex:
			num = chatDataList.Count - 1;
			break;
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			PhoneMsgChatData phoneMsgChatData2 = chatDataList[num2];
			if (phoneMsgChatData2 != null && phoneMsgChatData2.ChatContentType != EPhoneMsgContentType.Tips)
			{
				phoneMsgChatData = phoneMsgChatData2;
				text = GetTalkText(phoneMsgChatData, displayData);
				if (!(text == ""))
				{
					break;
				}
			}
		}
		if (text == "")
		{
			if (displayData.ReadIndex < 0)
			{
				int count = chatDataList.Count;
				for (int i = 0; i < count; i++)
				{
					PhoneMsgChatData phoneMsgChatData3 = chatDataList[i];
					if (phoneMsgChatData3 != null && phoneMsgChatData3.ChatContentType != EPhoneMsgContentType.Tips)
					{
						phoneMsgChatData = phoneMsgChatData3;
						text = GetTalkText(phoneMsgChatData, displayData);
						if (!(text == ""))
						{
							break;
						}
					}
				}
			}
			else
			{
				text = TextConfig.Instance.GetMultiText("ChatBubble_Content_Input") ?? "";
			}
		}
		return text;
	}

	private string GetTalkText(PhoneMsgChatData lastChatData, ShortMessageDisplayData displayData)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		string result = "";
		if (lastChatData == null)
		{
			(string, string, string)? firstMsgDataByShortMsgId = Instance.GetFirstMsgDataByShortMsgId(displayData.ShortMsgId);
			if (!firstMsgDataByShortMsgId.HasValue)
			{
				return "";
			}
			return firstMsgDataByShortMsgId.Value.Item3;
		}
		switch (lastChatData.ContentType)
		{
		case EChatMsgType.Text:
			result = lastChatData.ContentStr;
			break;
		case EChatMsgType.Emoji:
		{
			int contentNum = lastChatData.ContentNum;
			Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(contentNum);
			if (expressionConfig.HasValue)
			{
				ChatExpression value2 = expressionConfig.Value;
				string name = value2.Name;
				string text = TextConfig.Instance.GetMultiText(name) ?? "";
				result = TextConfig.Instance.GetMultiText("ChatBubble_Content_Expression", text);
			}
			break;
		}
		case EChatMsgType.Attachment:
		{
			Nullable config = ConfigPhoneMessageAttachmentById.GetConfig(lastChatData.ContentNum, true);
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
			string text2 = (string)obj;
			if (text2 == "InformationView")
			{
				result = TextConfig.Instance.GetMultiText("ChatBubble_Content_Information") ?? "";
			}
			else
			{
				result = ((!(text2 == "CoordinateTeleport")) ? (TextConfig.Instance.GetMultiText("ChatBubble_Content_Attachment") ?? "") : (TextConfig.Instance.GetMultiText("PhoneSystem_MapCoordinates") ?? ""));
			}
			break;
		}
		case EChatMsgType.Voice:
		{
			string value = TextConfig.Instance.GetMultiText("MessagePreview_Voice") ?? "";
			double val = Math.Round(lastChatData.VoiceDuration / 1000f, MidpointRounding.AwayFromZero);
			val = Math.Max(val, 1.0);
			result = $"{value}{val}″";
			break;
		}
		}
		return result;
	}

	[AsyncStateMachine(typeof(_003CLoadDurationForShowTalkAsync_003Ed__88))]
	private UniTask LoadDurationForShowTalkAsync(int shortMsgId, ShowTalk showTalkAction, Dictionary<int, float> audioDurationMap)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDurationForShowTalkAsync_003Ed__88 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.shortMsgId = shortMsgId;
		obj.showTalkAction = showTalkAction;
		obj.audioDurationMap = audioDurationMap;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDurationForShowTalkAsync_003Ed__88>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadDurationForTalkItemAsync_003Ed__89))]
	private UniTask LoadDurationForTalkItemAsync(int shortMsgId, ITalkItem talkItem, Dictionary<int, float> audioDurationMap)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDurationForTalkItemAsync_003Ed__89 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.shortMsgId = shortMsgId;
		obj.talkItem = talkItem;
		obj.audioDurationMap = audioDurationMap;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDurationForTalkItemAsync_003Ed__89>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ProcessSetPlotMode(SetPlotMode setPlotModeAction, ShortMessageDisplayData displayData)
	{
		IPhoneMessageConfig phoneMessageConfig = setPlotModeAction.PhoneMessageConfig;
		displayData.IsJumpToFirstOption = phoneMessageConfig != null && phoneMessageConfig.IsJumpToFirstOption == true;
	}

	private void ProcessShowTalk(ShowTalk showTalkAction, ShortMessage msgConfig, ShortMessageDisplayData displayData, int startTalkItemIndex = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		List<ITalkItem> talkItems = showTalkAction.TalkItems;
		int num = startTalkItemIndex;
		int count = talkItems.Count;
		while (num >= 0 && num < count)
		{
			num = ProcessTalkItem(showTalkAction, msgConfig, displayData, num);
		}
		if (!displayData.IsLastOption())
		{
			ProcessFinalSystemTips(msgConfig, displayData);
		}
	}

	private int ProcessTalkItem(ShowTalk showTalkAction, ShortMessage msgConfig, ShortMessageDisplayData displayData, int startTalkItemIndex = 0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Invalid comparison between Unknown and I4
		List<ITalkItem> talkItems = showTalkAction.TalkItems;
		ITalkItem val = talkItems[startTalkItemIndex];
		PhoneMsgChatData phoneMsgChatData = null;
		int num = -1;
		bool flag = false;
		if (IsSystemTipMessage(val))
		{
			phoneMsgChatData = CreateSystemTipChatData((ITalkItemPhoneMessage)val);
		}
		else if (!IsOption(val))
		{
			phoneMsgChatData = ((val.WhoId != 750088 && val.WhoId != 701052) ? CreateOtherPhoneMsgChatData(val, displayData.AudioDurationMap) : CreateSelfPhoneMsgChatData(val, bOption: false, displayData.AudioDurationMap));
		}
		else if (displayData.OptionSelectedMap.ContainsKey(startTalkItemIndex))
		{
			num = ProcessTalkItemOptions(talkItems, startTalkItemIndex, displayData);
		}
		else
		{
			phoneMsgChatData = CreateSelfPhoneMsgChatData(val, bOption: true);
			flag = true;
		}
		if (phoneMsgChatData != null)
		{
			phoneMsgChatData.ShortMessageId = msgConfig.Id;
			displayData.ChatDataList.Add(phoneMsgChatData);
			if (phoneMsgChatData.ContentType == EChatMsgType.Voice)
			{
				phoneMsgChatData.VoiceEventHash = msgConfig.Id * 1000 + startTalkItemIndex;
				if (phoneMsgChatData.ChatContentType == EPhoneMsgContentType.Self)
				{
					AddPhoneMsgRedDot(EPhoneMsgServerRedDotType.VoiceOnce, phoneMsgChatData.VoiceEventHash);
				}
			}
		}
		if (num >= 0)
		{
			return num;
		}
		if (flag)
		{
			return -1;
		}
		List<ActionInfo> actions = val.Actions;
		if (actions != null && actions.Count > 0)
		{
			ActionInfo val2 = actions[0];
			EAction name = val2.Name;
			if ((int)name == 33)
			{
				return -1;
			}
			if ((int)name == 39)
			{
				return ProcessJumpTalkAction(val2, displayData);
			}
		}
		List<ITalkOption> options = val.Options;
		if (options != null && options.Count > 0)
		{
			if (displayData.OptionSelectedMap.ContainsKey(startTalkItemIndex))
			{
				return ProcessTalkItemOptions(talkItems, startTalkItemIndex, displayData);
			}
			PhoneMsgChatData phoneMsgChatData2 = CreateSelfPhoneMsgChatData(val, bOption: true);
			if (phoneMsgChatData2 != null)
			{
				displayData.ChatDataList.Add(phoneMsgChatData2);
				return -1;
			}
		}
		return startTalkItemIndex + 1;
	}

	private int ProcessTalkItemOptions(List<ITalkItem> talkItems, int inTalkItemIndex, ShortMessageDisplayData displayData)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		List<ITalkOption> options = talkItems[inTalkItemIndex].Options;
		if (options == null)
		{
			return inTalkItemIndex;
		}
		if (!displayData.OptionSelectedMap.TryGetValue(inTalkItemIndex, out var value))
		{
			value = -1;
		}
		if (value < 0 || value >= options.Count)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "[短信剧本配置ERROR] 选项选择索引错误", new ReadOnlySpan<(string, object)>(("短信ID", (object)displayData.ShortMsgId)));
			return -1;
		}
		List<ActionInfo> actions = options[value].Actions;
		if (actions == null || actions.Count == 0)
		{
			return inTalkItemIndex + 1;
		}
		ActionInfo val = actions.Find((ActionInfo action) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			return (int)action.Name == 39;
		});
		if (val != null)
		{
			return ProcessJumpTalkAction(val, displayData);
		}
		Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(displayData.ShortMsgId);
		if (phoneMsgConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("短信ID", displayData.ShortMsgId);
			ref(string, object) reference = ref buffer[1];
			ShortMessage value2 = phoneMsgConfig.Value;
			reference = ("剧本ID", value2.FlowParam()[0]);
			instance.Error((ELogModule)319, (ELogAuthor)44, "[短信剧本配置ERROR] 选项配置中找不到JumpTalk类型，注意！JumpTalk必须指向玩家选项所对应的完整发言，而非下一句NPC发言，否则将不显示玩家发言", (ReadOnlySpan<(string, object)>)buffer);
		}
		return -1;
	}

	private void ProcessFinalSystemTips(ShortMessage msgConfig, ShortMessageDisplayData displayData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PhoneMsgChatData phoneMsgChatData = CreateFinalSystemTips(msgConfig, displayData);
		if (phoneMsgChatData != null)
		{
			displayData.ChatDataList.Add(phoneMsgChatData);
		}
	}

	private int ProcessJumpTalkAction(ActionInfo action, ShortMessageDisplayData displayData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		JumpTalk val = (JumpTalk)action.Params;
		if (!displayData.IdToIndexMap.TryGetValue(val.TalkId, out var value))
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "[短信剧本配置ERROR] JumpTalk指向的选项Index不存在", new ReadOnlySpan<(string, object)>(("短信ID", (object)displayData.ShortMsgId)));
			return -1;
		}
		return value;
	}

	public void ProcessAfterAnswer(ShortMessageDisplayData displayData, int talkItemIndex)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (talkItemIndex < 0)
		{
			return;
		}
		ShowTalk showTalkConfig = displayData.ShowTalkConfig;
		if (showTalkConfig == null)
		{
			return;
		}
		int count = displayData.ChatDataList.Count;
		if (count > 0)
		{
			displayData.ChatDataList.RemoveAt(count - 1);
		}
		int num = ProcessTalkItemOptions(showTalkConfig.TalkItems, talkItemIndex, displayData);
		if (num >= 0)
		{
			Nullable phoneMsgConfig = PhoneMsgConfig.Instance.GetPhoneMsgConfig(displayData.ShortMsgId);
			if (phoneMsgConfig.HasValue)
			{
				ProcessShowTalk(showTalkConfig, phoneMsgConfig.Value, displayData, num);
			}
		}
	}

	private bool IsSystemTipMessage(ITalkItem talkItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if ((int)talkItem.Type.GetValueOrDefault() == 6)
		{
			return (int)((ITalkItemPhoneMessage)talkItem).MessageType.Type == 3;
		}
		return false;
	}

	private bool IsOption(ITalkItem talkItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((int)talkItem.Type.GetValueOrDefault() != 1)
		{
			return (int)talkItem.Type.GetValueOrDefault() == 3;
		}
		return true;
	}

	private (string, string) GetSpeakerNameAndHead(int? whoId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!whoId.HasValue)
		{
			return ("", "");
		}
		Nullable config = ConfigSpeakerById.GetConfig(whoId.Value, true);
		if (!config.HasValue)
		{
			return ("", "");
		}
		PublicUtil instance = PublicUtil.Instance;
		Speaker value = config.Value;
		string? item = instance.GetConfigTextByTable(ETableText.SpeakerName, value.Id) ?? "";
		value = config.Value;
		string headIconAsset = value.HeadIconAsset;
		return (item, headIconAsset);
	}

	private void FillChatDataContent(PhoneMsgChatData chatData, ITalkItem talkItem, bool bOption = false, Dictionary<int, float>? audioDurationMap = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (bOption)
		{
			FillOptionChatData(chatData, talkItem);
			return;
		}
		ETalkItemType value = talkItem.Type.Value;
		if ((int)value != 0)
		{
			if ((int)value == 6)
			{
				FillPhoneMessageChatData(chatData, talkItem, audioDurationMap);
				ITalkItemPhoneMessage val = (ITalkItemPhoneMessage)talkItem;
				chatData.SetScrollWaitTime((int)val.OtherIsTypingDuration.GetValueOrDefault());
			}
		}
		else
		{
			FillTalkChatData(chatData, talkItem);
			ITalkItemDialog val2 = (ITalkItemDialog)talkItem;
			chatData.SetScrollWaitTime((int)val2.OtherIsTypingDuration.GetValueOrDefault());
		}
	}

	private void FillOptionChatData(PhoneMsgChatData chatData, ITalkItem talkItem)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		List<ITalkOption> options = talkItem.Options;
		if (options == null || options.Count == 0)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "[短信剧本配置ERROR] 选项配置中找不到选项", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ITalkOption val = options[0];
		EChatMsgType? eChatMsgType = null;
		if (val.TypeParams == null)
		{
			eChatMsgType = EChatMsgType.TextOption;
		}
		else
		{
			if ((int)val.TypeParams.Type != 5)
			{
				Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "[短信剧本配置ERROR] 选项配置中找不到选项类型", default(ReadOnlySpan<(string, object)>));
				return;
			}
			eChatMsgType = EChatMsgType.EmojiOption;
		}
		chatData.ContentType = eChatMsgType.Value;
	}

	private void FillTalkChatData(PhoneMsgChatData chatData, ITalkItem talkItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		ITalkItemDialog val = (ITalkItemDialog)talkItem;
		chatData.IsSendError = val.Style != null && (int)val.Style.Type == 1;
		chatData.ContentStr = PublicUtil.Instance.GetFlowConfigLocalText(((ITalkItem)val).TidTalk) ?? "";
		SetDialogChatData(chatData, val);
	}

	private void FillPhoneMessageChatData(PhoneMsgChatData chatData, ITalkItem talkItem, Dictionary<int, float>? audioDurationMap = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected I4, but got Unknown
		ITalkItemPhoneMessage val = (ITalkItemPhoneMessage)talkItem;
		chatData.IsSendError = val.Style != null && (int)val.Style.Type == 1;
		EPhoneMessageType type = val.MessageType.Type;
		switch ((int)type)
		{
		case 1:
			SetEmojiChatData(chatData, val);
			break;
		case 2:
			SetAttachmentChatData(chatData, val);
			break;
		case 0:
			SetVoiceChatData(chatData, val, audioDurationMap);
			break;
		}
	}

	public PhoneMsgChatData CreateOtherPhoneMsgChatData(ITalkItem talkItem, Dictionary<int, float>? audioDurationMap = null)
	{
		PhoneMsgChatData phoneMsgChatData = new PhoneMsgChatData(EPhoneMsgContentType.Other);
		phoneMsgChatData.TalkItem = talkItem;
		(phoneMsgChatData.SpeakerName, phoneMsgChatData.SpeakerHeadIconPath) = GetSpeakerNameAndHead(talkItem.WhoId);
		FillChatDataContent(phoneMsgChatData, talkItem, bOption: false, audioDurationMap);
		return phoneMsgChatData;
	}

	public PhoneMsgChatData? CreateSelfPhoneMsgChatData(ITalkItem talkItem, bool bOption = false, Dictionary<int, float>? audioDurationMap = null)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		PhoneMsgChatData phoneMsgChatData = new PhoneMsgChatData(EPhoneMsgContentType.Self);
		phoneMsgChatData.TalkItem = talkItem;
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		if (!curSelectMainRoleId.HasValue)
		{
			return null;
		}
		int roleSkinIdByRoleId = RoleSkinModel.Instance.GetRoleSkinIdByRoleId(curSelectMainRoleId.Value);
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinIdByRoleId);
		if (roleSkinConfig.HasValue)
		{
			RoleSkin value = roleSkinConfig.Value;
			phoneMsgChatData.SpeakerHeadIconPath = value.RoleHeadIconCircle;
		}
		phoneMsgChatData.SpeakerName = FunctionModel.Instance.GetPlayerName() ?? "";
		FillChatDataContent(phoneMsgChatData, talkItem, bOption, audioDurationMap);
		return phoneMsgChatData;
	}

	public PhoneMsgChatData? CreateSystemTipChatData(ITalkItemPhoneMessage talkMsgItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)talkMsgItem.MessageType.Type != 3)
		{
			return null;
		}
		PhoneMsgChatData phoneMsgChatData = new PhoneMsgChatData(EPhoneMsgContentType.Tips);
		phoneMsgChatData.TalkItem = (ITalkItem?)(object)talkMsgItem;
		phoneMsgChatData.ContentType = EChatMsgType.Tips;
		if (((ITalkItem)talkMsgItem).TidTalk != null)
		{
			phoneMsgChatData.ContentStr = PublicUtil.Instance.GetFlowConfigLocalText(((ITalkItem)talkMsgItem).TidTalk) ?? "";
		}
		return phoneMsgChatData;
	}

	public void SetDialogChatData(PhoneMsgChatData targetChatData, ITalkItemDialog talkItem)
	{
		targetChatData.ContentType = EChatMsgType.Text;
		if (((ITalkItem)talkItem).TidTalk != null)
		{
			targetChatData.ContentStr = PublicUtil.Instance.GetFlowConfigLocalText(((ITalkItem)talkItem).TidTalk) ?? "";
		}
	}

	public void SetEmojiChatData(PhoneMsgChatData targetChatData, ITalkItemPhoneMessage talkMsgItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if ((int)talkMsgItem.MessageType.Type == 1)
		{
			ITalkItemPhoneMessageEmoji val = (ITalkItemPhoneMessageEmoji)talkMsgItem.MessageType;
			targetChatData.ContentType = EChatMsgType.Emoji;
			targetChatData.ContentNum = val.EmojiId;
		}
	}

	public void SetAttachmentChatData(PhoneMsgChatData targetChatData, ITalkItemPhoneMessage talkMsgItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if ((int)talkMsgItem.MessageType.Type == 2)
		{
			ITalkItemPhoneMessageAttachment val = (ITalkItemPhoneMessageAttachment)talkMsgItem.MessageType;
			targetChatData.ContentType = EChatMsgType.Attachment;
			targetChatData.ContentNum = val.AttachmentId;
		}
	}

	public void SetVoiceChatData(PhoneMsgChatData targetChatData, ITalkItemPhoneMessage talkMsgItem, Dictionary<int, float>? audioDurationMap = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if ((int)talkMsgItem.MessageType.Type == 0)
		{
			ITalkItemPhoneMessageVoice val = (ITalkItemPhoneMessageVoice)talkMsgItem.MessageType;
			targetChatData.ContentType = EChatMsgType.Voice;
			targetChatData.TalkItem = (ITalkItem?)(object)talkMsgItem;
			if (audioDurationMap != null && audioDurationMap.TryGetValue(((ITalkItem)talkMsgItem).Id, out var value))
			{
				targetChatData.VoiceDuration = value;
			}
			targetChatData.ContentStr = PublicUtil.Instance.GetFlowConfigLocalText(((ITalkItem)talkMsgItem).TidTalk) ?? "";
			targetChatData.PushCondition = val.PushCondition;
			targetChatData.IsAutoPlay = val.AutoPlay == true;
		}
	}

	private PhoneMsgChatData? CreateFinalSystemTips(ShortMessage msgConfig, ShortMessageDisplayData displayData)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (msgConfig.FinallPopType == 0)
		{
			return null;
		}
		PhoneMsgChatData phoneMsgChatData = new PhoneMsgChatData(EPhoneMsgContentType.Tips);
		switch ((EChatMsgType)msgConfig.FinallPopType)
		{
		case EChatMsgType.Task:
			phoneMsgChatData.ContentType = EChatMsgType.Task;
			phoneMsgChatData.QuestId = msgConfig.QuestId;
			break;
		case EChatMsgType.Birthday:
		{
			phoneMsgChatData.ContentType = EChatMsgType.Birthday;
			Nullable config = ConfigBirthDayByMsgId.GetConfig(msgConfig.Id, true);
			int birthdayCardItemId;
			if (!config.HasValue)
			{
				birthdayCardItemId = 0;
			}
			else
			{
				BirthDay value = config.Value;
				birthdayCardItemId = value.BirthDayCardItemId;
			}
			phoneMsgChatData.BirthdayCardItemId = birthdayCardItemId;
			break;
		}
		case EChatMsgType.Reward:
			phoneMsgChatData.ContentType = EChatMsgType.Reward;
			phoneMsgChatData.DropId = msgConfig.DropId;
			phoneMsgChatData.IsFinish = displayData.IsReceivedReward;
			break;
		case EChatMsgType.Activity:
			phoneMsgChatData.ContentType = EChatMsgType.Activity;
			phoneMsgChatData.ActivityId = msgConfig.ActivityId;
			break;
		case EChatMsgType.ActivityMainView:
			phoneMsgChatData.ContentType = EChatMsgType.ActivityMainView;
			phoneMsgChatData.ActivityId = msgConfig.ActivityId;
			break;
		case EChatMsgType.ActivityMainViewByController:
			phoneMsgChatData.ContentType = EChatMsgType.ActivityMainViewByController;
			phoneMsgChatData.ActivityId = msgConfig.ActivityId;
			break;
		}
		int whichChat = msgConfig.WhichChat;
		Nullable chatPartnerConfigNew = GetChatPartnerConfigNew(whichChat);
		int isGroupChat;
		if (chatPartnerConfigNew.HasValue)
		{
			ChatPartner value2 = chatPartnerConfigNew.Value;
			isGroupChat = (value2.IsGroupChat ? 1 : 0);
		}
		else
		{
			isGroupChat = 0;
		}
		phoneMsgChatData.IsGroupChat = (byte)isGroupChat != 0;
		phoneMsgChatData.ShortMessageId = msgConfig.Id;
		phoneMsgChatData.ChatPartnerId = msgConfig.WhichChat;
		if (Id2ShortMessagesDict.TryGetValue(msgConfig.Id, out PhoneMsgShortMsgData value3) && value3 != null)
		{
			phoneMsgChatData.UnLockTime = value3.UnLockTime;
		}
		else
		{
			phoneMsgChatData.UnLockTime = 0L;
		}
		return phoneMsgChatData;
	}

	public int CoverServerProgressToReadIndex(int progress)
	{
		return progress - 1;
	}

	public int CoverReadIndexToServerProgress(int readIndex)
	{
		return readIndex + 1;
	}

	public string GetEmojiTexturePathByEmojiId(int emojiId)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable expressionConfig = ChatConfig.Instance.GetExpressionConfig(emojiId);
		if (!expressionConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)44, "[短信表情包配置ERROR] 表情包配置中不存在对应Id" + emojiId, default(ReadOnlySpan<(string, object)>));
			return "";
		}
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		ChatExpression value = expressionConfig.Value;
		if (!string.IsNullOrEmpty(value.MaleVariant) & flag)
		{
			value = expressionConfig.Value;
			return value.MaleVariant;
		}
		value = expressionConfig.Value;
		return value.ExpressionTexturePath ?? "";
	}

	public bool IsChatShowHasRedDotById(int id)
	{
		if (LocalRedDotCache == null || !LocalRedDotCache.TryGetValue(EPhoneMsgServerRedDotType.Decoration, out HashSet<int> value))
		{
			return false;
		}
		return value.Contains(id);
	}

	public bool IsChatShowHasRedDot()
	{
		return HasRedDotByType(EPhoneMsgServerRedDotType.Decoration);
	}

	private bool HasRedDotByType(EPhoneMsgServerRedDotType type)
	{
		if (LocalRedDotCache == null || !LocalRedDotCache.TryGetValue(type, out HashSet<int> value))
		{
			return false;
		}
		return value.Count > 0;
	}

	public void RemoveChatShowRedDotById(int id)
	{
		RemovePhoneMsgRedDot(EPhoneMsgServerRedDotType.Decoration, id);
		EventSystem.Instance.Emit(EEventName.PhoneMsgDialogBgThemeCharmRedDotUpdate);
	}

	public void SetLastOpenBigPanelTime(double time)
	{
		long num = (long)(time / 1000.0);
		if (num > LastOpenBigPanelTime)
		{
			LastOpenBigPanelTime = num;
			LastOpenBigPanelTimeStorage?.Set(num);
		}
	}

	public void SetLatestShortMsgTime(long time)
	{
		if (time > LatestShortMsgTime)
		{
			LatestShortMsgTime = time;
		}
	}

	public bool IsHasPhoneMsgUnReview()
	{
		return LatestShortMsgTime > LastOpenBigPanelTime;
	}

	public Nullable GetChatPartnerConfigNew(int partnerId)
	{
		return PhoneMsgConfig.Instance.GetChatPartnerConfig(partnerId);
	}

	public static PhoneMsgModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PhoneMsgModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhoneMsgModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
