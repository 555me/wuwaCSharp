using System;
using System.Collections.Generic;

public class SpecialTagListener
{
	private BaseTagComponent? TagComp;

	private int ListenerTag;

	private bool Condition = true;

	private bool HasListenerTag;

	private List<int> ForbidTagList = new List<int>();

	private List<int> TargetTagList = new List<int>();

	private HashSet<int> ForbidTagSet = new HashSet<int>();

	private Func<double, bool>? CheckCondition;

	public void InitTagListener(BaseTagComponent tagComp, int tag, List<int> forbid, List<int> target, Func<double, bool>? check = null)
	{
		TagComp = tagComp;
		ListenerTag = tag;
		TargetTagList = target;
		ForbidTagList = forbid;
		CheckCondition = check;
		if (TagComp == null)
		{
			return;
		}
		TagComp.AddTagAddOrRemoveListener(ListenerTag, TagListenerStateChange);
		foreach (int forbidTag in ForbidTagList)
		{
			TagComp.AddTagAddOrRemoveListener(forbidTag, ForbidTagListenerStateChange);
		}
	}

	public void ClearTagListener()
	{
		if (TagComp == null)
		{
			return;
		}
		TagComp.RemoveTagAddOrRemoveListener(ListenerTag, TagListenerStateChange);
		foreach (int forbidTag in ForbidTagList)
		{
			TagComp.RemoveTagAddOrRemoveListener(forbidTag, ForbidTagListenerStateChange);
		}
	}

	private void TagListenerStateChange(int tagId, bool tagExist)
	{
		HasListenerTag = tagExist;
		RefreshCondition(0.0);
		UpdateTargetTagList();
	}

	private void ForbidTagListenerStateChange(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			if (!ForbidTagSet.Contains(tagId))
			{
				ForbidTagSet.Add(tagId);
			}
		}
		else if (ForbidTagSet.Contains(tagId))
		{
			ForbidTagSet.Remove(tagId);
		}
		RefreshCondition(0.0);
		UpdateTargetTagList();
	}

	private void UpdateTargetTagList()
	{
		if (TagComp == null)
		{
			return;
		}
		bool flag = ForbidTagSet.Count > 0 || !HasListenerTag || !Condition;
		foreach (int targetTag in TargetTagList)
		{
			if (!flag && !TagComp.HasTag(targetTag))
			{
				TagComp.AddTag(targetTag);
			}
			if (flag && TagComp.HasTag(targetTag))
			{
				TagComp.RemoveTag(targetTag);
			}
		}
	}

	private bool RefreshCondition(double delta)
	{
		if (CheckCondition == null)
		{
			return false;
		}
		bool flag = CheckCondition(delta);
		if (Condition != flag)
		{
			Condition = flag;
			return true;
		}
		return false;
	}

	public void UpdateCondition(double delta)
	{
		if (RefreshCondition(delta))
		{
			UpdateTargetTagList();
		}
	}
}
