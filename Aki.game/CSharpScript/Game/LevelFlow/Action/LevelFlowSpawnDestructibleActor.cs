using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.Destructible;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowSpawnDestructibleActor : LevelFlowActionBase
{
	private List<int> DestructibleIdList = new List<int>();

	private bool IsRelease;

	private int EntityId;

	public LevelFlowSpawnDestructibleActor Init(List<int> idList, bool isRelease, int entityId)
	{
		DestructibleIdList = idList;
		IsRelease = isRelease;
		EntityId = entityId;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		if (IsRelease)
		{
			foreach (int destructibleId in DestructibleIdList)
			{
				LevelFlowResourceManager.ReleaseDestructibleActor(destructibleId);
			}
			FinishExecute(isSuccess: true);
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		BaseActorComponent component = ((Entity)entityById.Entity).GetComponent<BaseActorComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "Entity没有ActorComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
			FinishExecute(isSuccess: false);
			return;
		}
		foreach (int destructibleId2 in DestructibleIdList)
		{
			DestructibleStruct dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<DestructibleStruct>(EDataTable.DestructibleTable, destructibleId2.ToString());
			if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
			{
				Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "DestructibleId not found in DestructibleTable", default(ReadOnlySpan<(string, object)>));
				FinishExecute(isSuccess: false);
				return;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			Nullable val = ((baseCharacter != null) ? new Nullable(((AActor)baseCharacter).D_GetTransform()) : ((Nullable)null));
			if (!val.HasValue)
			{
				Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "BaseCharacter Transform 为空", new ReadOnlySpan<(string, object)>(("EntityId", (object)EntityId)));
				FinishExecute(isSuccess: false);
				return;
			}
			FTransformDouble value = val.Value;
			if (dataTableRowFromName.IsRelativePosition)
			{
				FVectorDouble translation = value.GetTranslation();
				FVectorDouble position = dataTableRowFromName.Position;
				FVectorDouble val2 = (ref translation) + (ref position);
				value.SetTranslation(ref val2);
			}
			else
			{
				FVectorDouble translation = dataTableRowFromName.Position;
				value.SetLocation(ref translation);
			}
			SpawnDestructibleActorWithTrackCapability spawnDestructibleActorWithTrackCapability = new SpawnDestructibleActorWithTrackCapability
			{
				KuroDestructibleAsset = ((FSoftObjectPtr)dataTableRowFromName.DestructibleAsset).ToAssetPathName(),
				KuroDestructibleDestructionAsset = ((FSoftObjectPtr)dataTableRowFromName.DestructibleDestructionAsset).ToAssetPathName(),
				StartTransform = value
			};
			AActor? owner = component.Owner;
			spawnDestructibleActorWithTrackCapability.TargetToTrack = (APawn?)(object)((owner is APawn) ? owner : null);
			spawnDestructibleActorWithTrackCapability.TrackSpeed = dataTableRowFromName.TraceSpeed;
			spawnDestructibleActorWithTrackCapability.TrackMethod = dataTableRowFromName.TrackMethod;
			spawnDestructibleActorWithTrackCapability.TrackPredictionFactor = dataTableRowFromName.TrackPredictionFactor;
			spawnDestructibleActorWithTrackCapability.StopTrackTargetDistance = dataTableRowFromName.StopTrackTargetDistance;
			spawnDestructibleActorWithTrackCapability.ModelTransform = dataTableRowFromName.ModelTransform;
			spawnDestructibleActorWithTrackCapability.RotateParam = new IFauxPhysicsAxisRotateParam
			{
				Type = EFauxPhysicsRotateParam.AxisRotate,
				LocalRotationAxis = dataTableRowFromName.LocalRotationAxis,
				AngularImpulseRadians = dataTableRowFromName.AngularImpulseRadians
			};
			spawnDestructibleActorWithTrackCapability.DamageAmount = 20;
			spawnDestructibleActorWithTrackCapability.HitBuff = dataTableRowFromName.HitBuff;
			spawnDestructibleActorWithTrackCapability.RevertMaxHp = dataTableRowFromName.RevertMaximumHP;
			ActionSpawnDestructibleActorWithTrackCapability param = new ActionSpawnDestructibleActorWithTrackCapability(spawnDestructibleActorWithTrackCapability);
			LevelFlowResourceManager.LoadDestructibleActor(destructibleId2, param);
		}
		FinishExecute(isSuccess: true);
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("DestructibleIdList", string.Join(",", DestructibleIdList));
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
