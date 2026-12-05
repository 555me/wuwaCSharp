using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using UnrealEngine;

[TickController(0)]
public class HideActorController : ControllerBase
{
	private static readonly EEntityTypeQuery CHARACTER;

	private static readonly EEntityTypeQuery NPC;

	private bool IsHideMesh;

	private bool IsHideEffect;

	private readonly HashSet<EntityHandle> HiddenEffectSet = new HashSet<EntityHandle>();

	private readonly Dictionary<EntityHandle, int> HiddenMeshMap = new Dictionary<EntityHandle, int>();

	private bool IsHideNpcMesh;

	private bool IsHideNpcEffect;

	private readonly HashSet<EntityHandle> HiddenNpcEffectSet = new HashSet<EntityHandle>();

	private readonly Dictionary<EntityHandle, int> HiddenNpcMeshMap = new Dictionary<EntityHandle, int>();

	private float HideDistance;

	private FName HideBasisBoneName = FNameUtil.NONE;

	private long LastFrameUpdateActor;

	private long LastFrameUpdateNpc;

	private bool HideActorParameterDirty;

	private bool HideNpcParameterDirty;

	private readonly HashSet<EntityHandle> CharacterHandles = new HashSet<EntityHandle>();

	private readonly HashSet<EntityHandle> NpcHandles = new HashSet<EntityHandle>();

	private readonly Vector HideLocation = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private const bool Debug = false;

	private static HideActorController? _Instance;

	public static HideActorController Instance => _Instance;

	protected override bool OnInit()
	{
		IsHideMesh = false;
		IsHideEffect = false;
		HiddenEffectSet.Clear();
		HiddenMeshMap.Clear();
		IsHideNpcMesh = false;
		IsHideNpcEffect = false;
		HiddenNpcEffectSet.Clear();
		HiddenNpcMeshMap.Clear();
		HideActorParameterDirty = false;
		HideNpcParameterDirty = false;
		((ControllerBase)this).PauseTick();
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (!IsHideMesh && !IsHideEffect && !IsHideNpcMesh && !IsHideNpcEffect)
		{
			return;
		}
		if (HideActorParameterDirty || HideNpcParameterDirty)
		{
			HideActorInternal(IsHideMesh, IsHideEffect, forceUpdateEntity: true);
			HideNpcActorInternal(IsHideMesh, IsHideEffect, forceUpdateEntity: true);
		}
		else
		{
			if (!(HideDistance > 0f))
			{
				return;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid() || !(HideBasisBoneName != FNameUtil.NONE))
			{
				return;
			}
			USkeletalMeshComponent mesh = ((ACharacter)Global.BaseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(HideBasisBoneName))
			{
				Vector tmpVector = TmpVector;
				FVectorDouble val = ((USceneComponent)((ACharacter)Global.BaseCharacter).Mesh).D_GetSocketLocation(HideBasisBoneName);
				tmpVector.FromUeVector(ref val);
				if (!HideLocation.Equals(tmpVector, 0.0001))
				{
					HideActorInternal(IsHideMesh, IsHideEffect, forceUpdateEntity: true);
					HideNpcActorInternal(IsHideMesh, IsHideEffect, forceUpdateEntity: true);
				}
			}
		}
	}

	public void HideMesh()
	{
		if (!IsHideMesh)
		{
			IsHideMesh = true;
			HideActorInternal(hideMesh: true, hideEffect: false);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideEffect()
	{
		if (!IsHideEffect)
		{
			IsHideEffect = true;
			HideActorInternal(hideMesh: false, hideEffect: true);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideNpcMesh()
	{
		if (!IsHideNpcMesh)
		{
			IsHideNpcMesh = true;
			HideNpcActorInternal(hideMesh: true, hideEffect: false);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void HideNpcEffect()
	{
		if (!IsHideNpcEffect)
		{
			IsHideNpcEffect = true;
			HideNpcActorInternal(hideMesh: false, hideEffect: true);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void ShowMesh()
	{
		if (IsHideMesh)
		{
			IsHideMesh = false;
			ShowActorInternal(showMesh: true, showEffect: false);
		}
	}

	public void ShowEffect()
	{
		if (IsHideEffect)
		{
			IsHideEffect = false;
			ShowActorInternal(showMesh: false, showEffect: true);
		}
	}

	public void ShowNpcMesh()
	{
		if (IsHideNpcMesh)
		{
			IsHideNpcMesh = false;
			ShowNpcActorInternal(showMesh: true, showEffect: false);
		}
	}

	public void ShowNpcEffect()
	{
		if (IsHideNpcEffect)
		{
			IsHideNpcEffect = false;
			ShowNpcActorInternal(showMesh: false, showEffect: true);
		}
	}

	public void SetHideParameter(float distance, FName boneName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (HideDistance != distance || !(HideBasisBoneName == boneName))
		{
			HideDistance = distance;
			HideBasisBoneName = boneName;
			HideActorParameterDirty = true;
			HideNpcParameterDirty = true;
			((ControllerBase)this).ResumeTick();
		}
	}

	public void ResetHideParameter()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		HideDistance = 0f;
		HideBasisBoneName = FNameUtil.NONE;
		HideActorParameterDirty = false;
		HideNpcParameterDirty = false;
		((ControllerBase)this).PauseTick();
	}

	private void HideActorInternal(bool hideMesh, bool hideEffect, bool forceUpdateEntity = false)
	{
		if (Global.BaseCharacter == null)
		{
			return;
		}
		HashSet<EntityHandle> characterValidHandles = GetCharacterValidHandles(forceUpdateEntity);
		if (HiddenMeshMap.Count > 0)
		{
			List<EntityHandle> list = new List<EntityHandle>();
			foreach (KeyValuePair<EntityHandle, int> item in HiddenMeshMap)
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
				HiddenMeshMap.Remove(item2);
			}
		}
		if (HiddenEffectSet.Count > 0)
		{
			List<EntityHandle> list2 = new List<EntityHandle>();
			foreach (EntityHandle item3 in HiddenEffectSet)
			{
				if (!characterValidHandles.Contains(item3))
				{
					list2.Add(item3);
					if (item3.Valid)
					{
						HideEffectInternal(item3, hidden: false);
					}
				}
			}
			foreach (EntityHandle item4 in list2)
			{
				HiddenEffectSet.Remove(item4);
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
				if (!HiddenMeshMap.ContainsKey(item5) & hideMesh)
				{
					int value2 = component.DisableActor("[HideActorController] 隐藏Mesh");
					HiddenMeshMap[item5] = value2;
				}
				if (!HiddenEffectSet.Contains(item5) & hideEffect)
				{
					HideEffectInternal(item5, hidden: true);
					HiddenEffectSet.Add(item5);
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
		if (HiddenNpcMeshMap.Count > 0)
		{
			List<EntityHandle> list = new List<EntityHandle>();
			foreach (KeyValuePair<EntityHandle, int> item in HiddenNpcMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (!npcValidHandles.Contains(key))
				{
					list.Add(key);
					if (key.Valid)
					{
						((Entity)key.Entity).GetComponent<BaseCharacterComponent>().EnableActor(value);
						HideHeadInfoInternal(key, hidden: false);
					}
				}
			}
			foreach (EntityHandle item2 in list)
			{
				HiddenNpcMeshMap.Remove(item2);
			}
		}
		if (HiddenNpcEffectSet.Count > 0)
		{
			List<EntityHandle> list2 = new List<EntityHandle>();
			foreach (EntityHandle item3 in HiddenNpcEffectSet)
			{
				if (!npcValidHandles.Contains(item3))
				{
					list2.Add(item3);
					if (item3.Valid)
					{
						HideEffectInternal(item3, hidden: false);
					}
				}
			}
			foreach (EntityHandle item4 in list2)
			{
				HiddenNpcEffectSet.Remove(item4);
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
				if (!HiddenNpcMeshMap.ContainsKey(item5) & hideMesh)
				{
					HideHeadInfoInternal(item5, hidden: true);
					int value2 = component.DisableActor("[HideNpcActorController] 隐藏NpcMesh");
					HiddenNpcMeshMap[item5] = value2;
				}
				if (!HiddenNpcEffectSet.Contains(item5) & hideEffect)
				{
					HideEffectInternal(item5, hidden: true);
					HiddenNpcEffectSet.Add(item5);
				}
			}
		}
	}

	private void ShowActorInternal(bool showMesh, bool showEffect)
	{
		if (showMesh)
		{
			foreach (KeyValuePair<EntityHandle, int> item in HiddenMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (key.Valid)
				{
					((Entity)key.Entity).GetComponent<CharacterActorComponent>().EnableActor(value);
				}
			}
			HiddenMeshMap.Clear();
		}
		if (!showEffect)
		{
			return;
		}
		foreach (EntityHandle item2 in HiddenEffectSet)
		{
			if (item2.Valid)
			{
				HideEffectInternal(item2, hidden: false);
			}
		}
		HiddenEffectSet.Clear();
	}

	private void ShowNpcActorInternal(bool showMesh, bool showEffect)
	{
		if (showMesh)
		{
			foreach (KeyValuePair<EntityHandle, int> item in HiddenNpcMeshMap)
			{
				EntityHandle key = item.Key;
				int value = item.Value;
				if (key.Valid)
				{
					((Entity)key.Entity).GetComponent<BaseCharacterComponent>().EnableActor(value);
					HideHeadInfoInternal(key, hidden: false);
				}
			}
			HiddenNpcMeshMap.Clear();
		}
		if (!showEffect)
		{
			return;
		}
		foreach (EntityHandle item2 in HiddenNpcEffectSet)
		{
			if (item2.Valid)
			{
				HideEffectInternal(item2, hidden: false);
			}
		}
		HiddenNpcEffectSet.Clear();
	}

	private HashSet<EntityHandle> GetCharacterValidHandles(bool forceUpdateEntity)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (LastFrameUpdateActor == Time.Instance.Frame && !HideActorParameterDirty && !forceUpdateEntity)
		{
			return CharacterHandles;
		}
		LastFrameUpdateActor = Time.Instance.Frame;
		HideActorParameterDirty = false;
		CharacterHandles.Clear();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (HideDistance > 0f && baseCharacter != null && ((UnrealObject)baseCharacter).IsValid() && HideBasisBoneName != FNameUtil.NONE)
		{
			USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(HideBasisBoneName))
			{
				Vector hideLocation = HideLocation;
				FVectorDouble val = ((USceneComponent)((ACharacter)baseCharacter).Mesh).D_GetSocketLocation(HideBasisBoneName);
				hideLocation.FromUeVector(ref val);
				CreatureModel.Instance.GetEntitiesInRangeWithLocation(hideLocation, HideDistance, CHARACTER, CharacterHandles);
				return CharacterHandles;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("baseCharacter", (baseCharacter != null) ? new bool?(((UnrealObject)baseCharacter).IsValid()) : ((bool?)null));
		buffer[1] = ("HideDistance", HideDistance);
		buffer[2] = ("HideBasisBoneName", HideBasisBoneName);
		ref(string, object) reference = ref buffer[3];
		bool? flag;
		if (baseCharacter == null)
		{
			flag = null;
		}
		else
		{
			USkeletalMeshComponent mesh2 = ((ACharacter)baseCharacter).Mesh;
			flag = ((mesh2 != null) ? new bool?(((USceneComponent)mesh2).DoesSocketExist(HideBasisBoneName)) : ((bool?)null));
		}
		reference = ("SocketExist", flag);
		instance.Info((ELogModule)29, (ELogAuthor)58, "[HideActorController][Actor]隐藏全部角色", (ReadOnlySpan<(string, object)>)buffer);
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities != null)
		{
			foreach (EntityHandle item in allEntities)
			{
				CharacterHandles.Add(item);
			}
		}
		return CharacterHandles;
	}

	private HashSet<EntityHandle> GetNpcValidHandles(bool forceUpdateEntity)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (LastFrameUpdateNpc == Time.Instance.Frame && !HideNpcParameterDirty && !forceUpdateEntity)
		{
			return NpcHandles;
		}
		LastFrameUpdateNpc = Time.Instance.Frame;
		HideNpcParameterDirty = false;
		NpcHandles.Clear();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (HideDistance > 0f && baseCharacter != null && ((UnrealObject)baseCharacter).IsValid() && HideBasisBoneName != FNameUtil.NONE)
		{
			USkeletalMeshComponent mesh = ((ACharacter)baseCharacter).Mesh;
			if (mesh != null && ((USceneComponent)mesh).DoesSocketExist(HideBasisBoneName))
			{
				Vector hideLocation = HideLocation;
				FVectorDouble val = ((USceneComponent)((ACharacter)baseCharacter).Mesh).D_GetSocketLocation(HideBasisBoneName);
				hideLocation.FromUeVector(ref val);
				CreatureModel.Instance.GetEntitiesInRangeWithLocation(hideLocation, HideDistance, NPC, NpcHandles);
				return NpcHandles;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("baseCharacter", (baseCharacter != null) ? new bool?(((UnrealObject)baseCharacter).IsValid()) : ((bool?)null));
		buffer[1] = ("HideDistance", HideDistance);
		buffer[2] = ("HideBasisBoneName", HideBasisBoneName);
		ref(string, object) reference = ref buffer[3];
		bool? flag;
		if (baseCharacter == null)
		{
			flag = null;
		}
		else
		{
			USkeletalMeshComponent mesh2 = ((ACharacter)baseCharacter).Mesh;
			flag = ((mesh2 != null) ? new bool?(((USceneComponent)mesh2).DoesSocketExist(HideBasisBoneName)) : ((bool?)null));
		}
		reference = ("SocketExist", flag);
		instance.Info((ELogModule)29, (ELogAuthor)58, "[HideActorController][Npc]隐藏全部角色", (ReadOnlySpan<(string, object)>)buffer);
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities != null)
		{
			foreach (EntityHandle item in allEntities)
			{
				NpcHandles.Add(item);
			}
		}
		return NpcHandles;
	}

	private void HideEffectInternal(EntityHandle handle, bool hidden)
	{
		((Entity)handle.Entity).GetComponent<CharacterSkillComponent>()?.CurrentSkill?.SetEffectHidden(hidden);
		((Entity)handle.Entity).GetComponent<CharacterGameplayCueComponent>()?.SetHidden(hidden);
	}

	private void HideHeadInfoInternal(EntityHandle handle, bool hidden)
	{
		((Entity)handle.Entity).GetComponent<PawnHeadInfoComponent>()?.EnableHeadInfo(!hidden);
	}

	protected override bool OnClear()
	{
		IsHideMesh = false;
		IsHideEffect = false;
		ShowActorInternal(showMesh: true, showEffect: true);
		IsHideNpcMesh = false;
		IsHideNpcEffect = false;
		ShowNpcActorInternal(showMesh: true, showEffect: true);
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
		CHARACTER = (EEntityTypeQuery)448;
		NPC = (EEntityTypeQuery)112;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public HideActorController()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
