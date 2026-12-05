using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class AdamSmasherExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return AdamSmasherController.Instance.IsInAdamSmasherDungeon();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CyberPunkExitChallengeViewConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon());
		};
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.EnterEntrance(6090));
		};
		confirmBoxDataNew.FunctionMap[0] = () =>
		{
			data?.CancelBack?.Invoke();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
