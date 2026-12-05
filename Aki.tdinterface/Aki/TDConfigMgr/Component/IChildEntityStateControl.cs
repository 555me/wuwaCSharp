using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IChildEntityStateControl
{
	protected Aki.TDConfigMgr.Component.Fb.IChildEntityStateControl? FbInstance;

	protected IChildEntityStateControl_SetValue? PocoInterface;

	private List<IChildStateChangedConfig>? _OnChildStateChangedConfigsCache;

	private bool _OnChildStateChangedConfigsInited;

	public virtual ETemplateEntityGroupType GroupType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupType;
			}
			if (PocoInterface == null)
			{
				return (ETemplateEntityGroupType)0;
			}
			return PocoInterface.GroupType;
		}
		set
		{
			GetOrCreatePoco().GroupType = value;
		}
	}

	public virtual string InitState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.InitState;
		}
		set
		{
			GetOrCreatePoco().InitState = value;
		}
	}

	public virtual List<IChildStateChangedConfig>? OnChildStateChangedConfigs
	{
		get
		{
			if (_OnChildStateChangedConfigsInited)
			{
				return _OnChildStateChangedConfigsCache;
			}
			_OnChildStateChangedConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IChildStateChangedConfig> onChildStateChangedConfigs = FbInstance.OnChildStateChangedConfigs;
				if (onChildStateChangedConfigs != null)
				{
					_OnChildStateChangedConfigsCache = new List<IChildStateChangedConfig>(onChildStateChangedConfigs.Count);
					for (int i = 0; i < onChildStateChangedConfigs.Count; i++)
					{
						_OnChildStateChangedConfigsCache.Add(IChildStateChangedConfig.Create(onChildStateChangedConfigs[i]));
					}
				}
			}
			else
			{
				_OnChildStateChangedConfigsCache = PocoInterface?.OnChildStateChangedConfigs;
			}
			return _OnChildStateChangedConfigsCache;
		}
		set
		{
			GetOrCreatePoco().OnChildStateChangedConfigs = value;
			_OnChildStateChangedConfigsInited = false;
		}
	}

	private IChildEntityStateControl_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChildEntityStateControl 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChildEntityStateControl_SetValue());
	}

	public static IChildEntityStateControl Create(Aki.TDConfigMgr.Component.Fb.IChildEntityStateControl? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChildEntityStateControl
		{
			FbInstance = instance
		};
	}

	public static IChildEntityStateControl CreateFromSetValue(IChildEntityStateControl_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChildEntityStateControl
		{
			PocoInterface = value
		};
	}

	public IChildEntityStateControl_SetValue ToSetValue()
	{
		return new IChildEntityStateControl_SetValue
		{
			GroupType = GroupType,
			InitState = InitState,
			OnChildStateChangedConfigs = OnChildStateChangedConfigs
		};
	}
}
