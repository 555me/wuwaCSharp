using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TowerDefenseEvent.Define;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using UnrealEngine;

public class TowerDefenseEventEntityRedirectFilter : KscEntityRedirectFilter
{
	private static readonly Pool<TowerDefenseEventWorldEntityModel> WorldEntityPool;

	private readonly List<ITowerDefenseEventCombatInfo> PendingEntities = new List<ITowerDefenseEventCombatInfo>();

	private readonly List<ITowerDefenseEventCombatInfo> CachedAllEntities = new List<ITowerDefenseEventCombatInfo>();

	private readonly Dictionary<long, TowerDefenseEventWorldEntityModel> InitializedEntities = new Dictionary<long, TowerDefenseEventWorldEntityModel>();

	static TowerDefenseEventEntityRedirectFilter()
	{
		WorldEntityPool = new Pool<TowerDefenseEventWorldEntityModel>(100, (Func<TowerDefenseEventWorldEntityModel>)(() => new TowerDefenseEventWorldEntityModel()), (Action<TowerDefenseEventWorldEntityModel>)null);
	}

	protected override bool OnCreateEntity(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		ITowerDefenseEventCombatInfo towerDefenseEventCombatInfo = TowerDefenseEventEntityModelBuilder.Get(entityData, componentDataMap);
		if (towerDefenseEventCombatInfo != null)
		{
			string text = TowerDefenseEventConfig.FillUpModelInfo(towerDefenseEventCombatInfo);
			if (text != null)
			{
				Log instance = Log.Instance;
				string text2 = "创建塔防实体失败: " + text;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("creatureId", towerDefenseEventCombatInfo.Uid);
				buffer[1] = ("templateId", towerDefenseEventCombatInfo.TemplateId);
				buffer[2] = ("combatId", towerDefenseEventCombatInfo.CombatId);
				buffer[3] = ("subTypeId", towerDefenseEventCombatInfo.SubTypeId);
				instance.Error((ELogModule)280, (ELogAuthor)61, text2, (ReadOnlySpan<(string, object)>)buffer);
				towerDefenseEventCombatInfo.Release();
				return true;
			}
			CreateEntityFromModel(towerDefenseEventCombatInfo);
			return true;
		}
		return false;
	}

	private void CreateEntityFromModel(ITowerDefenseEventCombatInfo model)
	{
		ITowerDefenseEventCombatInfo towerDefenseEventCombatInfo = model;
		TowerDefenseEventModel instance = TowerDefenseEventModel.Instance;
		ITowerDefenseEventCombatInfo entity = instance.GetEntity(towerDefenseEventCombatInfo.Uid);
		if (entity != null)
		{
			entity.Update(towerDefenseEventCombatInfo);
			towerDefenseEventCombatInfo.Release();
			towerDefenseEventCombatInfo = entity;
		}
		else
		{
			string text = instance.TryAddEntity(towerDefenseEventCombatInfo);
			if (text != null)
			{
				Log instance2 = Log.Instance;
				string text2 = "创建塔防实体失败: " + text;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("creatureId", towerDefenseEventCombatInfo.Uid);
				buffer[1] = ("templateId", towerDefenseEventCombatInfo.TemplateId);
				buffer[2] = ("subTypeId", towerDefenseEventCombatInfo.SubTypeId);
				instance2.Error((ELogModule)280, (ELogAuthor)61, text2, (ReadOnlySpan<(string, object)>)buffer);
				towerDefenseEventCombatInfo.Release();
				return;
			}
		}
		if (GameModeModel.Instance.MapDone)
		{
			InstantiateEntity(towerDefenseEventCombatInfo);
		}
		else
		{
			PendingEntities.Add(towerDefenseEventCombatInfo);
		}
	}

	protected override void OnInstantiateEntities()
	{
		foreach (ITowerDefenseEventCombatInfo pendingEntity in PendingEntities)
		{
			InstantiateEntity(pendingEntity);
		}
		PendingEntities.Clear();
	}

	private void InstantiateEntity(ITowerDefenseEventCombatInfo model)
	{
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		AActor renderActor = null;
		Nullable faction = null;
		Action<AKSC_Entity> finishCallback = null;
		FTransformDouble transform;
		if (model is ITowerDefenseEventTrapInfo towerDefenseEventTrapInfo)
		{
			AKuroBuildingGrid val = UKuroBuildingGridSubsystem.K2_FindBuildingGrid((UObject)(object)GlobalData.World, towerDefenseEventTrapInfo.GridId);
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("creatureId", towerDefenseEventTrapInfo.Uid);
				buffer[1] = ("templateId", towerDefenseEventTrapInfo.TemplateId);
				buffer[2] = ("gridId", towerDefenseEventTrapInfo.GridId);
				buffer[3] = ("coords", towerDefenseEventTrapInfo.Coords);
				instance.Error((ELogModule)280, (ELogAuthor)61, "创建陷阱失败，找不到目标网格", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			TsTowerDefenseEventActor tsTowerDefenseEventActor = TsTowerDefenseEventActor.GetTrapActor((int)towerDefenseEventTrapInfo.Uid);
			if (tsTowerDefenseEventActor == null)
			{
				tsTowerDefenseEventActor = ActorSystem.Instance.Get(TsTowerDefenseEventActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as TsTowerDefenseEventActor;
			}
			renderActor = (AActor)(object)tsTowerDefenseEventActor;
			faction = (EKSC_Faction)2;
			string text = tsTowerDefenseEventActor.Init(towerDefenseEventTrapInfo, val);
			if (text != null)
			{
				Log instance2 = Log.Instance;
				string text2 = "创建陷阱失败: " + text;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("creatureId", towerDefenseEventTrapInfo.Uid);
				buffer2[1] = ("templateId", towerDefenseEventTrapInfo.TemplateId);
				buffer2[2] = ("gridId", towerDefenseEventTrapInfo.GridId);
				buffer2[3] = ("coords", towerDefenseEventTrapInfo.Coords);
				instance2.Error((ELogModule)280, (ELogAuthor)61, text2, (ReadOnlySpan<(string, object)>)buffer2);
				tsTowerDefenseEventActor.Destroy("TowerDefenseEventController.InstantiateEntity");
				return;
			}
			towerDefenseEventTrapInfo.UpdateTransform(((AActor)tsTowerDefenseEventActor).D_K2_GetActorLocation(), ((AActor)tsTowerDefenseEventActor).K2_GetActorRotation());
			transform = ((AActor)tsTowerDefenseEventActor).D_GetTransform();
		}
		else
		{
			FRotator val2 = model.Rotation.ToUeRotator();
			FVectorDouble val3 = model.Position.ToUeVector(false);
			FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
			transform = new FTransformDouble(ref val2, ref val3, ref val4);
			if (model is ITowerDefenseEventSpecialCellInfo towerDefenseEventSpecialCellInfo)
			{
				AKuroBuildingGrid val5 = UKuroBuildingGridSubsystem.K2_FindBuildingGrid((UObject)(object)GlobalData.World, towerDefenseEventSpecialCellInfo.GridId);
				if (val5 == null || !((UnrealObject)val5).IsValid())
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
					buffer3[0] = ("creatureId", towerDefenseEventSpecialCellInfo.Uid);
					buffer3[1] = ("templateId", towerDefenseEventSpecialCellInfo.TemplateId);
					buffer3[2] = ("gridId", towerDefenseEventSpecialCellInfo.GridId);
					buffer3[3] = ("coords", towerDefenseEventSpecialCellInfo.Coords);
					instance3.Error((ELogModule)280, (ELogAuthor)32, "创建特殊地块失败，找不到目标网格", (ReadOnlySpan<(string, object)>)buffer3);
				}
				else
				{
					FKuroBuildingGridCellVector val6 = new FKuroBuildingGridCellVector
					{
						X = (int)towerDefenseEventSpecialCellInfo.GridSize.X,
						Y = (int)towerDefenseEventSpecialCellInfo.GridSize.Y
					};
					FKuroBuildingGridCellVector val7 = new FKuroBuildingGridCellVector
					{
						X = (int)towerDefenseEventSpecialCellInfo.Coords.X,
						Y = (int)towerDefenseEventSpecialCellInfo.Coords.Y
					};
					FVectorDouble position = val5.GetPosition(ref val6, ref val7);
					transform.SetLocation(ref position);
				}
				finishCallback = OnSpecialCellTypeCreate(model);
			}
		}
		if (InitializedEntities.TryGetValue(model.Uid, out TowerDefenseEventWorldEntityModel value))
		{
			if (value.CombatId == model.CombatId && value.PropertyId == model.PropertyId && value.SplineId == model.SplineId && !(value.AssetPath != model.AssetPath))
			{
				return;
			}
			if (value.SplineId.HasValue && value.SplineId.Value != 0)
			{
				GameSplineModel.Instance.ReleaseSpline(value.SplineId.Value, model.Uid, EIdType.SimpleCombatId);
			}
			value.CombatId = model.CombatId;
			value.PropertyId = model.PropertyId;
			value.SplineId = model.SplineId;
			value.AssetPath = model.AssetPath;
			value.BuffIdLayers = model.BuffIdLayers;
			KuroSimpleCombatController.Instance.RemoveEntity(model.Uid, TowerDefenseEventRemoveReason.CombatDirty);
		}
		else
		{
			TowerDefenseEventWorldEntityModel towerDefenseEventWorldEntityModel = WorldEntityPool.Get() ?? WorldEntityPool.Create();
			towerDefenseEventWorldEntityModel.Uid = model.Uid;
			towerDefenseEventWorldEntityModel.CombatId = model.CombatId;
			towerDefenseEventWorldEntityModel.PropertyId = model.PropertyId;
			towerDefenseEventWorldEntityModel.AssetPath = model.AssetPath;
			towerDefenseEventWorldEntityModel.SplineId = model.SplineId;
			towerDefenseEventWorldEntityModel.BuffIdLayers = model.BuffIdLayers;
			InitializedEntities[model.Uid] = towerDefenseEventWorldEntityModel;
		}
		USplineComponent spline = null;
		if (model.SplineId.HasValue && model.SplineId.Value != 0)
		{
			spline = GameSplineModel.Instance.LoadAndGetSplineComponent(model.SplineId.Value, (int)model.Uid, EIdType.SimpleCombatId);
		}
		KuroSimpleCombatController.Instance.AsyncAddEntity(new KscEntityParam
		{
			CreatureId = model.Uid,
			SimpleCombatId = model.CombatId,
			AssetPath = model.AssetPath,
			PropertyId = model.PropertyId,
			Transform = transform,
			Spline = spline,
			Buffs = model.BuffIdLayers,
			Faction = faction,
			RenderActor = renderActor,
			FinishCallback = finishCallback
		});
	}

	protected override bool OnRemoveEntity(int creatureDataId)
	{
		ITowerDefenseEventCombatInfo towerDefenseEventCombatInfo = TowerDefenseEventModel.Instance.RemoveEntity(creatureDataId);
		if (towerDefenseEventCombatInfo != null)
		{
			DestroyEntity(towerDefenseEventCombatInfo);
			towerDefenseEventCombatInfo.Release();
		}
		return true;
	}

	private void DestroyEntity(ITowerDefenseEventCombatInfo model)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (model is ITowerDefenseEventTrapInfo towerDefenseEventTrapInfo)
		{
			TsTowerDefenseEventActor.GetTrapActor((int)towerDefenseEventTrapInfo.Uid)?.Destroy("TowerDefenseEventController.DestroyEntity");
		}
		if (InitializedEntities.Remove(model.Uid, out TowerDefenseEventWorldEntityModel value))
		{
			WorldEntityPool.Put(value);
			KuroSimpleCombatController.Instance.RemoveEntity(model.Uid, TowerDefenseEventRemoveReason.Destroy);
			if (value.SplineId.HasValue && value.SplineId.Value != 0)
			{
				GameSplineModel.Instance.ReleaseSpline(value.SplineId.Value, model.Uid, EIdType.SimpleCombatId);
			}
		}
	}

	public override void Reset()
	{
		TowerDefenseEventModel.Instance.GetAllEntities(CachedAllEntities);
		foreach (ITowerDefenseEventCombatInfo cachedAllEntity in CachedAllEntities)
		{
			TryRemoveEntity(cachedAllEntity.Uid);
		}
		CachedAllEntities.Clear();
		TowerDefenseEventEntityModelBuilder.Clear();
		base.Reset();
		foreach (TowerDefenseEventWorldEntityModel value in InitializedEntities.Values)
		{
			WorldEntityPool.Put(value);
		}
		InitializedEntities.Clear();
		WorldEntityPool.Clear();
		PendingEntities.Clear();
	}

	public void UpdateEntity(TrapDefenseEntityDataChangeNotify data)
	{
		ITowerDefenseEventCombatInfo entity = TowerDefenseEventModel.Instance.GetEntity(MathUtils.Instance.LongToNumber(data.EntityId));
		if (entity == null)
		{
			Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "塔防实体数据变更失败: 未找到实体模型", new ReadOnlySpan<(string, object)>(("entityId", (object)data.EntityId)));
		}
		else
		{
			if (!(entity is ITowerDefenseEventConfigInfo))
			{
				return;
			}
			TrapDefenseComponentPb newComponentData = data.NewComponentData;
			TrapDefenseBuildingPbData buildingPbData = newComponentData.BuildingPbData;
			int? num;
			if (buildingPbData == null)
			{
				TrapDefenseMonsterPbData monsterPbData = newComponentData.MonsterPbData;
				if (monsterPbData == null)
				{
					TrapDefenseGoldenCoinPbData goldenCoinPbData = newComponentData.GoldenCoinPbData;
					if (goldenCoinPbData == null)
					{
						TrapDefenseSpecialCellPbData specialCellPbData = newComponentData.SpecialCellPbData;
						num = ((specialCellPbData != null) ? new int?(specialCellPbData.ConfigId) : ((int?)null));
					}
					else
					{
						num = goldenCoinPbData.ConfigId;
					}
				}
				else
				{
					num = monsterPbData.ConfigId;
				}
			}
			else
			{
				num = buildingPbData.ConfigId;
			}
			int? num2 = num;
			if (!num2.HasValue || num2.Value == 0)
			{
				Log.Instance.Error((ELogModule)280, (ELogAuthor)61, "塔防实体数据变更失败: 未找到配置ID", new ReadOnlySpan<(string, object)>(("entityId", (object)data.EntityId)));
				return;
			}
			ITowerDefenseEventCombatInfo towerDefenseEventCombatInfo = entity.Clone();
			(towerDefenseEventCombatInfo as ITowerDefenseEventConfigInfo).ConfigId = num2.Value;
			if (newComponentData.BuildingPbData != null && towerDefenseEventCombatInfo is ITowerDefenseEventTrapBaseInfo towerDefenseEventTrapBaseInfo)
			{
				towerDefenseEventTrapBaseInfo.Level = newComponentData.BuildingPbData.BattleLevel;
				towerDefenseEventTrapBaseInfo.DeconstructReturn = newComponentData.BuildingPbData.DeconstructReturn;
			}
			string text = TowerDefenseEventConfig.FillUpModelInfo(towerDefenseEventCombatInfo, @override: true);
			if (text != null)
			{
				towerDefenseEventCombatInfo.Release();
				Log instance = Log.Instance;
				string text2 = "塔防实体数据变更失败: " + text;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("creatureDataId", entity.Uid);
				buffer[1] = ("configId", num2);
				instance.Error((ELogModule)280, (ELogAuthor)61, text2, (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				entity.Update(towerDefenseEventCombatInfo);
				towerDefenseEventCombatInfo.Release();
				if (GameModeModel.Instance.MapDone)
				{
					InstantiateEntity(entity);
				}
			}
		}
	}

	private Action<AKSC_Entity>? OnSpecialCellTypeCreate(ITowerDefenseEventCombatInfo model)
	{
		if (!(model is ITowerDefenseEventSpecialCellBaseInfo towerDefenseEventSpecialCellBaseInfo))
		{
			return null;
		}
		if (towerDefenseEventSpecialCellBaseInfo.CellType == 1)
		{
			return OnLandFireCellCreate(model);
		}
		return null;
	}

	private Action<AKSC_Entity> OnLandFireCellCreate(ITowerDefenseEventCombatInfo model)
	{
		Dictionary<ETowerDefenseEventCombatExtraInfoType, CombatExtraInfoBase> extraInfo = TowerDefenseEventModel.Instance.GetEntity(model.OwnerId)?.ExtraInfo;
		model.ExtraInfo = extraInfo;
		return Callback;
		void Callback(AKSC_Entity kscEntity)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			if (model.ExtraInfo == null || !model.ExtraInfo.TryGetValue(ETowerDefenseEventCombatExtraInfoType.LandFire, out CombatExtraInfoBase value) || !(value is LandFireExtraInfo { Params: not null } landFireExtraInfo))
			{
				return;
			}
			Enumerator<EKSC_AttrType, int> enumerator = landFireExtraInfo.Params.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					var (val2, num2) = enumerator.Current;
					kscEntity.SetAttr(val2, num2);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
	}
}
