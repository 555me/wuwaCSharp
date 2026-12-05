using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class TagModifier
{
	private readonly HashSet<int> AddTagSet = new HashSet<int>();

	private readonly HashSet<int> CheckTagSet = new HashSet<int>();

	private bool CheckHasTag;

	private bool CheckAll;

	private bool HasAddTag;

	public static TagModifier Create(SFollowShooterTagConfig config, Dictionary<int, HashSet<int>> listenTagToCheckIndexMap, int dataIndex)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		TagModifier tagModifier = new TagModifier();
		Enumerator<FGameplayTag> enumerator = config.AddTags.GameplayTags.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				FGameplayTag current = enumerator.Current;
				tagModifier.AddTagSet.Add(GameplayTagExtensions.TagId(current));
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		enumerator = config.CheckTags.GameplayTags.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				int num = GameplayTagExtensions.TagId(enumerator.Current);
				if (!listenTagToCheckIndexMap.TryGetValue(num, out HashSet<int> value))
				{
					value = (listenTagToCheckIndexMap[num] = new HashSet<int>());
				}
				value.Add(dataIndex);
				tagModifier.CheckTagSet.Add(num);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		tagModifier.CheckHasTag = config.CheckHasTag;
		tagModifier.CheckAll = config.LogicType == TEnumAsByte<ETagLogicType>.op_Implicit(ETagLogicType.All);
		return tagModifier;
	}

	public void TriggerModifyTag(BaseTagComponent? currentRoleTagComp, BaseTagComponent selfTagComp)
	{
		if (CheckNeedAdd(currentRoleTagComp))
		{
			if (HasAddTag)
			{
				return;
			}
			HasAddTag = true;
			{
				foreach (int item in AddTagSet)
				{
					selfTagComp.TagContainer.UpdateExactTag(ETagChannel.Common, item, 1);
				}
				return;
			}
		}
		if (!HasAddTag)
		{
			return;
		}
		HasAddTag = false;
		foreach (int item2 in AddTagSet)
		{
			selfTagComp.TagContainer.UpdateExactTag(ETagChannel.Common, item2, -1);
		}
	}

	private bool CheckNeedAdd(BaseTagComponent? currentRoleTagComp)
	{
		if (currentRoleTagComp == null)
		{
			return false;
		}
		bool flag = (CheckAll ? currentRoleTagComp.HasAllTag(CheckTagSet) : currentRoleTagComp.HasAnyTag(CheckTagSet));
		if (!CheckHasTag)
		{
			return !flag;
		}
		return flag;
	}
}
