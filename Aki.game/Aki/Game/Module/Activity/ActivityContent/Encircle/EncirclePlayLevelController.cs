using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle.View;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class EncirclePlayLevelController : Singleton
{
	private readonly EncirclePlayDataManager EncirclePlayDataManagerField = new EncirclePlayDataManager();

	private readonly Dictionary<EPlayStates, EPlayStates> StateTransitions = new Dictionary<EPlayStates, EPlayStates>
	{
		{
			EPlayStates.START,
			EPlayStates.MONSTERMOVE
		},
		{
			EPlayStates.MONSTERMOVE,
			EPlayStates.MAPCHECK
		},
		{
			EPlayStates.MAPCHECK,
			EPlayStates.END
		},
		{
			EPlayStates.END,
			EPlayStates.START
		}
	};

	private readonly Dictionary<EPlayStates, Action> StateHandlers;

	private EPlayStates CurrentState;

	private int CurrentDifficulty;

	private int LoseCount;

	private int Round;

	private int GroupId;

	private int ChallengeId;

	private int DifficultyRound;

	private double ChallengeStartTime = -1.0;

	private bool GmLog;

	private static EncirclePlayLevelController? _instance;

	public static EncirclePlayLevelController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EncirclePlayLevelController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public EncirclePlayLevelController()
	{
		StateHandlers = new Dictionary<EPlayStates, Action>
		{
			{
				EPlayStates.START,
				HandleStart
			},
			{
				EPlayStates.MONSTERMOVE,
				HandleMonsterMove
			},
			{
				EPlayStates.MAPCHECK,
				HandleMapCheck
			},
			{
				EPlayStates.END,
				HandleEnd
			}
		};
	}

	public int GetCurrentDifficulty()
	{
		return CurrentDifficulty;
	}

	public int GetCurrentRound()
	{
		return Round;
	}

	public bool GetGmLog()
	{
		return GmLog;
	}

	public int GetTotalRound()
	{
		return Round + DifficultyRound;
	}

	public void SetGmLog(bool value)
	{
		GmLog = value;
	}

	private bool PushNextState()
	{
		if (StateTransitions.TryGetValue(CurrentState, out var value))
		{
			CurrentState = value;
			ExecuteStateHandler();
			return true;
		}
		return false;
	}

	private bool AddObstacle(int? x, int? y)
	{
		if (!EncirclePlayDataManagerField.CheckCanAddObstacle(x, y))
		{
			return false;
		}
		EncirclePlayDataManagerField.AddObstacle(x, y);
		return true;
	}

	public bool ClickMapItem(int? x, int? y)
	{
		if (CurrentState != EPlayStates.START)
		{
			return false;
		}
		if (AddObstacle(x, y))
		{
			IncreaseRound();
			PushNextState();
			return true;
		}
		return false;
	}

	private bool TryChangeLevelDifficulty()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		Nullable encircleGroup = ActivityEncircleConfig.Instance.GetEncircleGroup(GroupId);
		EncircleChallengeGroup value = encircleGroup.Value;
		if (value.ReduceDiffCnt() == null)
		{
			return false;
		}
		bool flag = false;
		int targetDifficulty = 0;
		int num = 0;
		value = encircleGroup.Value;
		foreach (int item in value.ReduceDiffCntIter())
		{
			_ = item;
			num++;
		}
		for (int i = CurrentDifficulty; i < num; i++)
		{
			value = encircleGroup.Value;
			int num2 = value.ReduceDiffCnt(i);
			if (LoseCount >= num2)
			{
				targetDifficulty = i + 1;
				flag = true;
			}
		}
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.EncircleDifficultyChangeConfirm);
			confirmBoxDataNew.FunctionMap.Add(1, DoResetEncircle);
			confirmBoxDataNew.FunctionMap.Add(2, ConfirmCallback);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		return flag;
		void ConfirmCallback()
		{
			CurrentDifficulty = targetDifficulty;
			EncircleChallengeStartRequest val = EncircleChallengeStartRequest.Create();
			val.ChallengeId = ChallengeId;
			ActivityEncircleController.SendEnterRequest(val, DoResetEncircle);
		}
	}

	public int GetCurrentChallengeId()
	{
		return ChallengeId;
	}

	public LimitWall? GetLimitWallByPosKey(int posKey)
	{
		return EncirclePlayDataManagerField.GetLimitWall(posKey);
	}

	public void EnterPlay(int groupId, int challengeId)
	{
		EncircleChallengeStartRequest val = EncircleChallengeStartRequest.Create();
		val.ChallengeId = challengeId;
		ActivityEncircleController.SendEnterRequest(val, () =>
		{
			InitMap(groupId, challengeId);
		});
	}

	private void InitMap(int groupId, int challengeId)
	{
		GroupId = groupId;
		ChallengeId = challengeId;
		CurrentDifficulty = 0;
		ClearMap();
		Dictionary<int, IHexData> hexes = EncirclePlayDataManagerField.InitHexMap(challengeId);
		EncircleArgs param = new EncircleArgs
		{
			Hexes = hexes,
			Height = EncirclePlayDataManagerField.GetMapHeight(),
			Width = EncirclePlayDataManagerField.GetMapWidth()
		};
		UiManager.Instance.OpenView(EUiViewName.EncirclePlayView, param, (bool _, int __) =>
		{
			TryShowMonsterMoveEffect();
		});
	}

	public void ClearMap()
	{
		CurrentState = EPlayStates.START;
		Round = 0;
		LoseCount = 0;
		DifficultyRound = 0;
		ChallengeStartTime = TimeUtil.Instance.GetServerTime();
		EncirclePlayDataManagerField.Clear();
	}

	private void ExecuteStateHandler()
	{
		if (StateHandlers.TryGetValue(CurrentState, out Action value))
		{
			value();
		}
	}

	private void HandleStart()
	{
		TryShowMonsterMoveEffect();
	}

	public void TryShowMonsterMoveEffect()
	{
		EncirclePlayDataManagerField.TryShowMonsterMoveEffect();
	}

	public void ShowItemMoveEffect(IHexPos monsterPos, bool value)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.EncirclePlayView) is EncirclePlayView encirclePlayView)
		{
			encirclePlayView.ShowItemMoveEffect(EncircleUtils.Instance.HexPosToKey(monsterPos), value);
		}
	}

	public void IncreaseRound()
	{
		Round++;
		if (UiManager.Instance.GetViewByName(EUiViewName.EncirclePlayView) is EncirclePlayView encirclePlayView)
		{
			encirclePlayView.SetCurrentStepText(Round);
		}
	}

	public void IncreaseDifficultyRound()
	{
		DifficultyRound++;
		if (UiManager.Instance.GetViewByName(EUiViewName.EncirclePlayView) is EncirclePlayView encirclePlayView)
		{
			encirclePlayView.SetDifficultyStepTxt(DifficultyRound);
		}
	}

	public void ExecuteWin()
	{
		TryCompleteRequest();
	}

	private void ExecuteLose()
	{
		RewardData<IEncircleRewardInfo> rewardData = new RewardData<IEncircleRewardInfo>();
		EncircleRewardInfo rewardInfo = new EncircleRewardInfo
		{
			ViewName = EUiViewName.EncircleResultView,
			IsSuccess = false,
			Type = ERewardInfoType.Common,
			Score = Round + DifficultyRound
		};
		rewardData.SetRewardInfo(rewardInfo);
		ActivityEncircleController.Instance.SendCompleteRequest(GenRequestData(0), () =>
		{
			UiManager.Instance.OpenView(EUiViewName.EncircleResultView, rewardData);
		});
	}

	private void ShowAgainWinWindow()
	{
		RewardData<IEncircleRewardInfo> rewardData = new RewardData<IEncircleRewardInfo>();
		EncircleRewardInfo rewardInfo = new EncircleRewardInfo
		{
			ViewName = EUiViewName.EncircleResultView,
			IsSuccess = true,
			Type = ERewardInfoType.Common,
			Score = Round + DifficultyRound,
			RecordScore = ActivityEncircleController.Instance.GetEncircleData().GetChallengeRecord(ChallengeId)
		};
		rewardData.SetRewardInfo(rewardInfo);
		UiManager.Instance.OpenView(EUiViewName.EncircleResultView, rewardData);
	}

	private void TryCompleteRequest()
	{
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData != null && encircleData.CheckChallengeComplete(ChallengeId))
		{
			ShowAgainWinWindow();
		}
		ActivityEncircleController.Instance.SendCompleteRequest(GenRequestData(1), ClearMap);
	}

	public void SetAllMonsterDead()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.EncirclePlayView) is EncirclePlayView encirclePlayView)
		{
			encirclePlayView.SetAllMonsterDead(EncirclePlayDataManagerField.GetAllMonsterId());
		}
	}

	public void CloseEncircle()
	{
		ActivityEncircleController.Instance.SendCompleteRequest(GenRequestData(2), () =>
		{
			UiManager.Instance.CloseView(EUiViewName.EncirclePlayView);
		});
	}

	public void ResetEncircle()
	{
		EncircleChallengeStartRequest val = EncircleChallengeStartRequest.Create();
		val.ChallengeId = ChallengeId;
		ActivityEncircleController.SendEnterRequest(val, () =>
		{
			LoseCount++;
			if (!TryChangeLevelDifficulty())
			{
				DoResetEncircle();
			}
		});
	}

	private void DoResetEncircle()
	{
		CurrentState = EPlayStates.START;
		Round = 0;
		DifficultyRound = 0;
		ChallengeStartTime = TimeUtil.Instance.GetServerTime();
		EncirclePlayDataManagerField.Clear();
		Dictionary<int, IHexData> p = EncirclePlayDataManagerField.InitHexMap(ChallengeId);
		EventSystem.Instance.Emit(EEventName.EncircleReset, p);
		TryShowMonsterMoveEffect();
	}

	public void ChangeViewMapType(int mapItemId, IHexPos currentPos, IHexPos? oldPos)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.EncirclePlayView) is EncirclePlayView encirclePlayView)
		{
			encirclePlayView.ChangeEncircleMap(mapItemId, currentPos, oldPos);
		}
	}

	private void HandleMonsterMove()
	{
		if (!EncirclePlayDataManagerField.TryMoveMonster())
		{
			SetAllMonsterDead();
		}
	}

	private void HandleMapCheck()
	{
		PushWallLimit();
		if (CheckMonsterEscape())
		{
			ExecuteLose();
		}
		else
		{
			PushNextState();
		}
	}

	public void TryPushMoveToNextState()
	{
		if (CurrentState == EPlayStates.MONSTERMOVE)
		{
			PushNextState();
		}
	}

	public void SetMonsterDead(int monsterId)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.EncirclePlayView) is EncirclePlayView encirclePlayView)
		{
			encirclePlayView.SetMonsterDead(monsterId);
		}
	}

	private void HandleEnd()
	{
		PushNextState();
	}

	private bool CheckMonsterEscape()
	{
		return EncirclePlayDataManagerField.CheckMonsterEscape();
	}

	public EPlayStates GetNextState()
	{
		StateTransitions.TryGetValue(CurrentState, out var value);
		return value;
	}

	private void PushWallLimit()
	{
		EncirclePlayDataManagerField.PushWallLimit();
	}

	public bool CheckIsBoundary(IHexPos pos)
	{
		return EncirclePlayDataManagerField.CheckIsBoundary(pos);
	}

	private EncircleChallengeCompleteRequest GenRequestData(int result)
	{
		EncircleChallengeCompleteRequest val = EncircleChallengeCompleteRequest.Create();
		val.ChallengeId = ChallengeId;
		val.Step = Round + DifficultyRound;
		val.Result = result;
		val.ReducedDifficulty = CurrentDifficulty > 0;
		val.GameSeconds = (int)(TimeUtil.Instance.GetServerTime() - ChallengeStartTime);
		return val;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EncirclePlayLevelController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EncirclePlayLevelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
