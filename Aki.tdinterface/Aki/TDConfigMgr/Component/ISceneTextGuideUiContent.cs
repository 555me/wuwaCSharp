using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneTextGuideUiContent
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUiContent? FbInstance;

	protected ISceneTextGuideUiContent_SetValue? PocoInterface;

	private List<ISceneTextGuideUiActionMappingIcon> _ActionMappingIconListCache;

	private bool _ActionMappingIconListInited;

	public virtual string TidText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidText;
		}
		set
		{
			GetOrCreatePoco().TidText = value;
		}
	}

	public virtual List<ISceneTextGuideUiActionMappingIcon> ActionMappingIconList
	{
		get
		{
			if (_ActionMappingIconListInited)
			{
				return _ActionMappingIconListCache;
			}
			_ActionMappingIconListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUiActionMappingIcon> actionMappingIconList = FbInstance.ActionMappingIconList;
				if (actionMappingIconList != null)
				{
					_ActionMappingIconListCache = new List<ISceneTextGuideUiActionMappingIcon>(actionMappingIconList.Count);
					for (int i = 0; i < actionMappingIconList.Count; i++)
					{
						_ActionMappingIconListCache.Add(ISceneTextGuideUiActionMappingIcon.Create(actionMappingIconList[i]));
					}
				}
			}
			else
			{
				_ActionMappingIconListCache = PocoInterface?.ActionMappingIconList;
			}
			return _ActionMappingIconListCache;
		}
		set
		{
			GetOrCreatePoco().ActionMappingIconList = value;
			_ActionMappingIconListInited = false;
		}
	}

	public virtual List<string> MobileIconList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MobileIconList;
			}
			return PocoInterface?.MobileIconList;
		}
		set
		{
			GetOrCreatePoco().MobileIconList = value;
		}
	}

	public virtual string? EdTidText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidText = value;
		}
	}

	private ISceneTextGuideUiContent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneTextGuideUiContent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneTextGuideUiContent_SetValue());
	}

	public static ISceneTextGuideUiContent Create(Aki.TDConfigMgr.Component.Fb.ISceneTextGuideUiContent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneTextGuideUiContent
		{
			FbInstance = instance
		};
	}

	public static ISceneTextGuideUiContent CreateFromSetValue(ISceneTextGuideUiContent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneTextGuideUiContent
		{
			PocoInterface = value
		};
	}

	public ISceneTextGuideUiContent_SetValue ToSetValue()
	{
		return new ISceneTextGuideUiContent_SetValue
		{
			TidText = TidText,
			ActionMappingIconList = ActionMappingIconList,
			MobileIconList = MobileIconList,
			EdTidText = EdTidText
		};
	}
}
