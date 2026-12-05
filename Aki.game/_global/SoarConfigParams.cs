using System;
using AkiClient.Game.Aki.Data.Fight.Movement;
using UnrealEngine;

public class SoarConfigParams : IStaticVariableResetter
{
	private static SoarConfigParams? SoarConfigBaseInternal;

	public float SoarInputNormalAngleMin = 12.38f;

	public float SoarInputNormalAngleMax = 45f;

	public float SoarAerodynamicsMin = 4.9f;

	public float SoarAerodynamicsMax = 30f;

	public float SoarSpeedThresholdMin = 1700f;

	public float SoarSpeedThresholdMax = 2200f;

	public float SoarPitchMin = 10f;

	public float SoarPitchMax = 140f;

	public float SoarNormalSpeedNoInput = 6f;

	public Vector SoarBalanceVelocity = Vector.Create(1650.0, 0.0, -385.0);

	public float SoarBalanceSpeed;

	public float SoarBalanceInputThreshold = -0.8f;

	public float SoarBalanceAccelMin = 100f;

	public float SoarBalanceAccelMax = 1000f;

	public float SoarBalanceAccelOffset = 400f;

	public float SoarBalanceSpeedThreshold = 1700f;

	public float SoarBalanceSpeed2 = 1500f;

	public float SoarBalanceSpeedThreshold2 = 1500f;

	public float SoarNormalSpeed = 200f;

	public float SoarNormalLerp = 0.95f;

	public float SoarRotateSpeed = 65f;

	public float SoarRotateLerp = 0.98f;

	public float SoarBoostNormalSpeed = 50f;

	public float SoarBoostNormalLerp = 0.95f;

	public float SoarBoostAccel = 5000f;

	public float SoarSplineMinSpeed = 500f;

	public float SoarSplineAccel = 500f;

	public float SoarSplineRotateAngleSpeedWithoutInput = 360f;

	public float SoarSplineRotateAngleSpeedWithInput = 180f;

	public float SoarSplineRotateLerp = 0.95f;

	public float SoarSplinePushCenterDistMin;

	public float SoarSplinePushCenterDistMax = 800f;

	public float SoarSplinePushCenterSpeedMin;

	public float SoarSplinePushCenterSpeedMax = 300f;

	public float SoarSplineInputAngle = 30f;

	public float SoarSplineInputAngleCos;

	public float SoarSplineInputAngleSin;

	public float SoarSplineInputDirectMinX;

	public float SoarAirFriction = 0.02f;

	public float SoarGravityValue = 1900f;

	public float SoarMaxSpeed = 3000f;

	public float SoarHitWallExitTimeLength = 1500f;

	public bool DebugDraw;

	public static SoarConfigParams SoarConfigBase
	{
		get
		{
			if (SoarConfigBaseInternal == null)
			{
				SoarConfigBaseInternal = new SoarConfigParams();
				SoarConfigBaseInternal.Init(ResourceSystem.Instance.GetLoadedAsset<BP_SoarConfig_C>("/Game/Aki/Data/Fight/Movement/DA_SoarConfigBase.DA_SoarConfigBase"));
			}
			return SoarConfigBaseInternal;
		}
	}

	static SoarConfigParams()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void ReInitSoarConfigBase()
	{
		if (SoarConfigBaseInternal == null)
		{
			SoarConfigBaseInternal = new SoarConfigParams();
		}
		SoarConfigBaseInternal.Init(ResourceSystem.Instance.GetLoadedAsset<BP_SoarConfig_C>("/Game/Aki/Data/Fight/Movement/DA_SoarConfigBase.DA_SoarConfigBase"));
	}

	public SoarConfigParams()
	{
		SoarBalanceSpeed = (float)SoarBalanceVelocity.Size();
		SoarSplineInputAngleCos = (float)Math.Cos(SoarSplineInputAngle * ((float)Math.PI / 180f));
		SoarSplineInputAngleSin = (float)Math.Sin(SoarSplineInputAngle * ((float)Math.PI / 180f));
		SoarSplineInputDirectMinX = (float)Math.Sin(SoarPitchMin * ((float)Math.PI / 180f));
	}

	public void Init(BP_SoarConfig_C ueConfig)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		SoarInputNormalAngleMin = ueConfig.阻挡面角度极限最小值;
		SoarInputNormalAngleMax = ueConfig.阻挡面角度极限最大值;
		SoarAerodynamicsMin = ueConfig.空气阻力面系数最小值;
		SoarAerodynamicsMax = ueConfig.空气阻力面系数最大值;
		SoarSpeedThresholdMin = ueConfig.阻挡面最小值对应速度值;
		SoarSpeedThresholdMax = ueConfig.阻挡面最大值对应速度值;
		SoarPitchMin = ueConfig.阻挡面最小角度;
		SoarPitchMax = ueConfig.阻挡面最大角度;
		SoarNormalSpeedNoInput = ueConfig.无输入时阻挡面转速;
		Vector soarBalanceVelocity = SoarBalanceVelocity;
		FVector 满抬升输入时平衡速度向量 = ueConfig.满抬升输入时平衡速度向量;
		FVectorDouble val = FVectorDouble.op_Implicit(ref 满抬升输入时平衡速度向量);
		soarBalanceVelocity.DeepCopy(ref val);
		SoarBalanceSpeed = (float)SoarBalanceVelocity.Size();
		SoarBalanceInputThreshold = ueConfig.满抬升输入判定阈值;
		SoarBalanceAccelMin = ueConfig.平衡用最小加速度;
		SoarBalanceAccelMax = ueConfig.平衡用最大加速度;
		SoarBalanceAccelOffset = ueConfig.平衡使用最大值对应速度差;
		SoarBalanceSpeedThreshold = ueConfig.满抬升输入平衡开启速度阈值;
		SoarBalanceSpeed2 = ueConfig.非满抬升输入平衡速度值;
		SoarBalanceSpeedThreshold2 = ueConfig.非满抬升输入平衡开启速度阈值;
		SoarNormalSpeed = ueConfig.阻挡面转速第一段线性;
		SoarNormalLerp = ueConfig.阻挡面转速第二段比例;
		SoarRotateSpeed = ueConfig.面向转速第一段线性;
		SoarRotateLerp = ueConfig.面向转速第二段比例;
		SoarBoostNormalSpeed = ueConfig.Boost阻挡面转速第一段线性;
		SoarBoostNormalLerp = ueConfig.Boost阻挡面转速第二段比例;
		SoarBoostAccel = ueConfig.Boost加速度;
		SoarSplineMinSpeed = ueConfig.风道最小速度;
		SoarSplineAccel = ueConfig.风道最大加速度;
		SoarSplineRotateAngleSpeedWithoutInput = ueConfig.风道无输入面向修正速度;
		SoarSplineRotateAngleSpeedWithInput = ueConfig.风道有输入面向修正速度;
		SoarSplineRotateLerp = ueConfig.风道转向第二段比例;
		SoarSplinePushCenterDistMin = ueConfig.风道中线拉回最小速对应距离;
		SoarSplinePushCenterDistMax = ueConfig.风道中线拉回最大速对应距离;
		SoarSplinePushCenterSpeedMin = ueConfig.风道中线拉回最小速度;
		SoarSplinePushCenterSpeedMax = ueConfig.风道中线拉回最大速度;
		SoarSplineInputAngle = ueConfig.风道输入对应偏转;
		SoarSplineInputAngleCos = (float)Math.Cos(SoarSplineInputAngle * ((float)Math.PI / 180f));
		SoarSplineInputAngleSin = (float)Math.Sin(SoarSplineInputAngle * ((float)Math.PI / 180f));
		SoarSplineInputDirectMinX = (float)Math.Sin(SoarPitchMin * ((float)Math.PI / 180f));
		SoarAirFriction = ueConfig.空气阻力;
		SoarGravityValue = ueConfig.重力加速度;
		SoarMaxSpeed = ueConfig.最大速度;
		SoarHitWallExitTimeLength = ueConfig.撞墙结束时间;
		DebugDraw = GlobalData.IsPlayInEditor && ueConfig.DebugDraw;
	}

	public static void CreateStaticDefaultValue()
	{
		SoarConfigBaseInternal = null;
	}

	public static void ResetStaticDefaultValue()
	{
		SoarConfigBaseInternal = null;
	}
}
