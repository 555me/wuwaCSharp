using System;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Common;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class PostProcessBridgeComponent : EntityComponent
{
	private const int DEFAULT_PRIORITY = 10;

	private const int TICK_TIME = 1000;

	private bool IsInit;

	private bool IsEnabled;

	private string? WeatherDataAssetPath;

	private string? TodDataAssetPath;

	private UKuroWeatherDataAsset? WeatherDataAsset;

	private UKuroTODData? TodDataAsset;

	private RangeComponent? RangeComponent;

	private UKuroPostProcessComponent? KuroPostProcessComponent;

	private AActor? Actor;

	private bool ActiveByTriggerComponent = true;

	private ISkyboxTrigger? TriggerMode;

	private float? TriggerDistanceSquared;

	private float TickTime;

	private bool InTrigger;

	private float ChangeSpeed = 0.001f;

	private float Priority = 10f;

	private float TargetBlendWeight;

	private float CurBlendWeight;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedForceTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Invalid comparison between Unknown and I4
		object? param = args.GetP1<CreateEntityData>().GetParam<PostProcessBridgeComponent>();
		SkyboxComponent val = (SkyboxComponent)((param is SkyboxComponent) ? param : null);
		int? skyboxSetting = val.SkyboxSetting;
		if (skyboxSetting.HasValue && skyboxSetting.GetValueOrDefault() != 0)
		{
			Nullable config = ConfigSkyboxById.GetConfig(val.SkyboxSetting.Value, true);
			if (config.HasValue)
			{
				Skybox value = config.Value;
				WeatherDataAssetPath = value.StaticSkybox;
				value = config.Value;
				TodDataAssetPath = value.DynamicSkybox;
			}
		}
		else
		{
			WeatherDataAssetPath = val.WeatherDataAsset;
			TodDataAssetPath = val.PPTODDataAsset;
		}
		if (val.FadeTime.HasValue && val.FadeTime > 0f)
		{
			ChangeSpeed = (1f / (val.FadeTime * (float)TimeUtil.Instance.InverseMillisecond)).Value;
		}
		else
		{
			ChangeSpeed = 0f;
		}
		Priority = ((val.Priority != 0f) ? val.Priority.Value : 10f);
		ActiveByTriggerComponent = val.TriggerMode == null;
		TriggerMode = val.TriggerMode;
		ISkyboxTrigger triggerMode = val.TriggerMode;
		if (triggerMode != null && (int)triggerMode.Type == 0)
		{
			ISkyboxTrigger triggerMode2 = val.TriggerMode;
			ISkyboxDistanceTrigger val2 = (ISkyboxDistanceTrigger)(object)((triggerMode2 is ISkyboxDistanceTrigger) ? triggerMode2 : null);
			TriggerDistanceSquared = val2.Distance * val2.Distance;
		}
		else
		{
			TriggerDistanceSquared = 0f;
		}
		TickTime = 0f;
		InTrigger = false;
		return true;
	}

	protected override bool OnStart()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>().Owner;
		if (owner != null && ((UnrealObject)owner).IsValid())
		{
			Actor = owner;
			UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroPostProcessComponent.StaticClass()));
			KuroPostProcessComponent = (UKuroPostProcessComponent?)(object)((componentByClass is UKuroPostProcessComponent) ? componentByClass : null);
			UKuroPostProcessComponent? kuroPostProcessComponent = KuroPostProcessComponent;
			if (kuroPostProcessComponent == null || !((UnrealObject)kuroPostProcessComponent).IsValid())
			{
				UActorComponent val = owner.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroPostProcessComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
				KuroPostProcessComponent = (UKuroPostProcessComponent?)(object)((val is UKuroPostProcessComponent) ? val : null);
			}
			((UPostProcessComponent)KuroPostProcessComponent).bUnbound = true;
			((UPostProcessComponent)KuroPostProcessComponent).BlendWeight = CurBlendWeight;
			UpdatePostProcessComponentEnable();
			if (ActiveByTriggerComponent)
			{
				RangeComponent = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
				if (!(EntityComponent)(object)RangeComponent)
				{
					IsInit = false;
					Log.Instance.Error((ELogModule)9, (ELogAuthor)17, "氛围组件初始化失败，缺少RangeComponent", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				RangeComponent.AddOnPlayerOverlapCallback(OnPlayerTrigger);
			}
			IsInit = true;
			EnableComponent();
			if (!string.IsNullOrEmpty(WeatherDataAssetPath))
			{
				ResourceSystem.Instance.LoadAsync<UKuroWeatherDataAsset>(WeatherDataAssetPath, (Action<UKuroWeatherDataAsset, string>)((UKuroWeatherDataAsset? dataAsset, string _) =>
				{
					if (dataAsset != null && ((UnrealObject)dataAsset).IsValid())
					{
						WeatherDataAsset = dataAsset;
						KuroPostProcessComponent.WeatherDataAsset = WeatherDataAsset;
						((UPostProcessComponent)KuroPostProcessComponent).SetPriority(Priority);
					}
				}), 100, "js_undefined");
				return true;
			}
			if (!string.IsNullOrEmpty(TodDataAssetPath))
			{
				ResourceSystem.Instance.LoadAsync<UKuroTODData>(TodDataAssetPath, (Action<UKuroTODData, string>)((UKuroTODData? dataAsset, string _) =>
				{
					if (dataAsset != null && ((UnrealObject)dataAsset).IsValid())
					{
						TodDataAsset = dataAsset;
						KuroPostProcessComponent.PPTODDataAsset = TodDataAsset;
						((UPostProcessComponent)KuroPostProcessComponent).SetPriority(Priority);
					}
				}), 100, "js_undefined");
				return true;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("WeatherDataAssetPath", WeatherDataAssetPath);
			buffer[1] = ("TodDataAssetPath", TodDataAssetPath);
			instance.Error((ELogModule)9, (ELogAuthor)17, "氛围组件初始化失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Log.Instance.Error((ELogModule)9, (ELogAuthor)17, "氛围组件初始化失败, actor为空", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private void OnPlayerTrigger(bool isEnter)
	{
		if (isEnter)
		{
			OnTriggerEnter();
		}
		else
		{
			OnTriggerExit();
		}
	}

	public void OnTriggerEnter()
	{
		if (IsInit && IsEnabled)
		{
			InTrigger = true;
			SetTargetBlendWeight(1f);
		}
	}

	public void OnTriggerExit()
	{
		if (IsInit && IsEnabled)
		{
			InTrigger = false;
			SetTargetBlendWeight(0f);
		}
	}

	public void SetTargetBlendWeight(float blendWeight, bool immediately = false)
	{
		if (IsInit)
		{
			TargetBlendWeight = blendWeight;
			if (immediately || ChangeSpeed == 0f)
			{
				CurBlendWeight = blendWeight;
				((UPostProcessComponent)KuroPostProcessComponent).BlendWeight = CurBlendWeight;
				UpdatePostProcessComponentEnable();
			}
		}
	}

	public void EnableComponent()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		if (!IsInit)
		{
			return;
		}
		IsEnabled = true;
		TickTime = 1000f;
		InTrigger = false;
		if (ActiveByTriggerComponent)
		{
			if (RangeComponent.IsOverlappingPlayer())
			{
				OnTriggerEnter();
			}
			return;
		}
		ISkyboxTrigger? triggerMode = TriggerMode;
		if (triggerMode != null && (int)triggerMode.Type == 1)
		{
			OnTriggerEnter();
		}
	}

	public void DisableComponent()
	{
		if (IsInit)
		{
			IsEnabled = false;
			SetTargetBlendWeight(0f);
		}
	}

	protected override void OnActivate()
	{
		if (!Info.Instance.EnableForceTick && ((EntityComponent)this).Active)
		{
			ComponentForceTickController.Instance.RegisterTick((EntityComponent)(object)this, ForceTickInternal);
		}
	}

	protected override void OnEnable()
	{
		if (!Info.Instance.EnableForceTick)
		{
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null && entity.IsInit)
			{
				ComponentForceTickController.Instance.RegisterTick((EntityComponent)(object)this, ForceTickInternal);
			}
		}
	}

	protected override void OnDisable(string reason)
	{
		if (!Info.Instance.EnableForceTick)
		{
			ComponentForceTickController.Instance.UnregisterTick((EntityComponent)(object)this);
		}
	}

	protected override void OnForceTick(float delta)
	{
		ForceTickInternal(delta);
	}

	private void ForceTickInternal(float delta)
	{
		if (!IsInit)
		{
			return;
		}
		if (TriggerDistanceSquared > 0f)
		{
			CheckInTriggerByTriggerDistance(delta);
		}
		if (!(Math.Abs(CurBlendWeight - TargetBlendWeight) < 1.1754944E-38f))
		{
			if (TargetBlendWeight > CurBlendWeight)
			{
				CurBlendWeight += delta * ChangeSpeed;
				CurBlendWeight = Math.Min(CurBlendWeight, TargetBlendWeight);
			}
			else
			{
				CurBlendWeight -= delta * ChangeSpeed;
				CurBlendWeight = Math.Max(CurBlendWeight, TargetBlendWeight);
			}
			((UPostProcessComponent)KuroPostProcessComponent).BlendWeight = CurBlendWeight;
			UpdatePostProcessComponentEnable();
		}
	}

	private void CheckInTriggerByTriggerDistance(float delta)
	{
		TickTime += delta;
		if (TickTime < 1000f)
		{
			return;
		}
		TickTime = 0f;
		AActor myRoleTrigger = RoleTriggerController.Instance.GetMyRoleTrigger();
		if (myRoleTrigger == null || !((UnrealObject)myRoleTrigger).IsValid())
		{
			return;
		}
		AActor? actor = Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		bool flag = myRoleTrigger.GetSquaredDistanceTo(Actor) < TriggerDistanceSquared;
		if (!InTrigger)
		{
			if (flag)
			{
				OnTriggerEnter();
			}
		}
		else if (!flag)
		{
			OnTriggerExit();
		}
	}

	private void UpdatePostProcessComponentEnable()
	{
		((UPostProcessComponent)KuroPostProcessComponent).bEnabled = CurBlendWeight > 0f;
	}

	protected override bool OnEnd()
	{
		if (RangeComponent != null)
		{
			RangeComponent.RemoveOnPlayerOverlapCallback(OnPlayerTrigger);
			RangeComponent = null;
		}
		IsInit = false;
		if (!Info.Instance.EnableForceTick)
		{
			ComponentForceTickController.Instance.UnregisterTick((EntityComponent)(object)this);
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PostProcessBridgeComponent postProcessBridgeComponent = (PostProcessBridgeComponent)(object)componentTemplate;
		IsInit = postProcessBridgeComponent.IsInit;
		IsEnabled = postProcessBridgeComponent.IsEnabled;
		WeatherDataAssetPath = postProcessBridgeComponent.WeatherDataAssetPath;
		TodDataAssetPath = postProcessBridgeComponent.TodDataAssetPath;
		if (postProcessBridgeComponent.WeatherDataAsset == null)
		{
			WeatherDataAsset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeatherDataAsset), "WeatherDataAsset"))
		{
			return false;
		}
		if (postProcessBridgeComponent.TodDataAsset == null)
		{
			TodDataAsset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TodDataAsset), "TodDataAsset"))
		{
			return false;
		}
		if (postProcessBridgeComponent.RangeComponent == null)
		{
			RangeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComponent), "RangeComponent"))
		{
			return false;
		}
		if (postProcessBridgeComponent.KuroPostProcessComponent == null)
		{
			KuroPostProcessComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KuroPostProcessComponent), "KuroPostProcessComponent"))
		{
			return false;
		}
		if (postProcessBridgeComponent.Actor == null)
		{
			Actor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Actor), "Actor"))
		{
			return false;
		}
		ActiveByTriggerComponent = postProcessBridgeComponent.ActiveByTriggerComponent;
		if (postProcessBridgeComponent.TriggerMode == null)
		{
			TriggerMode = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TriggerMode), "TriggerMode"))
		{
			return false;
		}
		TriggerDistanceSquared = postProcessBridgeComponent.TriggerDistanceSquared;
		TickTime = postProcessBridgeComponent.TickTime;
		InTrigger = postProcessBridgeComponent.InTrigger;
		ChangeSpeed = postProcessBridgeComponent.ChangeSpeed;
		Priority = postProcessBridgeComponent.Priority;
		TargetBlendWeight = postProcessBridgeComponent.TargetBlendWeight;
		CurBlendWeight = postProcessBridgeComponent.CurBlendWeight;
		return true;
	}
}
