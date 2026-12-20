using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

public class GongduolaAudioComponent : VehicleAudioComponent
{
	private const string VEHICLE_MOVE_EVENT = "play_interactive_gongduola_move";

	private const float MAX_VEHICLE_SPEED_RTPC_PARAM = 50f;

	private const float CHANGE_VEHICLE_SPEED_TOLERENCE = 50f;

	private const float VEHICLE_MOVE_SPEED_MAPPING = 100f;

	private float LastSpeed;

	private int MoveSoundEventHandle;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
		GameAudioModel.Instance.GondolaGetOnAudioEvent(((EntityComponent)this).Entity);
		if (info.IsNpcPassenger())
		{
			GameAudioModel instance = GameAudioModel.Instance;
			if (instance != null && instance.CheckRideSharingState())
			{
				GameAudioModel.Instance?.PlayRideSharingPlotAudio((EGondolaVoiceTriggeredType)5);
			}
		}
	}

	protected override void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
		GameAudioModel.Instance.GondolaGetOnAudioEvent(((EntityComponent)this).Entity);
	}

	public override void UpdateVehicleMoveSound(float speed, AActor owner)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!(Math.Abs(LastSpeed - speed) < 50f) || (LastSpeed != 0f && speed == 0f))
		{
			LastSpeed = speed;
			AudioSystem.Instance.SetRtpcValue("vehicle_speed", MathUtils.Instance.Clamp(speed / 100f, 0f, 50f), (Nullable)new SetRtpcValueArgs
			{
				Actor = owner
			});
			if (speed == 0f)
			{
				StopMoveSound(owner);
			}
			else if (MoveSoundEventHandle == 0)
			{
				MoveSoundEventHandle = AudioSystem.Instance.PostEvent("play_interactive_gongduola_move", owner, (Nullable)null);
			}
		}
	}

	private void StopMoveSound(AActor owner)
	{
		if (MoveSoundEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(MoveSoundEventHandle, (EAudioActionType)0, (Nullable)null);
			MoveSoundEventHandle = 0;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		GongduolaAudioComponent gongduolaAudioComponent = (GongduolaAudioComponent)(object)componentTemplate;
		LastSpeed = gongduolaAudioComponent.LastSpeed;
		MoveSoundEventHandle = gongduolaAudioComponent.MoveSoundEventHandle;
		return true;
	}
}
