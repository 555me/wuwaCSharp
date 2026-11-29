using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEventCheckView(UiViewInfo viewInfo) : SolarSchoolHideHudViewBase(viewInfo)
{
	private class SequenceNames
	{
		public const string TargetMove = "TargetMove";

		public const string TargetAim = "TargetAim";

		public const string Aim = "Aim";

		public const string EventResult = "EventResult";
	}

	private class EComponents
	{
		public const int PnlEventInfo = 0;

		public const int PnlEventAttribute = 1;

		public const int BtnMask = 2;
	}

	private static class AnimParams
	{
		public const int PointPathCount = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEventCheckView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEventCheckView solarSchoolEventCheckView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					solarSchoolEventCheckView.PnlEventInfo = new SolarSchoolEventInfoPanel();
					list.Add(solarSchoolEventCheckView.PnlEventInfo.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEventCheckView.GetItem(0)).GetOwner()));
					solarSchoolEventCheckView.PnlEventAttribute = new SolarSchoolEventAttributePanel();
					list.Add(solarSchoolEventCheckView.PnlEventAttribute.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEventCheckView.GetItem(1)).GetOwner()));
					list.Add(solarSchoolEventCheckView.NumberTool.InitCurve("SolarSchoolCurve_Map"));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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
	private struct _003CPlayJudgeAnimAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEventCheckView _003C_003E4__this;

		public int animationVersion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEventCheckView solarSchoolEventCheckView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				int? positiveDuration = GetPositiveDuration("EventCheckRadarDuration");
				UniTask val2;
				if (positiveDuration.HasValue)
				{
					val2 = solarSchoolEventCheckView.PlayNumberAnimAsync(solarSchoolEventCheckView.OnEventRadarProgress, positiveDuration.Value);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayJudgeAnimAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
				goto end_IL_000e;
				IL_009c:
				val.GetResult();
				if (animationVersion == solarSchoolEventCheckView.AnimationVersion)
				{
					solarSchoolEventCheckView.PnlEventAttribute.SetEventAttr(solarSchoolEventCheckView.EventTargetRadii);
					val2 = solarSchoolEventCheckView.PlayPointHopAnimAsync(animationVersion);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayJudgeAnimAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0122;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPointHopAnimAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEventCheckView _003C_003E4__this;

		public int animationVersion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEventCheckView solarSchoolEventCheckView = _003C_003E4__this;
			try
			{
				UniTask val4;
				Awaiter val;
				switch (num)
				{
				default:
				{
					solarSchoolEventCheckView.BuildHopPoints();
					if (solarSchoolEventCheckView.HopPoints.Count > 0)
					{
						solarSchoolEventCheckView.ApplyPointAt(solarSchoolEventCheckView.HopPoints[0].X, solarSchoolEventCheckView.HopPoints[0].Y);
					}
					solarSchoolEventCheckView.PnlEventAttribute.SetPanelPointVisible(visible: true, ESolarSchoolEventCheckPointState.Going);
					int? positiveDuration = GetPositiveDuration("EventCheckTargetMoveDuration");
					if (positiveDuration.HasValue)
					{
						Nullable val2 = solarSchoolEventCheckView.CreateSequenceTask("TargetMove");
						if (val2.HasValue)
						{
							UniTask val3 = ((solarSchoolEventCheckView.HopPoints.Count >= 2) ? solarSchoolEventCheckView.PlayNumberAnimAsync(solarSchoolEventCheckView.OnPointHopProgress, positiveDuration.Value) : UniTask.CompletedTask);
							val4 = UniTask.WhenAll(new UniTask[2] { val3, val2.Value });
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPointHopAnimAsync_003Ed__28>(ref val, ref this);
								return;
							}
							goto IL_0148;
						}
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0148;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0148:
					val.GetResult();
					if (animationVersion == solarSchoolEventCheckView.AnimationVersion)
					{
						if (solarSchoolEventCheckView.HopPoints.Count > 0)
						{
							List<Vector2D> hopPoints = solarSchoolEventCheckView.HopPoints;
							double x = hopPoints[hopPoints.Count - 1].X;
							List<Vector2D> hopPoints2 = solarSchoolEventCheckView.HopPoints;
							solarSchoolEventCheckView.ApplyPointAt(x, hopPoints2[hopPoints2.Count - 1].Y);
						}
						Nullable val5 = solarSchoolEventCheckView.CreateSequenceTask("TargetAim");
						if (val5.HasValue)
						{
							val4 = val5.Value;
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPointHopAnimAsync_003Ed__28>(ref val, ref this);
								return;
							}
							goto IL_021d;
						}
					}
					goto end_IL_000e;
					IL_021d:
					val.GetResult();
					if (animationVersion == solarSchoolEventCheckView.AnimationVersion)
					{
						Nullable val6 = solarSchoolEventCheckView.CreateSequenceTask("Aim");
						if (val6.HasValue)
						{
							val4 = val6.Value;
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPointHopAnimAsync_003Ed__28>(ref val, ref this);
								return;
							}
							break;
						}
					}
					goto end_IL_000e;
				}
				val.GetResult();
				if (animationVersion == solarSchoolEventCheckView.AnimationVersion)
				{
					solarSchoolEventCheckView.OpenResultPopup();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayResultAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEventCheckView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEventCheckView solarSchoolEventCheckView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				Nullable val2 = solarSchoolEventCheckView.CreateSequenceTask("EventResult");
				if (val2.HasValue)
				{
					solarSchoolEventCheckView.PnlEventInfo.PlayResultDescTyping();
					UniTask value = val2.Value;
					val = value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayResultAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				goto end_IL_000e;
				IL_008c:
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

	private SolarSchoolEventInfoPanel? PnlEventInfo;

	private SolarSchoolEventAttributePanel? PnlEventAttribute;

	private ISolarSchoolEventCheckViewHandler? Handler;

	private readonly List<int> OptionIds = new List<int>();

	private const float RadarStartAngleDeg = -90f;

	private const string JudgeResultSequenceEventName = "Change";

	private readonly List<Vector2D> HopPoints = new List<Vector2D>();

	private readonly ScrollingNumberTool NumberTool = new ScrollingNumberTool();

	private UniTaskCompletionSource? NumberAnimPromise;

	private int AnimationVersion;

	private bool JudgeSuccess;

	private bool IsResultDescTyping;

	private double FinalRate;

	private int LowRateThreshold;

	private float[] PlayerTargetRadii = Array.Empty<float>();

	private float[] EventTargetRadii = Array.Empty<float>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnMaskClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
		PnlEventInfo.OnChoiceSelected = OnChoiceSelected;
		PnlEventInfo.OnConfirmClick = OnConfirmClick;
		PnlEventInfo.OnResultDescTypingFinished = OnResultDescTypingFinished;
		Handler = OpenParam as ISolarSchoolEventCheckViewHandler;
		if (Handler != null)
		{
			PnlEventInfo.SetConfirmActive(active: false);
			SetMaskActive(active: true);
			Handler.OnViewReady(this);
		}
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		AnimationVersion++;
		NumberTool.Clear();
		UniTaskCompletionSource? numberAnimPromise = NumberAnimPromise;
		if (numberAnimPromise != null)
		{
			numberAnimPromise.TrySetResult();
		}
		NumberAnimPromise = null;
		IsResultDescTyping = false;
		if (PnlEventInfo != null)
		{
			PnlEventInfo.OnResultDescTypingFinished = null;
		}
		Handler?.OnViewClosed();
		Handler = null;
	}

	public void ShowEvent(SolarSchoolEventCheck evt, IReadOnlyList<SolarSchoolEventCheckOpt> opts, float[] playerRadii)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		OptionIds.Clear();
		if (opts != null)
		{
			foreach (SolarSchoolEventCheckOpt opt in opts)
			{
				SolarSchoolEventCheckOpt current = opt;
				OptionIds.Add(current.Id);
			}
		}
		PnlEventInfo.RefreshEvent(evt, OptionIds);
		PlayerTargetRadii = playerRadii;
		PnlEventAttribute.SetEventAttr(new float[SolarSchoolDefine.AttrsShowList.Length]);
		PnlEventAttribute.SetPlayerAttr(playerRadii);
		PnlEventAttribute.SetPanelRatioVisible(visible: false);
		PnlEventAttribute.SetPanelPointVisible(visible: false);
		PnlEventAttribute.SetActive(visibility: true);
		SetMaskActive(active: false);
	}

	public void PlayJudgeAnim(bool success, double rate, int lowRateThreshold, float[] eventRadii)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		SetMaskActive(active: true);
		JudgeSuccess = success;
		FinalRate = rate;
		LowRateThreshold = lowRateThreshold;
		EventTargetRadii = eventRadii;
		PnlEventAttribute.ResetResultColorTransition();
		PnlEventAttribute.SetEventAttr(new float[eventRadii.Length]);
		PnlEventAttribute.SetRatio(0.0);
		PnlEventAttribute.SetPanelRatioVisible(visible: true);
		UniTaskExtensions.Forget(PlayJudgeAnimAsync(++AnimationVersion));
	}

	[AsyncStateMachine(typeof(_003CPlayJudgeAnimAsync_003Ed__26))]
	private UniTask PlayJudgeAnimAsync(int animationVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayJudgeAnimAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.animationVersion = animationVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayJudgeAnimAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnEventRadarProgress(float value)
	{
		PnlEventAttribute.SetEventAttr(ScaleRadii(EventTargetRadii, value));
		double num = FinalRate * (double)value;
		PnlEventAttribute.SetRatio(num, num < (double)LowRateThreshold);
	}

	[AsyncStateMachine(typeof(_003CPlayPointHopAnimAsync_003Ed__28))]
	private UniTask PlayPointHopAnimAsync(int animationVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPointHopAnimAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.animationVersion = animationVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPointHopAnimAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPointHopProgress(float value)
	{
		int num = HopPoints.Count - 1;
		float num2 = Math.Clamp(value, 0f, 1f) * (float)num;
		int num3 = Math.Min((int)num2, num - 1);
		double num4 = num2 - (float)num3;
		num4 *= 2.0 - num4;
		double x = HopPoints[num3].X + (HopPoints[num3 + 1].X - HopPoints[num3].X) * num4;
		double y = HopPoints[num3].Y + (HopPoints[num3 + 1].Y - HopPoints[num3].Y) * num4;
		ApplyPointAt(x, y);
	}

	private void SetJudgeResultState()
	{
		if (JudgeSuccess)
		{
			PnlEventAttribute.SetSuccess();
		}
		else
		{
			PnlEventAttribute.SetFail();
		}
	}

	private void OpenResultPopup()
	{
		SolarSchoolEventPopupParam param = new SolarSchoolEventPopupParam
		{
			PopupId = (JudgeSuccess ? ESolarSchoolPopupId.EventCheckSuccess : ESolarSchoolPopupId.EventCheckFail),
			OnCloseCallback = OnJudgeAnimFinished
		};
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolEventPopupView, param);
	}

	private void OnJudgeAnimFinished()
	{
		Handler?.OnJudgeAnimFinished();
	}

	public void ShowResult(bool success, string? resultDescKey)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		int animationVersion = ++AnimationVersion;
		PnlEventInfo.SetResultMark(success);
		PnlEventInfo.SetResultDesc(resultDescKey, !success);
		PnlEventInfo.SetConfirmActive(active: false);
		IsResultDescTyping = true;
		SetMaskActive(active: true);
		UniTaskExtensions.Forget(PlayResultAsync(animationVersion));
	}

	[AsyncStateMachine(typeof(_003CPlayResultAsync_003Ed__34))]
	private UniTask PlayResultAsync(int animationVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayResultAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayResultAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask PlayNumberAnimAsync(Action<float> progressCallback, int duration)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource? numberAnimPromise = NumberAnimPromise;
		if (numberAnimPromise != null)
		{
			numberAnimPromise.TrySetResult();
		}
		UniTaskCompletionSource promise = new UniTaskCompletionSource();
		NumberAnimPromise = promise;
		NumberTool.Init(0f, 1f, progressCallback, duration, () =>
		{
			if (NumberAnimPromise == promise)
			{
				NumberAnimPromise = null;
			}
			promise.TrySetResult();
		});
		NumberTool.StartScrolling();
		return promise.Task;
	}

	private Nullable CreateSequenceTask(string sequenceName)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (UiViewSequence == null)
		{
			return null;
		}
		return UiViewSequence.PlaySequenceAsync(sequenceName, new CustomPromise<bool>());
	}

	private static int? GetPositiveDuration(string paramKey)
	{
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		int paramInt = SolarSchoolConfig.Instance.GetParamInt(activityId, paramKey);
		if (paramInt <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("paramKey", paramKey);
			buffer[2] = ("duration", paramInt);
			instance.Error((ELogModule)355, (ELogAuthor)38, "SolarSchoolEventCheckView 动画时长参数无效", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return paramInt;
	}

	private float[] ScaleRadii(float[] target, float progress)
	{
		float[] array = new float[target.Length];
		for (int i = 0; i < target.Length; i++)
		{
			array[i] = target[i] * progress;
		}
		return array;
	}

	private void BuildHopPoints()
	{
		Random rng = new Random();
		double startAngleRad = -Math.PI / 2.0;
		ERadarSampleRegion region = ((!JudgeSuccess) ? ERadarSampleRegion.AOnly : ERadarSampleRegion.Overlap);
		List<(double, double)> list = new List<(double, double)>();
		double[] array = new double[4] { 0.1, 0.06, 0.02, 0.0 };
		foreach (double margin in array)
		{
			list = SolarSchoolRadarOverlapUtil.SamplePoints(EventTargetRadii, PlayerTargetRadii, region, 1, margin, 0.0, rng, startAngleRad);
			if (list.Count > 0)
			{
				break;
			}
		}
		if (list.Count == 0)
		{
			list.Add((0.0, 0.0));
		}
		ERadarSampleRegion region2 = (JudgeSuccess ? ERadarSampleRegion.AOnly : ERadarSampleRegion.Overlap);
		List<(double, double)> list2 = SolarSchoolRadarOverlapUtil.SamplePoints(EventTargetRadii, PlayerTargetRadii, region2, 1, 0.06, 0.22, rng, startAngleRad, list);
		List<(double, double)> list3 = new List<(double, double)>(list);
		list3.AddRange(list2);
		List<(double Theta, double Dist)> list4 = SolarSchoolRadarOverlapUtil.SamplePoints(EventTargetRadii, PlayerTargetRadii, ERadarSampleRegion.AFull, 4, 0.06, 0.22, rng, startAngleRad, list3);
		List<(double, double)> list5 = new List<(double, double)>(list4.Count);
		List<(double, double)> list6 = new List<(double, double)>(list4);
		(double, double) item = (0.0, 0.0);
		while (list6.Count > 0)
		{
			int index = 0;
			double num = -1.0;
			double num2 = Math.Cos(item.Item1) * item.Item2;
			double num3 = Math.Sin(item.Item1) * item.Item2;
			for (int j = 0; j < list6.Count; j++)
			{
				double num4 = Math.Cos(list6[j].Item1) * list6[j].Item2 - num2;
				double num5 = Math.Sin(list6[j].Item1) * list6[j].Item2 - num3;
				double num6 = num4 * num4 + num5 * num5;
				if (num6 > num)
				{
					num = num6;
					index = j;
				}
			}
			item = list6[index];
			list5.Add(item);
			list6.RemoveAt(index);
		}
		List<(double, double)> list7 = new List<(double, double)>(list5.Count + list2.Count + list.Count);
		list7.AddRange(list5);
		list7.AddRange(list2);
		list7.AddRange(list);
		HopPoints.Clear();
		foreach (var item2 in list7)
		{
			HopPoints.Add(Vector2D.Create(Math.Cos(item2.Item1) * item2.Item2, Math.Sin(item2.Item1) * item2.Item2));
		}
	}

	private void ApplyPointAt(double x, double y)
	{
		double num = Math.Sqrt(x * x + y * y);
		if (num > 9.99999993922529E-09)
		{
			double theta = Math.Atan2(y, x);
			double startAngleRad = -Math.PI / 2.0;
			double num2 = SolarSchoolRadarOverlapUtil.GetRadialBoundary(EventTargetRadii, theta, startAngleRad) - 0.06;
			if (num2 > 0.0 && num > num2)
			{
				double num3 = num2 / num;
				x *= num3;
				y *= num3;
			}
		}
		PnlEventAttribute.SetPointPosition((float)x, 0f - (float)y);
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (!(sequenceName != "Aim") && !(eventName != "Change"))
		{
			SetJudgeResultState();
		}
	}

	private void OnChoiceSelected(int optionId)
	{
		SetMaskActive(active: true);
		PnlEventInfo?.SetChoiceInteractable(interactable: false);
		Handler?.OnChoiceSelected(optionId);
	}

	private void SetMaskActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	private void OnConfirmClick()
	{
		Handler?.OnResultConfirmed();
	}

	private void OnBtnMaskClick()
	{
		if (IsResultDescTyping)
		{
			PnlEventInfo?.SkipResultDescTyping();
		}
	}

	private void OnResultDescTypingFinished()
	{
		IsResultDescTyping = false;
		PnlEventInfo.SetConfirmActive(active: true);
		SetMaskActive(active: false);
	}
}
