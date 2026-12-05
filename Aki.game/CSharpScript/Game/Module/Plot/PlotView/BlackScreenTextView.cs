using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class BlackScreenTextView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitText_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IFadeBackgroundUiPrefabBlackScreenWhiteText param;

		public BlackScreenTextView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Invalid comparison between Unknown and I4
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackScreenTextView blackScreenTextView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0298;
				}
				string text = ((!string.IsNullOrEmpty(param.Text)) ? (ConfigMultiTextLang.GetLocalTextNew(param.Text, (string)null) ?? "") : "");
				UUIText text2 = blackScreenTextView.GetText(0);
				UUILayoutBase layoutBase = blackScreenTextView.GetLayoutBase(1);
				UUIItem item = blackScreenTextView.GetItem(2);
				UUIItem item2 = blackScreenTextView.GetItem(3);
				item.SetUIActive(false);
				item2.SetUIActive(false);
				if ((int)param.StartAnimName == 1)
				{
					List<UniTask> list = new List<UniTask>();
					string[] lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
					if (LanguageSystem.Instance.PackageLanguage == "zh-Hans" || LanguageSystem.Instance.PackageLanguage == "zh-Hant" || LanguageSystem.Instance.PackageLanguage == "ja" || LanguageSystem.Instance.PackageLanguage == "ko")
					{
						for (int num2 = lines.Length - 1; num2 >= 0; num2--)
						{
							UUIItem val2 = ((num2 % 2 == 0) ? item2 : item);
							AActor actor = LguiUtil.Instance.DuplicateActor(((UActorComponent)val2).GetOwner(), (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)layoutBase).RootUIComp));
							TextPanel textPanel = new TextPanel();
							int lineIndex = num2;
							list.Add(UniTaskExtensions.ContinueWith(textPanel.CreateByActorAsync(actor), (Action)(() =>
							{
								textPanel.SetText(lines[lineIndex]);
								textPanel.Show();
							})));
						}
					}
					else
					{
						for (int num3 = 0; num3 < lines.Length; num3++)
						{
							UUIItem val3 = ((num3 % 2 == 1) ? item2 : item);
							AActor actor2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)val3).GetOwner(), (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)layoutBase).RootUIComp));
							TextPanel textPanel2 = new TextPanel();
							int lineIndex2 = num3;
							list.Add(UniTaskExtensions.ContinueWith(textPanel2.CreateByActorAsync(actor2), (Action)(() =>
							{
								textPanel2.SetText(lines[lineIndex2]);
								textPanel2.Show();
							})));
						}
					}
					UniTask val4 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitText_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0298;
				}
				text2.SetText(text, true);
				FloatingSubtitleLanguageUtil.Instance.ApplySpaceMark(text2);
				goto end_IL_000e;
				IL_0298:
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlackScreenTextView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackScreenTextView blackScreenTextView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					AUIBaseActor? rootActor = blackScreenTextView.RootActor;
					UActorComponent obj = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILangToPrefabComp.StaticClass())) : null);
					UActorComponent obj2 = ((obj is UUILangToPrefabComp) ? obj : null);
					UUIItem val = ((obj2 != null) ? ((UUILangToPrefabComp)obj2).GetRootItem() : null);
					if (val != null)
					{
						blackScreenTextView.LevelSequencePlayer = new LevelSequencePlayer(val);
					}
					else
					{
						Log.Instance.Error((ELogModule)112, (ELogAuthor)27, "[BlackScreenText] 初始化LevelSequencePlayer失败", default(ReadOnlySpan<(string, object)>));
					}
					object? openParam = blackScreenTextView.OpenParam;
					IFadeBackgroundUiPrefabBlackScreenWhiteText param = (IFadeBackgroundUiPrefabBlackScreenWhiteText)((openParam is IFadeBackgroundUiPrefabBlackScreenWhiteText) ? openParam : null);
					UniTask val2 = blackScreenTextView.InitText(param);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BlackScreenTextView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BlackScreenTextView blackScreenTextView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				}
				object? openParam = blackScreenTextView.OpenParam;
				IFadeBackgroundUiPrefabBlackScreenWhiteText val2 = (IFadeBackgroundUiPrefabBlackScreenWhiteText)((openParam is IFadeBackgroundUiPrefabBlackScreenWhiteText) ? openParam : null);
				blackScreenTextView.PlayAudio(val2.AudioEvent);
				CustomPromise<bool> stopPromise = new CustomPromise<bool>();
				if (blackScreenTextView.LevelSequencePlayer != null)
				{
					UniTask val3 = blackScreenTextView.LevelSequencePlayer.PlaySequenceAsync(EBlackScreenWhiteTextStartAnimNameExtensions.ToEnumString(val2.StartAnimName), stopPromise, blockClick: true);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00ad;
				}
				goto end_IL_000e;
				IL_00ad:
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

	private int AudioHandle;

	private LevelSequencePlayer? LevelSequencePlayer;

	public BlackScreenTextView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__5))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		StopAudio();
	}

	[AsyncStateMachine(typeof(_003CInitText_003Ed__7))]
	private UniTask InitText(IFadeBackgroundUiPrefabBlackScreenWhiteText param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitText_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitText_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayAudio(string? audioEvent)
	{
		if (string.IsNullOrEmpty(audioEvent))
		{
			return;
		}
		string text = AudioSystem.Instance.parseAudioEventPath(audioEvent);
		if (!string.IsNullOrEmpty(text))
		{
			AudioHandle = AudioSystem.Instance.PostEvent(text);
			if (AudioHandle == 0)
			{
				Log.Instance.Error((ELogModule)112, (ELogAuthor)27, "[BlackScreenText] 音频播放失败", new ReadOnlySpan<(string, object)>(("akEvent", (object)text)));
			}
		}
	}

	private void StopAudio()
	{
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)null);
			AudioHandle = 0;
		}
	}
}
