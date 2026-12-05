using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class SurvivorsRogueController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestLastFile_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SurvivorsActivityDefine.SurvivorsLevelInfo> _003C_003Et__builder;

		private SurvivorsActivityDefine.SurvivorsLevelInfo _003ClevelInfo_003E5__2;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsActivityDefine.SurvivorsLevelInfo result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					_003ClevelInfo_003E5__2 = new SurvivorsActivityDefine.SurvivorsLevelInfo();
					SurvivorsLastInfoRequest val = SurvivorsLastInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)23667, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestLastFile_003Ed__23>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsLastInfoResponse val3 = (SurvivorsLastInfoResponse)val2.GetResult();
				if (val3 == null)
				{
					result = _003ClevelInfo_003E5__2;
				}
				else
				{
					SurvivorLastInfo survivorLastInfo = val3.SurvivorLastInfo;
					if (survivorLastInfo == null)
					{
						result = _003ClevelInfo_003E5__2;
					}
					else
					{
						_003ClevelInfo_003E5__2.LevelId = survivorLastInfo.LevelId;
						_003ClevelInfo_003E5__2.RoleId = survivorLastInfo.RoleId;
						_003ClevelInfo_003E5__2.IsEndless = survivorLastInfo.InfiniteMode;
						_003ClevelInfo_003E5__2.IsSaveFile = survivorLastInfo.LevelId != 0;
						_003ClevelInfo_003E5__2.Batch = survivorLastInfo.WaveId;
						_003ClevelInfo_003E5__2.MaxBatch = survivorLastInfo.MaxWaveId;
						result = _003ClevelInfo_003E5__2;
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClevelInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClevelInfo_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CRequestWeaponInfoUpdate_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					SurvivorsWeaponInfoRequest val = SurvivorsWeaponInfoRequest.Create();
					val2 = Net.Instance.CallAsync((ERequestMessageId)19901, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestWeaponInfoUpdate_003Ed__22>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				SurvivorsWeaponInfoResponse val3 = (SurvivorsWeaponInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					IEnumerator<KeyValuePair<int, int>> enumerator = val3.WeaponKillDict.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, int> current = enumerator.Current;
							int key = current.Key;
							int value = current.Value;
							SurvivorsRogueModel.Instance.GainData.WeaponGainMap.TryGetValue(key, out SurvivorsWeaponGainData value2);
							value2?.SetWeaponKillCount(value);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryOpenWeaponUnlockView_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
				if (activityData == null)
				{
					result = false;
				}
				else
				{
					List<int> allNeedPopupWeaponId = activityData.GetAllNeedPopupWeaponId();
					if (allNeedPopupWeaponId != null && allNeedPopupWeaponId.Count > 0)
					{
						val = UiManager.Instance.OpenViewAsync(EUiViewName.SurvivorsWeaponUnlockView, allNeedPopupWeaponId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CTryOpenWeaponUnlockView_003Ed__30>(ref val, ref this);
							return;
						}
						goto IL_00a5;
					}
					result = false;
				}
				goto end_IL_0007;
				IL_00a5:
				val.GetResult();
				result = true;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private static SurvivorsRogueController? _Instance;

	public static SurvivorsRogueController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28285, (Action<IMessage, CallbackStatus>)OnSurvivorsInstGlobalDataNotify);
		Net.Instance.Register((ENotifyMessageId)28759, (Action<IMessage, CallbackStatus>)OnSurvivorsGainDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20390, (Action<IMessage, CallbackStatus>)OnSurvivorsOpDataUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20232, (Action<IMessage, CallbackStatus>)OnSurvivorsOpDataForceChangeNotify);
		Net.Instance.Register((ENotifyMessageId)24499, (Action<IMessage, CallbackStatus>)OnSurvivorsStepUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20648, (Action<IMessage, CallbackStatus>)OnSurvivorsVarRecordNotify);
		Net.Instance.Register((ENotifyMessageId)20928, (Action<IMessage, CallbackStatus>)OnSurvivorsComboParamUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28285);
		Net.Instance.UnRegister((ENotifyMessageId)28759);
		Net.Instance.UnRegister((ENotifyMessageId)20390);
		Net.Instance.UnRegister((ENotifyMessageId)20232);
		Net.Instance.UnRegister((ENotifyMessageId)24499);
		Net.Instance.UnRegister((ENotifyMessageId)20648);
		Net.Instance.UnRegister((ENotifyMessageId)20928);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.SurvivorsTabMainView, CanOpenSurvivorsTabMainView, "SurvivorsRogueController.CanOpenSurvivorsTabMainView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.SurvivorsTabMainView, CanOpenSurvivorsTabMainView);
	}

	private bool CanOpenSurvivorsTabMainView(EUiViewName viewName, object? param)
	{
		AKSC_Entity val = KuroSimpleCombatController.Instance.CurSubModel?.KscPlayerEntity;
		if (val == null)
		{
			return false;
		}
		UKSC_SkillComp skillComp = val.GetSkillComp();
		object obj;
		if (skillComp == null)
		{
			obj = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
			obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
		}
		if (obj == null)
		{
			return false;
		}
		return true;
	}

	private void OnSurvivorsInstGlobalDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsInstGlobalDataNotify val = (SurvivorsInstGlobalDataNotify)msg;
		SurvivorsRogueModel.Instance.CurLevelId = val.LevelId;
		SurvivorsRogueModel.Instance.InitComboEnhanceCfg((IList<ComboParamInfo>)val.ComboParamInfos);
		SurvivorsRogueModel.Instance.GainData.InitGain((IList<SurvivorsGainData>)val.SurvivorsGainDatas, val.WeaponMaxCount, (IList<int>)val.UnlockWeaponWave);
		SurvivorsRogueModel.Instance.InitCommandQueue();
		SurvivorsRogueCommandQueue? commandQueue = SurvivorsRogueModel.Instance.CommandQueue;
		commandQueue.SetForegroundIncId(val.ForceIncId);
		commandQueue.InitCommands((IList<SurvivorsOpData>)val.SurvivorsOpDatas);
	}

	private void OnSurvivorsVarRecordNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsVarRecordNotify val = (SurvivorsVarRecordNotify)msg;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> variableKeyName in val.VariableKeyNames)
		{
			dictionary[variableKeyName.Key] = variableKeyName.Value;
		}
		SurvivorsRogueModel.Instance.BattleData.SetBehaviorTreeVar(dictionary);
	}

	private void OnSurvivorsGainDataUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsGainDataUpdateNotify val = (SurvivorsGainDataUpdateNotify)msg;
		SurvivorsRogueGainData gainData = SurvivorsRogueModel.Instance.GainData;
		for (int i = 0; i < val.Adds.Count; i++)
		{
			gainData.AddGain(val.Adds[i]);
		}
		for (int j = 0; j < val.Updates.Count; j++)
		{
			gainData.UpdateGain(val.Updates[j]);
		}
		for (int k = 0; k < val.Removes.Count; k++)
		{
			gainData.RemoveGain(val.Removes[k]);
		}
	}

	private void OnSurvivorsOpDataUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsOpDataUpdateNotify val = (SurvivorsOpDataUpdateNotify)msg;
		SurvivorsRogueCommandQueue commandQueue = SurvivorsRogueModel.Instance.CommandQueue;
		if (commandQueue != null)
		{
			commandQueue.SetForegroundIncId(val.ForceIncId);
			for (int i = 0; i < val.Adds.Count; i++)
			{
				commandQueue.AddCommand(val.Adds[i]);
			}
			for (int j = 0; j < val.Updates.Count; j++)
			{
				commandQueue.UpdateCommand(val.Updates[j]);
			}
			for (int k = 0; k < val.Removes.Count; k++)
			{
				commandQueue.RemoveCommand(val.Removes[k]);
			}
			commandQueue.StartForegroundCommand();
		}
	}

	private void OnSurvivorsOpDataForceChangeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsOpDataForceChangeNotify val = (SurvivorsOpDataForceChangeNotify)msg;
		SurvivorsRogueCommandQueue commandQueue = SurvivorsRogueModel.Instance.CommandQueue;
		if (commandQueue != null)
		{
			commandQueue.SetForegroundIncId(val.ForceIncId);
			commandQueue.StartForegroundCommand();
		}
	}

	private void OnSurvivorsStepUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsStepUpdateNotify val = (SurvivorsStepUpdateNotify)msg;
		if (val.PrepareStepPbData != null)
		{
			SurvivorsRogueModel.Instance.WaveTipsState = SurvivorsRogueModel.EWaveTipsState.PopWaveTips;
		}
		else if (val.CombatStepPbData != null)
		{
			SurvivorsRogueModel.Instance.WaveTipsState = SurvivorsRogueModel.EWaveTipsState.ResidentWaveTips;
		}
		else if (val.EndStepPbData != null)
		{
			SurvivorsRogueModel.Instance.WaveTipsState = SurvivorsRogueModel.EWaveTipsState.WaveCompleteTips;
		}
	}

	private void OnSurvivorsComboParamUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SurvivorsComboParamUpdateNotify val = (SurvivorsComboParamUpdateNotify)msg;
		SurvivorsRogueModel.Instance.InitComboEnhanceCfg((IList<ComboParamInfo>)val.ComboParamInfos);
	}

	private void OnWorldDone()
	{
		if (SurvivorsRogueModel.Instance.NeedOpenActivityMainView)
		{
			AddMainViewSplashTask();
		}
		if (CheckInSurvivorsRogueInstance())
		{
			SurvivorsRogueModel.Instance.CommandQueue?.StartForegroundCommand();
		}
	}

	private void OnInstanceChange(int lastInstanceId, int newInstanceId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(newInstanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 41)
			{
				SkillButtonUiController.Instance.AddEventInterface(SurvivorsRogueModel.Instance.BattleData);
				return;
			}
		}
		SkillButtonUiController.Instance.RemoveEventInterface(SurvivorsRogueModel.Instance.BattleData);
	}

	private void AddMainViewSplashTask()
	{
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueMainView);
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
	}

	public void RequestEnterStep(ESurvivorsStepType stepType)
	{
		SurvivorsStepAdvanceRequest val = SurvivorsStepAdvanceRequest.Create();
		switch (stepType)
		{
		case ESurvivorsStepType.Prepare:
			val.PrepareStepPbData = SurvivorsPrepareStepPbData.Create();
			break;
		case ESurvivorsStepType.End:
			val.EndStepPbData = SurvivorsEndStepPbData.Create();
			break;
		}
		Net.Instance.Call((ERequestMessageId)28159, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsStepAdvanceResponse val2 = (SurvivorsStepAdvanceResponse)msg;
			if (val2 != null && (int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 23962);
			}
		}), 0);
	}

	public void RequestCommandOperation(int commandIncId, IEnumerable<int> operationIds, Action<bool>? callback = null)
	{
		SurvivorsOpDoneRequest val = SurvivorsOpDoneRequest.Create();
		val.IncId = commandIncId;
		val.ClientSelectIds.AddRange(operationIds);
		Net.Instance.Call((ERequestMessageId)27513, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsOpDoneResponse val2 = (SurvivorsOpDoneResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 18127);
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void RequestDataLock(int commandIncId, int dataIncId, bool isLock, Action<bool>? callback = null)
	{
		SurvivorsLockRequest val = SurvivorsLockRequest.Create();
		val.IncId = commandIncId;
		val.IsLock = isLock;
		val.ClientSelectId = dataIncId;
		Net.Instance.Call((ERequestMessageId)19978, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsLockResponse val2 = (SurvivorsLockResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 24428);
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void RequestEnterInst(int levelId, int survivorRoleId, int weaponId, bool isInfinite, bool isContinue)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsLevel = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(levelId);
		if (survivorsLevel.HasValue)
		{
			Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(survivorRoleId);
			if (survivorsRole.HasValue)
			{
				SurvivorsCtx val = SurvivorsCtx.Create();
				val.Continue = isContinue;
				val.LevelId = levelId;
				val.InfiniteMode = isInfinite;
				val.WeaponId = weaponId;
				val.RoleId = survivorRoleId;
				InstanceDungeonModel.Instance.InstanceEnterContentText.SurvivorsCtx = val;
				InstanceDungeonController instance = InstanceDungeonController.Instance;
				SurvivorsLevel value = survivorsLevel.Value;
				int instId = value.InstId;
				List<int> list = new List<int>();
				SurvivorsRole value2 = survivorsRole.Value;
				list.Add(value2.TrialRoleId);
				instance.PrewarTeamFightRequest(instId, list);
			}
		}
	}

	public void RequestInstSettle(bool openSettleView)
	{
		SurvivorsResultRequest val = SurvivorsResultRequest.Create();
		Net.Instance.Call((ERequestMessageId)17323, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			SurvivorsResultResponse val2 = (SurvivorsResultResponse)msg;
			if (val2 == null)
			{
				EventSystem.Instance.Emit(EEventName.SurvivorsInstSettle, p1: false);
			}
			else if ((int)val2.ErrCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 24240);
				EventSystem.Instance.Emit(EEventName.SurvivorsInstSettle, p1: false);
			}
			else
			{
				if (openSettleView && val2.ResultView != null)
				{
					UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueSettleExternalView, val2.ResultView);
					SurvivorsRogueModel.Instance.SelectLevelInfo = null;
				}
				EventSystem.Instance.Emit(EEventName.SurvivorsInstSettle, p1: true);
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRequestWeaponInfoUpdate_003Ed__22))]
	public UniTask RequestWeaponInfoUpdate()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestWeaponInfoUpdate_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestWeaponInfoUpdate_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestLastFile_003Ed__23))]
	public UniTask<SurvivorsActivityDefine.SurvivorsLevelInfo?> RequestLastFile()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestLastFile_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SurvivorsActivityDefine.SurvivorsLevelInfo>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestLastFile_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestEnterInstByLevelInfo()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsActivityDefine.SurvivorsLevelInfo selectLevelInfo = SurvivorsRogueModel.Instance.SelectLevelInfo;
		if (selectLevelInfo != null)
		{
			Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(selectLevelInfo.RoleId);
			if (survivorsRole.HasValue)
			{
				int levelId = selectLevelInfo.LevelId;
				int roleId = selectLevelInfo.RoleId;
				SurvivorsRole value = survivorsRole.Value;
				RequestEnterInst(levelId, roleId, value.InitWeapon, selectLevelInfo.IsEndless, selectLevelInfo.IsSaveFile);
			}
		}
	}

	public bool CheckInSurvivorsRogueInstance()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 41)
			{
				return true;
			}
		}
		return false;
	}

	public void OpenLeaveInstanceView()
	{
		int batch = SurvivorsRogueModel.Instance.BattleData.GetBatch();
		int maxBatch = SurvivorsRogueModel.Instance.BattleData.GetMaxBatch();
		SurvivorsExitViewParams param = new SurvivorsExitViewParams
		{
			IsExternal = false,
			Batch = batch,
			MaxBatch = maxBatch
		};
		UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueExitView, param);
	}

	public void LeaveRogueInstance()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0), (Action<bool>)((bool success) =>
		{
			if (success)
			{
				SurvivorsRogueModel.Instance.ClearGlobal();
			}
		}));
	}

	public void OpenRogueHelp()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueActivityConfig = SurvivorsRogueModel.Instance.GetRogueActivityConfig();
		int? num;
		if (!rogueActivityConfig.HasValue)
		{
			num = null;
		}
		else
		{
			SurvivorsActivityConfig valueOrDefault = rogueActivityConfig.GetValueOrDefault();
			num = valueOrDefault.HelpId;
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			HelpController.Instance.OpenHelpById(num2.Value);
		}
	}

	public void OpenEnterInstConfirm()
	{
		if (SurvivorsRogueModel.Instance.ActivityData.NotTipsEnterInst)
		{
			RequestEnterInstByLevelInfo();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SurvivorsEnterInstConfirm);
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
		};
		confirmBoxDataNew.FunctionMap[2] = RequestEnterInstByLevelInfo;
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "SurvivorsRoleConfirmationDialog_PrompText";
		confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
		{
			SurvivorsRogueModel.Instance.ActivityData.NotTipsEnterInst = isSelectOn;
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003CTryOpenWeaponUnlockView_003Ed__30))]
	public UniTask<bool> TryOpenWeaponUnlockView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CTryOpenWeaponUnlockView_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryOpenWeaponUnlockView_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static SurvivorsRogueController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SurvivorsRogueController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SurvivorsRogueController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
