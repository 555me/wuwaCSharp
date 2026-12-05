using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISceneUiSubtitleLocalizationConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleLocalizationConfig? FbInstance;

	protected ISceneUiSubtitleLocalizationConfig_SetValue? PocoInterface;

	private List<ISceneUiSubtitleLanguageOverride> _OverrideListCache;

	private bool _OverrideListInited;

	public virtual List<ISceneUiSubtitleLanguageOverride> OverrideList
	{
		get
		{
			if (_OverrideListInited)
			{
				return _OverrideListCache;
			}
			_OverrideListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleLanguageOverride> overrideList = FbInstance.OverrideList;
				if (overrideList != null)
				{
					_OverrideListCache = new List<ISceneUiSubtitleLanguageOverride>(overrideList.Count);
					for (int i = 0; i < overrideList.Count; i++)
					{
						_OverrideListCache.Add(ISceneUiSubtitleLanguageOverride.Create(overrideList[i]));
					}
				}
			}
			else
			{
				_OverrideListCache = PocoInterface?.OverrideList;
			}
			return _OverrideListCache;
		}
		set
		{
			GetOrCreatePoco().OverrideList = value;
			_OverrideListInited = false;
		}
	}

	private ISceneUiSubtitleLocalizationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneUiSubtitleLocalizationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneUiSubtitleLocalizationConfig_SetValue());
	}

	public static ISceneUiSubtitleLocalizationConfig Create(Aki.TDConfigMgr.Action.Fb.ISceneUiSubtitleLocalizationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneUiSubtitleLocalizationConfig
		{
			FbInstance = instance
		};
	}

	public static ISceneUiSubtitleLocalizationConfig CreateFromSetValue(ISceneUiSubtitleLocalizationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneUiSubtitleLocalizationConfig
		{
			PocoInterface = value
		};
	}

	public ISceneUiSubtitleLocalizationConfig_SetValue ToSetValue()
	{
		return new ISceneUiSubtitleLocalizationConfig_SetValue
		{
			OverrideList = OverrideList
		};
	}
}
