using System;
using System.Collections.Generic;
using CSharpScript.Utils;

public class TagStackTrigger : Trigger
{
	protected int TagId;

	protected int OldCount;

	protected TagTrigger.ETagTriggerInitBehavior InitBehavior;

	public TagStackTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck)
		: base(c, h, o, f, cb, ck)
	{
	}

	public override void OnInitParams(string[] triggerParams)
	{
		string text = ((triggerParams.Length != 0) ? triggerParams[0].Trim() : string.Empty);
		TagId = GameplayTagUtils.GetTagIdByName(text);
		InitBehavior = (TagTrigger.ETagTriggerInitBehavior)Convert.ToInt32((triggerParams.Length > 1) ? triggerParams[1] : "0");
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object obj;
		if (ownerTriggerComp == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null)
		{
			return;
		}
		int tagCount = baseTagComponent.GetTagCount(TagId);
		switch (InitBehavior)
		{
		case TagTrigger.ETagTriggerInitBehavior.CheckWhenHasTag:
			if (tagCount > 0)
			{
				OnEvent(tagCount, TagId, TagId, OldCount);
			}
			break;
		case TagTrigger.ETagTriggerInitBehavior.CheckWhenNotHasTag:
			if (tagCount <= 0)
			{
				OnEvent(tagCount, TagId, TagId, OldCount);
			}
			break;
		}
		OldCount = tagCount;
		baseTagComponent.AddTagChangedListener(TagId, OnEvent);
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object obj;
		if (ownerTriggerComp == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)ownerTriggerComp).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		((BaseTagComponent)obj)?.RemoveTagChangedListener(TagId, (BaseTagComponent.TTagChangedCallback)OnEvent);
	}

	protected void OnEvent(int newCount, int tagId, int exactTagId, int oldCount)
	{
		if (Checker == null || Checker())
		{
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["NewStack"] = newCount,
				["OldStack"] = OldCount
			});
			OldCount = newCount;
		}
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
