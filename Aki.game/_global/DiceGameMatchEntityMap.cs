using System;
using System.Collections;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;

internal sealed class DiceGameMatchEntityMap : IReadOnlyDictionary<int, DiceGameEntityDataComponent>, IEnumerable<KeyValuePair<int, DiceGameEntityDataComponent>>, IEnumerable, IReadOnlyCollection<KeyValuePair<int, DiceGameEntityDataComponent>>
{
	private readonly Dictionary<int, ActivityGameplayEntity> Entities = new Dictionary<int, ActivityGameplayEntity>();

	private readonly Action<DiceGameEntityDataComponent> BindRelationship;

	private readonly Action<DiceGameEntityDataComponent> UnbindRelationship;

	private readonly Action<int> RemoveIndexes;

	internal bool RelationshipsDirty { get; private set; }

	public int Count => Entities.Count;

	public IEnumerable<int> Keys => Entities.Keys;

	public IEnumerable<DiceGameEntityDataComponent> Values
	{
		get
		{
			foreach (ActivityGameplayEntity value in Entities.Values)
			{
				yield return value.CheckGetComponent<DiceGameEntityDataComponent>();
			}
		}
	}

	public DiceGameEntityDataComponent this[int key] => Entities[key].CheckGetComponent<DiceGameEntityDataComponent>();

	internal DiceGameMatchEntityMap(Action<DiceGameEntityDataComponent> bindRelationship, Action<DiceGameEntityDataComponent> unbindRelationship, Action<int> removeIndexes)
	{
		BindRelationship = bindRelationship;
		UnbindRelationship = unbindRelationship;
		RemoveIndexes = removeIndexes;
	}

	internal void BeginRelationshipBinding()
	{
		RelationshipsDirty = true;
	}

	internal void CompleteRelationshipBinding()
	{
		RelationshipsDirty = false;
	}

	internal bool TryGetDiceFace(int incId, out int faceIndex, out int point)
	{
		faceIndex = 0;
		point = 0;
		DiceGameDiceDataComponent diceGameDiceDataComponent = GetEntity(incId)?.GetComponent<DiceGameDiceDataComponent>();
		if (diceGameDiceDataComponent == null || !diceGameDiceDataComponent.FaceIndex.HasValue)
		{
			return false;
		}
		faceIndex = diceGameDiceDataComponent.FaceIndex.Value;
		if (diceGameDiceDataComponent.EffectivePoint.HasValue)
		{
			point = diceGameDiceDataComponent.EffectivePoint.Value;
			return true;
		}
		return DiceGameConfig.Instance.TryResolveFacePoint(incId, faceIndex, this, out point);
	}

	internal Dictionary<int, int> CaptureDicePoints()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key in Keys)
		{
			if (TryGetDiceFace(key, out var _, out var point))
			{
				dictionary.Add(key, point);
			}
		}
		return dictionary;
	}

	internal void ClearDiceFaces()
	{
		foreach (ActivityGameplayEntity value in Entities.Values)
		{
			value.GetComponent<DiceGameDiceDataComponent>()?.PrepareForRoll();
		}
	}

	internal DiceGameDiceDataComponent? GetDicePresentation(int incId)
	{
		return GetEntity(incId)?.GetComponent<DiceGameDiceDataComponent>();
	}

	internal bool SetBadgeMarkActive(int incId, DiceGameBadgeMarkType type, bool active)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		DiceGameBadgeDataComponent diceGameBadgeDataComponent = GetEntity(incId)?.GetComponent<DiceGameBadgeDataComponent>();
		if (diceGameBadgeDataComponent == null)
		{
			return false;
		}
		diceGameBadgeDataComponent.SetMarkActive(type, active);
		return true;
	}

	internal bool IsBadgeMarkActive(int incId, DiceGameBadgeMarkType type)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ActivityGameplayEntity? entity = GetEntity(incId);
		if (entity == null)
		{
			return false;
		}
		return entity.GetComponent<DiceGameBadgeDataComponent>()?.IsMarkActive(type) == true;
	}

	internal ActivityGameplayEntity? GetEntity(int incId)
	{
		Entities.TryGetValue(incId, out ActivityGameplayEntity value);
		return value;
	}

	public bool ContainsKey(int key)
	{
		return Entities.ContainsKey(key);
	}

	public bool TryGetValue(int key, out DiceGameEntityDataComponent value)
	{
		if (!Entities.TryGetValue(key, out ActivityGameplayEntity value2))
		{
			value = null;
			return false;
		}
		value = value2.CheckGetComponent<DiceGameEntityDataComponent>();
		return true;
	}

	internal ActivityGameplayEntity? Add(int key, DiceGameMatchUnit value)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (value == null || key <= 0 || key != value.IncId || ContainsKey(key))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] invalid or duplicate entity identity IncId={key}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		ActivityGameplayEntity activityGameplayEntity;
		try
		{
			activityGameplayEntity = CreateEntity(value);
		}
		catch (Exception value2)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity creation failed IncId={key} Type={value.Type} Error={value2}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Entities.Add(key, activityGameplayEntity);
		if (!RelationshipsDirty)
		{
			BindRelationship(activityGameplayEntity.CheckGetComponent<DiceGameEntityDataComponent>());
		}
		return activityGameplayEntity;
	}

	private ActivityGameplayEntity CreateEntity(DiceGameMatchUnit value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		EActivityEntityKind kind;
		if ((int)value.Type == 2)
		{
			DiceGameBadgeUnitInfo val = value.BadgeInfo ?? throw new InvalidOperationException("Badge entity data is missing.");
			kind = EActivityEntityKind.DiceGameBadge;
			if (val.IsCore)
			{
				kind = EActivityEntityKind.DiceGameCoreBadge;
			}
		}
		else
		{
			DiceGameMatchUnitType type = value.Type;
			kind = (int)type switch
			{
				0 => EActivityEntityKind.DiceGamePlayer, 
				1 => EActivityEntityKind.DiceGameDice, 
				3 => EActivityEntityKind.DiceGameWeather, 
				_ => throw new InvalidOperationException("Unsupported dice entity type."), 
			};
		}
		ActivityGameplayEntity activityGameplayEntity = ActivityGameplayEntitySystem.CreateEntity(kind, new DiceGameEntityCreateData(value));
		if (activityGameplayEntity == null)
		{
			throw new InvalidOperationException("Failed to create dice entity.");
		}
		if (activityGameplayEntity.GetComponent<DiceGameEntityDataComponent>() == null)
		{
			ActivityGameplayEntitySystem.DestroyEntity(activityGameplayEntity);
			throw new InvalidOperationException("Dice entity data component is missing.");
		}
		return activityGameplayEntity;
	}

	internal bool Remove(int key)
	{
		if (!Entities.Remove(key, out ActivityGameplayEntity value))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] remove entity target missing IncId={key}", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		DiceGameEntityDataComponent obj = value.CheckGetComponent<DiceGameEntityDataComponent>();
		UnbindRelationship(obj);
		ActivityGameplayEntitySystem.DestroyEntity(value);
		RemoveIndexes(key);
		return true;
	}

	internal void Clear()
	{
		List<ActivityGameplayEntity> list = new List<ActivityGameplayEntity>(Entities.Values);
		Entities.Clear();
		foreach (ActivityGameplayEntity item in list)
		{
			DiceGameEntityDataComponent diceGameEntityDataComponent = item.CheckGetComponent<DiceGameEntityDataComponent>();
			UnbindRelationship(diceGameEntityDataComponent);
			ActivityGameplayEntitySystem.DestroyEntity(item);
			RemoveIndexes(diceGameEntityDataComponent.IncId);
		}
		RelationshipsDirty = false;
	}

	public IEnumerator<KeyValuePair<int, DiceGameEntityDataComponent>> GetEnumerator()
	{
		foreach (KeyValuePair<int, ActivityGameplayEntity> entity in Entities)
		{
			yield return new KeyValuePair<int, DiceGameEntityDataComponent>(entity.Key, entity.Value.CheckGetComponent<DiceGameEntityDataComponent>());
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal ActivityGameplayEntity? ApplyEntity(int key, DiceGameMatchUnit value)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (value == null || key <= 0 || key != value.IncId)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] update entity identity mismatch IncId={key}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (!Entities.TryGetValue(key, out ActivityGameplayEntity value2))
		{
			return Add(key, value);
		}
		DiceGameEntityDataComponent diceGameEntityDataComponent = value2.CheckGetComponent<DiceGameEntityDataComponent>();
		if (diceGameEntityDataComponent.Type != value.Type)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] update entity type changed IncId={key} Before={diceGameEntityDataComponent.Type} After={value.Type}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if ((int)value.Type == 2)
		{
			DiceGameBadgeUnitInfo badgeInfo = value.BadgeInfo;
			if (badgeInfo == null)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] badge entity data missing IncId={key}", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			if (diceGameEntityDataComponent.IsCore() != badgeInfo.IsCore)
			{
				ActivityGameplayEntity activityGameplayEntity;
				try
				{
					activityGameplayEntity = CreateEntity(value);
				}
				catch (Exception value3)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity replacement failed IncId={key} Error={value3}", default(ReadOnlySpan<(string, object)>));
					return null;
				}
				UnbindRelationship(diceGameEntityDataComponent);
				ActivityGameplayEntitySystem.DestroyEntity(value2);
				Entities[key] = activityGameplayEntity;
				if (!RelationshipsDirty)
				{
					BindRelationship(activityGameplayEntity.CheckGetComponent<DiceGameEntityDataComponent>());
				}
				return activityGameplayEntity;
			}
		}
		bool flag = diceGameEntityDataComponent.OwnerIncId != value.OwnerIncId;
		if (diceGameEntityDataComponent is DiceGamePlayerDataComponent && value.PlayerInfo != null)
		{
			flag |= diceGameEntityDataComponent.IsNpc() != value.PlayerInfo.IsNpc;
		}
		if (flag)
		{
			UnbindRelationship(diceGameEntityDataComponent);
		}
		try
		{
			diceGameEntityDataComponent.Refresh(value);
		}
		catch (Exception value4)
		{
			if (flag && !RelationshipsDirty)
			{
				BindRelationship(diceGameEntityDataComponent);
			}
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] entity data refresh failed IncId={key} Error={value4}", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (flag && !RelationshipsDirty)
		{
			BindRelationship(diceGameEntityDataComponent);
		}
		return value2;
	}
}
