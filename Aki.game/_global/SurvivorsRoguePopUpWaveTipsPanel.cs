using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRoguePopUpWaveTipsPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int WavePointRoot = 0;

		public const int WavePointTemplate = 1;

		public const int WaveNum = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRoguePopUpWaveTipsPanel _003C_003E4__this;

		private SurvivorsRogueWavePointItem _003CwavePointTemplate_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRoguePopUpWaveTipsPanel survivorsRoguePopUpWaveTipsPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				List<UniTask> list;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)survivorsRoguePopUpWaveTipsPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_007b;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0109:
					val.GetResult();
					survivorsRoguePopUpWaveTipsPanel.WavePointWidth = _003CwavePointTemplate_003E5__2.GetRootItem().GetWidth();
					item = survivorsRoguePopUpWaveTipsPanel.GetItem(0);
					list = new List<UniTask>();
					for (int i = 1; i < 12; i++)
					{
						SurvivorsRogueWavePointItem survivorsRogueWavePointItem = new SurvivorsRogueWavePointItem();
						survivorsRoguePopUpWaveTipsPanel.WavePointItems[i] = survivorsRogueWavePointItem;
						list.Add(survivorsRogueWavePointItem.CreateByActorAsync(((UActorComponent)LguiUtil.Instance.CopyItem(_003CwavePointTemplate_003E5__2.GetRootItem(), (USceneComponent?)(object)item)).GetOwner()));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					break;
					IL_007b:
					val.GetResult();
					_003CwavePointTemplate_003E5__2 = new SurvivorsRogueWavePointItem();
					survivorsRoguePopUpWaveTipsPanel.WavePointItems[0] = _003CwavePointTemplate_003E5__2;
					val2 = _003CwavePointTemplate_003E5__2.CreateByActorAsync(((UActorComponent)survivorsRoguePopUpWaveTipsPanel.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CwavePointTemplate_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CwavePointTemplate_003E5__2 = null;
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

	private const int WAVE_POINT_COUNT = 12;

	private const int WAVE_POINT_START_INDEX = 6;

	private const float WAVE_POINT_MOVE_SPEED = 0.25f;

	private UUIText WaveNumText;

	private LevelSequencePlayer SequencePlayer;

	private readonly SurvivorsRogueWavePointItem[] WavePointItems = new SurvivorsRogueWavePointItem[12];

	private bool NeedTick;

	private float MoveLengthRecord;

	private float WavePointWidth;

	private bool TickEnabled;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		WaveNumText = GetText(2);
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Start")
			{
				SequencePlayer.PlayOrReplaySequenceByName("Close");
			}
			else if (sequenceName == "Close")
			{
				WavePointItems[6].PlayResetSequence();
				SurvivorsRogueController.Instance.RequestEnterStep(ESurvivorsStepType.Prepare);
			}
		});
	}

	protected override void OnBeforeShow()
	{
		OnAddEventListener();
		TickEnabled = true;
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
		TickEnabled = false;
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	public void ShowWaveTips()
	{
		Show();
		InitWavePointItem();
		WaveNumText.SetText(SurvivorsRogueModel.Instance.CurWaveNum.ToString(), true);
		SequencePlayer.PlayOrReplaySequenceByName("Start");
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "TipsShow")
		{
			if (SurvivorsRogueModel.Instance.IsEndlessWave)
			{
				EventSystem.Instance.Emit(EEventName.SurvivorsRogueShowEndlessWaveTips);
			}
			if (SurvivorsRogueModel.Instance.IsBonusWave)
			{
				EventSystem.Instance.Emit(EEventName.SurvivorsRogueShowBonusWaveTips);
			}
		}
		else if (param == "MoveLeft")
		{
			NeedTick = true;
			MoveLengthRecord = WavePointWidth;
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.SurvivorsRogueExitView)
		{
			SequencePlayer.PauseSequence();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.SurvivorsRogueExitView)
		{
			SequencePlayer.ResumeSequence();
		}
	}

	public void InitWavePointItem()
	{
		int num = SurvivorsRogueModel.Instance.CurWaveNum - 1;
		int num2 = Math.Max(0, 6 - num);
		int num3 = 0;
		for (int i = 0; i < 12; i++)
		{
			SurvivorsRogueWavePointItem survivorsRogueWavePointItem = WavePointItems[i];
			if (i < num2)
			{
				survivorsRogueWavePointItem.Hide();
				continue;
			}
			int num4 = num + num3 - (6 - num2);
			if (num4 >= SurvivorsRogueModel.Instance.MaxWaveNum)
			{
				survivorsRogueWavePointItem.Hide();
			}
			else
			{
				survivorsRogueWavePointItem.SetState((EWaveType)SurvivorsRogueModel.Instance.WaveTypeArray[num4]);
			}
			survivorsRogueWavePointItem.GetRootItem().SetAnchorOffsetX(WavePointWidth * (float)(num2 - 6 + num3 + 1));
			num3++;
		}
	}

	public void OnTick(float delta)
	{
		if (TickEnabled && NeedTick)
		{
			float num = 0.25f * delta;
			if (MoveLengthRecord - num < 0f)
			{
				num = MoveLengthRecord;
			}
			MoveLengthRecord -= num;
			if (MoveLengthRecord <= 0f)
			{
				NeedTick = false;
				WavePointItems[6].PlayBubbleSequence();
			}
			for (int i = 0; i < 12; i++)
			{
				SurvivorsRogueWavePointItem survivorsRogueWavePointItem = WavePointItems[i];
				survivorsRogueWavePointItem.GetRootItem().SetAnchorOffsetX(survivorsRogueWavePointItem.GetRootItem().GetAnchorOffsetX() - num);
			}
		}
	}
}
