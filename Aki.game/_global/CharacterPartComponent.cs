using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using Google.Protobuf.Collections;
using UnrealEngine;

public class CharacterPartComponent : EntityComponent
{
	public TsBaseCharacter? BaseChar;

	public CharacterActorComponent? ActorComp;

	public BaseTagComponent? TagComponent;

	public UDataTable? DtCharacterPart;

	public CharacterPart[]? Parts;

	public Dictionary<string, CharacterPart>? PartMapByBone;

	public Dictionary<string, CharacterPart>? PartMapByTag;

	public Dictionary<string, CharacterPart>? WeaknessByBone;

	public Dictionary<string, string>? PartForwardByBone;

	public Dictionary<string, string>? GroupMapByBone;

	public Dictionary<string, CharacterPart>? PartMapByCombineBone;

	private ITagTask[]? PartActiveTagChangeTaskList;

	private PartComponentPb? PartComponentPb;

	private bool IsMultiPartInternal;

	public bool IsMultiPart => IsMultiPartInternal;

	public override bool NeedInitInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		if (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().ComponentDataMap.TryGetValue("PartComponent", out EntityComponentPb value))
		{
			PartComponentPb = ((value != null) ? value.PartComponent : null);
		}
		Parts = new CharacterPart[0];
		PartMapByBone = new Dictionary<string, CharacterPart>();
		PartMapByTag = new Dictionary<string, CharacterPart>();
		GroupMapByBone = new Dictionary<string, string>();
		WeaknessByBone = new Dictionary<string, CharacterPart>();
		PartForwardByBone = new Dictionary<string, string>();
		PartActiveTagChangeTaskList = new ITagTask[0];
		return true;
	}

	protected override bool OnInit()
	{
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>().Actor?.DtCharacterPart != null)
		{
			IsMultiPartInternal = true;
		}
		return true;
	}

	protected override void OnActivate()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMultiPartInternal)
		{
			return;
		}
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		BaseChar = ActorComp.Actor;
		DtCharacterPart = BaseChar.DtCharacterPart;
		List<SCharacterPart> dataTableAllRowFromTable = DataTableUtil.GetDataTableAllRowFromTable<SCharacterPart>(DtCharacterPart);
		PartComponentPb partComponentPb = PartComponentPb;
		List<CharacterPart> list = new List<CharacterPart>();
		List<ITagTask> list2 = new List<ITagTask>();
		for (int i = 0; i < dataTableAllRowFromTable.Count; i++)
		{
			SCharacterPart sCharacterPart = dataTableAllRowFromTable[i];
			CharacterPart characterPart = new CharacterPart(((EntityComponent)this).Entity, i, sCharacterPart);
			list.Add(characterPart);
			PartMapByBone.Add(sCharacterPart.部位名, characterPart);
			int num = sCharacterPart.骨骼名.Num();
			bool isWeakness = characterPart.IsWeakness;
			for (int j = 0; j < num; j++)
			{
				string key = sCharacterPart.骨骼名.Get(j);
				GroupMapByBone.Add(key, sCharacterPart.部位名);
				if (isWeakness)
				{
					WeaknessByBone.Add(key, characterPart);
				}
			}
			TMap<string, string> 碰撞框朝向 = sCharacterPart.碰撞框朝向;
			if (碰撞框朝向 != null)
			{
				int maxIndex = 碰撞框朝向.GetMaxIndex();
				for (int k = 0; k < maxIndex; k++)
				{
					if (碰撞框朝向.IsValidIndex(k))
					{
						string key2 = 碰撞框朝向.GetKey(k);
						string text = 碰撞框朝向.Get(key2);
						if (text != null)
						{
							PartForwardByBone[key2] = text;
						}
					}
				}
			}
			TagComponent.RemoveTag(GameplayTagExtensions.TagId(sCharacterPart.部位标签));
			Dictionary<string, CharacterPart>? partMapByTag = PartMapByTag;
			FGameplayTag 部位标签 = sCharacterPart.部位标签;
			if (partMapByTag.ContainsKey(((object)部位标签.TagName/*cast due to constrained. prefix*/).ToString()))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Part, ((EntityComponent)this).Entity, "部位标签重复注册", ("v", (object)sCharacterPart.部位标签.TagName));
			}
			Dictionary<string, CharacterPart>? partMapByTag2 = PartMapByTag;
			部位标签 = sCharacterPart.部位标签;
			partMapByTag2.Add(((object)部位标签.TagName/*cast due to constrained. prefix*/).ToString(), characterPart);
			ITagTask tagTask = ListenCharPartActiveChange(characterPart, sCharacterPart.部位激活标签);
			if (tagTask != null)
			{
				list2.Add(tagTask);
			}
			if (!FNameUtil.IsNothing(sCharacterPart.合体骨骼名))
			{
				if (PartMapByCombineBone == null)
				{
					PartMapByCombineBone = new Dictionary<string, CharacterPart>();
				}
				PartMapByCombineBone.Add(((object)sCharacterPart.合体骨骼名/*cast due to constrained. prefix*/).ToString(), characterPart);
			}
			if (partComponentPb == null)
			{
				if (sCharacterPart.是否出生激活)
				{
					if (TagComponent.HasTag(GameplayTagExtensions.TagId(sCharacterPart.部位激活标签)))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("角色", BaseChar);
						buffer[1] = ("部位", sCharacterPart.部位名);
						instance.Error((ELogModule)29, (ELogAuthor)21, "部位勾选了[是否出生激活]，但是在蓝图中提前加了标签，会导致标签添加时无法触发从无到有事件，引起功能失效", (ReadOnlySpan<(string, object)>)buffer);
					}
					TagComponent.AddTag(GameplayTagExtensions.TagId(sCharacterPart.部位激活标签));
				}
				PartInformation val = PartInformation.Create();
				val.LifeValue = characterPart.Life;
				val.LifeMax = characterPart.LifeMax;
				val.PartId = characterPart.Index;
				val.Activated = sCharacterPart.是否出生激活;
				val.PartTag = GameplayTagExtensions.TagId(characterPart.PartTag.Value);
				continue;
			}
			PartInformation val2 = null;
			RepeatedField<PartInformation> partLifeInfos = partComponentPb.PartLifeInfos;
			for (int l = 0; l < partLifeInfos.Count; l++)
			{
				if (partLifeInfos[l].PartId == i)
				{
					val2 = partLifeInfos[l];
					break;
				}
			}
			if (val2 != null)
			{
				characterPart.UpdatePartInfo(val2);
			}
		}
		Parts = list.ToArray();
		PartActiveTagChangeTaskList = list2.ToArray();
	}

	protected override bool OnEnd()
	{
		if (IsMultiPartInternal)
		{
			ITagTask[] partActiveTagChangeTaskList = PartActiveTagChangeTaskList;
			for (int i = 0; i < partActiveTagChangeTaskList.Length; i++)
			{
				partActiveTagChangeTaskList[i].EndTask();
			}
		}
		return true;
	}

	public bool IsWeakness(string boneName)
	{
		return (WeaknessByBone.ContainsKey(boneName) ? WeaknessByBone[boneName] : null)?.Active ?? false;
	}

	public CharacterPart? GetPart(string boneName)
	{
		string valueOrDefault = GroupMapByBone.GetValueOrDefault(boneName);
		if (valueOrDefault == null)
		{
			return null;
		}
		return PartMapByBone.GetValueOrDefault(valueOrDefault);
	}

	public CharacterPart? GetPartByTag(FGameplayTag tag)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		PartMapByTag.TryGetValue(((object)tag.TagName/*cast due to constrained. prefix*/).ToString(), out CharacterPart value);
		if (value == null)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Part, ((EntityComponent)this).Entity, "获取部位失败", ("TagName", (object)tag.TagName));
		}
		return value;
	}

	public CharacterPart? GetPartByIndex(int index)
	{
		if (index < 0 || index >= Parts.Length)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Part, ((EntityComponent)this).Entity, "获取部位失败", ("index", (object)index));
			return null;
		}
		return Parts[index];
	}

	public CharacterPart? GetPartByCombineBoneName(string boneName)
	{
		if (PartMapByCombineBone == null)
		{
			return null;
		}
		return PartMapByCombineBone.GetValueOrDefault(boneName);
	}

	private ITagTask? ListenCharPartActiveChange(CharacterPart part, FGameplayTag tag)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return TagComponent.ListenForTagAddOrRemove(GameplayTagExtensions.TagId(tag), (int tagId, bool bTagExists) =>
		{
			part.SetActive(bTagExists);
		});
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void PartUpdateNotify(Entity? entity, PartUpdateNotify data, CombatCommon? combatCommon = null)
	{
		long entityId = data.EntityId;
		EntityHandle entity2 = CreatureModel.Instance.GetEntity(entityId);
		if (entity2 == null)
		{
			return;
		}
		CharacterPartComponent component = ((Entity)entity2.Entity).GetComponent<CharacterPartComponent>();
		foreach (PartInformation partInfo in data.PartInfos)
		{
			component.GetPartByIndex(partInfo.PartId)?.UpdatePartInfo(partInfo);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void PartComponentInitNotify(Entity? entity, PartComponentInitNotify data, CombatCommon? combatCommon = null)
	{
		long entityId = data.EntityId;
		EntityHandle entity2 = CreatureModel.Instance.GetEntity(entityId);
		if (entity2 == null)
		{
			return;
		}
		CombatLog.Instance.Info(CombatLog.EDebugModule.Part, entity, "PartComponentInitNotify", default(ReadOnlySpan<(string, object)>));
		CharacterPartComponent component = ((Entity)entity2.Entity).GetComponent<CharacterPartComponent>();
		foreach (PartInformation partLifeInfo in data.PartComponent.PartLifeInfos)
		{
			component.GetPartByIndex(partLifeInfo.PartId)?.UpdatePartInfo(partLifeInfo);
		}
	}

	public string GetDebugText()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		CharacterPart[] parts = Parts;
		foreach (CharacterPart characterPart in parts)
		{
			text = text + "\n\t\t" + characterPart.Index + " " + (characterPart.PartTag?.TagName).ToString() + " : " + characterPart.Life + ", " + characterPart.Active;
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterPartComponent characterPartComponent = (CharacterPartComponent)(object)componentTemplate;
		if (characterPartComponent.BaseChar == null)
		{
			BaseChar = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BaseChar), "BaseChar"))
		{
			return false;
		}
		if (characterPartComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterPartComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterPartComponent.DtCharacterPart == null)
		{
			DtCharacterPart = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DtCharacterPart), "DtCharacterPart"))
		{
			return false;
		}
		if (characterPartComponent.Parts == null)
		{
			Parts = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Parts), "Parts"))
		{
			return false;
		}
		if (characterPartComponent.PartMapByBone == null)
		{
			PartMapByBone = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartMapByBone), "PartMapByBone"))
		{
			return false;
		}
		if (characterPartComponent.PartMapByTag == null)
		{
			PartMapByTag = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartMapByTag), "PartMapByTag"))
		{
			return false;
		}
		if (characterPartComponent.WeaknessByBone == null)
		{
			WeaknessByBone = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeaknessByBone), "WeaknessByBone"))
		{
			return false;
		}
		if (characterPartComponent.PartForwardByBone == null)
		{
			PartForwardByBone = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartForwardByBone), "PartForwardByBone"))
		{
			return false;
		}
		if (characterPartComponent.GroupMapByBone == null)
		{
			GroupMapByBone = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GroupMapByBone), "GroupMapByBone"))
		{
			return false;
		}
		if (characterPartComponent.PartMapByCombineBone == null)
		{
			PartMapByCombineBone = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartMapByCombineBone), "PartMapByCombineBone"))
		{
			return false;
		}
		if (characterPartComponent.PartActiveTagChangeTaskList == null)
		{
			PartActiveTagChangeTaskList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartActiveTagChangeTaskList), "PartActiveTagChangeTaskList"))
		{
			return false;
		}
		if (characterPartComponent.PartComponentPb == null)
		{
			PartComponentPb = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartComponentPb), "PartComponentPb"))
		{
			return false;
		}
		IsMultiPartInternal = characterPartComponent.IsMultiPartInternal;
		return true;
	}
}
