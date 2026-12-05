using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Utils;

public class TagTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	public enum ETagTriggerInitBehavior
	{
		None,
		CheckWhenHasTag,
		CheckWhenNotHasTag
	}

	protected bool CheckRemove;

	protected ETriggerTargetType TargetType;

	protected ETagTriggerInitBehavior InitBehavior;

	protected readonly List<int> TagIds = new List<int>();

	protected int LogicRelation;

	private readonly Dictionary<long, (int EntityId, BaseTagComponent Comp, BaseTagComponent.TTagSwitchedCallback Cb)> ListeningEntries = new Dictionary<long, (int, BaseTagComponent, BaseTagComponent.TTagSwitchedCallback)>();

	public override void OnInitParams(string[] triggerParams)
	{
		TagIds.Clear();
		string[] array = ((triggerParams.Length != 0) ? triggerParams[0] : "").Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length != 0)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(text);
				TagIds.Add(tagIdByName);
			}
		}
		CheckRemove = Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : "0") != 0;
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length > 2) ? triggerParams[2] : "0");
		InitBehavior = (ETagTriggerInitBehavior)Convert.ToInt32((triggerParams.Length > 3) ? triggerParams[3] : "0");
		LogicRelation = Convert.ToInt32((triggerParams.Length > 4) ? triggerParams[4] : "0");
	}

	private bool IsFormationTarget()
	{
		if (TargetType != ETriggerTargetType.LocalFormation)
		{
			return TargetType == ETriggerTargetType.AllFormation;
		}
		return true;
	}

	private List<(long CreatureDataId, int EntityId, BaseTagComponent Comp)> CollectTargetMembers()
	{
		List<(long, int, BaseTagComponent)> list = new List<(long, int, BaseTagComponent)>();
		switch (TargetType)
		{
		case ETriggerTargetType.Self:
		{
			CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
			Entity val = ((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null);
			BaseTagComponent baseTagComponent2 = ((val != null) ? val.GetComponent<BaseTagComponent>() : null);
			long valueOrDefault = ((val == null) ? ((long?)null) : val.GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
			if (baseTagComponent2 != null)
			{
				list.Add((valueOrDefault, ((ObjectBase)val).Id, baseTagComponent2));
			}
			break;
		}
		case ETriggerTargetType.LocalFormation:
		case ETriggerTargetType.AllFormation:
		{
			bool onlyMyRole = TargetType == ETriggerTargetType.LocalFormation;
			foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole))
			{
				WorldEntity? entity = teamEntity.Entity;
				BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
				if (baseTagComponent != null)
				{
					list.Add((teamEntity.CreatureDataId, teamEntity.Id, baseTagComponent));
				}
			}
			break;
		}
		}
		return list;
	}

	private bool ShouldInitTrigger(BaseTagComponent tagComp)
	{
		switch (InitBehavior)
		{
		case ETagTriggerInitBehavior.CheckWhenHasTag:
			if (LogicRelation != 1)
			{
				return tagComp.HasAllTag(TagIds.ToArray());
			}
			return tagComp.HasAnyTag((IEnumerable<int>)TagIds.ToArray());
		case ETagTriggerInitBehavior.CheckWhenNotHasTag:
			if (LogicRelation != 1)
			{
				return !tagComp.HasAnyTag((IEnumerable<int>)TagIds.ToArray());
			}
			return !tagComp.HasAllTag(TagIds.ToArray());
		default:
			return false;
		}
	}

	private void SubscribeMember(long creatureDataId, int entityId, BaseTagComponent? tagComp, bool doInitCheck)
	{
		if (tagComp != null && !ListeningEntries.ContainsKey(creatureDataId))
		{
			if (doInitCheck && ShouldInitTrigger(tagComp) && (Checker == null || Checker()) && CheckTagCondition(tagComp, needCheckOrLogic: true))
			{
				EvaluateAndExecute(new Dictionary<string, TFormulaValue>());
			}
			BaseTagComponent comp = tagComp;
			BaseTagComponent.TTagSwitchedCallback tTagSwitchedCallback = (int _, bool tagExist) =>
			{
				OnEvent(comp, tagExist);
			};
			for (int num = 0; num < TagIds.Count; num++)
			{
				comp.AddTagAddOrRemoveListener(TagIds[num], tTagSwitchedCallback);
			}
			ListeningEntries[creatureDataId] = (entityId, comp, tTagSwitchedCallback);
		}
	}

	private void UnsubscribeMember(long creatureDataId)
	{
		if (ListeningEntries.TryGetValue(creatureDataId, out (int, BaseTagComponent, BaseTagComponent.TTagSwitchedCallback) value))
		{
			for (int i = 0; i < TagIds.Count; i++)
			{
				value.Item2.RemoveTagAddOrRemoveListener(TagIds[i], value.Item3);
			}
			ListeningEntries.Remove(creatureDataId);
		}
	}

	protected override void OnActive()
	{
		foreach (var (creatureDataId, entityId, tagComp) in CollectTargetMembers())
		{
			SubscribeMember(creatureDataId, entityId, tagComp, doInitCheck: true);
		}
		if (IsFormationTarget())
		{
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnTeamChanged);
		}
	}

	protected override void OnInactive()
	{
		if (IsFormationTarget())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnTeamChanged);
		}
		long[] array = new long[ListeningEntries.Count];
		ListeningEntries.Keys.CopyTo(array, 0);
		long[] array2 = array;
		foreach (long creatureDataId in array2)
		{
			UnsubscribeMember(creatureDataId);
		}
		ListeningEntries.Clear();
	}

	private void OnTeamChanged()
	{
		bool onlyMyRole = TargetType == ETriggerTargetType.LocalFormation;
		List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities(onlyMyRole);
		HashSet<long> hashSet = new HashSet<long>();
		foreach (EntityHandle item in teamEntities)
		{
			hashSet.Add(item.CreatureDataId);
		}
		long[] array = new long[ListeningEntries.Count];
		ListeningEntries.Keys.CopyTo(array, 0);
		long[] array2 = array;
		foreach (long num in array2)
		{
			if (!hashSet.Contains(num))
			{
				UnsubscribeMember(num);
			}
		}
		foreach (EntityHandle item2 in teamEntities)
		{
			WorldEntity? entity = item2.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			if (baseTagComponent == null)
			{
				continue;
			}
			if (ListeningEntries.TryGetValue(item2.CreatureDataId, out (int, BaseTagComponent, BaseTagComponent.TTagSwitchedCallback) value))
			{
				if (value.Item1 != item2.Id || value.Item2 != baseTagComponent)
				{
					UnsubscribeMember(item2.CreatureDataId);
					SubscribeMember(item2.CreatureDataId, item2.Id, baseTagComponent, doInitCheck: false);
				}
			}
			else
			{
				SubscribeMember(item2.CreatureDataId, item2.Id, baseTagComponent, doInitCheck: true);
			}
		}
	}

	private bool CheckTagCondition(BaseTagComponent tagComp, bool needCheckOrLogic = false)
	{
		if (TagIds.Count == 0)
		{
			return false;
		}
		if (LogicRelation != 1 && LogicRelation != 0)
		{
			return false;
		}
		if (LogicRelation == 1)
		{
			if (needCheckOrLogic)
			{
				if (CheckRemove)
				{
					return !tagComp.HasAllTag(TagIds.ToArray());
				}
				return tagComp.HasAnyTag((IEnumerable<int>)TagIds.ToArray());
			}
			return true;
		}
		if (CheckRemove)
		{
			return !tagComp.HasAnyTag((IEnumerable<int>)TagIds.ToArray());
		}
		return tagComp.HasAllTag(TagIds.ToArray());
	}

	private void OnEvent(BaseTagComponent tagComp, bool tagExist)
	{
		if (CheckRemove != tagExist && (Checker == null || Checker()) && CheckTagCondition(tagComp))
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>());
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
