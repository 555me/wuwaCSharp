using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotPortraitItem : UiPanelBase
{
	private static class EPlotPortraitItem
	{
		public const int Name = 0;

		public const int HeadIcon = 1;

		public const int Frame = 2;

		public const int NormalCall = 3;

		public const int VideoCall = 4;

		public const int AudioCall = 5;

		public const int InterferenceCall = 6;

		public const int EmergencyCall = 7;

		public const int HeadIconNiagara = 8;

		public const int MonsterDisplayCall = 9;

		public const int CommonBg = 10;

		public const int MonsterDisplayTexture = 11;

		public const int MonsterIconNiagara = 12;

		public const int MonsterName = 13;

		public const int MonsterIntroduce = 14;

		public const int AudioCallLine = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItem plotPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00cb;
					}
					val = plotPortraitItem.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__28>(ref val, ref this);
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
				val = plotPortraitItem.DestroyAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseAsync_003Ed__28>(ref val, ref this);
					return;
				}
				goto IL_00cb;
				IL_00cb:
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
	private struct _003COnCreateAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Invalid comparison between Unknown and I4
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Invalid comparison between Unknown and I4
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Expected Obj, but got Unknown
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Expected Obj, but got Unknown
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItem plotPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0194;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0345;
				}
				Speaker val2;
				UniTask task;
				if ((int)plotPortraitItem.OwnedSetHeadIcon.Type == 0)
				{
					PlotPortraitItem plotPortraitItem2 = plotPortraitItem;
					IHeadStyle? ownedSetHeadIcon = plotPortraitItem.OwnedSetHeadIcon;
					IHeadStyleNormal config = (IHeadStyleNormal)(object)((ownedSetHeadIcon is IHeadStyleNormal) ? ownedSetHeadIcon : null);
					Nullable whoData = ConfigSpeakerById.GetConfig(config.WhoId, true);
					ref Nullable reference = ref whoData;
					object obj;
					if (!reference.HasValue)
					{
						obj = null;
					}
					else
					{
						val2 = reference.GetValueOrDefault();
						obj = val2.HeadIconAsset;
					}
					if (!StringUtils.IsEmpty((string)obj))
					{
						PublicUtil instance = PublicUtil.Instance;
						val2 = whoData.Value;
						plotPortraitItem.Name = instance.GetConfigIdByTable(ETableText.SpeakerName, val2.Id);
						UniTaskCompletionSource promise = new UniTaskCompletionSource();
						ResourceSystem instance2 = ResourceSystem.Instance;
						val2 = whoData.Value;
						instance2.LoadAsync<UTexture>(val2.HeadIconAsset, (Action<UTexture, string>)((UTexture? textureData, string _) =>
						{
							//IL_0058: Unknown result type (might be due to invalid IL or missing references)
							//IL_005d: Unknown result type (might be due to invalid IL or missing references)
							if (!ObjectUtils.IsValid((UObject)(object)textureData))
							{
								Log instance7 = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("id", config.WhoId);
								ref(string, object) reference3 = ref buffer[1];
								Speaker value = whoData.Value;
								reference3 = ("path", value.HeadIconAsset);
								instance7.Warn((ELogModule)112, (ELogAuthor)27, "对话人头像资源为空", (ReadOnlySpan<(string, object)>)buffer);
							}
							plotPortraitItem2.Texture = textureData;
							promise.TrySetResult();
						}), 100, "js_undefined");
						task = promise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_0194;
					}
					Log.Instance.Warn((ELogModule)112, (ELogAuthor)27, "对话人不存在或头像未配置", new ReadOnlySpan<(string, object)>(("id", (object)config.WhoId)));
				}
				else if ((int)plotPortraitItem.OwnedSetHeadIcon.Type == 5)
				{
					PlotPortraitItem plotPortraitItem3 = plotPortraitItem;
					IHeadStyle? ownedSetHeadIcon2 = plotPortraitItem.OwnedSetHeadIcon;
					IHeadStyleMonsterDisplay config2 = (IHeadStyleMonsterDisplay)(object)((ownedSetHeadIcon2 is IHeadStyleMonsterDisplay) ? ownedSetHeadIcon2 : null);
					Nullable data = ConfigMonsterDisplayById.GetConfig(config2.MonsterDisplayId, true);
					ref Nullable reference2 = ref data;
					object obj2;
					MonsterDisplay val3;
					if (!reference2.HasValue)
					{
						obj2 = null;
					}
					else
					{
						val3 = reference2.GetValueOrDefault();
						obj2 = val3.MonsterPileIconAsset;
					}
					if (StringUtils.IsEmpty((string)obj2))
					{
						PublicUtil instance3 = PublicUtil.Instance;
						val3 = data.Value;
						plotPortraitItem.Intro = instance3.GetConfigIdByTable(ETableText.MonsterDisplayIntroduce, val3.Id);
						PublicUtil instance4 = PublicUtil.Instance;
						val3 = data.Value;
						plotPortraitItem.Name = instance4.GetConfigIdByTable(ETableText.MonsterDisplayName, val3.Id);
						UniTaskCompletionSource promise2 = new UniTaskCompletionSource();
						ResourceSystem instance5 = ResourceSystem.Instance;
						val3 = data.Value;
						instance5.LoadAsync<UTexture>(val3.MonsterPileIconAsset, (Action<UTexture, string>)((UTexture? textureData, string _) =>
						{
							//IL_0058: Unknown result type (might be due to invalid IL or missing references)
							//IL_005d: Unknown result type (might be due to invalid IL or missing references)
							if (!ObjectUtils.IsValid((UObject)(object)textureData))
							{
								Log instance7 = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("id", config2.MonsterDisplayId);
								ref(string, object) reference3 = ref buffer[1];
								MonsterDisplay value = data.Value;
								reference3 = ("path", value.MonsterPileIconAsset);
								instance7.Warn((ELogModule)112, (ELogAuthor)19, "怪物半身像资源为空", (ReadOnlySpan<(string, object)>)buffer);
							}
							plotPortraitItem3.Texture = textureData;
							promise2.TrySetResult();
						}), 100, "js_undefined");
						task = promise2.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_0345;
					}
					Log.Instance.Warn((ELogModule)112, (ELogAuthor)27, "怪物显示不存在或未配置", new ReadOnlySpan<(string, object)>(("id", (object)config2.MonsterDisplayId)));
				}
				else if ((int)plotPortraitItem.OwnedSetHeadIcon.Type == 1)
				{
					IHeadStyle? ownedSetHeadIcon3 = plotPortraitItem.OwnedSetHeadIcon;
					IHeadStyleVoiceOnly val4 = (IHeadStyleVoiceOnly)(object)((ownedSetHeadIcon3 is IHeadStyleVoiceOnly) ? ownedSetHeadIcon3 : null);
					Nullable config3 = ConfigSpeakerById.GetConfig(val4.WhoId, true);
					if (!config3.HasValue)
					{
						Log.Instance.Warn((ELogModule)112, (ELogAuthor)27, "对话人不存在", new ReadOnlySpan<(string, object)>(("id", (object)val4.WhoId)));
					}
					else
					{
						PublicUtil instance6 = PublicUtil.Instance;
						val2 = config3.Value;
						plotPortraitItem.Name = instance6.GetConfigIdByTable(ETableText.SpeakerName, val2.Id);
					}
				}
				goto end_IL_000e;
				IL_0194:
				val.GetResult();
				goto end_IL_000e;
				IL_0345:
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
	private struct _003COnHideAsyncImplementImplement_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItem plotPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AudioController.Instance.PostEventByUi(PlotModel.Instance.PlotGlobalConfig.CallHideAudioEvent, plotPortraitItem.AudioPlayResult, (int?)null, (FOnAkPostEventCallback)null);
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = plotPortraitItem.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__34>(ref val2, ref this);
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
				plotPortraitItem.IsShowingPlotPortraitItem = false;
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
	private struct _003COnShowAsyncImplementImplement_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItem plotPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				}
				plotPortraitItem.IsShowingPlotPortraitItem = true;
				CustomPromise<bool> stopPromise = new CustomPromise<bool>();
				if (plotPortraitItem.AudioPlayResult.PlayingIds.Count != 0)
				{
					AudioController.Instance.StopEvent(plotPortraitItem.AudioPlayResult, true, (int?)null);
				}
				AudioController.Instance.SetSwitch("phone_call", plotPortraitItem.AudioSwitchMap[plotPortraitItem.OwnedSetHeadIcon.Type], (AActor)(object)plotPortraitItem.RootActor);
				AudioController.Instance.PostEventByUi(PlotModel.Instance.PlotGlobalConfig.CallShowAudioEvent, plotPortraitItem.AudioPlayResult, (int?)null, (FOnAkPostEventCallback)null);
				if (plotPortraitItem.SequenceMap.TryGetValue(plotPortraitItem.OwnedSetHeadIcon.Type, out string value))
				{
					UniTask val2 = plotPortraitItem.LevelSequencePlayer.PlaySequenceAsync(value, stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0129;
				}
				goto end_IL_000e;
				IL_0129:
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
	private struct _003COpenAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotPortraitItem _003C_003E4__this;

		public IHeadStyle param;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotPortraitItem plotPortraitItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					plotPortraitItem.OwnedSetHeadIcon = param;
					UniTask val = plotPortraitItem.CreateThenShowByResourceIdAsync("UiItem_PlotCall_Prefab", parentItem, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenAsync_003Ed__27>(ref val2, ref this);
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
	private struct _003CSwitchAsync_003Ed__29 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchAsync_003Ed__29>(ref val, ref this);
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

	private const float VELOCITY_FOLLOW = 0.01f;

	private const float ARM_LENGTH_MIN = 100f;

	private const float ARM_LENGTH_MAX = 350f;

	private const float HORI_DEC_RATIO = 4f;

	private const float HORI_INC_RATIO = 0.3f;

	private const float SCALE_RATIO = 0.002f;

	private const float VO_RTPC_VALUE_MIN = -48f;

	private const float VO_RTPC_VALUE_MAX = 0f;

	private const string AUDIO_GROUP_NAME = "phone_call";

	private IHeadStyle? OwnedSetHeadIcon;

	private int TickId;

	private FVector2D TargetOffset;

	private Nullable TargetScale;

	private readonly float TargetRefreshInterval;

	private float CurTime;

	private FVector4 MatParam;

	private float VoRtpcValue;

	private bool IsShowingPlotPortraitItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly PlayResult AudioPlayResult = new PlayResult();

	private UTexture? Texture;

	private string? Name;

	private string? Intro;

	private readonly Dictionary<EHeadStyle, string> AudioSwitchMap = new Dictionary<EHeadStyle, string>
	{
		{
			(EHeadStyle)0,
			"call_01"
		},
		{
			(EHeadStyle)1,
			"call_02"
		},
		{
			(EHeadStyle)2,
			"call_03"
		},
		{
			(EHeadStyle)3,
			"call_04"
		}
	};

	private readonly Dictionary<EHeadStyle, string> SequenceMap = new Dictionary<EHeadStyle, string>
	{
		{
			(EHeadStyle)0,
			"Start01"
		},
		{
			(EHeadStyle)1,
			"Start01"
		},
		{
			(EHeadStyle)2,
			"Start02"
		},
		{
			(EHeadStyle)3,
			"Start03"
		}
	};

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUINiagara));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUINiagara));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__27))]
	public UniTask OpenAsync(UUIItem parentItem, IHeadStyle param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseAsync_003Ed__28))]
	public UniTask CloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSwitchAsync_003Ed__29))]
	public UniTask SwitchAsync(IHeadStyle param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__30))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected I4, but got Unknown
		HideAll();
		TickId = PlotController.Instance.AddTick(OnTick);
		EHeadStyle type = OwnedSetHeadIcon.Type;
		switch ((int)type)
		{
		case 0:
			ShowVideoCall();
			break;
		case 1:
			ShowAudioCall();
			break;
		case 2:
			ShowInterferenceCall();
			break;
		case 3:
			ShowEmergencyCall();
			break;
		case 5:
			ShowMonsterDispalyCall();
			break;
		case 4:
			break;
		}
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__33))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__34))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		PlotController.Instance.RemoveTick(TickId);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		Texture = null;
		Name = null;
		Intro = null;
		CurTime = 0f;
		TickId = 0;
	}

	private void ShowVideoCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(3).SetUIActive(true);
		GetItem(4).SetUIActive(true);
		GetItem(2).SetUIActive(true);
		GetText(0).ShowTextNew(string.IsNullOrEmpty(Name) ? "" : Name);
		UUITexture texture = GetTexture(1);
		UUINiagara? uiNiagara = GetUiNiagara(8);
		((UUITextureBase)texture).SetTexture(Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("head_portrait_01", "Mask", Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("head_portrait_02", "Mask", Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("head_portrait_03", "Mask", Texture);
		uiNiagara.SetNiagaraVarFloat("Size X", ((UUIItem)texture).Width);
		uiNiagara.SetNiagaraVarFloat("Size Y", ((UUIItem)texture).Height);
	}

	private void ShowAudioCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(3).SetUIActive(true);
		GetItem(5).SetUIActive(true);
		GetText(0).ShowTextNew(string.IsNullOrEmpty(Name) ? "" : Name);
	}

	private void ShowInterferenceCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(6).SetUIActive(true);
		GetItem(2).SetUIActive(true);
	}

	private void ShowEmergencyCall()
	{
		GetItem(10).SetUIActive(true);
		GetItem(7).SetUIActive(true);
		GetItem(2).SetUIActive(true);
	}

	private void ShowMonsterDispalyCall()
	{
		GetItem(9).SetUIActive(true);
		((UUITextureBase)GetTexture(11)).SetTexture(Texture);
		UUINiagara? uiNiagara = GetUiNiagara(12);
		uiNiagara.SetNiagaraEmitterCustomTexture("Frame001", "BaseTexture", Texture);
		uiNiagara.SetNiagaraEmitterCustomTexture("Frame001", "BackgroundTexture", Texture);
		GetText(13).ShowTextNew(string.IsNullOrEmpty(Name) ? "" : Name);
		GetText(14).ShowTextNew(string.IsNullOrEmpty(Intro) ? "" : Intro);
	}

	private void HideAll()
	{
		GetItem(2).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(10).SetUIActive(false);
	}

	public void OnTick(float delta)
	{
		if (CanRefresh())
		{
			CurTime += delta;
			if (!(CurTime < TargetRefreshInterval))
			{
				CurTime = 0f;
				RefreshTargetParams();
				RefreshAnchorOffset(delta);
				RefreshScale();
				RefreshWaveMatParams();
			}
		}
	}

	private void RefreshTargetParams()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)Global.BaseCharacter).D_K2_GetActorLocation();
		FVector val2 = FVectorDouble.op_Implicit(ref val);
		FVector2D val3 = new FVector2D();
		TsCharacterController? characterController = Global.CharacterController;
		val = FVectorDouble.op_Implicit(ref val2);
		UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref val3, true);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		TargetOffset = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val3);
		TargetOffset.Y = UiLayer.Instance.UiRootItem.Height / 2f;
		Vector cameraLocation = CameraModel.Instance.MainModel.CameraLocation;
		if (cameraLocation != null)
		{
			double d = Math.Pow(cameraLocation.X - (double)val2.X, 2.0) + Math.Pow(cameraLocation.Y - (double)val2.Y, 2.0) + Math.Pow(cameraLocation.Z - (double)val2.Z, 2.0);
			d = (float)Math.Sqrt(d);
			if (d < 100.0)
			{
				TargetOffset.X -= (100f - (float)d) * 4f;
			}
			else if (d > 350.0)
			{
				TargetOffset.X += ((float)d - 350f) * 0.3f;
				float num = MathUtils.Instance.Clamp(1f - ((float)d - 350f) * 0.002f, 0.5f, 1f);
				TargetScale = new FVector(num);
			}
		}
	}

	private void RefreshAnchorOffset(float delta)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		FVector2D anchorOffset = RootItem.GetAnchorOffset();
		float num = MathUtils.Instance.Clamp(delta * 0.01f, 0f, 1f);
		float anchorOffsetX = MathUtils.Instance.Lerp(anchorOffset.X, TargetOffset.X, num);
		float anchorOffsetY = MathUtils.Instance.Lerp(anchorOffset.Y, TargetOffset.Y, num);
		RootItem.SetAnchorOffsetX(anchorOffsetX);
		RootItem.SetAnchorOffsetY(anchorOffsetY);
	}

	private void RefreshScale()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (TargetScale.HasValue)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIItemScale(TargetScale.GetValueOrDefault());
			}
		}
	}

	private void RefreshWaveMatParams()
	{
	}

	private bool CanRefresh()
	{
		if (IsShowingPlotPortraitItem && GetActive())
		{
			return Global.BaseCharacter != null;
		}
		return false;
	}

	public PlotPortraitItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
