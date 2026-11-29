using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class ShipTowerStageData
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestTeamRecommendList_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerStageData _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerStageData shipTowerStageData = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ShipTowerController.Instance.SlashAndTowerRecommendRequest(shipTowerStageData.Id);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestTeamRecommendList_003Ed__78>(ref val2, ref this);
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
	private struct _003CSureCoverChallenge_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerStageData _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerStageData shipTowerStageData = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ShipTowerController.Instance.SlashAndTowerSaveRecordRequest(shipTowerStageData.Id);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSureCoverChallenge_003Ed__72>(ref val2, ref this);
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
	private struct _003CSureResetStage_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerStageData _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerStageData shipTowerStageData = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ShipTowerController.Instance.SlashAndTowerResetRequest(shipTowerStageData.Id);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSureResetStage_003Ed__70>(ref val2, ref this);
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

	public int Id;

	public int OrderIndex;

	public EShipTowerStageType StageType;

	public int Season;

	public bool IsEndLess;

	public bool IsQuickPass;

	public List<int> InstIds;

	public List<int> PreLevel;

	public string TitleKey;

	public string DescKey;

	public List<int> TargetScoreList;

	public List<string> ScoreStageList;

	public int CurrentScore;

	public int PassScore;

	public int PassReward;

	private readonly List<TItem> PassRewardItems;

	public readonly List<ShipTowerTeamData> TeamDataList;

	public bool ProtoIsUnLocked;

	public int NewChallengeScore;

	public bool IsHaveProtoData;

	public bool LastIsPass;

	public int LastScore;

	public bool IsNeedSureScore;

	public int BelongToSeason;

	public bool ProtoIsPassed;

	public List<ShipTowerTeamRecommendItemData> TeamRecommendList;

	public int CurSelectTeamIndex;

	public ShipTowerStageData()
	{
		OrderIndex = 1;
		StageType = EShipTowerStageType.OneTimeStage;
		InstIds = new List<int>();
		PreLevel = new List<int>();
		TitleKey = "";
		DescKey = "";
		TargetScoreList = new List<int>();
		ScoreStageList = new List<string>();
		PassRewardItems = new List<TItem>();
		TeamDataList = new List<ShipTowerTeamData>();
		TeamRecommendList = new List<ShipTowerTeamRecommendItemData>();
	}

	public void Init(SlashAndTowerCfg cfg)
	{
		Id = cfg.Id;
		Season = cfg.Season;
		IsEndLess = cfg.EndLess;
		InstIds = new List<int>(cfg.InstIds());
		PreLevel = new List<int>(cfg.PreLevel());
		PassScore = cfg.PassScore;
		PassReward = cfg.LevelPassReward;
		TitleKey = cfg.Title;
		DescKey = cfg.Desc;
		TargetScoreList = new List<int>(cfg.TargetScore());
		ScoreStageList = new List<string>(cfg.ScoreStage());
		BelongToSeason = cfg.Season;
		AfterInit();
	}

	private void AfterInit()
	{
		if (IsEndLess)
		{
			StageType = EShipTowerStageType.EndlessStage;
		}
		else if (Season == 0)
		{
			StageType = EShipTowerStageType.OneTimeStage;
		}
		else
		{
			StageType = EShipTowerStageType.RefreshStage;
		}
		for (int i = 0; i < InstIds.Count; i++)
		{
			int instId = InstIds[i];
			ShipTowerTeamData shipTowerTeamData = new ShipTowerTeamData();
			shipTowerTeamData.Init(instId, i, Id);
			TeamDataList.Add(shipTowerTeamData);
		}
	}

	public bool IsUnLocked()
	{
		if (IsHaveProtoData)
		{
			return ProtoIsUnLocked;
		}
		if (PreLevel.Count == 0)
		{
			return true;
		}
		foreach (int item in PreLevel)
		{
			if (!ShipTowerModel.Instance.GetStageDataById(item).IsPassed())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsPassed()
	{
		if (IsHaveProtoData)
		{
			return ProtoIsPassed;
		}
		return CurrentIsPassed();
	}

	public bool CurrentIsPassed()
	{
		return CurrentScore >= PassScore;
	}

	public bool CanReset()
	{
		return IsTeamSetRoleFinish();
	}

	public bool IsNewRecord(int? currentScore = null)
	{
		return (currentScore ?? CurrentScore) > LastScore;
	}

	public bool IsNotChallenge()
	{
		if (IsTeamSetBuffFinish())
		{
			return !IsTeamSetRoleFinish();
		}
		return true;
	}

	public void SetOrderIndex(int index)
	{
		OrderIndex = index;
	}

	public bool IsCurrent()
	{
		if (IsUnLocked())
		{
			return !IsPassed();
		}
		return false;
	}

	public void OpenViewStageDesc()
	{
		if (!IsUnLocked())
		{
			string text = "GhostShipLevelNotUnlock_Text";
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(text, text);
			ScrollingTipsController.Instance.ShowTipsByText(multiTextByKey);
		}
		else
		{
			ShipTowerModel.Instance.OpenViewDesc(new ShipTowerDescViewParams
			{
				StageId = Id
			});
		}
	}

	public void OpenViewPassBuffShow()
	{
		ShipTowerModel.Instance.OpenViewPassBuffShow(new ShipTowerPassBuffShowViewParams
		{
			StageData = this
		});
	}

	public void OpenViewTeamRecommend()
	{
		ShipTowerModel.Instance.OpenViewTeamRecommend(new ShipTowerTeamRecommendViewParams
		{
			StageData = this
		});
	}

	public void OpenViewMonsterDesc(int? instId = null)
	{
		ShipTowerModel.Instance.OpenViewMonsterDesc(new ShipTowerMonsterDescViewParams
		{
			StageData = this,
			InstId = instId
		});
	}

	public List<ShipTowerScoreInfoData> GetTargetScoreInfoList()
	{
		List<ShipTowerScoreInfoData> list = new List<ShipTowerScoreInfoData>();
		ShipTowerScoreInfoData passTargetScoreInfo = GetPassTargetScoreInfo();
		if (passTargetScoreInfo != null)
		{
			list.Add(passTargetScoreInfo);
		}
		ShipTowerScoreInfoData challengeTargetScoreInfo = GetChallengeTargetScoreInfo();
		list.Add(challengeTargetScoreInfo);
		return list;
	}

	private ShipTowerScoreInfoData? GetPassTargetScoreInfo()
	{
		if (IsEndLess)
		{
			return null;
		}
		string text = "GhostShipLevelPass_Text";
		string text2 = "GhostShipLevelPoints_Text";
		return new ShipTowerScoreInfoData
		{
			Title = TextConfig.Instance.GetMultiTextByKey(text, text),
			TargetList = new List<ShipTowerScoreTargetData>
			{
				new ShipTowerScoreTargetData
				{
					Title = TextConfig.Instance.GetMultiTextByKey(text2, text2),
					ScoreTarget = PassScore,
					IsFinish = CurrentIsPassed()
				}
			}
		};
	}

	private ShipTowerScoreInfoData GetChallengeTargetScoreInfo()
	{
		string text = "GhostShipLevelPoints_Text";
		string text2 = "GhostShipLevelChallenge_Text";
		List<ShipTowerScoreTargetData> list = new List<ShipTowerScoreTargetData>();
		ShipTowerScoreInfoData result = new ShipTowerScoreInfoData
		{
			Title = TextConfig.Instance.GetMultiTextByKey(text2, text2),
			TargetList = list
		};
		for (int i = 0; i < TargetScoreList.Count; i++)
		{
			int num = TargetScoreList[i];
			string stageGradeResId = ShipTowerModel.Instance.GetStageGradeResId(ScoreStageList[i]);
			list.Add(new ShipTowerScoreTargetData
			{
				Title = TextConfig.Instance.GetMultiTextByKey(text, text),
				ScoreTarget = num,
				IsFinish = (CurrentScore >= num),
				ScoreGradeRes = stageGradeResId
			});
		}
		return result;
	}

	public string? GetStageGradeResIdByScore(int score)
	{
		return ShipTowerModel.Instance.GetStageGradeResIdByScore(score, TargetScoreList.ToArray(), ScoreStageList.ToArray());
	}

	public string? GetShareStageGradeResIdByScore(int score)
	{
		return ShipTowerModel.Instance.GetShareStageGradeResIdByScore(score, TargetScoreList.ToArray(), ScoreStageList.ToArray());
	}

	public List<TItem> GetPassUnlockBuffList()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (PassReward > 0 && PassRewardItems.Count == 0)
		{
			Nullable dropPackage = RewardConfig.Instance.GetDropPackage(PassReward);
			if (dropPackage.HasValue)
			{
				DropPackage value = dropPackage.Value;
				foreach (DicIntInt item in value.DropPreviewIter())
				{
					DicIntInt current = item;
					int key = current.Key;
					PassRewardItems.Add(new TItem(new InventoryDefine.GetItemData(key, 0), 0));
				}
			}
		}
		return PassRewardItems;
	}

	public void UpdateCurSelectTeamIndex(int index)
	{
		if (CurSelectTeamIndex != index)
		{
			CurSelectTeamIndex = index;
		}
	}

	public void UpdateOtherTeamRoleToModel(int index)
	{
		ShipTowerModel.Instance.ClearOtherTeamRoleData();
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (teamData.Index != index)
			{
				teamData.UpdateOtherTeamRoleToShipTowerModel();
				teamData.UpdateRoleIndexInAllTeam();
			}
		}
	}

	public void UpdateAllTeamRoleToModel()
	{
		ShipTowerModel.Instance.ClearAllTeamRoleData();
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			teamData.UpdateAllTeamRoleToShipTowerModel();
		}
	}

	public bool UpdateOtherTeamRoleRepeat(int index, int? roleId = null)
	{
		ShipTowerTeamData indexTeamData = TeamDataList[index];
		bool flag = false;
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (teamData.Index != index)
			{
				flag = teamData.UpdateOtherTeamRoleRepeat(indexTeamData) | flag;
				teamData.RemoveRoleIdEdit(roleId);
			}
		}
		UpdateOtherTeamRoleToModel(index);
		return flag;
	}

	public void ExchangeTeamData()
	{
		bool flag = true;
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (!teamData.TeamIsEmpty())
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		ShipTowerTeamData curSelectTeamData = GetCurSelectTeamData();
		ShipTowerTeamData shipTowerTeamData = null;
		foreach (ShipTowerTeamData teamData2 in TeamDataList)
		{
			if (teamData2 != curSelectTeamData)
			{
				shipTowerTeamData = teamData2;
				break;
			}
		}
		if (curSelectTeamData != null && shipTowerTeamData != null)
		{
			curSelectTeamData.ExChangeTeamData(shipTowerTeamData);
			UpdateOtherTeamRoleToModel(curSelectTeamData.Index);
			UpdateAllTeamRoleToModel();
		}
	}

	public bool StartChallenge()
	{
		if (!IsTeamSetRoleFinishEdit())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GhostShipConditionTeamError_Text");
			return false;
		}
		if (!IsTeamSetBuffFinishEdit())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("GhostShipConditionBuffError_Text2");
			return false;
		}
		ShipTowerModel.Instance.StartChallenge(this);
		return true;
	}

	public bool IsTeamSetRoleFinish()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (!teamData.IsSetRoleFinish())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTeamSetRoleFinishEdit()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (!teamData.IsSetRoleFinishEdit())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTeamSetBuffFinish()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (!teamData.IsSetBuffFinish())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTeamSetBuffFinishEdit()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (!teamData.IsSetBuffFinishEdit())
			{
				return false;
			}
		}
		return true;
	}

	public List<int> GetAllTeamBuffIdList()
	{
		List<int> list = new List<int>();
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			list.Add(teamData.BuffDataEdit?.Id ?? 0);
		}
		return list;
	}

	public int GetChallengeInstId()
	{
		return InstIds[0];
	}

	private void UpdateCurrentScore()
	{
		int num = 0;
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			num += teamData.CurrentScore;
		}
		CurrentScore = num;
	}

	private void UpdateCurrentScoreAndSaveLast()
	{
		UpdateCurrentScore();
		SaveLastData();
	}

	public void ProtoUpdateDataBase(SlashLevelPlayInfo data)
	{
		IsHaveProtoData = true;
		ProtoIsUnLocked = data.UnLock;
		ProtoIsPassed = data.LevelPass;
		ShipTowerTeamData shipTowerTeamData = TeamDataList[0];
		ShipTowerTeamData shipTowerTeamData2 = TeamDataList[1];
		IsQuickPass = data.IsEasyPass;
		int num = 0;
		while (true)
		{
			int num2 = num;
			BattleFormation firstBattle = data.FirstBattle;
			if (!(num2 < ((firstBattle != null) ? new int?(firstBattle.SelectRoles.Count) : ((int?)null))))
			{
				break;
			}
			int roleId = data.FirstBattle.SelectRoles[num];
			shipTowerTeamData.ProtoSetRole(roleId, num);
			BattleFormation firstBattle2 = data.FirstBattle;
			int skillBranchId = ((((firstBattle2 != null) ? firstBattle2.SkillBranchIds : null) != null && num < data.FirstBattle.SkillBranchIds.Count) ? data.FirstBattle.SkillBranchIds[num] : 0);
			shipTowerTeamData.ProtoSetSkillBranch(skillBranchId, num);
			num++;
		}
		BattleFormation firstBattle3 = data.FirstBattle;
		shipTowerTeamData.ProtoSetBuff((firstBattle3 != null) ? new int?(firstBattle3.BuffSelect) : ((int?)null));
		shipTowerTeamData.UpdateCurrentScore(data.SlashFirstScore);
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			BattleFormation secondBattle = data.SecondBattle;
			if (!(num4 < ((secondBattle != null) ? new int?(secondBattle.SelectRoles.Count) : ((int?)null))))
			{
				break;
			}
			int roleId2 = data.SecondBattle.SelectRoles[num3];
			shipTowerTeamData2.ProtoSetRole(roleId2, num3);
			BattleFormation secondBattle2 = data.SecondBattle;
			int skillBranchId2 = ((((secondBattle2 != null) ? secondBattle2.SkillBranchIds : null) != null && num3 < data.SecondBattle.SkillBranchIds.Count) ? data.SecondBattle.SkillBranchIds[num3] : 0);
			shipTowerTeamData2.ProtoSetSkillBranch(skillBranchId2, num3);
			num3++;
		}
		BattleFormation secondBattle3 = data.SecondBattle;
		shipTowerTeamData2.ProtoSetBuff((secondBattle3 != null) ? new int?(secondBattle3.BuffSelect) : ((int?)null));
		shipTowerTeamData2.UpdateCurrentScore(data.SlashSecondScore);
	}

	public void ProtoNotifyInitData(SlashLevelPlayInfo data)
	{
		ProtoUpdateDataBase(data);
		UpdateCurrentScore();
		SaveLastData();
		EventSystem.Instance.Emit(EEventName.ShipTowerStageUpdate, Id);
	}

	public void ProtoNotifyUpdateData(SlashLevelPlayInfo data)
	{
		ProtoUpdateDataBase(data);
		UpdateCurrentScore();
		EventSystem.Instance.Emit(EEventName.ShipTowerStageUpdate, Id);
	}

	public void SaveLastData()
	{
		LastIsPass = IsPassed();
		LastScore = CurrentScore;
		IsNeedSureScore = LastScore > 0;
	}

	public bool CheckPass(int newScore = 0)
	{
		return newScore >= PassScore;
	}

	public void SureResultFromInstance()
	{
		ShipTowerModel.Instance.OpenViewMain(new ShipTowerViewParams
		{
			StageId = Id,
			IsOpenStageDesc = true,
			IsOpenCover = true,
			IsFromInstanceDungeon = true
		});
	}

	public void GotoDescFromInstance()
	{
		ShipTowerModel.Instance.OpenViewMain(new ShipTowerViewParams
		{
			StageId = Id,
			IsOpenStageDesc = true,
			IsFromInstanceDungeon = true
		});
	}

	public void GotoNextDescFromInstance(ShipTowerStageData nextStageData)
	{
		ShipTowerModel.Instance.OpenViewMain(new ShipTowerViewParams
		{
			StageId = nextStageData.Id,
			IsOpenStageDesc = true,
			IsFromInstanceDungeon = true,
			ApplyTeamEditStageId = Id
		});
	}

	[AsyncStateMachine(typeof(_003CSureResetStage_003Ed__70))]
	public UniTask SureResetStage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSureResetStage_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSureResetStage_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetStage()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			teamData.ResetStage();
		}
		ResetQuickPass();
		UpdateCurrentScoreAndSaveLast();
	}

	[AsyncStateMachine(typeof(_003CSureCoverChallenge_003Ed__72))]
	public UniTask SureCoverChallenge()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSureCoverChallenge_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSureCoverChallenge_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CoverChallenge()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			teamData.CoverChallenge();
		}
		ResetQuickPass();
		UpdateCurrentScoreAndSaveLast();
	}

	public void UpdateNewChallengeScore()
	{
		NewChallengeScore = 0;
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			NewChallengeScore += teamData.NewChallengeScore;
		}
	}

	public void UpdateToEdit()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			teamData.UpdateToEdit();
		}
	}

	public void CopyTeamRoleToEdit(int targetId)
	{
		ShipTowerStageData stageDataById = ShipTowerModel.Instance.GetStageDataById(targetId);
		for (int i = 0; i < TeamDataList.Count; i++)
		{
			TeamDataList[i].CopyTeamRoleToEdit(stageDataById.TeamDataList[i]);
		}
	}

	public void ProtoTeamEditFromResult(SlashAndTowerResultNotify result)
	{
		ShipTowerTeamData shipTowerTeamData = TeamDataList[0];
		ShipTowerTeamData shipTowerTeamData2 = TeamDataList[1];
		shipTowerTeamData.ProtoTeamEditFromResult(result.FirstFormation);
		shipTowerTeamData2.ProtoTeamEditFromResult(result.SecondFormation);
		int score = result.FirstKillMonsterScore + result.FirstRoundScore;
		int score2 = result.SecondKillMonsterScore + result.SecondRoundScore;
		shipTowerTeamData.ProtoSetNewChallengeScore(score);
		shipTowerTeamData2.ProtoSetNewChallengeScore(score2);
		UpdateNewChallengeScore();
	}

	[AsyncStateMachine(typeof(_003CRequestTeamRecommendList_003Ed__78))]
	public UniTask RequestTeamRecommendList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTeamRecommendList_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTeamRecommendList_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ProtoUpdateTeamRecommendList(SlashAndTowerRecommendResponse response)
	{
		TeamRecommendList.Clear();
		for (int i = 0; i < response.RecommendInfos.Count; i++)
		{
			SlashLevelRecommend val = response.RecommendInfos[i];
			List<ShipTowerMediumItemData> list = new List<ShipTowerMediumItemData>();
			List<ShipTowerMediumItemData> list2 = new List<ShipTowerMediumItemData>();
			BattleFormation formationFirst = val.FormationFirst;
			if (((formationFirst != null) ? formationFirst.SelectRoles : null) != null)
			{
				for (int j = 0; j < val.FormationFirst.SelectRoles.Count; j++)
				{
					int id = val.FormationFirst.SelectRoles[j];
					int skillBranchId = ((val.FormationFirst.SkillBranchIds != null && j < val.FormationFirst.SkillBranchIds.Count) ? val.FormationFirst.SkillBranchIds[j] : 0);
					list.Add(new ShipTowerMediumItemData
					{
						Id = id,
						Count = 0,
						SkillBranchId = skillBranchId
					});
				}
			}
			BattleFormation formationSecond = val.FormationSecond;
			if (((formationSecond != null) ? formationSecond.SelectRoles : null) != null)
			{
				for (int k = 0; k < val.FormationSecond.SelectRoles.Count; k++)
				{
					int id2 = val.FormationSecond.SelectRoles[k];
					int skillBranchId2 = ((val.FormationSecond.SkillBranchIds != null && k < val.FormationSecond.SkillBranchIds.Count) ? val.FormationSecond.SkillBranchIds[k] : 0);
					list2.Add(new ShipTowerMediumItemData
					{
						Id = id2,
						Count = 0,
						SkillBranchId = skillBranchId2
					});
				}
			}
			int num = 100;
			ShipTowerTeamRecommendItemData shipTowerTeamRecommendItemData = new ShipTowerTeamRecommendItemData
			{
				UseRate = val.Usage / num,
				Name = $"{i + 1}",
				RoleIdList1 = list,
				RoleIdList2 = list2
			};
			BattleFormation formationFirst2 = val.FormationFirst;
			shipTowerTeamRecommendItemData.Buff1 = ((formationFirst2 != null) ? formationFirst2.BuffSelect : 0);
			BattleFormation formationSecond2 = val.FormationSecond;
			shipTowerTeamRecommendItemData.Buff2 = ((formationSecond2 != null) ? formationSecond2.BuffSelect : 0);
			shipTowerTeamRecommendItemData.StageData = this;
			ShipTowerTeamRecommendItemData item = shipTowerTeamRecommendItemData;
			TeamRecommendList.Add(item);
		}
	}

	public bool UseTeamRecommend(ShipTowerTeamRecommendItemData data)
	{
		ShipTowerTeamData shipTowerTeamData = TeamDataList[0];
		ShipTowerTeamData shipTowerTeamData2 = TeamDataList[1];
		List<int> list = new List<int>();
		foreach (ShipTowerMediumItemData item in data.RoleIdList1)
		{
			list.Add(item.Id);
		}
		List<int> list2 = new List<int>();
		foreach (ShipTowerMediumItemData item2 in data.RoleIdList2)
		{
			list2.Add(item2.Id);
		}
		shipTowerTeamData.CopyIdsToEdit(list);
		shipTowerTeamData2.CopyIdsToEdit(list2);
		shipTowerTeamData.CopyBuffIdToEdit(data.Buff1, Id);
		shipTowerTeamData2.CopyBuffIdToEdit(data.Buff2, Id);
		foreach (ShipTowerMediumItemData item3 in data.RoleIdList1)
		{
			RoleModel.Instance.SetRoleSkillBranchGamePlayCache(item3.Id, item3.SkillBranchId, ESkillBranchCacheType.ShipTower);
		}
		foreach (ShipTowerMediumItemData item4 in data.RoleIdList2)
		{
			RoleModel.Instance.SetRoleSkillBranchGamePlayCache(item4.Id, item4.SkillBranchId, ESkillBranchCacheType.ShipTower);
		}
		EventSystem.Instance.Emit(EEventName.ShipTowerTeamRecommendApplyFinish, Id);
		return true;
	}

	public bool IsCanApplyTeamRecommend(ShipTowerTeamRecommendItemData data)
	{
		ShipTowerBuffData? buffDataByBuffId = ShipTowerModel.Instance.GetBuffDataByBuffId(data.Buff1);
		if (buffDataByBuffId != null && buffDataByBuffId.IsCanUse(Id))
		{
			return true;
		}
		ShipTowerBuffData? buffDataByBuffId2 = ShipTowerModel.Instance.GetBuffDataByBuffId(data.Buff2);
		if (buffDataByBuffId2 != null && buffDataByBuffId2.IsCanUse(Id))
		{
			return true;
		}
		foreach (ShipTowerMediumItemData item in data.RoleIdList1)
		{
			if (ShipTowerModel.Instance.IsCanUseRole(item.Id))
			{
				return true;
			}
		}
		foreach (ShipTowerMediumItemData item2 in data.RoleIdList2)
		{
			if (ShipTowerModel.Instance.IsCanUseRole(item2.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateMainRoleToEdit()
	{
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			teamData.UpdateMainRoleToEdit();
		}
	}

	public bool IsOldSeasonData()
	{
		if (IsTeamSetRoleFinish() && !IsTeamSetBuffFinish())
		{
			return true;
		}
		foreach (ShipTowerTeamData teamData in TeamDataList)
		{
			if (teamData.BuffData != null)
			{
				ShipTowerModel instance = ShipTowerModel.Instance;
				if (instance != null && instance.IsOldSeason(teamData.BuffData.Season))
				{
					return true;
				}
			}
		}
		return false;
	}

	public ShipTowerTeamData? GetCurrentTeamData()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		int num = -1;
		for (int i = 0; i < TeamDataList.Count; i++)
		{
			if (TeamDataList[i].InstId == instanceId)
			{
				num = i;
				break;
			}
		}
		return TeamDataList[(num >= 0) ? num : 0];
	}

	public ShipTowerTeamData? GetCurSelectTeamData()
	{
		if (CurSelectTeamIndex < TeamDataList.Count)
		{
			return TeamDataList[CurSelectTeamIndex];
		}
		return null;
	}

	private void ResetQuickPass()
	{
		IsQuickPass = false;
	}
}
