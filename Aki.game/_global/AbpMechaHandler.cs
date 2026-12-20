using System;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.EMechaMd10011;
using UnrealEngine;

public class AbpMechaHandler : AbpUpdateHandlerBase
{
	public static readonly FName AbpClassName = FName.op_Implicit("ABP_MechaMd10011_C");

	private TWeakObjectPtr<ABP_MechaMd10011_C> MechaAbp;

	private float PitchStart;

	private CurveBase PitchCurve = (CurveBase)(object)CurveUtils.DefaultLinear;

	public override void OnCreate(UAnimInstance abp, int entityId)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!(abp is ABP_MechaMd10011_C aBP_MechaMd10011_C))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			ref(string, object) reference = ref buffer[1];
			UClassStackOnlyPtr val = ((UnrealUObject)abp).GetClass();
			reference = ("AbpClass", val.GetName());
			instance.Error((ELogModule)29, (ELogAuthor)6, "AbpMechaHandler.OnCreate ABP 类型不匹配", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			MechaAbp = new TWeakObjectPtr<ABP_MechaMd10011_C>(aBP_MechaMd10011_C);
		}
	}

	public override void Update(UAnimInstance abp, int entityId, float deltaTime)
	{
		ABP_MechaMd10011_C aBP_MechaMd10011_C = MechaAbp.Get();
		if (aBP_MechaMd10011_C != null)
		{
			UpdatePitch(aBP_MechaMd10011_C, deltaTime);
		}
	}

	private void UpdatePitch(ABP_MechaMd10011_C mechaAbp, float deltaTime)
	{
		float specPitchLerpTime = mechaAbp.SpecPitchLerpTime;
		if (!(mechaAbp.SpecPitchCurrentTime >= specPitchLerpTime))
		{
			if (mechaAbp.SpecPitchCurrentTime == 0f)
			{
				PitchStart = mechaAbp.SpecPitchCurrent;
				PitchCurve = CurveUtils.CreateCurveByStruct(mechaAbp.SpecPitchCurve);
			}
			mechaAbp.SpecPitchCurrentTime += deltaTime;
			float num = ((specPitchLerpTime > 0f) ? Math.Clamp(mechaAbp.SpecPitchCurrentTime / specPitchLerpTime, 0f, 1f) : 1f);
			float currentValue = PitchCurve.GetCurrentValue(num);
			mechaAbp.SpecPitchCurrent = MathUtils.Instance.Lerp(PitchStart, mechaAbp.SpecPitchTarget, currentValue);
		}
	}

	public override void OnRelease()
	{
		MechaAbp.Reset();
		PitchCurve = (CurveBase)(object)CurveUtils.DefaultLinear;
		PitchStart = 0f;
	}

	static AbpMechaHandler()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
