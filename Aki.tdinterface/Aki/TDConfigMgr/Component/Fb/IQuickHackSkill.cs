using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IQuickHackSkill
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IQuickHackSkill Instance;

	private List<IQuickHackSkillContent> _ContentCache;

	private bool _ContentInited;

	public virtual int Id => Instance.Id;

	public virtual List<IQuickHackSkillContent> Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			int contentLength = Instance.ContentLength;
			_ContentCache = new List<IQuickHackSkillContent>(contentLength);
			for (int i = 0; i < contentLength; i++)
			{
				_ContentCache.Add(IQuickHackSkillContent.Create(Instance.Content(i)));
			}
			return _ContentCache;
		}
	}

	public static IQuickHackSkill Create(Aki.UniverseEditor.Interface.Fbs.Component.IQuickHackSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuickHackSkill
		{
			Instance = instance.Value
		};
	}
}
