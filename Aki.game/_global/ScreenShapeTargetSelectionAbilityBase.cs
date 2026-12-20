using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

public abstract class ScreenShapeTargetSelectionAbilityBase(CharacterSpecialSkillComponent specialSkillComponent, string abilityName) : CodeAbilityBase(specialSkillComponent, abilityName)
{
	[StaticVariableRuleIgnore]
	private static Dictionary<int, float> PbInteractDistanceCache = new Dictionary<int, float>();

	[StaticVariableRuleIgnore]
	private static string SceneItemDistanceKey = "MechaLockDistanceLimit";

	private readonly List<EntityHandle> CandidateEntities = new List<EntityHandle>();

	private readonly List<ScreenShapeTargetSelectionCandidate> CandidateResults = new List<ScreenShapeTargetSelectionCandidate>();

	private readonly List<ScreenShapeTargetSelectionCandidate> SelectedTargets = new List<ScreenShapeTargetSelectionCandidate>();

	private readonly List<ScreenShapeTargetSelectionCandidate> LastSelectedTargetsSnapshot = new List<ScreenShapeTargetSelectionCandidate>();

	private readonly Vector TmpOwnerLocation = Vector.Create();

	private readonly Vector TmpTargetLocation = Vector.Create();

	private readonly Vector TmpDeltaVector = Vector.Create();

	private readonly Vector2D TmpScreenPosition = Vector2D.Create();

	private CharacterActorComponent? OwnerCharacterActorComp;

	private BaseActorComponent? OwnerActorComp;

	private BaseTagComponent? OwnerTagComp;

	protected EScreenShapeTargetSelectionShape ShapeType;

	protected float SearchDistance;

	protected EEntityTypeQuery EntityTypeQuery = (EEntityTypeQuery)192;

	protected int MaxTargetCount = 1;

	protected int TargetCountPerSelection = 1;

	protected EScreenShapeTargetSelectionTargetListUpdateMode TargetListUpdateMode;

	protected bool ContinueDetectWhenTargetFull = true;

	protected bool ClearInvalidTargetsWhenTargetFull = true;

	protected float RefreshIntervalMs;

	protected string TargetSocketName = "";

	protected string SceneItemSocketName = "";

	protected bool FilterFriend = true;

	protected bool CheckBlock;

	protected bool RequireRenderedOnScreen;

	protected bool LockSceneItem;

	protected double ShapeCenterX;

	protected double ShapeCenterY;

	protected double RectExtentX;

	protected double RectExtentY;

	protected double CircleRadius;

	protected readonly List<string> SceneItemTags = new List<string>();

	protected readonly List<string> SceneItemInvalidTags = new List<string>();

	private bool HasDoneFirstRefresh;

	private float RefreshTimeCounter;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatRefreshTarget = Stat.Create("ScreenShapeTargetSelection Refresh", "", "");

	protected abstract bool OnInitPayload(FKuroCodeFunctionPayload payload);

	protected abstract double CalculateScore(ScreenShapeTargetSelectionCandidate candidate, Vector targetLocation, Vector2D screenPosition, Vector ownerLocation);

	protected abstract void ApplyTargets(IReadOnlyList<ScreenShapeTargetSelectionCandidate> targets);

	protected abstract void ClearOutput();

	protected sealed override bool OnInit(FKuroCodeFunctionPayload payload)
	{
		if (!OnInitPayload(payload))
		{
			return false;
		}
		NormalizeTargetCountParams();
		return ValidateSelectionParams();
	}

	protected void ApplySelectionParams(ScreenShapeTargetSelectionParams parameters)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ShapeType = parameters.ShapeType;
		SearchDistance = parameters.SearchDistance;
		EntityTypeQuery = parameters.EntityTypeQuery;
		MaxTargetCount = parameters.MaxTargetCount;
		TargetCountPerSelection = parameters.TargetCountPerSelection;
		TargetListUpdateMode = parameters.TargetListUpdateMode;
		ContinueDetectWhenTargetFull = parameters.ContinueDetectWhenTargetFull;
		ClearInvalidTargetsWhenTargetFull = parameters.ClearInvalidTargetsWhenTargetFull;
		RefreshIntervalMs = parameters.RefreshIntervalMs;
		TargetSocketName = parameters.TargetSocketName ?? "";
		SceneItemSocketName = parameters.SceneItemSocketName ?? "";
		FilterFriend = parameters.FilterFriend;
		CheckBlock = parameters.CheckBlock;
		RequireRenderedOnScreen = parameters.RequireRenderedOnScreen;
		LockSceneItem = parameters.LockSceneItem;
		ShapeCenterX = parameters.ShapeCenterX;
		ShapeCenterY = parameters.ShapeCenterY;
		RectExtentX = parameters.RectExtentX;
		RectExtentY = parameters.RectExtentY;
		CircleRadius = parameters.CircleRadius;
		SceneItemTags.Clear();
		SceneItemTags.AddRange(parameters.SceneItemTags);
		SceneItemInvalidTags.Clear();
		SceneItemInvalidTags.AddRange(parameters.SceneItemInvalidTags);
		NormalizeTargetCountParams();
	}

	protected void SetMaxTargetCount(int maxTargetCount)
	{
		MaxTargetCount = Math.Max(1, maxTargetCount);
		TargetCountPerSelection = Math.Min(Math.Max(1, TargetCountPerSelection), MaxTargetCount);
		TrimSelectedTargetsToMaxCount();
	}

	protected override bool OnBegin()
	{
		OwnerCharacterActorComp = GetOwnerEntity().GetComponent<CharacterActorComponent>();
		OwnerActorComp = OwnerCharacterActorComp ?? GetOwnerEntity().GetComponent<BaseActorComponent>();
		OwnerTagComp = GetOwnerEntity().GetComponent<BaseTagComponent>();
		BaseActorComponent? ownerActorComp = OwnerActorComp;
		if (ownerActorComp != null)
		{
			AActor? owner = ownerActorComp.Owner;
			if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true)
			{
				HasDoneFirstRefresh = false;
				RefreshTimeCounter = 0f;
				SelectedTargets.Clear();
				ClearOutput();
				RefreshSelectionAndApply();
				HasDoneFirstRefresh = true;
				return true;
			}
		}
		Log.Instance.Warn((ELogModule)35, (ELogAuthor)114, "[ScreenShapeTargetSelection]Owner Actor 无效", new ReadOnlySpan<(string, object)>(("AbilityName", (object)AbilityName)));
		return false;
	}

	protected override void OnTick(float delta)
	{
		if (!((ObjectBase)GetOwnerEntity()).Valid)
		{
			End("OwnerEntityInvalid");
			return;
		}
		if (RefreshIntervalMs <= 0f)
		{
			RefreshSelectionAndApply();
			HasDoneFirstRefresh = true;
			return;
		}
		RefreshTimeCounter += delta;
		if (!HasDoneFirstRefresh || RefreshTimeCounter >= RefreshIntervalMs)
		{
			RefreshTimeCounter = 0f;
			RefreshSelectionAndApply();
			HasDoneFirstRefresh = true;
		}
	}

	protected override void OnEnd(string reason)
	{
		ClearOutput();
		CandidateEntities.Clear();
		CandidateResults.Clear();
		SelectedTargets.Clear();
		LastSelectedTargetsSnapshot.Clear();
		SceneItemTags.Clear();
		SceneItemInvalidTags.Clear();
		OwnerCharacterActorComp = null;
		OwnerActorComp = null;
		OwnerTagComp = null;
	}

	protected override void OnDisable(string reason)
	{
		ClearOutput();
		SelectedTargets.Clear();
	}

	protected override void OnEnable()
	{
		RefreshTimeCounter = 0f;
		HasDoneFirstRefresh = false;
		RefreshSelectionAndApply();
		HasDoneFirstRefresh = true;
	}

	private void RefreshSelectionAndApply()
	{
		if (SelectTargets() || IsOutputOutOfSync(SelectedTargets))
		{
			ApplyTargets(SelectedTargets);
		}
	}

	protected virtual bool IsOutputOutOfSync(IReadOnlyList<ScreenShapeTargetSelectionCandidate> targets)
	{
		return false;
	}

	private bool SelectTargets()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		SnapshotSelectedTargets();
		CandidateEntities.Clear();
		CandidateResults.Clear();
		BaseActorComponent? ownerActorComp = OwnerActorComp;
		if (ownerActorComp != null)
		{
			AActor? owner = ownerActorComp.Owner;
			if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true)
			{
				if (IsSelectedTargetsReachedMaxCount() && ClearInvalidTargetsWhenTargetFull)
				{
					RemoveInvalidSelectedTargets();
				}
				if (IsSelectedTargetsReachedMaxCount() && !ContinueDetectWhenTargetFull)
				{
					TrimSelectedTargetsToMaxCount();
					return HasSelectedTargetsChangedFromSnapshot();
				}
				if (TargetListUpdateMode == EScreenShapeTargetSelectionTargetListUpdateMode.Overwrite)
				{
					SelectedTargets.Clear();
				}
				TmpOwnerLocation.DeepCopy(OwnerActorComp.ActorLocationProxy);
				CreatureModel.Instance.GetEntitiesInRangeWithLocation(TmpOwnerLocation, SearchDistance, EntityTypeQuery, CandidateEntities);
				foreach (EntityHandle candidateEntity in CandidateEntities)
				{
					AddCandidates(candidateEntity);
				}
				CandidateResults.Sort(CompareCandidate);
				int num = Math.Min(GetEffectiveTargetCountPerSelection(), CandidateResults.Count);
				if (TargetListUpdateMode == EScreenShapeTargetSelectionTargetListUpdateMode.Overwrite)
				{
					for (int i = 0; i < num; i++)
					{
						SelectedTargets.Add(CandidateResults[i]);
					}
					return HasSelectedTargetsChangedFromSnapshot();
				}
				AppendCandidatesToSelectedTargets(num);
				return HasSelectedTargetsChangedFromSnapshot();
			}
		}
		SelectedTargets.Clear();
		return HasSelectedTargetsChangedFromSnapshot();
	}

	private void SnapshotSelectedTargets()
	{
		LastSelectedTargetsSnapshot.Clear();
		LastSelectedTargetsSnapshot.AddRange(SelectedTargets);
	}

	private bool HasSelectedTargetsChangedFromSnapshot()
	{
		if (LastSelectedTargetsSnapshot.Count != SelectedTargets.Count)
		{
			return true;
		}
		for (int i = 0; i < SelectedTargets.Count; i++)
		{
			if (LastSelectedTargetsSnapshot[i].Handle.Id != SelectedTargets[i].Handle.Id || LastSelectedTargetsSnapshot[i].SocketName != SelectedTargets[i].SocketName)
			{
				return true;
			}
		}
		return false;
	}

	private int GetEffectiveTargetCountPerSelection()
	{
		return Math.Min(Math.Max(1, TargetCountPerSelection), MaxTargetCount);
	}

	private bool IsSelectedTargetsReachedMaxCount()
	{
		return SelectedTargets.Count >= MaxTargetCount;
	}

	private void AppendCandidatesToSelectedTargets(int maxAppendCount)
	{
		int num = MaxTargetCount - SelectedTargets.Count;
		if (num <= 0 || maxAppendCount <= 0)
		{
			TrimSelectedTargetsToMaxCount();
			return;
		}
		int num2 = Math.Min(maxAppendCount, num);
		for (int i = 0; i < CandidateResults.Count; i++)
		{
			if (num2 <= 0)
			{
				break;
			}
			ScreenShapeTargetSelectionCandidate screenShapeTargetSelectionCandidate = CandidateResults[i];
			if (!ContainsSelectedTarget(screenShapeTargetSelectionCandidate))
			{
				SelectedTargets.Add(screenShapeTargetSelectionCandidate);
				num2--;
			}
		}
		TrimSelectedTargetsToMaxCount();
	}

	private void RemoveInvalidSelectedTargets()
	{
		for (int num = SelectedTargets.Count - 1; num >= 0; num--)
		{
			if (!IsCandidateValid(SelectedTargets[num]))
			{
				SelectedTargets.RemoveAt(num);
			}
		}
	}

	private void TrimSelectedTargetsToMaxCount()
	{
		while (SelectedTargets.Count > MaxTargetCount)
		{
			SelectedTargets.RemoveAt(SelectedTargets.Count - 1);
		}
	}

	private bool ContainsSelectedTarget(ScreenShapeTargetSelectionCandidate candidate)
	{
		for (int i = 0; i < SelectedTargets.Count; i++)
		{
			if (SelectedTargets[i].Handle.Id == candidate.Handle.Id && SelectedTargets[i].SocketName == candidate.SocketName)
			{
				return true;
			}
		}
		return false;
	}

	private void AddCandidates(EntityHandle handle)
	{
		if (PassCommonFilter(handle) && !TryAddLockOnPartCandidates(handle))
		{
			bool flag = IsSceneItemTarget(handle);
			AddCandidateIfValid(handle, flag ? SceneItemSocketName : TargetSocketName);
		}
	}

	private bool TryAddLockOnPartCandidates(EntityHandle handle)
	{
		WorldEntity? entity = handle.Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent == null || characterActorComponent.LockOnParts.Count == 0)
		{
			return false;
		}
		WorldEntity? entity2 = handle.Entity;
		CharacterPartComponent targetPartComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterPartComponent>() : null);
		WorldEntity? entity3 = handle.Entity;
		CharacterSkillComponent targetSkillComp = ((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterSkillComponent>() : null);
		foreach (LockOnPart value in characterActorComponent.LockOnParts.Values)
		{
			if (IsValidLockOnPart(value, targetPartComp, targetSkillComp))
			{
				AddCandidateIfValid(handle, value.BoneNameString);
			}
		}
		return true;
	}

	private void AddCandidateIfValid(EntityHandle handle, string socketName)
	{
		ScreenShapeTargetSelectionCandidate screenShapeTargetSelectionCandidate = BuildCandidate(handle, socketName);
		if (screenShapeTargetSelectionCandidate != null)
		{
			CandidateResults.Add(screenShapeTargetSelectionCandidate);
		}
	}

	private bool IsCandidateValid(ScreenShapeTargetSelectionCandidate candidate)
	{
		if (!PassCommonFilter(candidate.Handle))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(candidate.SocketName))
		{
			WorldEntity? entity = candidate.Handle.Entity;
			LockOnPart lockOnPart = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null)?.LockOnParts.GetValueOrDefault(candidate.SocketName);
			if (lockOnPart != null)
			{
				WorldEntity? entity2 = candidate.Handle.Entity;
				CharacterPartComponent targetPartComp = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterPartComponent>() : null);
				WorldEntity? entity3 = candidate.Handle.Entity;
				CharacterSkillComponent targetSkillComp = ((entity3 != null) ? ((Entity)entity3).GetComponent<CharacterSkillComponent>() : null);
				if (!IsValidLockOnPart(lockOnPart, targetPartComp, targetSkillComp))
				{
					return false;
				}
			}
		}
		if (!PassPositionFilter(candidate.Handle, candidate.SocketName))
		{
			return false;
		}
		WorldEntity? entity4 = candidate.Handle.Entity;
		AActor targetActor = ((entity4 == null) ? null : ((Entity)entity4).GetComponent<BaseActorComponent>()?.Owner);
		if (CheckBlock)
		{
			return !IsBlocked(targetActor, TmpTargetLocation);
		}
		return true;
	}

	private static bool IsValidLockOnPart(LockOnPart lockOnPart, CharacterPartComponent? targetPartComp, CharacterSkillComponent? targetSkillComp)
	{
		if (!lockOnPart.SoftLockValid)
		{
			return false;
		}
		if (targetSkillComp != null && targetSkillComp.IgnoreSocketName.Contains(lockOnPart.BoneNameString))
		{
			return false;
		}
		if (targetPartComp != null && !string.IsNullOrEmpty(lockOnPart.EnablePartName))
		{
			CharacterPart valueOrDefault = targetPartComp.PartMapByBone.GetValueOrDefault(lockOnPart.EnablePartName);
			if (valueOrDefault != null && !valueOrDefault.Active)
			{
				return false;
			}
		}
		return true;
	}

	private ScreenShapeTargetSelectionCandidate? BuildCandidate(EntityHandle handle, string socketName)
	{
		if (!PassPositionFilter(handle, socketName))
		{
			return null;
		}
		WorldEntity? entity = handle.Entity;
		AActor targetActor = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
		if (CheckBlock && IsBlocked(targetActor, TmpTargetLocation))
		{
			return null;
		}
		ScreenShapeTargetSelectionCandidate screenShapeTargetSelectionCandidate = new ScreenShapeTargetSelectionCandidate(handle, socketName);
		screenShapeTargetSelectionCandidate.Score = CalculateScore(screenShapeTargetSelectionCandidate, TmpTargetLocation, TmpScreenPosition, TmpOwnerLocation);
		return screenShapeTargetSelectionCandidate;
	}

	private bool PassCommonFilter(EntityHandle handle)
	{
		if (!handle.Valid || handle.Entity == null || (object)handle.Entity == GetOwnerEntity())
		{
			return false;
		}
		AActor? obj = ((Entity)handle.Entity).GetComponent<BaseActorComponent>()?.Owner;
		if (obj == null || !((UnrealObject)obj).IsValid())
		{
			return false;
		}
		if (IsSceneItemTarget(handle))
		{
			return PassSceneItemFilter(handle);
		}
		if (!LockOnUtils.IsValidLockOnTarget(handle))
		{
			return false;
		}
		if (FilterFriend)
		{
			BaseCharacterComponent component = ((Entity)handle.Entity).GetComponent<BaseCharacterComponent>();
			if (component != null && LockOnUtils.CheckFriendCamp((int)component.Actor.Camp))
			{
				return false;
			}
		}
		return true;
	}

	public bool WasSceneItemRecentlyRenderOnScreen(EntityHandle handle, float tolerance = 0.2f)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? entity = handle.Entity;
		SceneItemActorComponent sceneItemActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null);
		if (sceneItemActorComponent == null)
		{
			return false;
		}
		AActor val = sceneItemActorComponent?.CurLevelPrefabShowActor;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			AEffectSystemActor val2 = (AEffectSystemActor)(object)((val is AEffectSystemActor) ? val : null);
			if (val2 != null)
			{
				int handle2 = val2.GetHandle();
				if (!EffectSystem.Instance.IsValid(handle2))
				{
					sceneItemActorComponent.RefreshShowActor();
					val = sceneItemActorComponent.CurLevelPrefabShowActor;
					if (val == null || !((UnrealObject)val).IsValid())
					{
						return false;
					}
				}
			}
			if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.BP_BASEITEM))
			{
				sceneItemActorComponent.RefreshShowActor();
				val = sceneItemActorComponent.CurLevelPrefabShowActor;
				if (val == null || !((UnrealObject)val).IsValid())
				{
					return false;
				}
			}
			return val.WasRecentlyRenderedOnScreen(tolerance);
		}
		return false;
	}

	private bool PassPositionFilter(EntityHandle handle, string socketName)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		WorldEntity? entity = handle.Entity;
		AActor val = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
		WorldEntity? entity2 = handle.Entity;
		bool flag = entity2 != null && (int)(((Entity)entity2).GetComponent<CreatureDataComponent>()?.GetEntityType()).GetValueOrDefault() == 5;
		if (RequireRenderedOnScreen)
		{
			if (flag)
			{
				if (!WasSceneItemRecentlyRenderOnScreen(handle))
				{
					return false;
				}
			}
			else if (val != null && ((UnrealObject)val).IsValid() && !val.WasRecentlyRenderedOnScreen(0.2f))
			{
				return false;
			}
		}
		if (!TryGetTargetLocation(handle, val, socketName, TmpTargetLocation))
		{
			return false;
		}
		if (flag)
		{
			float sceneItemInteractorDistance = GetSceneItemInteractorDistance(handle);
			Vector actorLocationProxy = ((EntityComponent)GetSkillComp()).Entity.GetComponent<BaseActorComponent>().ActorLocationProxy;
			TmpTargetLocation.Subtraction(actorLocationProxy, TmpDeltaVector);
			if (sceneItemInteractorDistance > 0f && TmpDeltaVector.SizeSquared() > (double)(sceneItemInteractorDistance * sceneItemInteractorDistance))
			{
				return false;
			}
		}
		if (!ProjectWorldToScreen(TmpTargetLocation, TmpScreenPosition))
		{
			return false;
		}
		if (!TryGetDistanceToShapeCenterSq(TmpScreenPosition, out var _))
		{
			return false;
		}
		return true;
	}

	private bool IsSceneItemTarget(EntityHandle handle)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		WorldEntity? entity = handle.Entity;
		if (entity == null)
		{
			return false;
		}
		return (int)(((Entity)entity).GetComponent<CreatureDataComponent>()?.GetEntityType()).GetValueOrDefault() == 5;
	}

	private bool PassSceneItemFilter(EntityHandle handle)
	{
		if (!LockSceneItem)
		{
			return false;
		}
		WorldEntity? entity = handle.Entity;
		CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		WorldEntity? entity2 = handle.Entity;
		LevelTagComponent levelTagComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<LevelTagComponent>() : null);
		if (SceneItemInvalidTags.Count > 0 && HasAnySceneItemTag(creatureDataComponent, levelTagComponent, SceneItemInvalidTags))
		{
			return false;
		}
		if (SceneItemTags.Count <= 0)
		{
			return true;
		}
		return HasAnySceneItemTag(creatureDataComponent, levelTagComponent, SceneItemTags);
	}

	private static bool HasAnySceneItemTag(CreatureDataComponent? creatureDataComponent, LevelTagComponent? levelTagComponent, List<string> tags)
	{
		for (int i = 0; i < tags.Count; i++)
		{
			string text = tags[i];
			if (!string.IsNullOrEmpty(text) && ((creatureDataComponent != null && creatureDataComponent.ContainsTag(text)) || (levelTagComponent != null && levelTagComponent.ContainsTagByName(text))))
			{
				return true;
			}
		}
		return false;
	}

	private float GetSceneItemInteractorDistance(EntityHandle handle)
	{
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		int pbDataId = component.GetPbDataId();
		if (PbInteractDistanceCache.ContainsKey(pbDataId))
		{
			return PbInteractDistanceCache[pbDataId];
		}
		if (PbInteractDistanceCache.Count >= 500)
		{
			PbInteractDistanceCache.Clear();
		}
		BaseInfoComponent? baseInfo = component.GetBaseInfo();
		List<IEntityAttachPoint> list = ((baseInfo != null) ? baseInfo.EntityAttachPointList : null);
		if (list != null)
		{
			foreach (IEntityAttachPoint item in list)
			{
				if (item != null && item.Name == SceneItemDistanceKey)
				{
					float num = item.AttachPoint.X ?? (-1f);
					PbInteractDistanceCache[pbDataId] = num;
					return num;
				}
			}
		}
		PbInteractDistanceCache[pbDataId] = -1f;
		return -1f;
	}

	private bool TryGetTargetLocation(EntityHandle handle, AActor? targetActor, string? socketName, Vector outLocation)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble socketLocation;
		if (IsSceneItemTarget(handle))
		{
			WorldEntity? entity = handle.Entity;
			SceneItemActorComponent sceneItemActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemActorComponent>() : null);
			if (sceneItemActorComponent == null)
			{
				return false;
			}
			socketLocation = sceneItemActorComponent.GetSocketLocation(FNameUtil.GetDynamicFName(socketName) ?? FNameUtil.NONE);
			outLocation.FromUeVector(ref socketLocation);
			return true;
		}
		if (!string.IsNullOrEmpty(socketName) && handle.Entity != null)
		{
			Nullable targetSocketTransform = SkillUtils.GetTargetSocketTransform((Entity)(object)handle.Entity, socketName, (ERelativeTransformSpace)0, "屏幕形状索敌", ESocketTransformDefault.BaseActor);
			if (!targetSocketTransform.HasValue)
			{
				return false;
			}
			FTransformDouble value = targetSocketTransform.Value;
			socketLocation = value.GetLocation();
			outLocation.FromUeVector(ref socketLocation);
			return true;
		}
		Nullable lockOnTargetLocation = LockOnUtils.GetLockOnTargetLocation(targetActor);
		if (!lockOnTargetLocation.HasValue)
		{
			return false;
		}
		socketLocation = lockOnTargetLocation.Value;
		outLocation.FromUeVector(ref socketLocation);
		return true;
	}

	private bool ProjectWorldToScreen(Vector worldLocation, Vector2D outScreenPosition)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(worldLocation.ToUeVector(false), outScreenPosition))
		{
			return false;
		}
		outScreenPosition.Set(outScreenPosition.X, outScreenPosition.Y);
		return true;
	}

	protected bool TryGetDistanceToShapeCenterSq(Vector2D screenPosition, out double distanceToShapeCenterSq)
	{
		switch (ShapeType)
		{
		case EScreenShapeTargetSelectionShape.Rect:
		{
			double num3 = screenPosition.X - ShapeCenterX;
			double num4 = screenPosition.Y - ShapeCenterY;
			if (Math.Abs(num3) > RectExtentX || Math.Abs(num4) > RectExtentY)
			{
				distanceToShapeCenterSq = double.MaxValue;
				return false;
			}
			distanceToShapeCenterSq = num3 * num3 + num4 * num4;
			return true;
		}
		case EScreenShapeTargetSelectionShape.Circle:
		{
			double num = screenPosition.X - ShapeCenterX;
			double num2 = screenPosition.Y - ShapeCenterY;
			distanceToShapeCenterSq = num * num + num2 * num2;
			return distanceToShapeCenterSq <= CircleRadius * CircleRadius;
		}
		default:
			distanceToShapeCenterSq = double.MaxValue;
			return false;
		}
	}

	private bool IsBlocked(AActor? targetActor, Vector targetLocation)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent? ownerActorComp = OwnerActorComp;
		if (ownerActorComp != null)
		{
			AActor? owner = ownerActorComp.Owner;
			if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true)
			{
				return LockOnUtils.TraceDetectBlock((UObject?)(object)OwnerActorComp.Owner, TmpOwnerLocation.ToUeVectorOld(), targetLocation.ToUeVectorOld(), targetActor, showLine: false, OwnerTagComp);
			}
		}
		return true;
	}

	private static int CompareCandidate(ScreenShapeTargetSelectionCandidate a, ScreenShapeTargetSelectionCandidate b)
	{
		return b.Score.CompareTo(a.Score);
	}

	private void NormalizeTargetCountParams()
	{
		MaxTargetCount = Math.Max(1, MaxTargetCount);
		TargetCountPerSelection = Math.Max(1, TargetCountPerSelection);
		TargetCountPerSelection = Math.Min(TargetCountPerSelection, MaxTargetCount);
	}

	private bool ValidateSelectionParams()
	{
		if (SearchDistance <= 0f)
		{
			LogInvalidParam("SearchDistance", SearchDistance.ToString());
			return false;
		}
		switch (ShapeType)
		{
		case EScreenShapeTargetSelectionShape.Rect:
			if (RectExtentX <= 0.0)
			{
				LogInvalidParam("RectExtentX", RectExtentX.ToString());
				return false;
			}
			if (RectExtentY <= 0.0)
			{
				LogInvalidParam("RectExtentY", RectExtentY.ToString());
				return false;
			}
			return true;
		case EScreenShapeTargetSelectionShape.Circle:
			if (CircleRadius <= 0.0)
			{
				LogInvalidParam("CircleRadius", CircleRadius.ToString());
				return false;
			}
			return true;
		default:
			LogInvalidParam("ShapeType", ShapeType.ToString());
			return false;
		}
	}

	protected void LogMissingParam(string key)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("AbilityName", AbilityName);
		buffer[1] = ("Key", key);
		instance.Error((ELogModule)35, (ELogAuthor)114, "[ScreenShapeTargetSelection] 参数缺失", (ReadOnlySpan<(string, object)>)buffer);
	}

	protected void LogInvalidParam(string key, string value)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("AbilityName", AbilityName);
		buffer[1] = ("Key", key);
		buffer[2] = ("Value", value);
		instance.Error((ELogModule)35, (ELogAuthor)114, "[ScreenShapeTargetSelection] 参数非法", (ReadOnlySpan<(string, object)>)buffer);
	}
}
