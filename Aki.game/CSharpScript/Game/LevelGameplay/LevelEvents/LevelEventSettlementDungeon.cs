using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSettlementDungeon : LevelEventBase
{
	public LevelEventSettlementDungeon(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		if (InstanceDungeonModel.Instance.InstanceFinishSuccess != EInstanceFinishState.Success)
		{
			Log.Instance.Info((ELogModule)103, (ELogAuthor)5, "副本结算行为触发时，副本未成功", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: true);
			return;
		}
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		int? costPower = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(instanceId);
		if ((!costPower.HasValue || costPower.GetValueOrDefault() == 0) ? true : false)
		{
			FinishExecute(value: true);
			return;
		}
		if (InstanceDungeonModel.Instance.InstanceRewardHaveTake)
		{
			ScrollingTipsController.Instance.ShowTipsById("HaveReceiveRewrad");
			FinishExecute(value: true);
			return;
		}
		if (ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			FinishExecute(value: true);
			return;
		}
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanReward(instanceId))
		{
			OpenInstanceRewardTimesNotEnoughConfirmBox();
			FinishExecute(value: true);
			return;
		}
		if (!ExchangeRewardModel.Instance.GetInstanceDungeonIfCanExchange(instanceId))
		{
			OpenInstanceRewardTimesNotEnoughConfirmBox();
			FinishExecute(value: true);
			return;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		int? instanceFirstRewardId = InstanceDungeonConfig.Instance.GetInstanceFirstRewardId(instanceId);
		bool num = instanceFirstRewardId.HasValue && instanceFirstRewardId.GetValueOrDefault() != 0;
		bool? currentInstanceIsFinish = InstanceDungeonModel.Instance.CurrentInstanceIsFinish;
		InstanceDungeon value;
		if (num && currentInstanceIsFinish != true)
		{
			value = config.Value;
			if (value.InstSubType != 49)
			{
				FinishExecute(value: true);
				return;
			}
		}
		ActivityDoubleRewardController instance = ActivityDoubleRewardController.Instance;
		value = config.Value;
		ActivityDoubleRewardData dungeonUpActivity = instance.GetDungeonUpActivity(value.CustomTypes());
		(bool, int, int, string, string) regressDoubleDropTuple = ActivityRegressModel.Instance.GetRegressDoubleDropTuple(instanceId);
		bool item = regressDoubleDropTuple.Item1;
		int item2 = regressDoubleDropTuple.Item2;
		int item3 = regressDoubleDropTuple.Item3;
		string item4 = regressDoubleDropTuple.Item4;
		string item5 = regressDoubleDropTuple.Item5;
		bool flag = dungeonUpActivity != null && dungeonUpActivity.LeftUpCount > 0;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("MultiExchangeInstType");
		bool flag2 = false;
		if (intArrayConfig != null)
		{
			for (int i = 0; i < intArrayConfig.Count; i++)
			{
				int num2 = intArrayConfig[i];
				value = config.Value;
				if (num2 == value.InstSubType)
				{
					flag2 = true;
					break;
				}
			}
		}
		if ((!item && FunctionModel.Instance.IsOpen(EFunctionType.PowerMagnificationReward)) & flag2)
		{
			PowerMagnificationRewardPopViewData powerMagnificationRewardPopViewData = new PowerMagnificationRewardPopViewData
			{
				SinglePowerCost = costPower.Value,
				RewardCallBack = (int count) =>
				{
					InstanceDungeonController.Instance.GetInstExchangeRewardRequest(count);
				}
			};
			if (flag)
			{
				powerMagnificationRewardPopViewData.Tip = dungeonUpActivity.GetFullTip();
			}
			UiManager.Instance.OpenView(EUiViewName.PowerMagnificationRewardPopView, powerMagnificationRewardPopViewData);
			FinishExecute(value: true);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ReceiveLevelPlayReward);
		confirmBoxDataNew.ShowPowerItem = true;
		confirmBoxDataNew.CanExecuteCloseFunc = (int selectedIndex) => selectedIndex != 2 || PowerModel.Instance.IsPowerEnough(costPower);
		confirmBoxDataNew.SetTextArgs(costPower.ToString());
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (!PowerModel.Instance.IsPowerEnough(costPower))
			{
				string textById = TextConfig.Instance.GetTextById("ReceiveLevelPlayPowerNotEnough");
				ScrollingTipsController.Instance.ShowTipsByText(textById);
				PowerController.Instance.OpenPowerView(EPowerMenuType.Supply, PowerModel.Instance.GetCurrentNeedPower(costPower));
			}
			else
			{
				InstanceDungeonController.Instance.GetInstExchangeRewardRequest(1);
			}
		};
		if (flag)
		{
			confirmBoxDataNew.Tip = dungeonUpActivity.GetFullTip();
		}
		if (item)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(item5, (string)null);
			string text = StringUtils.FormatStaticBuilder(ConfigMultiTextLang.GetLocalTextNew(item4, (string)null), new object[2] { item2, item3 });
			confirmBoxDataNew.Tip = localTextNew + text;
		}
		FinishExecute(value: true);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void OpenInstanceRewardTimesNotEnoughConfirmBox()
	{
		bool? isMulti = GameModeModel.Instance?.IsMulti;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((isMulti == true) ? EConfirmBoxConfigId.InstanceRewardTimesNotEnoughMulti : EConfirmBoxConfigId.InstanceRewardTimesNotEnoughSingle);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (isMulti != true)
			{
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
			}
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (isMulti != true)
			{
				InstanceDungeonEntranceController instance = InstanceDungeonEntranceController.Instance;
				bool currentRechallengeInInst = instance.GetCurrentRechallengeInInst();
				instance.RestartInstanceDungeon(currentRechallengeInInst);
			}
			else
			{
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
