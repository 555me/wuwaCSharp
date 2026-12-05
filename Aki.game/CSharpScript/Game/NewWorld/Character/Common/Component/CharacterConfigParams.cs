using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterConfigParams
{
	private bool Activated;

	private readonly List<int> Tags = new List<int>();

	public FName Name;

	private readonly int Priority;

	private readonly UKuroDataBag DataBag;

	private readonly EConfigApplyTypeNew ApplyType;

	private readonly BaseTagComponent TagComp;

	private readonly UKuroConfigHelperNew ConfigHelper;

	public CharacterConfigParams(FName name, int priority, UKuroDataBag dataBag, FGameplayTagContainer activateTags, EConfigApplyTypeNew applyType, BaseTagComponent tagComp, UKuroConfigHelperNew configHelper)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Name = name;
		Priority = priority;
		DataBag = dataBag;
		ApplyType = applyType;
		TagComp = tagComp;
		ConfigHelper = configHelper;
		TArray<FGameplayTag> gameplayTags = activateTags.GameplayTags;
		for (int num = gameplayTags.Num() - 1; num >= 0; num--)
		{
			Tags.Add(GameplayTagExtensions.TagId(gameplayTags.Get(num)));
		}
	}

	public void TryActivate()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (Activated)
		{
			return;
		}
		foreach (int tag in Tags)
		{
			if (!TagComp.HasTag(tag))
			{
				return;
			}
		}
		Activated = true;
		ConfigHelper.AddSubConfigByBag(Name, Priority, DataBag, ApplyType);
		Log.Instance.Info((ELogModule)83, (ELogAuthor)6, "CharacterConfig AddSubConfigByBag", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
	}

	public void Inactivate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Activated)
		{
			Activated = false;
			ConfigHelper.RemoveSubConfig(Name);
			Log.Instance.Info((ELogModule)83, (ELogAuthor)6, "CharacterConfig RemoveSubConfig", new ReadOnlySpan<(string, object)>(("Name", (object)Name)));
		}
	}
}
