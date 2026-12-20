using System;
using Aki.Game.Module.Plot;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;

public class NpcFlowLogic(BaseActorComponent actorComp, BubbleComponent bubbleData) : CharacterFlowLogic(actorComp, bubbleData)
{
	private PlotMouthAnimPlayer MouthAnimPlayer = new PlotMouthAnimPlayer();

	private NpcRedDotFlowLogic? RedDotInternal;

	public NpcRedDotFlowLogic RedDotLogic
	{
		get
		{
			if (RedDotInternal == null)
			{
				RedDotInternal = new NpcRedDotFlowLogic();
			}
			return RedDotInternal;
		}
	}

	protected override void ResetFlowState()
	{
		MouthAnimPlayer.Stop();
		base.ResetFlowState();
		RedDotLogic.ManualControlRedDotActive(manualControl: false, redDotActive: false);
	}

	protected override bool GetDialogueRedDot()
	{
		return RedDotLogic.GetRedDotActive();
	}

	protected override void PlayTalk(int id)
	{
		MouthAnimPlayer.Stop();
		if (id < CurrentTalkItems.Count && DynamicFlowData != null && DynamicFlowData.RedDot.HasValue)
		{
			RedDotLogic.ManualControlRedDotActive(manualControl: true, DynamicFlowData.RedDot.Value);
		}
		base.PlayTalk(id);
	}

	protected override void PlayMouthAnim(Entity entity, ITalkItem config, Nullable plotAudio)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPlayMouthAnim || !plotAudio.HasValue || config.Type != (Nullable)0)
		{
			return;
		}
		ITalkItem obj = ((config is ITalkItemDialog) ? config : null);
		if (obj != null && ((ITalkItemDialog)obj).NoMouthAnim == true)
		{
			return;
		}
		ITalkItem obj2 = ((config is ITalkItemDialog) ? config : null);
		if (obj2 != null)
		{
			ITalkItemStyle style = ((ITalkItemDialog)obj2).Style;
			if (((style != null) ? new Nullable(style.Type) : ((Nullable)null)) == (Nullable)0)
			{
				return;
			}
		}
		MouthAnimPlayer.Play(entity, plotAudio.Value, config.TidTalk);
	}

	public override void ClearAudio()
	{
		MouthAnimPlayer.Stop();
		base.ClearAudio();
	}
}
