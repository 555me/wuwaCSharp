using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class PartStatePanel
{
	private readonly Dictionary<int, Dictionary<int, PartState>> PartStateGroupMap = new Dictionary<int, Dictionary<int, PartState>>();

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject = Stat.Create("[BattleView]PartStatePanelTick", "", "");

	public void InitializePartStatePanel()
	{
		AddEvents();
		InitializeExistingEntities();
	}

	private void InitializeExistingEntities()
	{
		IReadOnlyList<EntityHandle> allEntities = CreatureModel.Instance.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		foreach (EntityHandle item in allEntities)
		{
			if (item.IsInit)
			{
				OnCreateEntity((Entity)(object)item.Entity);
			}
		}
	}

	public void ResetPartStatePanel()
	{
		DestroyAllParStates();
		RemoveEvents();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnSetPartStateVisible, (Delegate)new Action<int, Nullable, bool>(OnSetPartStateVisible));
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnSetPartStateVisible, (Delegate)new Action<int, Nullable, bool>(OnSetPartStateVisible));
	}

	private void OnSetPartStateVisible(int entityId, Nullable boneName, bool bVisible)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (FNameUtil.IsNothing(boneName))
		{
			if (val != null)
			{
				if (bVisible)
				{
					ActivatePartStateByRole(val);
				}
				else
				{
					DestroyPartStateFromRole(val);
				}
			}
		}
		else
		{
			if (val == null)
			{
				return;
			}
			CharacterPart[] parts = val.GetComponent<CharacterPartComponent>().Parts;
			if (parts.Length == 0)
			{
				return;
			}
			CharacterPart[] array = parts;
			foreach (CharacterPart characterPart in array)
			{
				FName value = characterPart.BoneName.Value;
				Nullable val2 = boneName;
				if (val2.HasValue && !(value != val2.GetValueOrDefault()))
				{
					if (bVisible)
					{
						ActivatePartState(val, characterPart);
						continue;
					}
					int index = characterPart.Index;
					DestroyPartState(entityId, index);
				}
			}
		}
	}

	public void OnCreateEntity(Entity entity)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			return;
		}
		CharacterPartComponent component = entity.GetComponent<CharacterPartComponent>();
		if (component == null)
		{
			return;
		}
		CharacterPart[] parts = component.Parts;
		if (parts == null || parts.Length == 0)
		{
			return;
		}
		USkeletalMeshComponent mesh = ((ACharacter)(entity.GetComponent<BaseActorComponent>().Owner as TsBaseCharacter)).Mesh;
		CharacterPart[] array = parts;
		foreach (CharacterPart characterPart in array)
		{
			if (characterPart.IsPartStateVisible)
			{
				FName value = characterPart.PartSocketName.Value;
				if (!((USceneComponent)mesh).DoesSocketExist(value))
				{
					Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "[BattleView]激活部位血条时找不到部位插槽:", new ReadOnlySpan<(string, object)>(("SocketName", (object)value)));
				}
				else
				{
					ActivatePartState(entity, characterPart);
				}
			}
		}
	}

	public void ActivatePartStateByRole(Entity? entity)
	{
		if (entity == null)
		{
			return;
		}
		CharacterPart[] parts = entity.GetComponent<CharacterPartComponent>().Parts;
		if (parts.Length != 0)
		{
			CharacterPart[] array = parts;
			foreach (CharacterPart partInfo in array)
			{
				ActivatePartState(entity, partInfo);
			}
		}
	}

	public void ActivatePartState(Entity entity, CharacterPart partInfo)
	{
		PartState partState = GetPartState(((ObjectBase)entity).Id, partInfo.Index);
		if (partState != null)
		{
			partState.InitializePartState(entity, partInfo);
		}
		else
		{
			NewPartState(entity, partInfo);
		}
	}

	public void DestroyAllParStates()
	{
		foreach (Dictionary<int, PartState> value in PartStateGroupMap.Values)
		{
			foreach (PartState value2 in value.Values)
			{
				value2.Destroy();
			}
		}
		PartStateGroupMap.Clear();
	}

	public void DestroyPartStateFromRole(Entity entity)
	{
		int id = ((ObjectBase)entity).Id;
		IReadOnlyDictionary<int, PartState> allPartStates = GetAllPartStates(id);
		if (allPartStates == null)
		{
			return;
		}
		foreach (PartState value in allPartStates.Values)
		{
			value.Destroy();
		}
		PartStateGroupMap[id].Clear();
	}

	public void DestroyPartState(int entityId, int partIndex)
	{
		PartState partState = GetPartState(entityId, partIndex);
		if (partState != null)
		{
			partState.Destroy();
			if (PartStateGroupMap.TryGetValue(entityId, out Dictionary<int, PartState> value))
			{
				value.Remove(partIndex);
			}
		}
	}

	public void Tick(float delta)
	{
		foreach (Dictionary<int, PartState> value in PartStateGroupMap.Values)
		{
			foreach (PartState value2 in value.Values)
			{
				value2.Tick(delta);
			}
		}
	}

	private PartState NewPartState(Entity entity, CharacterPart partInfo)
	{
		int id = ((ObjectBase)entity).Id;
		PartState partState = new PartState(entity, partInfo);
		if (!PartStateGroupMap.TryGetValue(id, out Dictionary<int, PartState> value))
		{
			value = new Dictionary<int, PartState>();
			PartStateGroupMap.Add(id, value);
		}
		value[partInfo.Index] = partState;
		return partState;
	}

	public PartState? GetPartState(int entityId, int partIndex)
	{
		if (!PartStateGroupMap.TryGetValue(entityId, out Dictionary<int, PartState> value))
		{
			return null;
		}
		return value.GetValueOrDefault(partIndex);
	}

	public IReadOnlyDictionary<int, PartState>? GetAllPartStates(int entityId)
	{
		return PartStateGroupMap.GetValueOrDefault(entityId);
	}
}
