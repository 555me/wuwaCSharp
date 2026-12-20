using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

public class GuessJokerPlotAction : GuessJokerActionBase
{
	private ITalkItemDialog? TalkData;

	private Nullable PlotConfig;

	private Nullable AiPlotConfig;

	private readonly EGuessJokerPlotTiming TimingInternal;

	private readonly EGuessJokerPlayerType PlayerTypeInternal;

	private bool IsDelayed;

	private float DelayElapsed;

	public EGuessJokerPlotTiming Timing => TimingInternal;

	public EGuessJokerPlayerType PlayerType => PlayerTypeInternal;

	public int AiPlotId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable aiPlotConfig = ref AiPlotConfig;
			if (!aiPlotConfig.HasValue)
			{
				return 0;
			}
			GuessJokerAIPlotConfig valueOrDefault = aiPlotConfig.GetValueOrDefault();
			return valueOrDefault.Id;
		}
	}

	public int PlotId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable plotConfig = ref PlotConfig;
			if (!plotConfig.HasValue)
			{
				return 0;
			}
			GuessJokerPlotConfig valueOrDefault = plotConfig.GetValueOrDefault();
			return valueOrDefault.Id;
		}
	}

	public float DelayTime
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable aiPlotConfig = ref AiPlotConfig;
			int num;
			if (!aiPlotConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				GuessJokerAIPlotConfig valueOrDefault = aiPlotConfig.GetValueOrDefault();
				num = valueOrDefault.DelayTime;
			}
			return num;
		}
	}

	public bool CanHardCut
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable aiPlotConfig = ref AiPlotConfig;
			if (!aiPlotConfig.HasValue)
			{
				return false;
			}
			GuessJokerAIPlotConfig valueOrDefault = aiPlotConfig.GetValueOrDefault();
			return valueOrDefault.CanHardCut;
		}
	}

	public float WaitDeleteTime
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable aiPlotConfig = ref AiPlotConfig;
			int num;
			if (!aiPlotConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				GuessJokerAIPlotConfig valueOrDefault = aiPlotConfig.GetValueOrDefault();
				num = valueOrDefault.WaitDeleteTime;
			}
			return num;
		}
	}

	public float Cd
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable aiPlotConfig = ref AiPlotConfig;
			int num;
			if (!aiPlotConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				GuessJokerAIPlotConfig valueOrDefault = aiPlotConfig.GetValueOrDefault();
				num = valueOrDefault.Cd;
			}
			return num;
		}
	}

	public bool IsInDelay => IsDelayed;

	public GuessJokerPlotAction(EGuessJokerPlayerType playerType, EGuessJokerPlotTiming timing, int? extraParam = null)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Invalid comparison between Unknown and I4
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		TimingInternal = timing;
		PlayerTypeInternal = playerType;
		Nullable plotConfig = GuessJokerUtils.GetPlotConfig(playerType, timing, extraParam);
		if (!plotConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("playerType", playerType);
			buffer[1] = ("timing", timing);
			buffer[2] = ("extraParam", extraParam);
			instance.Error((ELogModule)325, (ELogAuthor)79, "GuessJokerPlotAction Fail：PlotConfig is undefined", (ReadOnlySpan<(string, object)>)buffer);
			Done = true;
			return;
		}
		Nullable jokerAiPlotConfig = GuessJokerConfig.Instance.GetJokerAiPlotConfig(playerType, timing, extraParam.GetValueOrDefault());
		if (!jokerAiPlotConfig.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("playerType", playerType);
			buffer2[1] = ("timing", timing);
			instance2.Error((ELogModule)325, (ELogAuthor)79, "GuessJokerPlotAction Fail：AiPlotConfig is undefined", (ReadOnlySpan<(string, object)>)buffer2);
			Done = true;
			return;
		}
		ITalkItemDialog val = null;
		FlowConfig instance3 = FlowConfig.Instance;
		GuessJokerPlotConfig value = plotConfig.Value;
		string flowListName = value.FlowListName;
		value = plotConfig.Value;
		int flowId = value.FlowId;
		value = plotConfig.Value;
		List<ActionInfo> flowStateActions = instance3.GetFlowStateActions(flowListName, flowId, value.StateId);
		if (flowStateActions != null)
		{
			ActionInfo val2 = null;
			for (int i = 0; i < flowStateActions.Count; i++)
			{
				if ((int)flowStateActions[i].Name == 87)
				{
					val2 = flowStateActions[i];
					break;
				}
			}
			if (val2 != null)
			{
				ITalkItem val3 = ((ShowTalk)val2.Params).TalkItems[0];
				if (val3.Type == (Nullable)0)
				{
					val = (ITalkItemDialog)val3;
				}
			}
		}
		if (val == null)
		{
			Done = true;
			return;
		}
		TalkData = val;
		PlotConfig = plotConfig;
		AiPlotConfig = jokerAiPlotConfig;
	}

	protected override void OnStart()
	{
		if (TalkData == null)
		{
			Done = true;
		}
		else if (DelayTime > 0f)
		{
			IsDelayed = true;
			DelayElapsed = 0f;
		}
		else
		{
			GuessJokerGamePlayModel.Instance.SetLastUsedPlotId(AiPlotId, PlotId);
			StartActualPlayback();
		}
	}

	protected override void OnTick(float delta)
	{
		if (IsDelayed)
		{
			DelayElapsed += delta;
			if (DelayElapsed >= DelayTime)
			{
				IsDelayed = false;
				DelayElapsed = 0f;
				GuessJokerGamePlayModel.Instance.SetLastUsedPlotId(AiPlotId, PlotId);
				StartActualPlayback();
			}
		}
	}

	private void StartActualPlayback()
	{
		if (TalkData == null)
		{
			Done = true;
			return;
		}
		GuessJokerDialogLogic activeDialogLogic = GuessJokerGamePlayModel.Instance.GetActiveDialogLogic();
		if (activeDialogLogic != null)
		{
			activeDialogLogic.PlayDialog(TalkData, () =>
			{
				Done = true;
			});
		}
		else
		{
			Log.Instance.Warn((ELogModule)325, (ELogAuthor)79, "GuessJokerPlotAction：未找到活跃的对话逻辑", default(ReadOnlySpan<(string, object)>));
			Done = true;
		}
	}

	protected override void OnFinish()
	{
		GuessJokerGamePlayModel.Instance.GetActiveDialogLogic()?.Clear();
		IsDelayed = false;
		DelayElapsed = 0f;
		PlotConfig = null;
		TalkData = null;
		AiPlotConfig = null;
	}
}
