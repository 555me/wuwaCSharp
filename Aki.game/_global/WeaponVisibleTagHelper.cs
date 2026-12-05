using System;
using System.Collections.Generic;

public class WeaponVisibleTagHelper
{
	private int TagCount;

	private readonly BaseTagComponent.TTagSwitchedCallback CountCallBack;

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	private Action<bool, CharacterWeapon>? WeaponCallBack;

	public int[] Tags { get; private set; } = Array.Empty<int>();

	public BaseTagComponent? TagComp { get; private set; }

	public CharacterWeapon? Owner { get; private set; }

	public WeaponVisibleTagHelper()
	{
		CountCallBack = (int tagId, bool tagExist) =>
		{
			int tagCount = TagCount;
			if (tagExist)
			{
				TagCount++;
			}
			else
			{
				TagCount--;
			}
			if (tagCount == 0 && TagCount > 0)
			{
				WeaponCallBack(arg1: true, Owner);
			}
			else if (tagCount > 0 && TagCount == 0)
			{
				WeaponCallBack(arg1: false, Owner);
			}
		};
	}

	public void Init(CharacterWeapon owner, BaseTagComponent tagComp, string[]? tagNames, Action<bool, CharacterWeapon> callBack)
	{
		if (tagNames == null)
		{
			return;
		}
		Clear();
		TagCount = 0;
		TagComp = tagComp;
		WeaponCallBack = callBack;
		Owner = owner;
		List<int> list = new List<int>();
		foreach (string text in tagNames)
		{
			if (!string.IsNullOrEmpty(text))
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(text);
				list.Add(tagIdByName);
			}
		}
		Tags = list.ToArray();
		int[] tags = Tags;
		foreach (int num in tags)
		{
			if (tagComp.HasTag(num))
			{
				TagCount++;
			}
			ITagTask tagTask = tagComp.ListenForTagAddOrRemove(num, CountCallBack);
			if (tagTask != null)
			{
				TagListeners.Add(tagTask);
			}
		}
		if (TagCount > 0)
		{
			WeaponCallBack(arg1: true, Owner);
		}
	}

	public void Clear()
	{
		Owner = null;
		TagComp = null;
		WeaponCallBack = null;
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
		TagListeners.Clear();
		Tags = Array.Empty<int>();
	}
}
