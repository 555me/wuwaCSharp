using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFullScreenDayTransitionAction : SolarSchoolActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolFullScreenDayTransitionAction _003C_003E4__this;

		private string _003CsequenceName_003E5__2;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolFullScreenDayTransitionAction solarSchoolFullScreenDayTransitionAction = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
					_003CsequenceName_003E5__2 = SolarSchoolUtils.GetDayTransitionSequenceName(instance.TimeData.CurrentMapTimePhase);
					Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 跨天全屏动效开始", new ReadOnlySpan<(string, object)>(("sequenceName", (object)_003CsequenceName_003E5__2)));
					SolarSchoolModel.Instance.BeginDayChangeLoading();
					val = UiManager.Instance.OpenViewAsync(EUiViewName.SolarSchoolDayChangeLoadingView, new SolarSchoolDayChangeLoadingParam
					{
						SequenceName = _003CsequenceName_003E5__2,
						StartDayIndex = solarSchoolFullScreenDayTransitionAction.StartDayIndex,
						TargetDayIndex = solarSchoolFullScreenDayTransitionAction.TargetDayIndex,
						DateChangeCallback = solarSchoolFullScreenDayTransitionAction.MarkDone,
						CoverReadyCallback = instance.CloseFinishedPresentView
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPlayAsync_003Ed__4>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult().HasValue)
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 跨天全屏动效起播失败，跳过表现直接跨天", new ReadOnlySpan<(string, object)>(("sequenceName", (object)_003CsequenceName_003E5__2)));
					SolarSchoolModel.Instance.OnLoadingViewHidden();
					solarSchoolFullScreenDayTransitionAction.MarkDone();
				}
				else
				{
					solarSchoolFullScreenDayTransitionAction.IsDone();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsequenceName_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsequenceName_003E5__2 = null;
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

	private int StartDayIndex;

	private int TargetDayIndex;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		StartDayIndex = ActivityActionBase.GetParamInt(parameters, "DayTransitionStartDayIndex");
		TargetDayIndex = ActivityActionBase.GetParamInt(parameters, "DayTransitionTargetDayIndex");
	}

	protected override void OnStart()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayAsync());
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__4))]
	private UniTask PlayAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnDelete()
	{
		SolarSchoolModel.Instance.OnLoadingViewHidden();
		UiManager.Instance.CloseView(EUiViewName.SolarSchoolDayChangeLoadingView);
	}
}
