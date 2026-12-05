using System;
using System.Collections.Generic;
using Aki.Protocol;

public class PinballBattleActivityEntityModel : PinballBattleEntityModel, IPinballBattleActivityEntityInfo, IPinballBattleCombatInfo, IPinballBattleConfigInfo
{
	private static Pool<PinballBattleActivityEntityModel>? ActivityEntityPool;

	public int ConfigId { get; set; }

	public EPinballBattleMonsterDeathType DeathType { get; set; }

	static PinballBattleActivityEntityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public new static void CreateStaticDefaultValue()
	{
		ActivityEntityPool = new Pool<PinballBattleActivityEntityModel>(100, (Func<PinballBattleActivityEntityModel>)(() => new PinballBattleActivityEntityModel()), (Action<PinballBattleActivityEntityModel>)null);
	}

	public new static void ResetStaticDefaultValue()
	{
		ActivityEntityPool = null;
	}

	public static PinballBattleActivityEntityModel InitFromConfigId(int configId)
	{
		PinballBattleActivityEntityModel pinballBattleActivityEntityModel = ActivityEntityPool.Get();
		if (pinballBattleActivityEntityModel == null)
		{
			pinballBattleActivityEntityModel = ActivityEntityPool.Create();
		}
		if (pinballBattleActivityEntityModel != null)
		{
			pinballBattleActivityEntityModel.ConfigId = configId;
		}
		return pinballBattleActivityEntityModel;
	}

	public new static IPinballBattleCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb") || !componentDataMap.ContainsKey("ActivityComponentPb"))
		{
			return null;
		}
		if (!componentDataMap.TryGetValue("ActivityComponentPb", out EntityComponentPb value) || ((value != null) ? value.ActivityComponentPb : null) == null)
		{
			return null;
		}
		PinballBattleActivityEntityModel pinballBattleActivityEntityModel = ActivityEntityPool.Get();
		if (pinballBattleActivityEntityModel == null)
		{
			pinballBattleActivityEntityModel = ActivityEntityPool.Create();
		}
		pinballBattleActivityEntityModel?.InitFromProto(entityData, componentDataMap);
		return pinballBattleActivityEntityModel;
	}

	public new static void Clear()
	{
		ActivityEntityPool.Clear();
	}

	protected override void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		base.InitFromProto(entityData, componentDataMap);
		ActivityComponentPb activityComponentPb = componentDataMap["ActivityComponentPb"].ActivityComponentPb;
		ConfigId = activityComponentPb.ConfigId;
	}

	public override void Update(IPinballBattleCombatInfo other)
	{
		base.Update(other);
		IPinballBattleActivityEntityInfo pinballBattleActivityEntityInfo = (IPinballBattleActivityEntityInfo)other;
		ConfigId = pinballBattleActivityEntityInfo.ConfigId;
		DeathType = pinballBattleActivityEntityInfo.DeathType;
	}

	public override void Reset()
	{
		base.Reset();
		ConfigId = 0;
		DeathType = EPinballBattleMonsterDeathType.Normal;
	}

	public override void Release()
	{
		Reset();
		ActivityEntityPool.Put(this);
	}

	public override IPinballBattleCombatInfo Clone()
	{
		PinballBattleActivityEntityModel pinballBattleActivityEntityModel = ActivityEntityPool.Get();
		if (pinballBattleActivityEntityModel == null)
		{
			pinballBattleActivityEntityModel = ActivityEntityPool.Create();
		}
		pinballBattleActivityEntityModel?.Update(this);
		return pinballBattleActivityEntityModel;
	}
}
