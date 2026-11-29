using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtOverride
{
	protected Aki.TDConfigMgr.Action.Fb.ICommonBtOverride? FbInstance;

	protected ICommonBtOverride_SetValue? PocoInterface;

	private List<ICommonBtPlaceholder> _OverridePlaceholdersCache;

	private bool _OverridePlaceholdersInited;

	private List<ICommonBtClientOverrideData> _ClientOverrideDataCache;

	private bool _ClientOverrideDataInited;

	public virtual int CommonBtId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CommonBtId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CommonBtId;
		}
		set
		{
			GetOrCreatePoco().CommonBtId = value;
		}
	}

	public virtual List<ICommonBtPlaceholder> OverridePlaceholders
	{
		get
		{
			if (_OverridePlaceholdersInited)
			{
				return _OverridePlaceholdersCache;
			}
			_OverridePlaceholdersInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ICommonBtPlaceholder> overridePlaceholders = FbInstance.OverridePlaceholders;
				if (overridePlaceholders != null)
				{
					_OverridePlaceholdersCache = new List<ICommonBtPlaceholder>(overridePlaceholders.Count);
					for (int i = 0; i < overridePlaceholders.Count; i++)
					{
						_OverridePlaceholdersCache.Add(ICommonBtPlaceholder.Create(overridePlaceholders[i]));
					}
				}
			}
			else
			{
				_OverridePlaceholdersCache = PocoInterface?.OverridePlaceholders;
			}
			return _OverridePlaceholdersCache;
		}
		set
		{
			GetOrCreatePoco().OverridePlaceholders = value;
			_OverridePlaceholdersInited = false;
		}
	}

	public virtual List<ICommonBtClientOverrideData> ClientOverrideData
	{
		get
		{
			if (_ClientOverrideDataInited)
			{
				return _ClientOverrideDataCache;
			}
			_ClientOverrideDataInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ICommonBtClientOverrideData> clientOverrideData = FbInstance.ClientOverrideData;
				if (clientOverrideData != null)
				{
					_ClientOverrideDataCache = new List<ICommonBtClientOverrideData>(clientOverrideData.Count);
					for (int i = 0; i < clientOverrideData.Count; i++)
					{
						_ClientOverrideDataCache.Add(ICommonBtClientOverrideData.Create(clientOverrideData[i]));
					}
				}
			}
			else
			{
				_ClientOverrideDataCache = PocoInterface?.ClientOverrideData;
			}
			return _ClientOverrideDataCache;
		}
		set
		{
			GetOrCreatePoco().ClientOverrideData = value;
			_ClientOverrideDataInited = false;
		}
	}

	private ICommonBtOverride_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonBtOverride 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonBtOverride_SetValue());
	}

	public static ICommonBtOverride Create(Aki.TDConfigMgr.Action.Fb.ICommonBtOverride? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonBtOverride
		{
			FbInstance = instance
		};
	}

	public static ICommonBtOverride CreateFromSetValue(ICommonBtOverride_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonBtOverride
		{
			PocoInterface = value
		};
	}

	public ICommonBtOverride_SetValue ToSetValue()
	{
		return new ICommonBtOverride_SetValue
		{
			CommonBtId = CommonBtId,
			OverridePlaceholders = OverridePlaceholders,
			ClientOverrideData = ClientOverrideData
		};
	}
}
