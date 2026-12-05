using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneTextGuideUiContent
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUiContent Instance;

	private List<ISceneTextGuideUiActionMappingIcon> _ActionMappingIconListCache;

	private bool _ActionMappingIconListInited;

	private List<string> _MobileIconListCache;

	private bool _MobileIconListInited;

	public virtual string TidText => Instance.TidText;

	public virtual List<ISceneTextGuideUiActionMappingIcon> ActionMappingIconList
	{
		get
		{
			if (_ActionMappingIconListInited)
			{
				return _ActionMappingIconListCache;
			}
			_ActionMappingIconListInited = true;
			int actionMappingIconListLength = Instance.ActionMappingIconListLength;
			_ActionMappingIconListCache = new List<ISceneTextGuideUiActionMappingIcon>(actionMappingIconListLength);
			for (int i = 0; i < actionMappingIconListLength; i++)
			{
				_ActionMappingIconListCache.Add(ISceneTextGuideUiActionMappingIcon.Create(Instance.ActionMappingIconList(i)));
			}
			return _ActionMappingIconListCache;
		}
	}

	public virtual List<string> MobileIconList
	{
		get
		{
			if (_MobileIconListInited)
			{
				return _MobileIconListCache;
			}
			_MobileIconListInited = true;
			int mobileIconListLength = Instance.MobileIconListLength;
			_MobileIconListCache = new List<string>(mobileIconListLength);
			for (int i = 0; i < mobileIconListLength; i++)
			{
				_MobileIconListCache.Add(Instance.MobileIconList(i));
			}
			return _MobileIconListCache;
		}
	}

	public virtual string? EdTidText => null;

	public static ISceneTextGuideUiContent Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextGuideUiContent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneTextGuideUiContent
		{
			Instance = instance.Value
		};
	}
}
