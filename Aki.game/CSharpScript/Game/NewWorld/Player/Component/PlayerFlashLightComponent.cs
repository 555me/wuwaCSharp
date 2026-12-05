using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Player.Component;

public class PlayerFlashLightComponent : EntityComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitFlashLightParams_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlayerFlashLightComponent _003C_003E4__this;

		public FlashLightConfig config;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlayerFlashLightComponent playerFlashLightComponent = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (SceneTeamModel.Instance.LoadTeamPromise == null)
					{
						goto IL_0086;
					}
					val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitFlashLightParams_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_0086;
				IL_0086:
				if (playerFlashLightComponent.IsEnabled)
				{
					AActor val2 = ActorSystem.Instance.Get(ASpotLight.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
					ASpotLight val3 = (ASpotLight)(object)((val2 is ASpotLight) ? val2 : null);
					((USceneComponent)val3.SpotLightComponent).SetMobility((EComponentMobility)2);
					((ULightComponent)val3.SpotLightComponent).SetIntensity(config.Intensity);
					((ULocalLightComponent)val3.SpotLightComponent).SetAttenuationRadius(config.AttenuationRadius);
					val3.SpotLightComponent.SetInnerConeAngle(config.InnerConeAngle);
					val3.SpotLightComponent.SetOuterConeAngle(config.OuterConeAngle);
					((ULightComponent)val3.SpotLightComponent).SetSpecularScale(config.SpecularScale);
					((UPointLightComponent)val3.SpotLightComponent).SetLightFalloffExponent(config.LightFalloffExponent);
					((ULightComponent)val3.SpotLightComponent).SetVolumetricScatteringIntensity(config.VolumetricScatteringIntensity);
					((ULightComponent)val3.SpotLightComponent).SetLightColor(config.LightColor, true);
					((ULightComponent)val3.SpotLightComponent).SetToonPointLightFallOff(config.ToonPointLightFallOff);
					((ULightComponent)val3.SpotLightComponent).SetToonDistanceBlendIntensity(config.ToonDistanceBlendIntensity);
					((ULightComponent)val3.SpotLightComponent).SetToonIntensity(config.ToonIntensity);
					((ULightComponent)val3.SpotLightComponent).SetLightToonColor(config.LightToonColor, true);
					((ULightComponent)val3.SpotLightComponent).SetToonShadowColorIntensity(config.ToonShadowColorIntensity);
					((ULightComponent)val3.SpotLightComponent).SetToonRealTimeShadowIntensity(config.ToonRealTimeShadowIntensity);
					((ULightComponent)val3.SpotLightComponent).SetToonLightingPriority(config.ToonLightingPriority);
					((ULightComponent)val3.SpotLightComponent).SetIESTexture(config.IESTexture);
					((ULightComponent)val3.SpotLightComponent).SetLightQualityType((ELightQualityType)3);
					playerFlashLightComponent.Config = config;
					playerFlashLightComponent.LastPitchRad = 360f;
					playerFlashLightComponent.FlashLightActor = (AActor?)(object)val3;
					playerFlashLightComponent.UpdateFlashLightTransform(0f);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string FLASH_LIGHT_CONFIG_PATH = "/Game/Aki/Character/Role/Common/Data/DA/DA_FlashLightCommon.DA_FlashLightCommon";

	private const float INVALID_PITCH_RAD = 360f;

	protected PlayerTagComponent? TagComp;

	private int? DisableKey;

	private ITagTask? SwitchFlashLight;

	protected FlashLightConfig? Config;

	protected AActor? FlashLightActor;

	protected bool IsEnabled;

	protected float LastPitchRad = 360f;

	protected Vector TmpVector1 = Vector.Create();

	protected Vector TmpVector2 = Vector.Create();

	protected Rotator TmpRotator = Rotator.Create();

	protected Transform TmpTrans1 = Transform.Create();

	protected Transform TmpTrans2 = Transform.Create();

	protected Quat TmpQuat1 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		TagComp = ((EntityComponent)this).Entity.CheckGetComponent<PlayerTagComponent>();
		DisableKey = ((EntityComponent)this).Disable("OnStart");
		SwitchFlashLight = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.启动手电筒"], (int tagId, bool tagExists) =>
		{
			EnableFlashLight(tagExists);
		});
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (IsEnabled)
		{
			UpdateFlashLightTransform(delta * 0.001f);
		}
	}

	protected override bool OnEnd()
	{
		SwitchFlashLight?.EndTask();
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override void OnEnable()
	{
		EnableFlashLight(enable: true);
	}

	protected override void OnDisable(string reason)
	{
		EnableFlashLight(enable: false);
	}

	protected void EnableFlashLight(bool enable)
	{
		if (IsEnabled != enable)
		{
			IsEnabled = enable;
			if (enable && DisableKey.HasValue)
			{
				LoadAndInitFlashLightActor();
				((EntityComponent)this).Enable(DisableKey, "EnableFlashLight");
				DisableKey = null;
			}
			else if (!enable && !DisableKey.HasValue)
			{
				ActorSystem.Instance.Put("DisableFlashLight", FlashLightActor, (TClearFunction)null);
				FlashLightActor = null;
				DisableKey = ((EntityComponent)this).Disable("DisableFlashLight");
			}
		}
	}

	protected void LoadAndInitFlashLightActor()
	{
		ResourceSystem.Instance.LoadTypeAsync("BP_FlashLightConfig_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_FlashLightConfig_C>("/Game/Aki/Character/Role/Common/Data/DA/DA_FlashLightCommon.DA_FlashLightCommon", (Action<BP_FlashLightConfig_C, string>)((BP_FlashLightConfig_C? asset, string _) =>
			{
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				if (asset != null && ((UnrealObject)asset).IsValid() && IsEnabled)
				{
					FlashLightConfig flashLightConfig = new FlashLightConfig();
					flashLightConfig.Init(asset);
					if (flashLightConfig.IsValid())
					{
						UniTaskExtensions.Forget(InitFlashLightParams(flashLightConfig));
					}
				}
			}), 100, "js_undefined");
		}), "js_undefined");
	}

	[AsyncStateMachine(typeof(_003CInitFlashLightParams_003Ed__23))]
	protected UniTask InitFlashLightParams(FlashLightConfig config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFlashLightParams_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFlashLightParams_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void UpdateFlashLightTransform(float deltaSecond)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return;
		}
		FlashLightConfig? config = Config;
		if (config == null || !config.IsValid())
		{
			return;
		}
		AActor? flashLightActor = FlashLightActor;
		if (flashLightActor == null || !((UnrealObject)flashLightActor).IsValid())
		{
			return;
		}
		BaseActorComponent component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		Transform tmpTrans = TmpTrans1;
		FTransformDouble actorTransform = component.ActorTransform;
		tmpTrans.FromUeTransform(ref actorTransform);
		Config.RelativeTrans.ComposeTransforms(TmpTrans1, TmpTrans2);
		TmpTrans1.Reset();
		TmpTrans1.SetLocation((IVector)(object)TmpTrans2.GetLocation());
		TmpVector1.DeepCopy(component.ActorForwardProxy);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(component, TmpVector1);
		GravityUtils.Instance.GetBaseQuatInGravityForActor(component, TmpQuat1);
		TmpQuat1.Inverse(TmpQuat2);
		TmpQuat2.RotateVector(TmpVector1, TmpVector2);
		TmpVector2.GetSafeNormal(TmpVector1, 9.99999993922529E-09);
		double num = TmpVector1.HeadingAngle();
		double num2 = Math.PI / 2.0;
		if (Config.IsUseCameraPitch)
		{
			CameraController.Instance.GetCameraRotation(TmpRotator);
			TmpRotator.Vector(TmpVector1);
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(component, TmpVector1);
			double num3 = Math.Acos(MathUtils.Instance.Clamp(znInGravityForActor, -1.0, 1.0));
			num2 = num3;
			if (Config.IsUsePitchLerp && LastPitchRad != 360f && deltaSecond > 0f)
			{
				double num4 = Math.Abs(num3 - (double)LastPitchRad) * 57.295780181884766;
				float lerpDegAlpha = Config.GetLerpDegAlpha((float)MathUtils.Instance.Clamp(num4 / (double)Config.LerpBeginDeg, 0.0, 1.0));
				float num5 = MathUtils.Instance.Lerp(Config.MinTurnSpeed, Config.MaxTurnSpeed, lerpDegAlpha) * ((float)Math.PI / 180f);
				num2 = MathUtils.Instance.InterpConstantTo((double)LastPitchRad, num3, (double)deltaSecond, (double)num5);
			}
		}
		double num6 = Math.Cos(num) * Math.Sin(num2);
		double num7 = Math.Sin(num) * Math.Sin(num2);
		double num8 = Math.Cos(num2);
		TmpVector1.Set(num6, num7, num8);
		TmpVector1.Rotation((IRotator)(object)TmpRotator);
		TmpQuat1.Multiply(TmpRotator.Quaternion((Quat)null), TmpQuat2);
		TmpTrans1.SetRotation((IQuat)(object)TmpQuat2);
		AActor? flashLightActor2 = FlashLightActor;
		actorTransform = TmpTrans1.ToUeTransform();
		ActorExtensions.D_K2_SetActorTransform(flashLightActor2, ref actorTransform, false, (FHitResult)null, false);
		LastPitchRad = (float)num2;
	}

	protected void OnClearWorld()
	{
		if (IsEnabled && FlashLightActor != null)
		{
			ActorSystem.Instance.Put("FlashLightComp.OnClearWorld", FlashLightActor, (TClearFunction)null);
			FlashLightActor = null;
		}
	}

	protected void OnWorldDone()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (IsEnabled)
		{
			if (FlashLightActor != null)
			{
				ActorSystem.Instance.Put("FlashLightComp.OnWorldDone", FlashLightActor, (TClearFunction)null);
				FlashLightActor = null;
			}
			UniTaskExtensions.Forget(InitFlashLightParams(Config));
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerFlashLightComponent playerFlashLightComponent = (PlayerFlashLightComponent)(object)componentTemplate;
		if (playerFlashLightComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		DisableKey = playerFlashLightComponent.DisableKey;
		if (playerFlashLightComponent.SwitchFlashLight == null)
		{
			SwitchFlashLight = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SwitchFlashLight), "SwitchFlashLight"))
		{
			return false;
		}
		if (playerFlashLightComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (playerFlashLightComponent.FlashLightActor == null)
		{
			FlashLightActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FlashLightActor), "FlashLightActor"))
		{
			return false;
		}
		IsEnabled = playerFlashLightComponent.IsEnabled;
		LastPitchRad = playerFlashLightComponent.LastPitchRad;
		if (playerFlashLightComponent.TmpVector1 == null)
		{
			TmpVector1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector1), "TmpVector1"))
		{
			return false;
		}
		if (playerFlashLightComponent.TmpVector2 == null)
		{
			TmpVector2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (playerFlashLightComponent.TmpRotator == null)
		{
			TmpRotator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (playerFlashLightComponent.TmpTrans1 == null)
		{
			TmpTrans1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTrans1), "TmpTrans1"))
		{
			return false;
		}
		if (playerFlashLightComponent.TmpTrans2 == null)
		{
			TmpTrans2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTrans2), "TmpTrans2"))
		{
			return false;
		}
		if (playerFlashLightComponent.TmpQuat1 == null)
		{
			TmpQuat1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat1), "TmpQuat1"))
		{
			return false;
		}
		if (playerFlashLightComponent.TmpQuat2 == null)
		{
			TmpQuat2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat2), "TmpQuat2"))
		{
			return false;
		}
		return true;
	}
}
