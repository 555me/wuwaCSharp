using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpGridEvent : MapRogueOp
{
	protected bool InEventView;

	private readonly HashSet<int> ExecutingStepIdSet = new HashSet<int>();

	public Action<int>? EventStepUpdateFunc;

	public override int StepSize { get; set; } = 2;

	public bool IsInStart
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			GridEventOp gridEventOp = Data.GridEventOp;
			return (int)((gridEventOp != null) ? new Nullable(gridEventOp.ClientStepState) : ((Nullable)null)).GetValueOrDefault() == 1;
		}
	}

	public bool IsInPlot
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			GridEventOp gridEventOp = Data.GridEventOp;
			return (int)((gridEventOp != null) ? new Nullable(gridEventOp.ClientStepState) : ((Nullable)null)).GetValueOrDefault() == 2;
		}
	}

	public int CurrentPlotId
	{
		get
		{
			if (!IsInPlot)
			{
				return 0;
			}
			GridEventOp gridEventOp = Data.GridEventOp;
			int? num;
			if (gridEventOp == null)
			{
				num = null;
			}
			else
			{
				EventPlotInfo eventPlotInfo = gridEventOp.EventPlotInfo;
				num = ((eventPlotInfo != null) ? new int?(eventPlotInfo.PlotId) : ((int?)null));
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int CurrentStepId
	{
		get
		{
			if (!IsInPlot)
			{
				return 0;
			}
			GridEventOp gridEventOp = Data.GridEventOp;
			int? num;
			if (gridEventOp == null)
			{
				num = null;
			}
			else
			{
				EventPlotInfo eventPlotInfo = gridEventOp.EventPlotInfo;
				num = ((eventPlotInfo != null) ? new int?(eventPlotInfo.StepId) : ((int?)null));
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int CurrentPlotBgId
	{
		get
		{
			if (!IsInPlot)
			{
				return 0;
			}
			GridEventOp gridEventOp = Data.GridEventOp;
			int? num;
			if (gridEventOp == null)
			{
				num = null;
			}
			else
			{
				EventPlotInfo eventPlotInfo = gridEventOp.EventPlotInfo;
				num = ((eventPlotInfo != null) ? new int?(eventPlotInfo.ModifyImage) : ((int?)null));
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int CurrentPlotBgmId
	{
		get
		{
			if (!IsInPlot)
			{
				return 0;
			}
			GridEventOp gridEventOp = Data.GridEventOp;
			int? num;
			if (gridEventOp == null)
			{
				num = null;
			}
			else
			{
				EventPlotInfo eventPlotInfo = gridEventOp.EventPlotInfo;
				num = ((eventPlotInfo != null) ? new int?(eventPlotInfo.ModifyBgm) : ((int?)null));
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public IList<EventOption> CurrentOptions
	{
		get
		{
			if (!IsInPlot)
			{
				return new List<EventOption>();
			}
			if (Data.GridEventOp.EventPlotInfo.Options == null)
			{
				return new List<EventOption>();
			}
			return new List<EventOption>((IEnumerable<EventOption>)Data.GridEventOp.EventPlotInfo.Options);
		}
	}

	public override string ToString()
	{
		return $"[GridEvent] IncId:{IncId} InStart:{IsInStart} InPlot:{IsInPlot} PlotStepId:{CurrentStepId}";
	}

	protected override void OnUpdate(MapRogueGameInfo gameInfo)
	{
		if (IsStartExecute)
		{
			RefreshEvent(gameInfo);
		}
	}

	private void RefreshEvent(MapRogueGameInfo gameInfo)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (IsInStart)
		{
			GridEventOp gridEventOp = Data.GridEventOp;
			int? num;
			if (gridEventOp == null)
			{
				num = null;
			}
			else
			{
				GridEventData gridEventData = gridEventOp.GridEventData;
				num = ((gridEventData != null) ? new int?(gridEventData.EventId) : ((int?)null));
			}
			int? num2 = num;
			int valueOrDefault = num2.GetValueOrDefault();
			Nullable gridEventConfigById = MapRogueConfig.Instance.GetGridEventConfigById(valueOrDefault);
			if (!gridEventConfigById.HasValue)
			{
				Execute(gameInfo);
				return;
			}
			Nullable globalParamConfig = MapRogueConfig.Instance.GetGlobalParamConfig();
			RogueResGlobalParam value = globalParamConfig.Value;
			int[] eventStartSpineTypeArray = value.GetEventStartSpineTypeArray();
			RogueResGridEvent value2;
			foreach (int num3 in eventStartSpineTypeArray)
			{
				value2 = gridEventConfigById.Value;
				if (num3 == value2.EventType)
				{
					gameInfo.RoleAnimProxy(EMapRogueSpineAnim.Fight, loop: false);
					break;
				}
			}
			bool flag = true;
			value = globalParamConfig.Value;
			eventStartSpineTypeArray = value.GetEventStartSeqTypeArray();
			foreach (int num4 in eventStartSpineTypeArray)
			{
				value2 = gridEventConfigById.Value;
				if (num4 == value2.EventType)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				Execute(gameInfo);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.MapRogueEventStartView, IncId);
			}
		}
		else
		{
			if (!IsInPlot || gameInfo.InBattle)
			{
				return;
			}
			if (!InEventView)
			{
				Nullable rogueEventStepById = MapRogueConfig.Instance.GetRogueEventStepById(CurrentStepId);
				if (rogueEventStepById.HasValue)
				{
					RogueResEventStep valueOrDefault2 = rogueEventStepById.GetValueOrDefault();
					if (valueOrDefault2.Type == 3)
					{
						ExecuteStep(CurrentStepId, 0);
						return;
					}
				}
				UiManager.Instance.OpenView(EUiViewName.MapRogueGridEventView, IncId, (bool success, int viewId) =>
				{
					InEventView = success;
				});
			}
			else
			{
				EventStepUpdateFunc?.Invoke(CurrentStepId);
			}
		}
	}

	protected override void OnBattleStateUpdate(bool inBattle, MapRogueGameInfo gameInfo)
	{
		if (inBattle && InEventView)
		{
			UiManager.Instance.CloseView(EUiViewName.MapRogueGridEventView, (bool _) =>
			{
				InEventView = false;
			});
		}
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		RefreshEvent(gameInfo);
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		if (CurrentStep == 1)
		{
			ExecuteOp();
		}
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}

	protected override void OnDelete(MapRogueGameInfo gameInfo)
	{
		if (InEventView)
		{
			UiManager.Instance.CloseView(EUiViewName.MapRogueGridEventView, (bool _) =>
			{
				InEventView = false;
			});
		}
	}

	public void ExecuteStep(int stepId, int optionId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		if (CurrentStepId == stepId && !ExecutingStepIdSet.Contains(stepId) && (int)Data.GridEventOp.EventPlotInfo.StepState == 1)
		{
			ExecutingStepIdSet.Add(stepId);
			OpExecuteClientId = optionId;
			ExecuteOp((bool _) =>
			{
				ExecutingStepIdSet.Remove(stepId);
			});
		}
	}
}
