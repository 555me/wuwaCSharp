using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;
using CSharpScript.Game.Module.Teleport;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

public class SunSpiritFlyingEffectState : SunSpiritBaseState
{
	private readonly Vector TempVector = Vector.Create();

	private readonly Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private float FlyingFailingTime;

	private int FlyingFailingCount;

	private int FlyingEffectHandle;

	private float CurrentWaitingBeforeFlyDuration;

	private float CurrentFlyingDuration;

	private float MaxFlyDistSquared;

	private float MaxFailingTime;

	private int MaxFailingCount;

	private float MinFlyDistSquared;

	private float MaxFlyingTime;

	protected bool IsInterrupt;

	protected bool KeepEffect;

	public Func<Vector, Quat, bool>? FlyingTargetGetter;

	public Action? FlyingFinishCallback;

	public Action? FlyingInterruptCallback;

	public float WaitBeforeFlyDuration;

	public float FlyingDuration;

	public override bool NeedTickInternal => true;

	protected SunSpiritFlyingEffectState(ESunSpiritStateType stateType, SunSpiritData sunSpiritData, float waitBeforeFlyDuration, float flyingDuration)
		: base(stateType, sunSpiritData)
	{
		WaitBeforeFlyDuration = waitBeforeFlyDuration;
		FlyingDuration = flyingDuration;
	}

	protected override bool OnEnter()
	{
		SunSpiritConfig sunSpiritConfig = SunSpiritModel.Instance?.GetSunSpiritConfig();
		if (sunSpiritConfig == null)
		{
			return false;
		}
		TempVector.Reset();
		TempQuat.Reset();
		MaxFlyDistSquared = sunSpiritConfig.FlyingEffectMaxDist * sunSpiritConfig.FlyingEffectMaxDist;
		MinFlyDistSquared = sunSpiritConfig.FlyingEffectMinDist * sunSpiritConfig.FlyingEffectMinDist;
		MaxFailingCount = sunSpiritConfig.FlyingEffectUpdateFailMaxCount;
		MaxFailingTime = sunSpiritConfig.FlyingEffectUpdateFailMaxTimeSec;
		MaxFlyingTime = sunSpiritConfig.FlyingEffectMaxFlyingDuration;
		if (!EventSystem.Instance.Has(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart)))
		{
			EventSystem.Instance.Add(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		}
		if (!EventSystem.Instance.Has(EEventName.LeaveInstanceDungeon, OnTeleportOrTransition))
		{
			EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)OnTeleportOrTransition);
		}
		return true;
	}

	protected override void OnExit()
	{
		if (EventSystem.Instance.Has(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart)))
		{
			EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		}
		if (EventSystem.Instance.Has(EEventName.LeaveInstanceDungeon, OnTeleportOrTransition))
		{
			EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)OnTeleportOrTransition);
		}
		if (!KeepEffect)
		{
			EffectSystem.Instance.StopEffectById(FlyingEffectHandle, "SunSpiritFlyToTargetEnd", immediately: false);
			FlyingEffectHandle = 0;
		}
		if (IsInterrupt)
		{
			FlyingInterruptCallback?.Invoke();
		}
		else
		{
			FlyingFinishCallback?.Invoke();
		}
	}

	private void OnTeleportStart(bool loading)
	{
		OnTeleportOrTransition();
	}

	private void OnTeleportOrTransition()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("SunSpiritId", SunSpiritData.SunSpiritId);
		buffer[1] = ("SunSpiritConfigId", SunSpiritData.ConfigId);
		instance.Info((ELogModule)317, (ELogAuthor)40, "日灵: 飞行中遇到传送或切场景，直接尝试设置到终点并结束", (ReadOnlySpan<(string, object)>)buffer);
		Vector tempVector = TempVector;
		Quat tempQuat = TempQuat;
		Func<Vector, Quat, bool>? flyingTargetGetter = FlyingTargetGetter;
		if (flyingTargetGetter != null && flyingTargetGetter(tempVector, tempQuat))
		{
			SunSpiritData.SetLocationAndRotation(tempVector, tempQuat);
		}
		OnSunSpiritFlyToTargetEnd(bKeepEffect: false, bIsInterrupt: true);
	}

	private void OnFlyingFailing(float deltaSeconds)
	{
		FlyingFailingTime += deltaSeconds;
		if (FlyingFailingTime > MaxFailingTime)
		{
			if (++FlyingFailingCount > MaxFailingCount)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("SunSpiritId", SunSpiritData.SunSpiritId);
				buffer[1] = ("SunSpiritConfigId", SunSpiritData.ConfigId);
				instance.Warn((ELogModule)317, (ELogAuthor)40, "日灵: 飞行中错误累积超时，直接结束", (ReadOnlySpan<(string, object)>)buffer);
				OnSunSpiritFlyToTargetEnd(bKeepEffect: false, bIsInterrupt: true);
			}
			else
			{
				FlyingFailingTime = 0f;
			}
		}
	}

	protected override void OnTick(float deltaSeconds)
	{
		TeleportModel instance = TeleportModel.Instance;
		if (instance == null || !instance.IsTeleport)
		{
			GameModeModel instance2 = GameModeModel.Instance;
			if (instance2 != null && instance2.WorldDoneAndLoadingClosed)
			{
				if (CurrentWaitingBeforeFlyDuration < WaitBeforeFlyDuration)
				{
					CurrentWaitingBeforeFlyDuration = MathUtils.Instance.Clamp(CurrentWaitingBeforeFlyDuration + deltaSeconds, 0f, WaitBeforeFlyDuration);
					if (!(SunSpiritData.GetSunSpiritPerform() is SunSpiritNonePerform))
					{
						Transform val = Transform.Create();
						((ISunSpiritScenePerform)SunSpiritData.GetSunSpiritPerform()).GetTransform(val);
						SunSpiritData.ChangeSunSpiritPerform(new SunSpiritNonePerform(SunSpiritData, val));
					}
					return;
				}
				CurrentFlyingDuration = MathUtils.Instance.Clamp(CurrentFlyingDuration + deltaSeconds, 0f, FlyingDuration);
				if (!(SunSpiritData.GetSunSpiritPerform() is SunSpiritEffectPerform))
				{
					Transform val2 = Transform.Create();
					((ISunSpiritScenePerform)SunSpiritData.GetSunSpiritPerform()).GetTransform(val2);
					SunSpiritData.ChangeSunSpiritPerform(new SunSpiritEffectPerform(SunSpiritData, val2));
				}
				Vector tempVector = TempVector;
				Quat tempQuat = TempQuat;
				Func<Vector, Quat, bool>? flyingTargetGetter = FlyingTargetGetter;
				if (flyingTargetGetter == null || !flyingTargetGetter(tempVector, tempQuat))
				{
					OnFlyingFailing(deltaSeconds);
					return;
				}
				Vector location = SunSpiritData.Location;
				Quat quaternion = SunSpiritData.Quaternion;
				if (location == null || quaternion == null)
				{
					OnFlyingFailing(deltaSeconds);
					return;
				}
				FlyingFailingTime = 0f;
				FlyingFailingCount = 0;
				if (CurrentFlyingDuration > MaxFlyingTime)
				{
					SunSpiritData.SetLocationAndRotation(tempVector, tempQuat);
					OnSunSpiritFlyToTargetEnd();
					return;
				}
				double num = Vector.DistSquared(location, tempVector);
				if (num > (double)MaxFlyDistSquared || num < (double)MinFlyDistSquared)
				{
					SunSpiritData.SetLocationAndRotation(tempVector, tempQuat);
					OnSunSpiritFlyToTargetEnd();
					return;
				}
				float num2 = FlyingDuration - CurrentFlyingDuration;
				float num3 = MathUtils.Instance.Clamp(deltaSeconds / num2, 0f, 1f);
				Vector.Lerp(location, tempVector, (double)num3, tempVector);
				Quat.Slerp(quaternion, tempQuat, num3, tempQuat);
				SunSpiritData.SetLocationAndRotation(tempVector, tempQuat);
				if ((SundryModel.Instance?.GetModuleDebugLevel("SunSpirit") ?? 0) >= 2)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("SunSpiritId", SunSpiritData.SunSpiritId);
					buffer[1] = ("SunSpiritConfigId", SunSpiritData.ConfigId);
					buffer[2] = ("Pos", tempVector);
					buffer[3] = ("Rot", tempQuat);
					instance3.Info((ELogModule)317, (ELogAuthor)40, "日灵: 飞行中信息", (ReadOnlySpan<(string, object)>)buffer);
				}
				return;
			}
		}
		OnTeleportOrTransition();
	}

	public override bool IsSameState(SunSpiritBaseState otherState)
	{
		if (base.IsSameState(otherState) && otherState is SunSpiritFlyingEffectState sunSpiritFlyingEffectState && FlyingTargetGetter == sunSpiritFlyingEffectState.FlyingTargetGetter && FlyingFinishCallback == sunSpiritFlyingEffectState.FlyingFinishCallback)
		{
			return FlyingInterruptCallback == sunSpiritFlyingEffectState.FlyingInterruptCallback;
		}
		return false;
	}

	protected virtual void OnSunSpiritFlyToTargetEnd(bool bKeepEffect = false, bool bIsInterrupt = false)
	{
		KeepEffect = bKeepEffect;
		IsInterrupt = bIsInterrupt;
		IsFinished = true;
	}
}
