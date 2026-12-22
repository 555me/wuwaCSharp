using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Teleport;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetPlayerPos : FlowActionServerAction
{
	private bool IsRequestFailed;

	private bool IsInterrupted;

	private int RequestSerial;

	protected override void OnExecute()
	{
		IsRequestFailed = false;
		IsInterrupted = false;
		int serial = ++RequestSerial;
		RequestServerAction(endWhenResponse: false, (ErrorCode code) =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (serial == RequestSerial)
			{
				OnFallback(code);
			}
		});
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	private void OnFallback(ErrorCode code)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if ((int)code != 0)
		{
			IsRequestFailed = true;
		}
		if ((int)code == 300196)
		{
			FlowController.Instance.BackgroundFlow("传送失败结束剧情");
		}
		if ((int)code != 0 && IsInterrupted && EventSystem.Instance.Has<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete))
		{
			FinishTeleport();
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
			if (!FlowLaunchResCheckHardCodingList.TempSetPlayerPosWaitTeleportComplete.Contains(Context.FormatId))
			{
				FinishTeleport();
			}
			else if (IsRequestFailed || Context.IsBreakdown)
			{
				FinishTeleport();
			}
			else
			{
				IsInterrupted = true;
			}
		}
	}

	private void FinishTeleport()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		RequestSerial++;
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
