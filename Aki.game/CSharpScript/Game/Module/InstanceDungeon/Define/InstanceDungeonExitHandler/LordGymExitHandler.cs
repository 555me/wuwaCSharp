using System;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class LordGymExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return LordGymController.Instance.IsInLordGymDungeon();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(GetExitConfirmBoxId());
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[0] = data?.CancelBack;
		confirmBoxDataNew.FunctionMap[1] = Leave;
		confirmBoxDataNew.FunctionMap[2] = ReChallenge;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void Leave()
		{
			OpenDifficultySelectViewOnLeave();
			LordGymController.Instance.ClearChallengeFailViewDelay();
		}
		void ReChallenge()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon(), (Action<bool>)((bool result) =>
				{
					if (result)
					{
						LordGymController.Instance.ClearChallengeFailViewDelay();
					}
				}));
			}
			finally
			{
				data?.CancelBack?.Invoke();
			}
		}
	}

	private void OpenDifficultySelectViewOnLeave()
	{
		ELordGymVersion? curLordGymVersion = GetCurLordGymVersion();
		if (!curLordGymVersion.HasValue)
		{
			return;
		}
		LordGymDifficultyViewInfo? difficultyViewInfo = GetDifficultyViewInfo(curLordGymVersion.Value);
		if (difficultyViewInfo.HasValue)
		{
			int curLordGymEntranceId = GetCurLordGymEntranceId();
			if (curLordGymEntranceId > 0)
			{
				TowerController.Instance.ClearAllHatredInTower();
				LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
				{
					LordEntranceSetId = difficultyViewInfo.Value.EntranceSetId,
					LordEntranceId = curLordGymEntranceId,
					IsPlaySpecialSequence = true,
					DefaultLordId = LordGymModel.Instance.EntryChallengeId
				};
				UiManager.Instance.OpenView(difficultyViewInfo.Value.ViewName, param);
			}
		}
	}

	private LordGymDifficultyViewInfo? GetDifficultyViewInfo(ELordGymVersion version)
	{
		return version switch
		{
			ELordGymVersion.First => (LordGymDifficultyViewInfo?)new LordGymDifficultyViewInfo
			{
				ViewName = EUiViewName.LordGymFirstDifficultySelectView,
				EntranceSetId = 200105
			}, 
			ELordGymVersion.Second => new LordGymDifficultyViewInfo
			{
				ViewName = EUiViewName.LordGymSecondDifficultySelectView,
				EntranceSetId = 200102
			}, 
			ELordGymVersion.Third => new LordGymDifficultyViewInfo
			{
				ViewName = EUiViewName.LordGymThirdDifficultySelectView,
				EntranceSetId = 200103
			}, 
			ELordGymVersion.Third5 => new LordGymDifficultyViewInfo
			{
				ViewName = EUiViewName.LordGymThird5DifficultySelectView,
				EntranceSetId = 200104
			}, 
			ELordGymVersion.Fourth => new LordGymDifficultyViewInfo
			{
				ViewName = EUiViewName.LordGymFourthDifficultySelectView,
				EntranceSetId = 200106
			}, 
			_ => null, 
		};
	}

	private int GetCurLordGymEntranceId()
	{
		int num = LordGymModel.Instance.EntryChallengeId;
		if (num <= 0)
		{
			num = LordGymModel.Instance.CurrentChallengeLordGymId;
		}
		if (num > 0)
		{
			int entranceIdByLordId = LordGymModel.Instance.GetEntranceIdByLordId(num);
			if (entranceIdByLordId > 0)
			{
				return entranceIdByLordId;
			}
		}
		return LordGymModel.Instance.EntranceEntityId;
	}

	private EConfirmBoxConfigId GetExitConfirmBoxId()
	{
		return GetCurLordGymVersion() switch
		{
			ELordGymVersion.Third5 => EConfirmBoxConfigId.LordGymThird5ExitConfirm, 
			ELordGymVersion.Fourth => EConfirmBoxConfigId.LordGymFourthExitConfirm, 
			ELordGymVersion.Third => EConfirmBoxConfigId.LordGymExitConfirm, 
			ELordGymVersion.First => EConfirmBoxConfigId.GuideLordGymExitDungeonConfirm, 
			ELordGymVersion.Second => EConfirmBoxConfigId.GuideLordGymExitDungeonConfirm, 
			_ => EConfirmBoxConfigId.LordGymExitConfirm, 
		};
	}

	private ELordGymVersion? GetCurLordGymVersion()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int num = LordGymModel.Instance.EntryChallengeId;
		if (num <= 0)
		{
			num = LordGymModel.Instance.CurrentChallengeLordGymId;
		}
		if (num <= 0)
		{
			return null;
		}
		Nullable lordGymConfig = LordGymConfig.Instance.GetLordGymConfig(num);
		if (!lordGymConfig.HasValue)
		{
			return null;
		}
		LordGym value = lordGymConfig.Value;
		return (ELordGymVersion)value.Version;
	}
}
