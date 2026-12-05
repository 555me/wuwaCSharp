using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTeleportDungeon : LevelEventBase
{
	public LevelEventTeleportDungeon(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		Log.Instance.Info((ELogModule)103, (ELogAuthor)37, "[LevelEventTeleportDungeon]ExecuteInGm", default(ReadOnlySpan<(string, object)>));
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Invalid comparison between Unknown and I4
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		SundryModel instance = SundryModel.Instance;
		if (instance != null && instance.IsBlockTpDungeon())
		{
			ScrollingTipsController.Instance.ShowTipsByText("TeleportDungeon被GM屏蔽，跳过执行");
			FinishExecute(value: true);
			return;
		}
		LoadingModel instance2 = LoadingModel.Instance;
		if (instance2 != null && instance2.IsLoading)
		{
			FinishExecute(value: false);
			return;
		}
		TeleportDungeon @params = (TeleportDungeon)(object)((inParams is TeleportDungeon) ? inParams : null);
		if (@params == null)
		{
			FinishExecute(value: false);
			return;
		}
		int dungeonId = @params.DungeonId;
		if (InstanceDungeonController.Instance.IsForbidDungeon(dungeonId))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomFormationEnterInstanceTip");
			FinishExecute(value: false);
			return;
		}
		if (ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			FinishExecute(value: true);
			return;
		}
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			_ = value.InstType;
			if (@params.IsNeedSecondaryConfirmation == true)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TeleportDungeonConfirm);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					InstanceDungeonEntranceModel.Instance.InstanceId = @params.DungeonId;
					SetBanMapSound(@params);
				};
				confirmBoxDataNew.FunctionMap[1] = () =>
				{
					InstanceDungeonEntranceModel.Instance.IsBanMapSound = false;
					ConfirmBoxController.Instance.CloseConfirmBoxView();
					RequestFinish();
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
			ITeleportTransitionType transitionOption = @params.TransitionOption;
			if (transitionOption != null && (int)transitionOption.Type == 3)
			{
				ITeleportTransitionType transitionOption2 = @params.TransitionOption;
				List<EKeepMovementState> keepMovementStates = ((ITeleportTransitionInSeamlessType)((transitionOption2 is ITeleportTransitionInSeamlessType) ? transitionOption2 : null)).KeepMovementStates;
				if (keepMovementStates != null && keepMovementStates.Contains((EKeepMovementState)0))
				{
					SeamlessTravelContext seamlessTravelContext = new SeamlessTravelContext();
					seamlessTravelContext.ParseParamsByProto(TeleportTransitionHelper.ParseTeleportTransitionOptionToPb(@params.TransitionOption).TransitionInSeamless);
					UniTaskExtensions.ContinueWith<bool>(SeamlessTravelController.Instance.EnableSeamlessTravel(seamlessTravelContext, isPreEnable: true), (Action<bool>)((bool task) =>
					{
						TeleportDungeon(@params);
					}));
					return;
				}
			}
			TeleportDungeon(@params);
		}
		else
		{
			FinishExecute(value: false);
		}
	}

	private void TeleportDungeon(TeleportDungeon @params)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int dungeonId = @params.DungeonId;
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		PrepareTeleport(@params);
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(dungeonId).Value;
		bool flag = value.InstType == 1;
		value = config.Value;
		if (value.InstType == 1)
		{
			if (flag)
			{
				RequestFinish();
			}
			else
			{
				EnterDungeon(@params.IsRegroup, dungeonId, @params.LocationEntityId);
			}
		}
		else if (flag)
		{
			RequestFinish();
		}
		else
		{
			EnterDungeon(@params.IsRegroup, dungeonId, @params.LocationEntityId);
		}
	}

	private void SetBanMapSound(TeleportDungeon @params)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
		int isBanMapSound;
		if (@params.IsBanMapSound == true)
		{
			ITeleportTransitionType transitionOption = @params.TransitionOption;
			isBanMapSound = ((transitionOption != null && (int)transitionOption.Type == 4) ? 1 : 0);
		}
		else
		{
			isBanMapSound = 0;
		}
		instance.IsBanMapSound = (byte)isBanMapSound != 0;
	}

	private void PrepareTeleport(TeleportDungeon @params)
	{
		InstanceDungeonEntranceModel.Instance.TransitionOption = ParseTransitionOptionParamToPb(@params);
		SetBanMapSound(@params);
		InstanceDungeonEntranceModel.Instance.InstanceId = @params.DungeonId;
	}

	private void EnterDungeon(bool isRegroup, int dungeonId, int? posEntityId = null)
	{
		if (isRegroup)
		{
			EventSystem.Instance.Add(EEventName.EnterInstanceDungeon, (Action)RequestFinish);
			FormationController.Instance.OpenBattleTeamView(dungeonId, isMulti: false, isNeedEntrance: false);
		}
		else
		{
			RequestFinish();
		}
	}

	private void RequestFinish()
	{
		FinishExecute(value: true);
	}

	protected override void OnReset()
	{
		if (EventSystem.Instance.Has(EEventName.EnterInstanceDungeon, RequestFinish))
		{
			EventSystem.Instance.Remove(EEventName.EnterInstanceDungeon, (Action)RequestFinish);
		}
	}

	private TransitionOptionPb? ParseTransitionOptionParamToPb(TeleportDungeon? @params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ITeleportTransitionType transitionOption = @params.TransitionOption;
		TransitionOptionPb result = TeleportTransitionHelper.ParseTeleportTransitionOptionToPb(transitionOption);
		if (transitionOption != null && (int)transitionOption.Type == 0 && ((ITeleportTransitionWithMp4)((transitionOption is ITeleportTransitionWithMp4) ? transitionOption : null)).IsFadeInScreenAfterTeleport == true)
		{
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "FadeInScreenAfterTeleport", null, 1f);
		}
		return result;
	}
}
