using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Teleport;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetPlayerPos : FlowActionServerAction
{
	protected override void OnExecute()
	{
		RequestServerAction(endWhenResponse: false, OnFallback);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	private void OnFallback(ErrorCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)code == 300196)
		{
			FlowController.Instance.BackgroundFlow("传送失败结束剧情");
		}
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		GeneralContext generalContext = LevelGeneralContextUtil.CreateByServerContext(teleportContext?.GameCtx);
		if (generalContext != null && generalContext.Type == EGeneralContextType.FlowAction && (((FlowActionContext)generalContext).FlowActionId == Context.CurActionId || ((FlowActionContext)generalContext).FlowActionId == Context.CurSubActionId))
		{
			FinishTeleport();
		}
	}

	protected override void OnBackgroundExecute()
	{
		if (AutoRunModel.Instance.IsInLogicTreeGmMode())
		{
			FinishExecute(isSuccess: true);
		}
		else
		{
			OnExecute();
		}
	}

	protected override void OnInterruptExecute()
	{
		if (EventSystem.Instance.Has<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete))
		{
			FinishTeleport();
		}
	}

	private void FinishTeleport()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		PlotModel.Instance.SetTemplatePlayerTransform(new PosAndRot
		{
			X = (float?)Global.BaseCharacter.CharacterActorComponent?.ActorLocationProxy.X,
			Y = (float?)Global.BaseCharacter.CharacterActorComponent?.ActorLocationProxy.Y,
			Z = (float?)Global.BaseCharacter.CharacterActorComponent?.ActorLocationProxy.Z,
			A = Global.BaseCharacter.CharacterActorComponent?.ActorRotationProxy.Yaw,
			Roll = Global.BaseCharacter.CharacterActorComponent?.ActorRotationProxy.Roll,
			Pitch = Global.BaseCharacter.CharacterActorComponent?.ActorRotationProxy.Pitch
		});
		if (EventSystem.Instance.Has<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete))
		{
			EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		}
		FinishExecute(isSuccess: true);
	}
}
