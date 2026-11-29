using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class InputDistributeTag
{
	private readonly InputDistributeTag? ParentTagInternal;

	private readonly HashSet<string> ParentTagNameSet = new HashSet<string>();

	private readonly string TagNameInternal;

	public string TagName => TagNameInternal;

	public InputDistributeTag? ParentTag => ParentTagInternal;

	public InputDistributeTag(string tag, InputDistributeTag? parentTag = null)
	{
		TagNameInternal = tag;
		ParentTagInternal = parentTag;
		for (InputDistributeTag inputDistributeTag = parentTag; inputDistributeTag != null; inputDistributeTag = inputDistributeTag.ParentTag)
		{
			string tagName = inputDistributeTag.TagName;
			ParentTagNameSet.Add(tagName);
		}
	}

	public bool MatchTag(string tag, bool bExactMatch = false)
	{
		if (TagNameInternal == tag)
		{
			return true;
		}
		if (bExactMatch)
		{
			return false;
		}
		return ParentTagNameSet.Contains(tag);
	}
}
