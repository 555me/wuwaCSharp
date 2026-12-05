using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DigitalScreen;

public class DigitalScreenaView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EDigitalScreenView
	{
		public const int ButtonMask = 0;

		public const int TextName = 1;

		public const int TextList = 2;

		public const int TextureBg = 3;

		public const int LogoIcon = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DigitalScreenaView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DigitalScreenaView digitalScreenaView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				IOpenSystem obj = digitalScreenaView.OpenParam as IOpenSystem;
				if (obj != null && obj.FadeBeforeHide)
				{
					UniTask val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "DigitalScreenaView_OnBeforeHide");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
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

	private static readonly FName factor = new FName("factor");

	private const string FONTSUFFIX = "</size>";

	private const string LOOP_DIGITAL_SCREEN = "play_ui_digital_screen";

	private ULGUIPlayTweenComponent? TextPlayTweenComp;

	private int CurLine;

	private int LineCount = 1;

	private int From = 1;

	private string LeftText = "";

	private string MiddleText = "";

	private int ContentPos;

	private string LeftTextWithLine = "";

	private string LeftTextWithoutLine = "";

	private string MiddleTextWithLine = "";

	private string MiddleTextWithoutLine = "";

	private bool IsTweening;

	private bool IsTextWithLine;

	private int Progress;

	private int TextStart;

	private string FontPrefix = "";

	private float TickDeltaTime;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private TimerHandle? TimerHandleCloseUi;

	private TimerHandle? TimerHandleNextLine;

	private Action<float>? OnUpdateDelegate;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		PlotModel.Instance.InDigitalScreen = true;
		InitInfo();
		AudioSystem.Instance.PostEvent("play_ui_digital_screen");
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UActorComponent componentByClass = ((UActorComponent)GetText(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextPlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		LevelSequencePlayer.PlayLevelSequenceByName("Loop");
		if (DigitalScreenModel.Instance.StartTimes[0] == 0f)
		{
			ResumeNextLine();
		}
		else
		{
			TimerHandleNextLine = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ResumeNextLine();
			}), (float)(int)TimeUtil.Instance.SetTimeMillisecond(DigitalScreenModel.Instance.StartTimes[0]), (Stat)null, (string)null, true, 1f);
		}
		TimerHandleCloseUi = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CloseMe();
		}), (float)(int)TimeUtil.Instance.SetTimeMillisecond(DigitalScreenModel.Instance.ExistTime), (Stat)null, (string)null, true, 1f);
	}

	protected override void OnBeforeHide()
	{
		PlotModel.Instance.InDigitalScreen = false;
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
		AudioSystem.Instance.ExecuteAction("play_ui_digital_screen", (EAudioActionType)0, (Nullable)null);
		RemoveTimerCheck();
	}

	private void RemoveTimerCheck()
	{
		if (TimerHandleCloseUi != null && TimerSystem.Instance.Has(TimerHandleCloseUi))
		{
			TimerSystem.Instance.Remove(TimerHandleCloseUi);
		}
		if (TimerHandleNextLine != null && TimerSystem.Instance.Has(TimerHandleNextLine))
		{
			TimerSystem.Instance.Remove(TimerHandleNextLine);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		if (IsTweening)
		{
			return;
		}
		TickDeltaTime += deltaTime;
		if (!(TickDeltaTime >= 300f))
		{
			return;
		}
		if (ContentPos == 0)
		{
			if (IsTextWithLine)
			{
				UUIText? text = GetText(1);
				if (text != null)
				{
					text.SetText(LeftTextWithoutLine, true);
				}
				IsTextWithLine = false;
			}
			else
			{
				UUIText? text2 = GetText(1);
				if (text2 != null)
				{
					text2.SetText(LeftTextWithLine, true);
				}
				IsTextWithLine = true;
			}
		}
		else if (ContentPos == 1)
		{
			if (IsTextWithLine)
			{
				UUIText? text3 = GetText(2);
				if (text3 != null)
				{
					text3.SetText(MiddleTextWithoutLine, true);
				}
				IsTextWithLine = false;
			}
			else
			{
				UUIText? text4 = GetText(2);
				if (text4 != null)
				{
					text4.SetText(MiddleTextWithLine, true);
				}
				IsTextWithLine = true;
			}
		}
		TickDeltaTime = 0f;
	}

	private void OnUpdateInternal(float progress)
	{
		ULGUIPlayTween playTween = TextPlayTweenComp.GetPlayTween();
		ULGUIPlayTween_Int val = (ULGUIPlayTween_Int)(object)((playTween is ULGUIPlayTween_Int) ? playTween : null);
		int num = (int)Math.Round(progress * (float)(val.to - val.from)) + val.from;
		if (Progress >= num)
		{
			return;
		}
		Progress = num;
		string text = FontPrefix + DigitalScreenModel.Instance.Text?.Substring(TextStart, Progress - TextStart) + "</size>";
		string text2 = FontPrefix + DigitalScreenModel.Instance.Text?.Substring(TextStart, Progress - TextStart) + "_</size>";
		if (ContentPos == 1)
		{
			LeftTextWithLine = LeftText + text2;
			LeftTextWithoutLine = LeftText + text;
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.SetText(LeftTextWithLine, true);
			}
		}
		else if (ContentPos == 0)
		{
			MiddleTextWithLine = MiddleText + text2;
			MiddleTextWithoutLine = MiddleText + text;
			UUIText? text4 = GetText(2);
			if (text4 != null)
			{
				text4.SetText(MiddleTextWithLine, true);
			}
		}
	}

	private void InitInfo()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		CurLine = -1;
		LineCount = DigitalScreenModel.Instance.StartTimes.Length;
		From = 0;
		if (!StringUtils.IsBlank(DigitalScreenModel.Instance.BackgroundPicture))
		{
			SetTextureByPath(DigitalScreenModel.Instance.BackgroundPicture, GetTexture(3));
		}
		if (DigitalScreenModel.Instance.ViewType == 0 && !StringUtils.IsBlank(DigitalScreenModel.Instance.LogoIcon))
		{
			SetSpriteByPath(DigitalScreenModel.Instance.LogoIcon, GetSprite(4), setSize: false);
		}
		LeftTextWithoutLine = "";
		LeftTextWithLine = "_";
		MiddleTextWithoutLine = "";
		MiddleTextWithLine = "_";
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText("", true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText("", true);
		}
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			((UUIBatchGeometryRenderable)text3).SetCustomMaterialScalarParameter(factor, DigitalScreenModel.Instance.TextFactor);
		}
		UUIText? text4 = GetText(1);
		if (text4 != null)
		{
			((UUIBatchGeometryRenderable)text4).SetCustomMaterialScalarParameter(factor, DigitalScreenModel.Instance.TextFactor);
		}
	}

	private void SetTweenAndPlay(int from, int to, float time, int startDelay)
	{
		ULGUIPlayTweenComponent? textPlayTweenComp = TextPlayTweenComp;
		ULGUIPlayTween obj = ((textPlayTweenComp != null) ? textPlayTweenComp.GetPlayTween() : null);
		ULGUIPlayTween_Int val = (ULGUIPlayTween_Int)(object)((obj is ULGUIPlayTween_Int) ? obj : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)191, (ELogAuthor)75, "[DigitalScreenaView] SetTweenAndPlay 获取 ULGUIPlayTween_Int 失败", new ReadOnlySpan<(string, object)>(("hasComp", (object)(TextPlayTweenComp != null))));
			return;
		}
		val.from = from;
		val.to = to;
		((ULGUIPlayTween)val).duration = time;
		((ULGUIPlayTween)val).startDelay = startDelay;
		TextPlayTweenComp.Play();
		From = to;
		IsTweening = true;
		ULTweener tweener = ((ULGUIPlayTween)val).GetTweener();
		if (tweener != null)
		{
			OnUpdateDelegate = OnUpdateInternal;
			FTweenerFloatDynamicDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FTweenerFloatDynamicDelegate>((Delegate)new Action<float>(OnUpdateInternal));
			tweener.OnUpdate(ref val2);
		}
	}

	private void SetMultiLineTextAnimTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		TimerHandleNextLine = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SetMultiLineWaitingSkipTimer();
		}), (float)(int)TimeUtil.Instance.SetTimeMillisecond(DigitalScreenModel.Instance.DuringTimes[CurLine]), (Stat)null, (string)null, true, 1f);
	}

	private void SetMultiLineWaitingSkipTimer()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		if (CurLine >= LineCount)
		{
			return;
		}
		IsTweening = false;
		ULGUIPlayTweenComponent? textPlayTweenComp = TextPlayTweenComp;
		ULGUIPlayTween obj = ((textPlayTweenComp != null) ? textPlayTweenComp.GetPlayTween() : null);
		ULTweener val = ((obj != null) ? obj.GetTweener() : null);
		if (val != null)
		{
			FTweenerFloatDynamicDelegate val2 = null;
			val.OnUpdate(ref val2);
			if (OnUpdateDelegate != null)
			{
				DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnUpdateInternal));
				OnUpdateDelegate = null;
			}
		}
		if (DigitalScreenModel.Instance.DelayTimes[CurLine] == 0f)
		{
			ResumeNextLine();
			return;
		}
		TimerHandleNextLine = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ResumeNextLine();
		}), (float)(int)TimeUtil.Instance.SetTimeMillisecond(DigitalScreenModel.Instance.DelayTimes[CurLine]), (Stat)null, (string)null, true, 1f);
	}

	private void ResumeNextLine()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(LeftTextWithoutLine, true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(MiddleTextWithoutLine, true);
		}
		CurLine++;
		if (CurLine < DigitalScreenModel.Instance.Size)
		{
			ContentPos = ((DigitalScreenModel.Instance.ContentPos[CurLine] != 0) ? 1 : 0);
			TextStart = Progress;
			LeftText = LeftTextWithoutLine;
			MiddleText = MiddleTextWithoutLine;
			FontPrefix = "<size=" + DigitalScreenModel.Instance.Font[CurLine] + ">";
			SetTweenAndPlay(From, From + DigitalScreenModel.Instance.TextLength[CurLine], DigitalScreenModel.Instance.DuringTimes[CurLine], 0);
			SetMultiLineTextAnimTimer();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__37))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (OnUpdateDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnUpdateInternal));
			OnUpdateDelegate = null;
		}
	}

	static DigitalScreenaView()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
