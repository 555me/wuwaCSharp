using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.OperationRestrict;

public class InputTagModifyUtils : Singleton
{
	private readonly Dictionary<string, string?> TagParentInfoCache = new Dictionary<string, string>();

	private readonly Dictionary<string, HashSet<string>> TagChildrenInfoCache = new Dictionary<string, HashSet<string>>();

	private static InputTagModifyUtils? _instance;

	public static InputTagModifyUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InputTagModifyUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void InitTagInfoCache()
	{
		TagParentInfoCache.Clear();
		TagChildrenInfoCache.Clear();
		foreach (var item in InputDistributeDefine.InitializeInputDistributeTagDefine)
		{
			if (item.Tag == "BlockAllInputTag")
			{
				continue;
			}
			TagParentInfoCache[item.Tag] = item.ParentTag;
			if (item.ParentTag == null || !TagChildrenInfoCache.TryGetValue(item.ParentTag, out HashSet<string> value))
			{
				value = new HashSet<string>();
				string text = item.ParentTag ?? "";
				TagChildrenInfoCache[text] = value;
				if (string.IsNullOrEmpty(text))
				{
					Log.Instance.Warn((ELogModule)119, (ELogAuthor)64, "ParentTag of $" + item.Tag + " is NullOrEmpty, possible overwriting other NullOrEmpty TagChildrenInfoCache!", default(ReadOnlySpan<(string, object)>));
				}
			}
			value.Add(item.Tag);
		}
	}

	private void GetAllChildInputTag(string inputTag, HashSet<string> childrenTagsContainer, bool bIncludeChildOfChild = false)
	{
		if (TagParentInfoCache.Count == 0 || TagChildrenInfoCache.Count > 0)
		{
			InitTagInfoCache();
		}
		if (!TagChildrenInfoCache.TryGetValue(inputTag, out HashSet<string> value) || value.Count == 0)
		{
			return;
		}
		foreach (string item in value)
		{
			childrenTagsContainer.Add(item);
		}
		if (!bIncludeChildOfChild)
		{
			return;
		}
		foreach (string item2 in value)
		{
			GetAllChildInputTag(item2, childrenTagsContainer, bIncludeChildOfChild: true);
		}
	}

	private void GetAllChildInputTag(string inputTag, List<string> childrenTagsContainer, bool bIncludeChildOfChild = false)
	{
		if (TagParentInfoCache.Count == 0 || TagChildrenInfoCache.Count > 0)
		{
			InitTagInfoCache();
		}
		if (!TagChildrenInfoCache.TryGetValue(inputTag, out HashSet<string> value) || value.Count == 0)
		{
			return;
		}
		childrenTagsContainer.AddRange(value);
		if (!bIncludeChildOfChild)
		{
			return;
		}
		foreach (string item in value)
		{
			GetAllChildInputTag(item, childrenTagsContainer, bIncludeChildOfChild: true);
		}
	}

	private string GetParentInputTag(string inputTag)
	{
		if (TagParentInfoCache.Count == 0 || TagChildrenInfoCache.Count > 0)
		{
			InitTagInfoCache();
		}
		TagParentInfoCache.TryGetValue(inputTag, out string value);
		return value ?? "";
	}

	public bool GetIsInputTagEnable(IEnumerable<string> targetTagList, string tagToCheck, bool fullMatch = false)
	{
		if (TagParentInfoCache.Count == 0 || TagChildrenInfoCache.Count > 0)
		{
			InitTagInfoCache();
		}
		if (fullMatch)
		{
			foreach (string targetTag in targetTagList)
			{
				if (targetTag == tagToCheck)
				{
					return true;
				}
			}
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>(targetTagList);
		string value = tagToCheck;
		while (value != null)
		{
			if (hashSet.Contains(value))
			{
				return true;
			}
			TagParentInfoCache.TryGetValue(value, out value);
		}
		return false;
	}

	private void ModifyInputTag(List<string> targetTagList, string[] tagsToAdd, string[] tagsToRem)
	{
		string[] array = tagsToRem;
		foreach (string item in array)
		{
			int num = targetTagList.IndexOf(item);
			if (num != -1)
			{
				targetTagList.RemoveAt(num);
			}
		}
		array = tagsToAdd;
		foreach (string item2 in array)
		{
			if (targetTagList.IndexOf(item2) == -1)
			{
				targetTagList.Add(item2);
			}
		}
	}

	private void EnableInputTag(List<string> targetTagList, string targetTagName)
	{
		if (GetIsInputTagEnable(targetTagList, targetTagName))
		{
			return;
		}
		string parentInputTag = GetParentInputTag(targetTagName);
		HashSet<string> hashSet = new HashSet<string>();
		GetAllChildInputTag(parentInputTag, hashSet);
		HashSet<string> hashSet2 = new HashSet<string>();
		GetAllChildInputTag(targetTagName, hashSet2, bIncludeChildOfChild: true);
		string[] array = new string[hashSet2.Count];
		hashSet2.CopyTo(array);
		ModifyInputTag(targetTagList, new string[1] { targetTagName }, array);
		int num = 0;
		foreach (string targetTag in targetTagList)
		{
			if (hashSet.Contains(targetTag))
			{
				num++;
			}
		}
		if (num == hashSet.Count && parentInputTag != null)
		{
			EnableInputTag(targetTagList, parentInputTag);
		}
	}

	private void DisableInputTag(List<string> targetTagList, string targetTagName)
	{
		if (!GetIsInputTagEnable(targetTagList, targetTagName))
		{
			return;
		}
		string parentInputTag = GetParentInputTag(targetTagName);
		HashSet<string> hashSet = new HashSet<string>();
		GetAllChildInputTag(parentInputTag, hashSet);
		HashSet<string> hashSet2 = new HashSet<string>();
		GetAllChildInputTag(targetTagName, hashSet2, bIncludeChildOfChild: true);
		List<string> list = new List<string> { targetTagName };
		list.AddRange(hashSet2);
		ModifyInputTag(targetTagList, Array.Empty<string>(), list.ToArray());
		List<string> list2 = new List<string>();
		foreach (string item in hashSet)
		{
			if (!(item == targetTagName) && GetIsInputTagEnable(targetTagList, item))
			{
				list2.Add(item);
			}
		}
		if (parentInputTag != null)
		{
			DisableInputTag(targetTagList, parentInputTag);
		}
		foreach (string item2 in list2)
		{
			EnableInputTag(targetTagList, item2);
		}
	}

	public void SetEnableInputTag(List<string> targetTagList, string targetTagName, bool enable)
	{
		if (enable)
		{
			EnableInputTag(targetTagList, targetTagName);
		}
		else
		{
			DisableInputTag(targetTagList, targetTagName);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InputTagModifyUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InputTagModifyUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
