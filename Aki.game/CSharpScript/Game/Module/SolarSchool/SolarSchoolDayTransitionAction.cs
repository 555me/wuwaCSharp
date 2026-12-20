using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ActivityAction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDayTransitionAction : SolarSchoolActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolDayTransitionAction _003C_003E4__this;

		private SolarSchoolGamePlayModel _003Cmodel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolDayTransitionAction solarSchoolDayTransitionAction = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cmodel_003E5__2 = SolarSchoolGamePlayModel.Instance;
					UniTask val = _003Cmodel_003E5__2.OpenMapViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__4>(ref val2, ref this);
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
				if (!solarSchoolDayTransitionAction.IsDone() && _003Cmodel_003E5__2.RootViewModel?.PlayDayTransition?.Invoke(solarSchoolDayTransitionAction.TransitionType, solarSchoolDayTransitionAction.OnPlayFinish) != true)
				{
					Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 跨天动效起播失败，跳过表现直接跨天", new ReadOnlySpan<(string, object)>(("transitionType", (object)solarSchoolDayTransitionAction.TransitionType)));
					solarSchoolDayTransitionAction.MarkDone();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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

	public const string ParamKeyType = "SolarSchoolDayTransitionType";

	private ESolarSchoolTimeTransition TransitionType;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		TransitionType = (ESolarSchoolTimeTransition)ActivityActionBase.GetParamInt(parameters, "SolarSchoolDayTransitionType", (int)TransitionType);
	}

	protected override void OnStart()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (TransitionType == ESolarSchoolTimeTransition.None)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] DayTransitionAction 缺少有效 TransitionType", default(ReadOnlySpan<(string, object)>));
			MarkFailed();
		}
		else
		{
			Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 跨天动效开始", new ReadOnlySpan<(string, object)>(("transitionType", (object)TransitionType)));
			UniTaskExtensions.Forget(PlayAsync());
		}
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

	private void OnPlayFinish()
	{
		MarkDone();
	}

	protected override void OnDelete()
	{
		SolarSchoolGamePlayModel.Instance.RootViewModel?.StopDayTransition?.Invoke();
	}
}
