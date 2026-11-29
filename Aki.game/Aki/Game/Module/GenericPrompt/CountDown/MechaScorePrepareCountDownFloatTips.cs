using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.GenericPrompt.CountDown;

public class MechaScorePrepareCountDownFloatTips(UiViewInfo viewInfo) : CountDownFloatTipViewBase(viewInfo)
{
	private enum ECountdownB2Components
	{
		TxtTips,
		TexNum
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNumberTextureAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScorePrepareCountDownFloatTips _003C_003E4__this;

		public int number;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScorePrepareCountDownFloatTips mechaScorePrepareCountDownFloatTips = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					MechaScorePrepareCountDownFloatTips mechaScorePrepareCountDownFloatTips2 = _003C_003E4__this;
					int number = this.number;
					UniTaskCompletionSource completion = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadAsync<UTexture>(NumberTexturePaths[number], (Action<UTexture, string>)((UTexture? texture, string _) =>
					{
						if (!mechaScorePrepareCountDownFloatTips2.Closing)
						{
							mechaScorePrepareCountDownFloatTips2.NumberTextures[number] = texture;
						}
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("Number", number);
						buffer[1] = ("TextureValid", texture != null && ((UnrealObject)texture).IsValid());
						buffer[2] = ("Path", NumberTexturePaths[number]);
						instance.Info((ELogModule)17, (ELogAuthor)80, "[MechaCountDown] 数字贴图预加载完成", (ReadOnlySpan<(string, object)>)buffer);
						completion.TrySetResult();
					}), 102, mechaScorePrepareCountDownFloatTips.MemoryTag);
					UniTask task = completion.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNumberTextureAsync_003Ed__18>(ref val, ref this);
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
	private struct _003COnCreateAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaScorePrepareCountDownFloatTips _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaScorePrepareCountDownFloatTips mechaScorePrepareCountDownFloatTips = _003C_003E4__this;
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
						goto IL_0129;
					}
					val2 = ((UiPanelBase)mechaScorePrepareCountDownFloatTips).OnCreateAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__17>(ref val, ref this);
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
				float remainSec = (mechaScorePrepareCountDownFloatTips.OpenParam as CountDownFloatTipParam)?.RemainSec ?? 0f;
				int num2 = (int)Math.Ceiling(mechaScorePrepareCountDownFloatTips.ClampDisplayTime(remainSec));
				UniTask[] array = new UniTask[num2];
				for (int i = 1; i <= num2; i++)
				{
					array[i - 1] = mechaScorePrepareCountDownFloatTips.LoadNumberTextureAsync(i);
				}
				val2 = UniTask.WhenAll(array);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_0129;
				IL_0129:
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

	private const string GO_SEQUENCE = "Go";

	private const int MAX_NUMBER = 9;

	[StaticVariableRuleIgnore]
	private static readonly string[] NumberTexturePaths = new string[10]
	{
		string.Empty,
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown01.T_Countdown01",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown02.T_Countdown02",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown03.T_Countdown03",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown04.T_Countdown04",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown05.T_Countdown05",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown06.T_Countdown06",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown07.T_Countdown07",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown08.T_Countdown08",
		"/Game/Aki/UI/UIResources/UiActivity/Image/Activity31/MotorcycleBattle/Countdown/T_Countdown09.T_Countdown09"
	};

	private readonly UTexture?[] NumberTextures = new UTexture[10];

	private bool HasInitialNumber;

	private bool HasReportedTimeOverflow;

	protected override int TipTextComponent => 0;

	protected override int CountDownTextureComponent => 1;

	protected override string FinishSequenceName => "Go";

	protected override string CountDownSwitchSequenceName => "Switch";

	protected override float GetDisplayRemainTime(float remainSec)
	{
		return ClampDisplayTime(remainSec);
	}

	private float ClampDisplayTime(float remainSec)
	{
		if (remainSec > 9f && !HasReportedTimeOverflow)
		{
			HasReportedTimeOverflow = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RemainSec", remainSec);
			buffer[1] = ("MaxNumber", 9);
			instance.Error((ELogModule)17, (ELogAuthor)80, "[MechaCountDown] 倒计时超过显示上限,截断为9秒", (ReadOnlySpan<(string, object)>)buffer);
		}
		return Math.Clamp(remainSec, 0f, 9f);
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__17))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadNumberTextureAsync_003Ed__18))]
	private UniTask LoadNumberTextureAsync(int number)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNumberTextureAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.number = number;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNumberTextureAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnCountDownUpdated(int second)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Second", second);
		buffer[1] = ("Closing", Closing);
		buffer[2] = ("FinishRequested", FinishRequested);
		buffer[3] = ("HasInitialNumber", HasInitialNumber);
		instance.Info((ELogModule)17, (ELogAuthor)80, "[MechaCountDown] 更新数字", (ReadOnlySpan<(string, object)>)buffer);
		if (second <= 0)
		{
			return;
		}
		UiBehaviorLevelSequence uiViewSequence = UiViewSequence;
		if (HasInitialNumber && uiViewSequence != null && uiViewSequence.HasSequenceNameInPlaying(uiViewSequence.StartSequenceName))
		{
			uiViewSequence.StopSequenceByKey(uiViewSequence.StartSequenceName, needEvent: true, toLastFrame: true);
		}
		UTexture val = ((second <= 9) ? NumberTextures[second] : null);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
		buffer2[0] = ("Second", second);
		buffer2[1] = ("TextureValid", val != null && ((UnrealObject)val).IsValid());
		ref(string, object) reference = ref buffer2[2];
		UUITexture? countDownTexture = CountDownTexture;
		reference = ("ComponentValid", countDownTexture != null && ((UnrealObject)countDownTexture).IsValid());
		ref(string, object) reference2 = ref buffer2[3];
		UUIItem? rootItem = RootItem;
		reference2 = ("HasSwitch", rootItem != null && rootItem.LevelSequences.Contains("Switch"));
		ref(string, object) reference3 = ref buffer2[4];
		UUIItem? rootItem2 = RootItem;
		reference3 = ("HasGo", rootItem2 != null && rootItem2.LevelSequences.Contains("Go"));
		instance2.Info((ELogModule)17, (ELogAuthor)80, "[MechaCountDown] 应用数字贴图", (ReadOnlySpan<(string, object)>)buffer2);
		UUITexture? countDownTexture2 = CountDownTexture;
		if (countDownTexture2 != null)
		{
			((UUIItem)countDownTexture2).SetUIActive(val != null);
		}
		if (val != null)
		{
			UUITexture? countDownTexture3 = CountDownTexture;
			if (countDownTexture3 != null)
			{
				((UUITextureBase)countDownTexture3).SetTexture(val);
			}
		}
		if (!HasInitialNumber)
		{
			HasInitialNumber = true;
		}
		else if (uiViewSequence != null && SequencesReady)
		{
			PlayOrReplaySequence("Switch");
		}
	}

	protected override void OnCountDownDestroy()
	{
		Array.Clear(NumberTextures, 0, NumberTextures.Length);
	}
}
