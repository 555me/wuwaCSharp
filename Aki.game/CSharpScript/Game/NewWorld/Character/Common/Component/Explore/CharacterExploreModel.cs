using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

[Model(0)]
public class CharacterExploreModel : ModelBase
{
	private BaseExploreComponent? ActiveExploreComponent;

	public readonly MotorcycleHookDetectRestriction MotorcycleHookDetectRestriction;

	public readonly CompositeExploreSkillSession CompositeExploreSkillSession = new CompositeExploreSkillSession();

	private bool AutoResetSkillFinishedInternal = true;

	private readonly int[] ExploreSkillIdLayerData = new int[5];

	private int DefaultExploreSkillId = 1001;

	private int TopLayerExplodeSkillId;

	private static CharacterExploreModel? _Instance;

	public bool AutoResetSkillFinished
	{
		get
		{
			return AutoResetSkillFinishedInternal;
		}
		set
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OldValue", AutoResetSkillFinishedInternal);
			buffer[1] = ("NewValue", value);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreModel] AutoResetSkillFinished Changed", (ReadOnlySpan<(string, object)>)buffer);
			AutoResetSkillFinishedInternal = value;
		}
	}

	public bool IsPlayerDrivingMotorcycle
	{
		get
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Invalid comparison between Unknown and I4
			CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				return false;
			}
			CharacterDriveVehicleComponent characterDriveVehicleComponent = ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>();
			if (characterDriveVehicleComponent == null)
			{
				return false;
			}
			return (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5;
		}
	}

	public static CharacterExploreModel Instance => _Instance;

	public CharacterExploreModel()
	{
		MotorcycleHookDetectRestriction = new MotorcycleHookDetectRestriction(GetMotorcycleExploreComponent);
	}

	public BaseExploreComponent? GetActiveExploreComponent()
	{
		BaseExploreComponent? activeExploreComponent = ActiveExploreComponent;
		if (activeExploreComponent != null && ((EntityComponent)activeExploreComponent).Valid)
		{
			return ActiveExploreComponent;
		}
		Log instance = Log.Instance;
		BaseExploreComponent? activeExploreComponent2 = ActiveExploreComponent;
		(string, object) reference = ("Valid", (activeExploreComponent2 != null) ? new bool?(((EntityComponent)activeExploreComponent2).Valid) : ((bool?)null));
		instance.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreModel] 当前没有激活的探索组件", new ReadOnlySpan<(string, object)>(in reference));
		return null;
	}

	public void RegisterExploreComponent(BaseExploreComponent component)
	{
		BaseExploreComponent? activeExploreComponent = ActiveExploreComponent;
		if (activeExploreComponent != null && ((EntityComponent)activeExploreComponent).Valid)
		{
			Log instance = Log.Instance;
			BaseExploreComponent? activeExploreComponent2 = ActiveExploreComponent;
			(string, object) reference = ("OldComponentEntityId", (activeExploreComponent2 != null) ? new int?(((ObjectBase)((EntityComponent)activeExploreComponent2).Entity).Id) : ((int?)null));
			instance.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreModel] RegisterExploreComponent", new ReadOnlySpan<(string, object)>(in reference));
		}
		ActiveExploreComponent = component;
	}

	private MotorcycleExploreComponent? GetMotorcycleExploreComponent()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		CharacterActorComponent? characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		CharacterDriveVehicleComponent characterDriveVehicleComponent = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>() : null);
		if (characterDriveVehicleComponent == null || (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() != 5)
		{
			return null;
		}
		Entity? vehicleEntity = characterDriveVehicleComponent.VehicleEntity;
		MotorcycleExploreComponent motorcycleExploreComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<MotorcycleExploreComponent>() : null);
		if (motorcycleExploreComponent == null || !((EntityComponent)motorcycleExploreComponent).Valid)
		{
			return null;
		}
		return motorcycleExploreComponent;
	}

	private void UpdateTopLayerExplodeSkillId(int? topSkillId = null)
	{
		if (topSkillId.HasValue)
		{
			TopLayerExplodeSkillId = ((topSkillId == 0) ? DefaultExploreSkillId : topSkillId.Value);
			return;
		}
		int topLayerExplodeSkillId = DefaultExploreSkillId;
		for (int num = 4; num >= 0; num--)
		{
			if (ExploreSkillIdLayerData[num] != 0)
			{
				topLayerExplodeSkillId = (TopLayerExplodeSkillId = ExploreSkillIdLayerData[num]);
				break;
			}
		}
		TopLayerExplodeSkillId = topLayerExplodeSkillId;
	}

	private void LogSetExploreSkillId(int skillId, EExploreSkillLayer layer, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("SkillId", skillId);
		buffer[1] = ("Layer", layer);
		buffer[2] = ("Reason", reason);
		buffer[3] = ("DefaultExploreSkillId", DefaultExploreSkillId);
		buffer[4] = ("ExploreSkillIdLayerData", ExploreSkillIdLayerData);
		instance.Info((ELogModule)29, (ELogAuthor)80, "[CharacterExploreModel] DoSetExploreSkillId", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void SetDefaultExploreSkillId(int skillId)
	{
		DefaultExploreSkillId = skillId;
		DoSetExploreSkillId(skillId, EExploreSkillLayer.Roulette, "SetDefaultExploreSkillId");
	}

	public int GetTopLayerExplodeSkillId()
	{
		return TopLayerExplodeSkillId;
	}

	private void DoSetExploreSkillId(int skillId, EExploreSkillLayer layer, string reason)
	{
		ExploreSkillIdLayerData[(int)layer] = skillId;
		if (layer != EExploreSkillLayer.Roulette)
		{
			LogSetExploreSkillId(skillId, layer, reason);
			UpdateTopLayerExplodeSkillId();
			return;
		}
		for (int num = 4; num > 0; num--)
		{
			ExploreSkillIdLayerData[num] = 0;
		}
		LogSetExploreSkillId(skillId, layer, reason);
		UpdateTopLayerExplodeSkillId(skillId);
	}

	public void SetExploreSkillId(int skillId, EExploreSkillLayer layer, string reason)
	{
		DoSetExploreSkillId(skillId, layer, reason);
	}

	public void ResetExplodeSkillId(EExploreSkillLayer layer, string reason)
	{
		DoSetExploreSkillId(0, layer, reason);
	}

	public bool ExistAutoLayerSkill()
	{
		return ExploreSkillIdLayerData[4] != 0;
	}

	public bool CheckNeedChangeSkill(int skillId, EExploreSkillLayer layer)
	{
		if (ExploreSkillIdLayerData[(int)layer] == skillId || TopLayerExplodeSkillId == skillId)
		{
			return false;
		}
		for (int i = (int)(layer + 1); i < 5; i++)
		{
			if (ExploreSkillIdLayerData[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static CharacterExploreModel GetOrCreateInstance()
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
		_Instance = new CharacterExploreModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CharacterExploreModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
