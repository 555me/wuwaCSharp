using System;
using CSharpScript.Game.Camera;
using UnrealEngine;

public class BulletLogicShakeCameraController : BulletLogicController<LogicDataShakeScreen, object>
{
	private readonly BulletActorComponent ActorComp;

	private bool Started;

	private float MsTimeCounter;

	private int Counter;

	private readonly int CountMax;

	private readonly float MsInterval;

	private UClass? ShakeClass;

	public BulletLogicShakeCameraController(LogicDataShakeScreen param, Entity bullet)
		: base(param, bullet)
	{
		NeedTick = true;
		ActorComp = bullet.GetComponent<BulletActorComponent>();
		CountMax = (int)param.Count;
		MsInterval = param.Interval * (float)TimeUtil.Instance.InverseMillisecond;
		if (CharacterUtils.CanCharacterMonsterOrSummonedDisplayEffect(Bullet.GetBulletInfo().AttackerHandle))
		{
			ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)LogicController.Shake).ToAssetPathName(), (Action<UClass, string>)((UClass? shakeClass, string path) =>
			{
				ShakeClass = shakeClass;
			}), 100, "js_undefined");
		}
	}

	protected override void Update(float deltaTime)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!Started || Counter >= CountMax)
		{
			return;
		}
		if (MsTimeCounter < MsInterval)
		{
			MsTimeCounter += deltaTime;
		}
		else if (ShakeClass != null)
		{
			MsTimeCounter = 0f;
			Counter++;
			if (CheckAiControlEffective())
			{
				CameraController.Instance.PlayWorldCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(ShakeClass), ActorComp.ActorLocation, LogicController.InnerRadius, LogicController.OuterRadius, LogicController.Falloff, LogicController.OrientShakeTowardsEpicenter);
			}
		}
	}

	private bool CheckAiControlEffective()
	{
		if (LogicController.AiControlEffective)
		{
			return true;
		}
		return !CameraUtility.CheckIsAiControlRole((Entity?)(object)Bullet.GetBulletInfo().AttackerHandle?.Entity);
	}

	public override void BulletLogicAction(object? param = null)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (ShakeClass != null)
		{
			Started = true;
			MsTimeCounter = 0f;
			Counter = 1;
			if (CheckAiControlEffective())
			{
				CameraController.Instance.PlayWorldCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(ShakeClass), ActorComp.ActorLocation, LogicController.InnerRadius, LogicController.OuterRadius, LogicController.Falloff, LogicController.OrientShakeTowardsEpicenter);
			}
		}
	}
}
