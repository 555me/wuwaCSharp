using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBehaviorAction : SolarSchoolActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenExecuteViewAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolBehaviorAction _003C_003E4__this;

		public int level;

		public bool success;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolBehaviorAction solarSchoolBehaviorAction = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = SolarSchoolGamePlayModel.Instance.OpenBehaviorExecuteViewAsync(new SolarSchoolBehaviorExecuteParam
					{
						BehaviorId = solarSchoolBehaviorAction.BehaviorId,
						Level = level,
						Success = success,
						OnSettle = solarSchoolBehaviorAction.SettleResult,
						OnFinish = solarSchoolBehaviorAction.OnViewFinished
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenExecuteViewAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult() && !solarSchoolBehaviorAction.Settled)
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 执行行为界面打开失败", new ReadOnlySpan<(string, object)>(("behaviorId", (object)solarSchoolBehaviorAction.BehaviorId)));
					solarSchoolBehaviorAction.SettleResult();
					solarSchoolBehaviorAction.Settled = true;
					solarSchoolBehaviorAction.ViewOpened = false;
					solarSchoolBehaviorAction.MarkFailed();
				}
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

	private int BehaviorId;

	private bool Settled;

	private bool ViewOpened;

	private bool IsSuccess;

	private bool ResultSettled;

	public override bool ConsumesActionPoint => true;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		BehaviorId = ActivityActionBase.GetParamInt(parameters, "SolarSchoolBehaviorId", BehaviorId);
	}

	protected override void OnStart()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Settled = false;
		ViewOpened = false;
		ResultSettled = false;
		if (BehaviorId <= 0)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] BehaviorAction 缺少有效 BehaviorId", default(ReadOnlySpan<(string, object)>));
			MarkFailed();
			return;
		}
		Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] BehaviorAction 开始", new ReadOnlySpan<(string, object)>(("behaviorId", (object)BehaviorId)));
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable currentLevelRow = instance.PlayerData.GetCurrentLevelRow(BehaviorId);
		int locationId;
		SolarSchoolBehavior valueOrDefault;
		if (!currentLevelRow.HasValue)
		{
			locationId = 0;
		}
		else
		{
			valueOrDefault = currentLevelRow.GetValueOrDefault();
			locationId = valueOrDefault.Location;
		}
		EnterBehaviorLocation(locationId);
		instance.RecordExecutedBehavior(BehaviorId);
		bool success = (IsSuccess = instance.RollBehaviorResult(BehaviorId));
		if (IsRoleBehavior(currentLevelRow))
		{
			SettleResult();
			Settle();
			return;
		}
		ViewOpened = true;
		int level;
		if (!currentLevelRow.HasValue)
		{
			level = 0;
		}
		else
		{
			valueOrDefault = currentLevelRow.GetValueOrDefault();
			level = valueOrDefault.Level;
		}
		UniTaskExtensions.Forget(OpenExecuteViewAsync(level, success));
	}

	private bool IsRoleBehavior(Nullable row)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (row.HasValue)
		{
			SolarSchoolBehavior value = row.Value;
			if (value.BehaviorType == 3)
			{
				value = row.Value;
				return value.RoleId != 0;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003COpenExecuteViewAsync_003Ed__10))]
	private UniTask OpenExecuteViewAsync(int level, bool success)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenExecuteViewAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.level = level;
		obj.success = success;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenExecuteViewAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SettleResult()
	{
		if (!ResultSettled)
		{
			ResultSettled = true;
			SolarSchoolGamePlayModel.Instance.SettleBehaviorResult(BehaviorId, IsSuccess);
		}
	}

	private void EnterBehaviorLocation(int locationId)
	{
		if (locationId != 0)
		{
			SolarSchoolGamePlayModel.Instance.MapData.SetCurrentLocation(locationId);
		}
	}

	private void OnViewFinished()
	{
		ViewOpened = false;
		Settle();
	}

	private void Settle()
	{
		if (!Settled)
		{
			Settled = true;
			MarkDone();
		}
	}

	protected override void OnDelete()
	{
		if (ViewOpened)
		{
			ViewOpened = false;
			SettleResult();
			Settled = true;
			SolarSchoolGamePlayModel.Instance.CloseBehaviorExecuteView();
		}
	}
}
