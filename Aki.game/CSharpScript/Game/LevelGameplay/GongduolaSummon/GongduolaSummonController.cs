using System;
using AkiClient.Game.Aki.Data.Level.SummonGongduola;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.GongduolaSummon;

[Controller(0)]
public class GongduolaSummonController : ControllerBase
{
	private UAnimMontage? CacheSummonAm;

	private UAnimMontage? CacheCancelSummonAm;

	private BaseActorComponent? CacheActorComponent;

	private VehicleAnimationComponent? CacheVehicleAnimationComponent;

	private VehicleMoveComponent? CacheVehicleMoveComponent;

	private UeSkeletalTickManageComponent? CacheUeSkeletalTickManagerComp;

	private BaseTagComponent? CacheVehicleTagComp;

	private static GongduolaSummonController? _Instance;

	public static GongduolaSummonController Instance => _Instance;

	public void PlaySummonAnim(Entity entity)
	{
		GongduolaSummonModel.Instance.SummonedActorComp = entity.GetComponent<BaseActorComponent>();
		TTimerAction val2 = default;
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(GongduolaSummonModel.Instance.SummonAmPath, (Action<UAnimMontage, string>)((UAnimMontage? am, string _) =>
		{
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Expected Obj, but got Unknown
			//IL_0223: Expected Obj, but got Unknown
			if (am == null)
			{
				Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 加载召唤动画失败", new ReadOnlySpan<(string, object)>(("Path", (object)GongduolaSummonModel.Instance.SummonAmPath)));
			}
			else
			{
				StartLookAtGongduola();
				CacheSummonAm = am;
				CacheVehicleAnimationComponent = entity.GetComponent<VehicleAnimationComponent>();
				if (CacheVehicleAnimationComponent == null)
				{
					Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到VehicleAnimationComponent", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					CacheVehicleMoveComponent = entity.GetComponent<VehicleMoveComponent>();
					if (CacheVehicleMoveComponent == null)
					{
						Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到VehicleMoveComponent", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						CacheUeSkeletalTickManagerComp = entity.GetComponent<UeSkeletalTickManageComponent>();
						if (CacheUeSkeletalTickManagerComp == null)
						{
							Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到UeSkeletalTickManageComponent", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							CacheVehicleTagComp = entity.GetComponent<BaseTagComponent>();
							if (CacheVehicleTagComp == null)
							{
								Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到BaseTagComponent", default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								CacheVehicleAnimationComponent.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.SpecialAction, enableAutoCancel: false);
								CacheUeSkeletalTickManagerComp.StartForceDisableAnimDelay(EForceDisableAnimDelayReason.GongduolaSummon);
								CacheVehicleAnimationComponent.Play(CacheSummonAm, OnSummonAnimEnd);
								Log.Instance.Info((ELogModule)267, (ELogAuthor)32, "[CHTest] PlaySummonAnim", default(ReadOnlySpan<(string, object)>));
								if (!CacheVehicleTagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止交互"]))
								{
									CacheVehicleTagComp.AddTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止交互"]);
								}
								TimerSystemInstance instance = TimerSystem.Instance;
								TTimerAction val = val2;
								if (val == null)
								{
									val2 = (float num) =>
									{
										CreatureController.Instance.SetEntityEnable(entity, enable: true, "GongduolaSummonController.PlaySummonAnim", sync: true);
										CacheVehicleMoveComponent.IsSummoningPerform = true;
										CacheVehicleMoveComponent?.EnableUeMovementTick("GongduolaSummonController.PlaySummonAnim");
									};
									TTimerAction val3 = val2;
									val2 = val2;
									val = val3;
								}
								instance.Delay(val, 100f, (Stat)null, (string)null, true, 1f);
							}
						}
					}
				}
			}
		}), 100, "js_undefined");
	}

	public void PlayCancelSummonAnim(Entity entity, Vector newLoc, Rotator newRot, Vector newGravityDir)
	{
		ResourceSystem.Instance.LoadAsync<UAnimMontage>(GongduolaSummonModel.Instance.CancelSummonAmPath, (Action<UAnimMontage, string>)((UAnimMontage? am, string _) =>
		{
			if (am == null)
			{
				Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 加载召唤动画失败", new ReadOnlySpan<(string, object)>(("Path", (object)GongduolaSummonModel.Instance.SummonAmPath)));
			}
			else
			{
				CacheCancelSummonAm = am;
				GongduolaSummonModel.Instance.SummonLocation = newLoc;
				GongduolaSummonModel.Instance.SummonRotation = newRot;
				GongduolaSummonModel.Instance.SummonGravityDir = newGravityDir;
				CacheVehicleAnimationComponent = entity.GetComponent<VehicleAnimationComponent>();
				if (CacheVehicleAnimationComponent == null)
				{
					Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到VehicleAnimationComponent", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					CacheVehicleMoveComponent = entity.GetComponent<VehicleMoveComponent>();
					if (CacheVehicleMoveComponent == null)
					{
						Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到VehicleMoveComponent", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						CacheActorComponent = entity.GetComponent<BaseActorComponent>();
						if (CacheActorComponent == null)
						{
							Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到BaseActorComponent", default(ReadOnlySpan<(string, object)>));
						}
						else
						{
							CacheUeSkeletalTickManagerComp = entity.GetComponent<UeSkeletalTickManageComponent>();
							if (CacheUeSkeletalTickManagerComp == null)
							{
								Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到UeSkeletalTickManageComponent", default(ReadOnlySpan<(string, object)>));
							}
							else
							{
								CacheVehicleTagComp = entity.GetComponent<BaseTagComponent>();
								if (CacheVehicleTagComp == null)
								{
									Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到BaseTagComponent", default(ReadOnlySpan<(string, object)>));
								}
								else
								{
									CacheVehicleMoveComponent.IsSummoningPerform = true;
									CacheUeSkeletalTickManagerComp.StartForceDisableAnimDelay(EForceDisableAnimDelayReason.GongduolaSummon);
									CacheVehicleAnimationComponent.StartForceDisableAnimOptimization(EForceDisableAnimOptimization.SpecialAction, enableAutoCancel: false);
									CacheVehicleMoveComponent?.EnableUeMovementTick("GongduolaSummonController.PlaySummonAnim");
									CacheVehicleAnimationComponent.Play(CacheCancelSummonAm, OnCancelSummonAnimEnd);
									if (!CacheVehicleTagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止交互"]))
									{
										CacheVehicleTagComp.AddTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止交互"]);
									}
									Log.Instance.Info((ELogModule)267, (ELogAuthor)32, "[CHTest] PlayCancelSummonAnim", default(ReadOnlySpan<(string, object)>));
								}
							}
						}
					}
				}
			}
		}), 100, "js_undefined");
	}

	public void StopCancelSummonAnim(Entity entity)
	{
		VehicleAnimationComponent component = entity.GetComponent<VehicleAnimationComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)32, "[GongduolaSummonController.PlaySummonAnim] 未找到VehicleAnimationComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		component.StopMontage();
		component.StopModelBuffer();
	}

	private void OnSummonAnimEnd(UAnimMontage? montage, bool interrupted)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Montage", montage);
		buffer[1] = ("interrupted", interrupted);
		instance.Info((ELogModule)4, (ELogAuthor)32, "[ChTest]OnSummonAnimEnd", (ReadOnlySpan<(string, object)>)buffer);
		if (montage == CacheSummonAm)
		{
			CacheVehicleAnimationComponent.RemoveOnMontageEnded(OnSummonAnimEnd);
			BaseTagComponent? cacheVehicleTagComp = CacheVehicleTagComp;
			if (cacheVehicleTagComp != null && cacheVehicleTagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止交互"]))
			{
				CacheVehicleTagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.贡多拉.逻辑.禁止交互"]);
			}
			OnAnimEnd();
		}
	}

	private void OnCancelSummonAnimEnd(UAnimMontage? montage, bool interrupted)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Montage", montage);
		buffer[1] = ("interrupted", interrupted);
		instance.Info((ELogModule)4, (ELogAuthor)32, "[ChTest]OnCancelSummonAnimEnd", (ReadOnlySpan<(string, object)>)buffer);
		if (montage == CacheCancelSummonAm)
		{
			CacheVehicleAnimationComponent.RemoveOnMontageEnded(OnCancelSummonAnimEnd);
			OnAnimEnd();
		}
	}

	private void OnAnimEnd()
	{
		CacheVehicleMoveComponent.IsSummoningPerform = false;
		CacheUeSkeletalTickManagerComp?.CancelForceDisableAnimDelay(EForceDisableAnimDelayReason.GongduolaSummon);
		CacheVehicleAnimationComponent?.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.SpecialAction);
	}

	private void StartLookAtGongduola()
	{
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		BP_SummonGongduolaConfig_C config = GongduolaSummonModel.Instance.SummonConfig;
		if (config == null)
		{
			Log.Instance.Error((ELogModule)267, (ELogAuthor)32, "[GongduolaSummonController.StartLookAtGongduola] 未找到召唤配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseActorComponent summonedActorComp = GongduolaSummonModel.Instance.SummonedActorComp;
		if (summonedActorComp == null || !((EntityComponent)summonedActorComp).Valid)
		{
			Log.Instance.Error((ELogModule)267, (ELogAuthor)32, "[GongduolaSummonController.StartLookAtGongduola] 未找到GongduolaActorComp", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (config.BanInput)
		{
			GeneralLogicTreeModel.Instance.DisableInput = true;
			EventSystem.Instance.Emit(EEventName.ForceReleaseInput, GongduolaSummonModel.Instance.BanInputReason);
			InputDistributeController.Instance.RefreshInputTag();
			Log.Instance.Info((ELogModule)267, (ELogAuthor)32, "[StartLookAtGongduola] StartLookAtGongduola BanInput", default(ReadOnlySpan<(string, object)>));
		}
		Vector val = Vector.Create((IVector)(object)summonedActorComp.ActorLocationProxy);
		val.Set(val.X, val.Y, val.Z + (double)config.OffsetZ);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ApplyCameraGuide(val, config.FadeInTime, config.StayTime, config.FadeOutTime, config.LockCamera, null, null);
		float num = config.FadeInTime + config.StayTime + config.FadeOutTime;
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (config.BanInput)
			{
				GeneralLogicTreeModel.Instance.DisableInput = false;
				InputDistributeController.Instance.RefreshInputTag();
				Log.Instance.Info((ELogModule)267, (ELogAuthor)32, "[StartLookAtGongduola] StartLookAtGongduola StopBanInput", default(ReadOnlySpan<(string, object)>));
			}
		}), (float)(int)(num * 1000f), (Stat)null, (string)null, true, 1f);
	}

	public static GongduolaSummonController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new GongduolaSummonController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GongduolaSummonController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
