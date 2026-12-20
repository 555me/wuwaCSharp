using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Effect;
using UnrealEngine;

[TickController(0)]
public class HideActorController : ControllerBase
{
	private static readonly EEntityTypeQuery Character;

	private static readonly EEntityTypeQuery Npc;

	private const int CUSTOM_ENTITY_SEARCH_DEPTH = 3;

	private bool isHideMesh;

	private bool isHideEffect;

	private readonly HashSet<EntityHandle> hiddenEffectSet = new HashSet<EntityHandle>();

	private readonly Dictionary<EntityHandle, int> hiddenMeshMap = new Dictionary<EntityHandle, int>();

	private bool isHideNpcMesh;

	private bool isHideNpcEffect;

	private readonly HashSet<EntityHandle> hiddenNpcEffectSet = new HashSet<EntityHandle>();

	private readonly Dictionary<EntityHandle, int> hiddenNpcMeshMap = new Dictionary<EntityHandle, int>();

	private bool isHideTeammateMesh;

	private bool isHideTeammateEffect;

	private readonly HashSet<EntityHandle> hiddenTeammateEffectSet = new HashSet<EntityHandle>();

	private readonly Dictionary<EntityHandle, int> hiddenTeammateMeshMap = new Dictionary<EntityHandle, int>();

	private float hideDistance;

	private FName hideBasisBoneName = FNameUtil.NONE;

	private long lastFrameUpdateActor;

	private long lastFrameUpdateNpc;

	private long lastFrameUpdateTeammate;

	private bool hideActorParameterDirty;

	private bool hideNpcParameterDirty;

	private bool hideTeammateParameterDirty;

	private readonly HashSet<EntityHandle> characterHandles = new HashSet<EntityHandle>();

	private readonly HashSet<EntityHandle> npcHandles = new HashSet<EntityHandle>();

	private readonly HashSet<EntityHandle> teammateHandles = new HashSet<EntityHandle>();

	private readonly Vector hideLocation = Vector.Create();

	private readonly Vector tmpVector = Vector.Create();

	private const bool DEBUG = false;

	private static HideActorController? _Instance;

	public static HideActorController Instance => _Instance;

	protected override bool OnInit()
	{
		isHideMesh = false;
		isHideEffect = false;
		hiddenEffectSet.Clear();
		hiddenMeshMap.Clear();
		isHideNpcMesh = false;
		isHideNpcEffect = false;
		hiddenNpcEffectSet.Clear();
		hiddenNpcMeshMap.Clear();
		isHideTeammateMesh = false;
		isHideTeammateEffect = false;
		hiddenTeammateEffectSet.Clear();
		hiddenTeammateMeshMap.Clear();
		hideActorParameterDirty = false;
		hideNpcParameterDirty = false;
		hideTeammateParameterDirty = false;
		((ControllerBase)this).PauseTick();
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (!isHideMesh && !isHideEffect && !isHideNpcMesh && !isHideNpcEffect && !isHideTeammateMesh && !isHideTeammateEffect)
		{
			return;
		}
		if (hideActorParameterDirty || hideNpcParameterDirty || hideTeammateParameterDirty)
		{
			HideActorInternal(isHideMesh, isHideEffect, forceUpdateEntity: true);
			HideNpcActorInternal(isHideNpcMesh, isHideNpcEffect, forceUpdateEntity: true);
			HideTeammateActorInternal(isHideTeammateMesh, isHideTeammateEffect, forceUpdateEntity: true);
		}
		else
		{
			if (!(hideDistance > 0f))
			{
				return;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid() || !(hideBasisBoneName != FNameUtil.NONE))
			{
				return;
			}
			USkeletalMeshComponent mesh = ((ACharacter)Global.BaseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(hideBasisBoneName))
			{
				Vector val = tmpVector;
				FVectorDouble val2 = ((USceneComponent)((ACharacter)Global.BaseCharacter).Mesh).D_GetSocketLocation(hideBasisBoneName);
				val.FromUeVector(ref val2);
				if (!hideLocation.Equals(val, 0.0001))
				{
					HideActorInternal(isHideMesh, isHideEffect, forceUpdateEntity: true);
					HideNpcActorInternal(isHideNpcMesh, isHideNpcEffect, forceUpdateEntity: true);
					HideTeammateActorInternal(isHideTeammateMesh, isHideTeammateEffect, forceUpdateEntity: true);
				}
			}
		}
	}

	public void HideMesh()
	{
		if (!isHideMesh)
		{
			isHideMesh = true;
			HideActorInternal(hideMesh: true, hideEffect: false);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideEffect()
	{
		if (!isHideEffect)
		{
			isHideEffect = true;
			HideActorInternal(hideMesh: false, hideEffect: true);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideNpcMesh()
	{
		if (!isHideNpcMesh)
		{
			isHideNpcMesh = true;
			HideNpcActorInternal(hideMesh: true, hideEffect: false);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideNpcEffect()
	{
		if (!isHideNpcEffect)
		{
			isHideNpcEffect = true;
			HideNpcActorInternal(hideMesh: false, hideEffect: true);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideTeammateMesh()
	{
		if (!isHideTeammateMesh)
		{
			isHideTeammateMesh = true;
			HideTeammateActorInternal(hideMesh: true, hideEffect: false);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideTeammateEffect()
	{
		if (!isHideTeammateEffect)
		{
			isHideTeammateEffect = true;
			HideTeammateActorInternal(hideMesh: false, hideEffect: true);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void ShowMesh()
	{
		if (isHideMesh)
		{
			isHideMesh = false;
			ShowActorInternal(showMesh: true, showEffect: false);
		}
	}

	public void ShowEffect()
	{
		if (isHideEffect)
		{
			isHideEffect = false;
			ShowActorInternal(showMesh: false, showEffect: true);
		}
	}

	public void ShowNpcMesh()
	{
		if (isHideNpcMesh)
		{
			isHideNpcMesh = false;
			ShowNpcActorInternal(showMesh: true, showEffect: false);
		}
	}

	public void ShowNpcEffect()
	{
		if (isHideNpcEffect)
		{
			isHideNpcEffect = false;
			ShowNpcActorInternal(showMesh: false, showEffect: true);
		}
	}

	public void ShowTeammateMesh()
	{
		if (isHideTeammateMesh)
		{
			isHideTeammateMesh = false;
			ShowTeammateActorInternal(showMesh: true, showEffect: false);
		}
	}

	public void ShowTeammateEffect()
	{
		if (isHideTeammateEffect)
		{
			isHideTeammateEffect = false;
			ShowTeammateActorInternal(showMesh: false, showEffect: true);
		}
	}

	public void SetHideParameter(float distance, FName boneName)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsNearlyEqual((double)hideDistance, (double)distance, (double?)null) || !(hideBasisBoneName == boneName))
		{
			hideDistance = distance;
			hideBasisBoneName = boneName;
			hideActorParameterDirty = true;
			hideNpcParameterDirty = true;
			hideTeammateParameterDirty = true;
			((ControllerBase)this).ResumeTick();
		}
	}

	public void ResetHideParameter()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		hideDistance = 0f;
		hideBasisBoneName = FNameUtil.NONE;
		hideActorParameterDirty = false;
		hideNpcParameterDirty = false;
		hideTeammateParameterDirty = false;
		((ControllerBase)this).PauseTick();
	}

	private void HideActorInternal(bool hideMesh, bool hideEffect, bool forceUpdateEntity = false)
	{
		if (Global.BaseCharacter == null)
		{
			return;
		}
		HashSet<EntityHandle> characterValidHandles = GetCharacterValidHandles(forceUpdateEntity);
		if (hiddenMeshMap.Count > 0)
		{
			List<EntityHandle> list = new List<EntityHandle>();
			foreach (KeyValuePair<EntityHandle, int> item in hiddenMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (!characterValidHandles.Contains(key))
				{
					list.Add(key);
					if (key.Valid)
					{
						((Entity)key.Entity).GetComponent<CharacterActorComponent>().EnableActor(value);
					}
				}
			}
			foreach (EntityHandle item2 in list)
			{
				hiddenMeshMap.Remove(item2);
			}
		}
		if (hiddenEffectSet.Count > 0)
		{
			List<EntityHandle> list2 = new List<EntityHandle>();
			foreach (EntityHandle item3 in hiddenEffectSet)
			{
				if (!characterValidHandles.Contains(item3))
				{
					list2.Add(item3);
					if (item3.Valid)
					{
						HideEffectInternal(item3, hidden: false, EEffectHiddenReason.HideCharacter);
					}
				}
			}
			foreach (EntityHandle item4 in list2)
			{
				hiddenEffectSet.Remove(item4);
			}
		}
		foreach (EntityHandle item5 in characterValidHandles)
		{
			if (!item5.Valid || !item5.IsInit || !((Entity)item5.Entity).Active)
			{
				continue;
			}
			CharacterActorComponent component = ((Entity)item5.Entity).GetComponent<CharacterActorComponent>();
			TsBaseCharacter tsBaseCharacter = component?.Actor;
			if (tsBaseCharacter != null && tsBaseCharacter != Global.BaseCharacter && CampUtils.GetCampRelationship(tsBaseCharacter.Camp, Global.BaseCharacter.Camp) != ERelation.Friend)
			{
				if (!hiddenMeshMap.ContainsKey(item5) & hideMesh)
				{
					int value2 = component.DisableActor("[HideActorController] 隐藏Mesh");
					hiddenMeshMap[item5] = value2;
				}
				if (!hiddenEffectSet.Contains(item5) & hideEffect)
				{
					HideEffectInternal(item5, hidden: true, EEffectHiddenReason.HideCharacter);
					hiddenEffectSet.Add(item5);
				}
			}
		}
	}

	private void HideNpcActorInternal(bool hideMesh, bool hideEffect, bool forceUpdateEntity = false)
	{
		if (Global.BaseCharacter == null)
		{
			return;
		}
		HashSet<EntityHandle> npcValidHandles = GetNpcValidHandles(forceUpdateEntity);
		if (hiddenNpcMeshMap.Count > 0)
		{
			List<EntityHandle> list = new List<EntityHandle>();
			foreach (KeyValuePair<EntityHandle, int> item in hiddenNpcMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (!npcValidHandles.Contains(key))
				{
					list.Add(key);
					if (key.Valid)
					{
						((Entity)key.Entity).GetComponent<BaseCharacterComponent>().EnableActor(value);
						HideHeadInfoInternal(key, hidden: false, EHeadInfoHiddenReason.HideNpc);
					}
				}
			}
			foreach (EntityHandle item2 in list)
			{
				hiddenNpcMeshMap.Remove(item2);
			}
		}
		if (hiddenNpcEffectSet.Count > 0)
		{
			List<EntityHandle> list2 = new List<EntityHandle>();
			foreach (EntityHandle item3 in hiddenNpcEffectSet)
			{
				if (!npcValidHandles.Contains(item3))
				{
					list2.Add(item3);
					if (item3.Valid)
					{
						HideEffectInternal(item3, hidden: false, EEffectHiddenReason.HideNpc);
					}
				}
			}
			foreach (EntityHandle item4 in list2)
			{
				hiddenNpcEffectSet.Remove(item4);
			}
		}
		foreach (EntityHandle item5 in npcValidHandles)
		{
			if (!item5.Valid || !item5.IsInit || !((Entity)item5.Entity).Active)
			{
				continue;
			}
			BaseCharacterComponent component = ((Entity)item5.Entity).GetComponent<BaseCharacterComponent>();
			TsBaseCharacter tsBaseCharacter = component?.Actor;
			if (tsBaseCharacter == null || tsBaseCharacter == Global.BaseCharacter)
			{
				continue;
			}
			CreatureDataComponent component2 = ((Entity)item5.Entity).GetComponent<CreatureDataComponent>();
			if (component2 != null && ((EntityComponent)component2).Valid && component2.IsNpc())
			{
				if (!hiddenNpcMeshMap.ContainsKey(item5) & hideMesh)
				{
					HideHeadInfoInternal(item5, hidden: true, EHeadInfoHiddenReason.HideNpc);
					int value2 = component.DisableActor("[HideNpcActorController] 隐藏NpcMesh");
					hiddenNpcMeshMap[item5] = value2;
				}
				if (!hiddenNpcEffectSet.Contains(item5) & hideEffect)
				{
					HideEffectInternal(item5, hidden: true, EEffectHiddenReason.HideNpc);
					hiddenNpcEffectSet.Add(item5);
				}
			}
		}
	}

	private void HideTeammateActorInternal(bool hideMesh, bool hideEffect, bool forceUpdateEntity = false)
	{
		if (Global.BaseCharacter == null)
		{
			return;
		}
		HashSet<EntityHandle> teammateValidHandles = GetTeammateValidHandles(forceUpdateEntity);
		if (hiddenTeammateMeshMap.Count > 0)
		{
			List<EntityHandle> list = new List<EntityHandle>();
			foreach (KeyValuePair<EntityHandle, int> item in hiddenTeammateMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (!teammateValidHandles.Contains(key))
				{
					list.Add(key);
					if (key.Valid)
					{
						((Entity)key.Entity).GetComponent<BaseActorComponent>()?.EnableActor(value);
						HideHeadInfoInternal(key, hidden: false, EHeadInfoHiddenReason.HideTeammate);
					}
				}
			}
			foreach (EntityHandle item2 in list)
			{
				hiddenTeammateMeshMap.Remove(item2);
			}
		}
		if (hiddenTeammateEffectSet.Count > 0)
		{
			List<EntityHandle> list2 = new List<EntityHandle>();
			foreach (EntityHandle item3 in hiddenTeammateEffectSet)
			{
				if (!teammateValidHandles.Contains(item3))
				{
					list2.Add(item3);
					if (item3.Valid)
					{
						HideEffectInternal(item3, hidden: false, EEffectHiddenReason.HideTeammate);
					}
				}
			}
			foreach (EntityHandle item4 in list2)
			{
				hiddenTeammateEffectSet.Remove(item4);
			}
		}
		foreach (EntityHandle item5 in teammateValidHandles)
		{
			if (!hiddenTeammateMeshMap.ContainsKey(item5) & hideMesh)
			{
				BaseActorComponent component = ((Entity)item5.Entity).GetComponent<BaseActorComponent>();
				if (component != null)
				{
					HideHeadInfoInternal(item5, hidden: true, EHeadInfoHiddenReason.HideTeammate);
					hiddenTeammateMeshMap[item5] = component.DisableActor("[HideActorController] 隐藏队友Mesh");
				}
			}
			if (!hiddenTeammateEffectSet.Contains(item5) & hideEffect)
			{
				HideEffectInternal(item5, hidden: true, EEffectHiddenReason.HideTeammate);
				hiddenTeammateEffectSet.Add(item5);
			}
		}
	}

	private void ShowActorInternal(bool showMesh, bool showEffect)
	{
		if (showMesh)
		{
			foreach (KeyValuePair<EntityHandle, int> item in hiddenMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (key.Valid)
				{
					((Entity)key.Entity).GetComponent<CharacterActorComponent>().EnableActor(value);
				}
			}
			hiddenMeshMap.Clear();
		}
		if (!showEffect)
		{
			return;
		}
		foreach (EntityHandle item2 in hiddenEffectSet)
		{
			if (item2.Valid)
			{
				HideEffectInternal(item2, hidden: false, EEffectHiddenReason.HideCharacter);
			}
		}
		hiddenEffectSet.Clear();
	}

	private void ShowNpcActorInternal(bool showMesh, bool showEffect)
	{
		if (showMesh)
		{
			foreach (KeyValuePair<EntityHandle, int> item in hiddenNpcMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (key.Valid)
				{
					((Entity)key.Entity).GetComponent<BaseCharacterComponent>().EnableActor(value);
					HideHeadInfoInternal(key, hidden: false, EHeadInfoHiddenReason.HideNpc);
				}
			}
			hiddenNpcMeshMap.Clear();
		}
		if (!showEffect)
		{
			return;
		}
		foreach (EntityHandle item2 in hiddenNpcEffectSet)
		{
			if (item2.Valid)
			{
				HideEffectInternal(item2, hidden: false, EEffectHiddenReason.HideNpc);
			}
		}
		hiddenNpcEffectSet.Clear();
	}

	private void ShowTeammateActorInternal(bool showMesh, bool showEffect)
	{
		if (showMesh)
		{
			foreach (KeyValuePair<EntityHandle, int> item in hiddenTeammateMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (key.Valid)
				{
					((Entity)key.Entity).GetComponent<BaseActorComponent>()?.EnableActor(value);
					HideHeadInfoInternal(key, hidden: false, EHeadInfoHiddenReason.HideTeammate);
				}
			}
			hiddenTeammateMeshMap.Clear();
		}
		if (!showEffect)
		{
			return;
		}
		foreach (EntityHandle item2 in hiddenTeammateEffectSet)
		{
			if (item2.Valid)
			{
				HideEffectInternal(item2, hidden: false, EEffectHiddenReason.HideTeammate);
			}
		}
		hiddenTeammateEffectSet.Clear();
	}

	private HashSet<EntityHandle> GetCharacterValidHandles(bool forceUpdateEntity)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (lastFrameUpdateActor == Time.Instance.Frame && !hideActorParameterDirty && !forceUpdateEntity)
		{
			return characterHandles;
		}
		lastFrameUpdateActor = Time.Instance.Frame;
		hideActorParameterDirty = false;
		characterHandles.Clear();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (hideDistance > 0f && baseCharacter != null && ((UnrealObject)baseCharacter).IsValid() && hideBasisBoneName != FNameUtil.NONE)
		{
			USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(hideBasisBoneName))
			{
				Vector val = hideLocation;
				FVectorDouble val2 = ((USceneComponent)((ACharacter)baseCharacter).Mesh).D_GetSocketLocation(hideBasisBoneName);
				val.FromUeVector(ref val2);
				CreatureModel.Instance.GetEntitiesInRangeWithLocation(val, hideDistance, Character, characterHandles);
				AddDelayRemoveCharacterHandles(checkDistance: true);
				return characterHandles;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("baseCharacter", (baseCharacter != null) ? new bool?(((UnrealObject)baseCharacter).IsValid()) : ((bool?)null));
		buffer[1] = ("HideDistance", hideDistance);
		buffer[2] = ("HideBasisBoneName", hideBasisBoneName);
		ref(string, object) reference = ref buffer[3];
		bool? flag;
		if (baseCharacter == null)
		{
			flag = null;
		}
		else
		{
			USkeletalMeshComponent mesh2 = ((ACharacter)baseCharacter).Mesh;
			flag = ((mesh2 != null) ? new bool?(((USceneComponent)mesh2).DoesSocketExist(hideBasisBoneName)) : ((bool?)null));
		}
		reference = ("SocketExist", flag);
		instance.Info((ELogModule)29, (ELogAuthor)58, "[HideActorController][Actor]隐藏全部角色", (ReadOnlySpan<(string, object)>)buffer);
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			characterHandles.Add(allEntity);
		}
		AddDelayRemoveCharacterHandles(checkDistance: false);
		return characterHandles;
	}

	private void AddDelayRemoveCharacterHandles(bool checkDistance)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		foreach (EntityHandle allEntity in CreatureModel.Instance.DelayRemoveContainer.GetAllEntities())
		{
			if (!allEntity.Valid || !allEntity.IsInit || !((Entity)allEntity.Entity).Active)
			{
				continue;
			}
			if (checkDistance)
			{
				CharacterActorComponent component = ((Entity)allEntity.Entity).GetComponent<CharacterActorComponent>();
				Nullable val = ((Entity)allEntity.Entity).GameBudgetConfig?.GroupName;
				if (component == null || !((EntityComponent)component).Valid)
				{
					continue;
				}
				TsBaseCharacter actor = component.Actor;
				if (actor == null || !((UnrealObject)actor).IsValid() || !val.HasValue)
				{
					continue;
				}
				bool flag = false;
				for (int i = 0; i < 9; i++)
				{
					if ((Character & (1 << i)) != 0 && val.Value == EntityHelperConstants.GlobalEntityTypeQueryName[i])
					{
						flag = true;
						break;
					}
				}
				if (!flag || Vector.DistSquared(component.ActorLocationProxy, hideLocation) > Math.Pow(hideDistance, 2.0))
				{
					continue;
				}
			}
			characterHandles.Add(allEntity);
		}
	}

	private HashSet<EntityHandle> GetNpcValidHandles(bool forceUpdateEntity)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (lastFrameUpdateNpc == Time.Instance.Frame && !hideNpcParameterDirty && !forceUpdateEntity)
		{
			return npcHandles;
		}
		lastFrameUpdateNpc = Time.Instance.Frame;
		hideNpcParameterDirty = false;
		npcHandles.Clear();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (hideDistance > 0f && baseCharacter != null && ((UnrealObject)baseCharacter).IsValid() && hideBasisBoneName != FNameUtil.NONE)
		{
			USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(hideBasisBoneName))
			{
				Vector val = hideLocation;
				FVectorDouble val2 = ((USceneComponent)((ACharacter)baseCharacter).Mesh).D_GetSocketLocation(hideBasisBoneName);
				val.FromUeVector(ref val2);
				CreatureModel.Instance.GetEntitiesInRangeWithLocation(val, hideDistance, Npc, npcHandles);
				return npcHandles;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("baseCharacter", (baseCharacter != null) ? new bool?(((UnrealObject)baseCharacter).IsValid()) : ((bool?)null));
		buffer[1] = ("HideDistance", hideDistance);
		buffer[2] = ("HideBasisBoneName", hideBasisBoneName);
		ref(string, object) reference = ref buffer[3];
		bool? flag;
		if (baseCharacter == null)
		{
			flag = null;
		}
		else
		{
			USkeletalMeshComponent mesh2 = ((ACharacter)baseCharacter).Mesh;
			flag = ((mesh2 != null) ? new bool?(((USceneComponent)mesh2).DoesSocketExist(hideBasisBoneName)) : ((bool?)null));
		}
		reference = ("SocketExist", flag);
		instance.Info((ELogModule)29, (ELogAuthor)58, "[HideActorController][Npc]隐藏全部角色", (ReadOnlySpan<(string, object)>)buffer);
		foreach (EntityHandle allEntity in CreatureModel.Instance.GetAllEntities())
		{
			npcHandles.Add(allEntity);
		}
		return npcHandles;
	}

	private HashSet<EntityHandle> GetTeammateValidHandles(bool forceUpdateEntity)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (lastFrameUpdateTeammate == Time.Instance.Frame && !hideTeammateParameterDirty && !forceUpdateEntity)
		{
			return teammateHandles;
		}
		lastFrameUpdateTeammate = Time.Instance.Frame;
		hideTeammateParameterDirty = false;
		teammateHandles.Clear();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		int num = baseCharacter?.GetEntityIdNoBlueprint() ?? 0;
		bool useDistance = false;
		if (hideDistance > 0f && baseCharacter != null && ((UnrealObject)baseCharacter).IsValid() && hideBasisBoneName != FNameUtil.NONE)
		{
			USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(hideBasisBoneName))
			{
				useDistance = true;
				Vector val = hideLocation;
				FVectorDouble val2 = ((USceneComponent)((ACharacter)baseCharacter).Mesh).D_GetSocketLocation(hideBasisBoneName);
				val.FromUeVector(ref val2);
			}
		}
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			EntityHandle entityHandle = teamItem.EntityHandle;
			if (entityHandle != null && entityHandle.Id != num)
			{
				TryAddTeammateHandle(entityHandle, useDistance);
				AddCustomEntityHandles(entityHandle, useDistance, 1);
			}
		}
		foreach (EntityHandle characterValidHandle in GetCharacterValidHandles(forceUpdateEntity))
		{
			if (characterValidHandle.Id != num && CharacterUtils.IsCharacterMonsterOrSummoned(characterValidHandle))
			{
				TsBaseCharacter tsBaseCharacter = ((Entity)characterValidHandle.Entity).GetComponent<CharacterActorComponent>()?.Actor;
				if (tsBaseCharacter != null && baseCharacter != null && CampUtils.GetCampRelationship(tsBaseCharacter.Camp, baseCharacter.Camp) == ERelation.Friend)
				{
					TryAddTeammateHandle(characterValidHandle, useDistance);
					AddCustomEntityHandles(characterValidHandle, useDistance, 1);
				}
			}
		}
		return teammateHandles;
	}

	private void AddCustomEntityHandles(EntityHandle owner, bool useDistance, int depth)
	{
		if (depth <= 3 && owner.Valid)
		{
			CreatureDataComponent component = ((Entity)owner.Entity).GetComponent<CreatureDataComponent>();
			if (component != null)
			{
				AddCustomEntityHandlesByIds(component.CustomServerEntityIds, useDistance, depth);
				AddCustomEntityHandlesByIds(component.VisionServerEntityIds, useDistance, depth);
			}
		}
	}

	private void AddCustomEntityHandlesByIds(IList<long> creatureDataIds, bool useDistance, int depth)
	{
		foreach (long creatureDataId in creatureDataIds)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
			if (entity != null)
			{
				TryAddTeammateHandle(entity, useDistance);
				AddCustomEntityHandles(entity, useDistance, depth + 1);
			}
		}
	}

	private void TryAddTeammateHandle(EntityHandle handle, bool useDistance)
	{
		if (!handle.Valid || !handle.IsInit)
		{
			return;
		}
		if (useDistance)
		{
			BaseActorComponent component = ((Entity)handle.Entity).GetComponent<BaseActorComponent>();
			if (component == null || Vector.DistSquared(component.ActorLocationProxy, hideLocation) > (double)(hideDistance * hideDistance))
			{
				return;
			}
		}
		teammateHandles.Add(handle);
	}

	private void HideEffectInternal(EntityHandle handle, bool hidden, EEffectHiddenReason reason)
	{
		((Entity)handle.Entity).GetComponent<CharacterSkillComponent>()?.CurrentSkill?.SetEffectHidden(hidden, reason);
		((Entity)handle.Entity).GetComponent<CharacterGameplayCueComponent>()?.SetHidden(hidden, reason);
	}

	private void HideHeadInfoInternal(EntityHandle handle, bool hidden, EHeadInfoHiddenReason reason)
	{
		((Entity)handle.Entity).GetComponent<PawnHeadInfoComponent>()?.EnableHeadInfo(!hidden, reason);
	}

	protected override bool OnClear()
	{
		isHideMesh = false;
		isHideEffect = false;
		ShowActorInternal(showMesh: true, showEffect: true);
		isHideNpcMesh = false;
		isHideNpcEffect = false;
		ShowNpcActorInternal(showMesh: true, showEffect: true);
		isHideTeammateMesh = false;
		isHideTeammateEffect = false;
		ShowTeammateActorInternal(showMesh: true, showEffect: true);
		ResetHideParameter();
		return true;
	}

	public static HideActorController GetOrCreateInstance()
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
		_Instance = new HideActorController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HideActorController()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Character = (EEntityTypeQuery)448;
		Npc = (EEntityTypeQuery)112;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public HideActorController()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
	}
}
