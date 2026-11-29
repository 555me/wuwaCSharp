using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventClaimDungeonReward : LevelEventBase
{
	public LevelEventClaimDungeonReward(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		int? costPower = InstanceDungeonEntranceModel.Instance.GetInstancePowerCost(instanceId);
		if (!costPower.HasValue || costPower <= 0)
		{
			return;
		}
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceCanReward(instanceId))
		{
			ScrollingTipsController.Instance.ShowTipsById("InstanceDungeonRewardTimeNotEnough");
			return;
		}
		bool powerEnough = PowerModel.Instance.IsPowerEnough(costPower);
		if (!powerEnough)
		{
			string textById = TextConfig.Instance.GetTextById("ReceiveLevelPlayPowerNotEnough");
			ScrollingTipsController.Instance.ShowTipsByText(textById);
			PowerController.Instance.OpenPowerView(EPowerMenuType.Supply, costPower.Value);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ReceiveLevelPlayReward);
		confirmBoxDataNew.ShowPowerItem = true;
		confirmBoxDataNew.SetTextArgs(costPower.ToString());
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (!powerEnough)
			{
				string textById2 = TextConfig.Instance.GetTextById("ReceiveLevelPlayPowerNotEnough");
				ScrollingTipsController.Instance.ShowTipsByText(textById2);
				PowerController.Instance.OpenPowerView(EPowerMenuType.Supply, costPower.Value);
			}
			else
			{
				InstanceDungeonController.Instance.GetInstExchangeRewardRequest(1);
			}
		};
		ActivityDoubleRewardController instance = ActivityDoubleRewardController.Instance;
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		ActivityDoubleRewardData dungeonUpActivity = instance.GetDungeonUpActivity(value.CustomTypes());
		if (dungeonUpActivity != null && dungeonUpActivity.LeftUpCount > 0)
		{
			confirmBoxDataNew.Tip = dungeonUpActivity.GetFullTip();
		}
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
