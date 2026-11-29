using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Vehicle.Motor;
using AkiClient.Game.Aki.Character.Vehicle.Motor.Data;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleConfigComponent : EntityComponent
{
	public class MotorConfigParams
	{
		private bool Activated;

		private readonly List<int> Tags = new List<int>();

		private readonly TArray<int> VarInt = new TArray<int>();

		public FName Name;

		private readonly SMotorConfigs Config;

		private readonly VehicleTagComponent TagComp;

		private readonly UKuroConfigHelper MotorConfigHelper;

		public static void ConvertVarNames(TArray<TEnumAsByte<EMotorPropertyName>> varNames, TArray<int> @out)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			@out.Empty(true);
			int num = varNames.Num();
			for (int i = 0; i < num; i++)
			{
				@out.Add((int)TEnumAsByte<EMotorPropertyName>.op_Implicit(varNames.Get(i)));
			}
		}

		public MotorConfigParams(FName name, SMotorConfigs config, VehicleTagComponent tagComp, UKuroConfigHelper motorConfigHelper)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			Name = name;
			Config = config;
			TagComp = tagComp;
			MotorConfigHelper = motorConfigHelper;
			TArray<FGameplayTag> gameplayTags = config.ActivateTags.GameplayTags;
			for (int num = gameplayTags.Num() - 1; num >= 0; num--)
			{
				Tags.Add(GameplayTagExtensions.TagId(gameplayTags.Get(num)));
			}
			ConvertVarNames(config.VarNames, VarInt);
		}

		public void TryActivate()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			if (Activated)
			{
				return;
			}
			foreach (int tag in Tags)
			{
				if (!TagComp.HasTag(tag))
				{
					return;
				}
			}
			Activated = true;
			MotorConfigHelper.AddSubConfigByNumber(Name, Config.Priority, ref VarInt, (UObject)(object)Config.Configs);
			Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "MotorConfig AddSubConfig", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
		}

		public void Inactivate()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			if (Activated)
			{
				Activated = false;
				MotorConfigHelper.RemoveSubConfig(Name);
				Log.Instance.Info((ELogModule)85, (ELogAuthor)6, "MotorConfig RemoveSubConfig", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
			}
		}
	}

	[StaticVariableRuleIgnore]
	private static readonly FName baseName = new FName("Base");

	private VehicleTagComponent? TagComp;

	private TsBaseVehicle? MotorActor;

	private UKuroConfigHelper? ConfigHelper;

	private readonly Dictionary<int, List<MotorConfigParams>> TagIdToConfigParams = new Dictionary<int, List<MotorConfigParams>>();

	private bool HasConfigData
	{
		get
		{
			TsBaseVehicle motorActor = MotorActor;
			if (motorActor is BP_Motor_BaseVehicle_C || motorActor is BP_Motor_BaseVehicle_MINI_BugFinder_C || motorActor is BP_Motor_BaseVehicle_Photo_C)
			{
				return true;
			}
			return false;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	private void GetConfigDataByKeyName(FName name, ref SMotorConfigs? config)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		TsBaseVehicle motorActor = MotorActor;
		if (!(motorActor is BP_Motor_BaseVehicle_C bP_Motor_BaseVehicle_C))
		{
			if (!(motorActor is BP_Motor_BaseVehicle_MINI_BugFinder_C bP_Motor_BaseVehicle_MINI_BugFinder_C))
			{
				if (motorActor is BP_Motor_BaseVehicle_Photo_C bP_Motor_BaseVehicle_Photo_C)
				{
					bP_Motor_BaseVehicle_Photo_C.GetConfigDataByKeyName(name, ref config);
				}
			}
			else
			{
				bP_Motor_BaseVehicle_MINI_BugFinder_C.GetConfigDataByKeyName(name, ref config);
			}
		}
		else
		{
			bP_Motor_BaseVehicle_C.GetConfigDataByKeyName(name, ref config);
		}
	}

	protected override bool OnStart()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		TagComp = ((EntityComponent)this).Entity.GetComponent<VehicleTagComponent>();
		if (TagComp == null)
		{
			return false;
		}
		MotorActor = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>()?.Actor;
		if (!HasConfigData)
		{
			return false;
		}
		ConfigHelper = ((AKuroBaseVehicle)MotorActor).VehicleMovementComponent.MotorConfigHelper;
		if (ConfigHelper == null)
		{
			ConfigHelper = new UKuroConfigHelper((UnrealUObject)(object)((AKuroBaseVehicle)MotorActor).VehicleMovementComponent, "MotorConfigHelper", (EObjectFlags)0);
			((AKuroBaseVehicle)MotorActor).VehicleMovementComponent.MotorConfigHelper = ConfigHelper;
		}
		TArray<FName> val = new TArray<FName>();
		UKuroVehicleMovementComponent vehicleMovementComponent = ((AKuroBaseVehicle)MotorActor).VehicleMovementComponent;
		UDataTableFunctionLibrary.GetDataTableRowNames((vehicleMovementComponent != null) ? vehicleMovementComponent.MotorConfigDataTable : null, ref val);
		int num = val.Num();
		TagIdToConfigParams.Clear();
		int key2;
		for (int i = 0; i < num; i++)
		{
			FName val2 = val.Get(i);
			SMotorConfigs config = new SMotorConfigs();
			GetConfigDataByKeyName(val2, ref config);
			if (val2 == baseName)
			{
				ConfigHelper.InitBase((UObject)(object)((AKuroBaseVehicle)MotorActor).VehicleMovementComponent, (UObject)(object)config.Configs);
				continue;
			}
			MotorConfigParams motorConfigParams = new MotorConfigParams(val2, config, TagComp, ConfigHelper);
			TArray<FGameplayTag> gameplayTags = config.ActivateTags.GameplayTags;
			int num2 = gameplayTags.Num();
			for (int j = 0; j < num2; j++)
			{
				FGameplayTag val3 = gameplayTags.Get(j);
				if (!(val3.TagName == FName.op_Implicit("None")))
				{
					List<MotorConfigParams> valueOrDefault = TagIdToConfigParams.GetValueOrDefault(GameplayTagExtensions.TagId(val3));
					if (valueOrDefault != null)
					{
						valueOrDefault.Add(motorConfigParams);
						continue;
					}
					Dictionary<int, List<MotorConfigParams>> tagIdToConfigParams = TagIdToConfigParams;
					int key = GameplayTagExtensions.TagId(val3);
					int num3 = 1;
					List<MotorConfigParams> list = new List<MotorConfigParams>(num3);
					CollectionsMarshal.SetCount(list, num3);
					Span<MotorConfigParams> span = CollectionsMarshal.AsSpan(list);
					key2 = 0;
					span[key2] = motorConfigParams;
					tagIdToConfigParams.Add(key, list);
				}
			}
			motorConfigParams.TryActivate();
		}
		foreach (KeyValuePair<int, List<MotorConfigParams>> tagIdToConfigParam in TagIdToConfigParams)
		{
			tagIdToConfigParam.Deconstruct(out key2, out var _);
			int tagId = key2;
			TagComp.AddTagAddOrRemoveListener(tagId, OnTagChanged);
		}
		if (!(((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>()?.Config?.Asset is BP_MotorConfig_C bP_MotorConfig_C))
		{
			return true;
		}
		UDataTable configDataTable = bP_MotorConfig_C.ConfigDataTable;
		if (configDataTable != null)
		{
			((AKuroBaseVehicle)MotorActor).VehicleMovementComponent.MotorConfigDataTable = configDataTable;
		}
		return true;
	}

	protected override bool OnEnd()
	{
		foreach (var (tagId, _) in TagIdToConfigParams)
		{
			TagComp.RemoveTagAddOrRemoveListener(tagId, OnTagChanged);
		}
		return true;
	}

	private void OnTagChanged(int tagId, bool tagExist)
	{
		if (MotorActor == null)
		{
			return;
		}
		List<MotorConfigParams> valueOrDefault = TagIdToConfigParams.GetValueOrDefault(tagId);
		if (valueOrDefault == null)
		{
			return;
		}
		if (tagExist)
		{
			foreach (MotorConfigParams item in valueOrDefault)
			{
				item.TryActivate();
			}
			return;
		}
		foreach (MotorConfigParams item2 in valueOrDefault)
		{
			item2.Inactivate();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleConfigComponent motorcycleConfigComponent = (MotorcycleConfigComponent)(object)componentTemplate;
		if (motorcycleConfigComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (motorcycleConfigComponent.MotorActor == null)
		{
			MotorActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MotorActor), "MotorActor"))
		{
			return false;
		}
		if (motorcycleConfigComponent.ConfigHelper == null)
		{
			ConfigHelper = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConfigHelper), "ConfigHelper"))
		{
			return false;
		}
		if (motorcycleConfigComponent.TagIdToConfigParams != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagIdToConfigParams), "TagIdToConfigParams"))
		{
			return false;
		}
		return true;
	}

	static MotorcycleConfigComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
