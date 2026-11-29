using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class LordGymSecondBossSelectView : LordGymLordEntranceSelectView
{
	public LordGymSecondBossSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		AddHomeBtnExitDungeonCallback();
	}

	private void AddHomeBtnExitDungeonCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__2_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__2_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__2_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	protected override void OpenSelectView()
	{
		LordGymModel.Instance.EntranceEntityId = SelectedEntranceId;
		LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
		{
			LordEntranceSetId = EntranceSetId,
			LordEntranceId = SelectedEntranceId,
			IsPlaySpecialSequence = false
		};
		UiManager.Instance.OpenView(EUiViewName.LordGymSecondDifficultySelectView, param);
	}

	protected override void InitSelect()
	{
		int index = 0;
		int entranceEntityId = LordGymModel.Instance.EntranceEntityId;
		if (entranceEntityId > 0 && LordEntranceList != null)
		{
			int num = LordEntranceList.IndexOf(entranceEntityId);
			if (num >= 0)
			{
				index = num;
			}
		}
		SelectLordEntranceByIndex(index);
		ScrollEntranceIntoView(index);
		RefreshLordGymCurrency();
		LordGymModel instance = LordGymModel.Instance;
		foreach (int lordEntrance in LordEntranceList)
		{
			instance.RecordNewLordGymEntrance(lordEntrance);
		}
	}

	protected override void OnCloseBtnClick()
	{
		if (!LordGymController.Instance.IsInLordGymDungeon())
		{
			CloseMe();
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.GuideLordGymExitChallengeConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool _) =>
			{
				if (UiManager.Instance.IsViewShow(ViewInfo.Name))
				{
					CloseMe();
				}
			})));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
