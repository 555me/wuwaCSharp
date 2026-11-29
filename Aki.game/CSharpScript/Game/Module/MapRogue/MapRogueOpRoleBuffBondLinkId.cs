using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpRoleBuffBondLinkId : MapRogueOp
{
	public Action? UpdateViewFunc;

	public int MaxSelectCount;

	public int CurrentSelectCount;

	private bool Lock;

	private EUiViewName? LastViewName;

	public override int StepSize { get; set; } = 2;

	public MapRogueOpRoleBuffBondLinkId()
	{
		Priority = ERogueOpPriority.RoleBuff;
	}

	public override string ToString()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 5);
		defaultInterpolatedStringHandler.AppendLiteral("[RoleBuff] IncId:");
		defaultInterpolatedStringHandler.AppendFormatted(IncId);
		defaultInterpolatedStringHandler.AppendLiteral(" Type:");
		RollBuffBondLinkIdOp rollBuffBondLinkIdOp = Data.RollBuffBondLinkIdOp;
		Nullable value;
		if (rollBuffBondLinkIdOp == null)
		{
			value = null;
		}
		else
		{
			RogueResOption rogueResOption = rollBuffBondLinkIdOp.RogueResOption;
			value = ((rogueResOption != null) ? new Nullable(rogueResOption.RogueResDataType) : ((Nullable)null));
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(" Cur:");
		defaultInterpolatedStringHandler.AppendFormatted(CurrentSelectCount);
		defaultInterpolatedStringHandler.AppendLiteral(" Max:");
		defaultInterpolatedStringHandler.AppendFormatted(MaxSelectCount);
		defaultInterpolatedStringHandler.AppendLiteral(" Lock:");
		defaultInterpolatedStringHandler.AppendFormatted(Lock);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	protected override void OnUpdate(MapRogueGameInfo gameInfo)
	{
		UpdateViewFunc?.Invoke();
		Lock = false;
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		if (Data.RollBuffBondLinkIdOp.RogueResOption != null)
		{
			OpenAndCloseLastView(EUiViewName.RogueBattleRoleBuffSelectView);
		}
	}

	public IList<RogueResGainData> GetGainDataList()
	{
		return new List<RogueResGainData>((IEnumerable<RogueResGainData>)Data.RollBuffBondLinkIdOp.RogueResOption.RogueResGainDatas);
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentStep == 1)
		{
			RoleBondInfoView roleBondInfoView = Data.RollBuffBondLinkIdOp.RoleBondInfoView;
			RogueResBondRole value = RogueBattleConfig.Instance.GetRogueResBondRole(roleBondInfoView.ParentId).Value;
			int upStar = roleBondInfoView.NewStar - roleBondInfoView.OldStar;
			bool flag = false;
			int[] bondIdsArray = value.GetBondIdsArray();
			foreach (int num in bondIdsArray)
			{
				RoleBondInfo val = null;
				foreach (RoleBondInfo oldRoleBondInfo in roleBondInfoView.OldRoleBondInfos)
				{
					if (oldRoleBondInfo.ConfigId == num)
					{
						val = oldRoleBondInfo;
						break;
					}
				}
				if (val == null)
				{
					val = RogueBattleModel.Instance.GetRoleBondDataById(num);
				}
				if (RogueBattleModel.Instance.GetRoleBondPreviewDataById(val.ConfigId, upStar, val.Level, val.CurStar).Level != val.Level)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				OpenAndCloseLastView(EUiViewName.RogueBattleRoleStarUpView);
			}
			else
			{
				Execute(gameInfo);
			}
		}
		else if (CurrentStep == 2)
		{
			if (Data.RollBuffBondLinkIdOp.LinkId.Count == 0)
			{
				Execute(gameInfo);
			}
			else
			{
				OpenAndCloseLastView(EUiViewName.RogueBattleLinkUnlockView);
			}
		}
		else
		{
			if (CurrentStep != 3)
			{
				return;
			}
			ExecuteOp((bool success) =>
			{
				if (!success)
				{
					Lock = false;
				}
			});
		}
	}

	private void OpenAndCloseLastView(EUiViewName viewName)
	{
		UiManager.Instance.OpenView(viewName, IncId, (bool isSuccess, int viewId) =>
		{
			CloseLastView();
			if (isSuccess)
			{
				LastViewName = viewName;
			}
		});
	}

	private void CloseLastView()
	{
		if (LastViewName.HasValue)
		{
			if (UiManager.Instance.IsViewOpen(LastViewName.Value) || UiManager.Instance.IsViewHide(LastViewName.Value))
			{
				UiManager.Instance.CloseView(LastViewName.Value);
			}
			LastViewName = null;
		}
	}

	public void Select(int index)
	{
		if (!Lock)
		{
			Lock = true;
			OpExecuteClientId = index;
		}
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}

	protected override void OnDelete(MapRogueGameInfo gameInfo)
	{
		CloseLastView();
	}

	protected override bool OnBeforeStartExecuteCheck(MapRogueGameInfo gameInfo)
	{
		foreach (MapRogueOp item in MapRogueModel.Instance.GetOpDataByType((RogueResOpType)6))
		{
			if (item.IsStartExecute)
			{
				return false;
			}
		}
		return true;
	}
}
