using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDayChangeLoadingView(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponents
	{
		public const int TxtWeekSlot = 0;

		public const int ArtTxtDate = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolDayChangeLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolDayChangeLoadingView solarSchoolDayChangeLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AUIBaseActor? rootActor = solarSchoolDayChangeLoadingView.RootActor;
					if (rootActor != null)
					{
						rootActor.OnSequencePlayEvent.Bind((Action<string, string>)solarSchoolDayChangeLoadingView.OnSequencePlayEvent);
					}
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private string SequenceName = string.Empty;

	private int TargetDayIndex;

	private bool DateChanged;

	private bool CoverReady;

	private bool SequenceFinished;

	private bool Closing;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		GameAudioController.Instance.UpdateLoadingType(ELoadingPerform.Loading);
		if (!(OpenParam is SolarSchoolDayChangeLoadingParam solarSchoolDayChangeLoadingParam) || string.IsNullOrEmpty(solarSchoolDayChangeLoadingParam.SequenceName))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 跨天全屏动效打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
			CloseSelf();
			return;
		}
		SequenceName = solarSchoolDayChangeLoadingParam.SequenceName;
		TargetDayIndex = solarSchoolDayChangeLoadingParam.TargetDayIndex;
		DateTime date = SolarSchoolUtils.GetDate(solarSchoolDayChangeLoadingParam.StartDayIndex);
		RefreshDateText(date.Month, date.Day, date.DayOfWeek, ESolarSchoolTimeSlot.Night);
	}

	protected override void OnAfterShow()
	{
		if (!string.IsNullOrEmpty(SequenceName))
		{
			PlaySequence(SequenceName, OnSequenceFinished, blockClick: true);
		}
	}

	protected override void OnTick(float delta)
	{
		TryClose();
	}

	protected override void OnBeforeHide()
	{
		GameAudioController.Instance.UpdateLoadingType(null);
	}

	protected override void OnAfterHide()
	{
		NotifyCoverReadyOnce();
		NotifyDateChangeOnce();
		SolarSchoolModel.Instance.OnLoadingViewHidden();
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	private void OnSequenceFinished()
	{
		SequenceFinished = true;
		NotifyCoverReadyOnce();
		NotifyDateChangeOnce();
		TryClose();
	}

	private void TryClose()
	{
		if (!Closing && SequenceFinished && SolarSchoolModel.Instance.IsFirstScreenReady)
		{
			Closing = true;
			CloseSelf();
		}
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Cover_Ready")
		{
			NotifyCoverReadyOnce();
		}
		else if (!(eventName != "Sequence_Date_Change"))
		{
			NotifyCoverReadyOnce();
			PushDateToNextDay();
			NotifyDateChangeOnce();
		}
	}

	private void NotifyCoverReadyOnce()
	{
		if (!CoverReady)
		{
			CoverReady = true;
			(OpenParam as SolarSchoolDayChangeLoadingParam)?.CoverReadyCallback?.Invoke();
		}
	}

	private void NotifyDateChangeOnce()
	{
		if (!DateChanged)
		{
			DateChanged = true;
			(OpenParam as SolarSchoolDayChangeLoadingParam)?.DateChangeCallback?.Invoke();
		}
	}

	private void PushDateToNextDay()
	{
		var (month, day) = SolarSchoolUtils.GetMonthDay(TargetDayIndex);
		RefreshDateText(month, day, SolarSchoolUtils.GetDate(TargetDayIndex).DayOfWeek, ESolarSchoolTimeSlot.Morning);
	}

	private void RefreshDateText(int month, int day, DayOfWeek dayOfWeek, ESolarSchoolTimeSlot slot)
	{
		UUIArtText? artText = GetArtText(1);
		if (artText != null)
		{
			artText.SetText($"{month:D2}/{day:D2}");
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(SolarSchoolUtils.GetLoadingWeekdayText(dayOfWeek) ?? "", true);
		}
	}
}
