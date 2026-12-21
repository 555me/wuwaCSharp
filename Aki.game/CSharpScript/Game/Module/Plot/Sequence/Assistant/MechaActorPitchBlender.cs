using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class MechaActorPitchBlender
{
	private const float EXTERNAL_CHANGE_TOLERANCE = 1f;

	private const double MAX_STALL_SECONDS = 5.0;

	private TsBaseCharacter? Target;

	private float OriginPitch;

	private float OriginRoll;

	private float LastPitch;

	private float Duration;

	private double StartTime;

	private double LastWorldTime;

	private double StallStartRealTime = -1.0;

	private int TickCount;

	private TimerHandle? Timer;

	public void Begin(TsBaseCharacter target, float duration)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		if (Target != null && Target != target)
		{
			Finish("换实机");
		}
		ClearState();
		if (!((UnrealObject)target).IsValid())
		{
			return;
		}
		CharacterActorComponent characterActorComponent = target.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterJetFlightComponent>() == null)
		{
			return;
		}
		FRotator actorRotation = characterActorComponent.ActorRotation;
		if (!MathUtils.Instance.IsNearlyZero((double)actorRotation.Pitch, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)actorRotation.Roll, (double?)null))
		{
			if (duration <= 0f)
			{
				MechaSequenceMotionInheritHandler.ResetActorPitchKeepYaw(target);
				return;
			}
			Target = target;
			OriginPitch = actorRotation.Pitch;
			OriginRoll = actorRotation.Roll;
			LastPitch = actorRotation.Pitch;
			Duration = duration;
			StartTime = Time.Instance.WorldTimeSeconds;
			LastWorldTime = StartTime;
			StallStartRealTime = -1.0;
			TickCount = 0;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("Target", target);
			buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
			buffer[2] = ("OriginPitch", OriginPitch);
			buffer[3] = ("OriginRoll", OriginRoll);
			buffer[4] = ("Yaw", actorRotation.Yaw);
			buffer[5] = ("Duration", duration);
			buffer[6] = ("EngineFrame", UKismetSystemLibrary.GetFrameCount());
			instance.Info((ELogModule)115, (ELogAuthor)75, "[MechaPitchBlend] 混出Actor俯仰开始渐变归零", (ReadOnlySpan<(string, object)>)buffer);
			ScheduleTick();
		}
	}

	public void Release()
	{
		if (Target == null)
		{
			ClearState();
		}
		else
		{
			Finish("提前结束");
		}
	}

	private void ScheduleTick()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		TimerHandle? timer = Timer;
		if (timer != null)
		{
			timer.Remove();
		}
		Timer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			OnTick();
		}), (Stat)null, (string)null);
		if (Timer == null)
		{
			Finish("定时器创建失败");
		}
	}

	private void OnTick()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		Timer = null;
		TsBaseCharacter target = Target;
		CharacterActorComponent characterActorComponent = ((target != null && ((UnrealObject)target).IsValid()) ? target.CharacterActorComponent : null);
		if (target == null || characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			ClearState();
			return;
		}
		CharacterJetFlightComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterJetFlightComponent>();
		if (component == null || !component.IsOwnMode())
		{
			Finish("离开JetFlight");
			return;
		}
		FRotator actorRotation = characterActorComponent.ActorRotation;
		if (Math.Abs(actorRotation.Pitch - LastPitch) > 1f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Target", target);
			buffer[1] = ("CurrentPitch", actorRotation.Pitch);
			buffer[2] = ("LastPitch", LastPitch);
			buffer[3] = ("EngineFrame", UKismetSystemLibrary.GetFrameCount());
			instance.Warn((ELogModule)115, (ELogAuthor)75, "[MechaPitchBlend] Actor俯仰被外部改写，放弃渐变", (ReadOnlySpan<(string, object)>)buffer);
			ClearState();
			return;
		}
		TickCount++;
		double worldTimeSeconds = Time.Instance.WorldTimeSeconds;
		if (worldTimeSeconds <= LastWorldTime)
		{
			double nowSeconds = Time.Instance.NowSeconds;
			if (StallStartRealTime < 0.0)
			{
				StallStartRealTime = nowSeconds;
			}
			else if (nowSeconds - StallStartRealTime >= 5.0)
			{
				Finish("世界时间停滞");
				return;
			}
			ScheduleTick();
			return;
		}
		StallStartRealTime = -1.0;
		LastWorldTime = worldTimeSeconds;
		float num = (float)Math.Clamp((worldTimeSeconds - StartTime) / (double)Duration, 0.0, 1.0);
		if (num >= 1f)
		{
			Finish("完成");
			return;
		}
		float num2 = 1f - num;
		LastPitch = OriginPitch * num2;
		characterActorComponent.SetActorRotation(new FRotator(LastPitch, actorRotation.Yaw, OriginRoll * num2), "[SequenceMotion] 机甲混出Actor俯仰渐变归零", sweep: false);
		ScheduleTick();
	}

	private void Finish(string reason)
	{
		TsBaseCharacter target = Target;
		if (target != null && ((UnrealObject)target).IsValid())
		{
			MechaSequenceMotionInheritHandler.ResetActorPitchKeepYaw(target);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("Target", target);
			buffer[1] = ("Reason", reason);
			buffer[2] = ("TickCount", TickCount);
			buffer[3] = ("Elapsed", Time.Instance.WorldTimeSeconds - StartTime);
			buffer[4] = ("EngineFrame", UKismetSystemLibrary.GetFrameCount());
			instance.Info((ELogModule)115, (ELogAuthor)75, "[MechaPitchBlend] 混出Actor俯仰渐变结束", (ReadOnlySpan<(string, object)>)buffer);
		}
		ClearState();
	}

	private void ClearState()
	{
		if (Timer != null)
		{
			Timer.Remove();
			Timer = null;
		}
		Target = null;
		TickCount = 0;
		StallStartRealTime = -1.0;
	}
}
