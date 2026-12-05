using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveSendScConfig : ILiveScOperation
{
	protected new Aki.TDConfigMgr.Action.Fb.ILiveSendScConfig? FbInstance;

	protected new ILiveSendScConfig_SetValue? PocoInterface;

	private List<ILiveScConfig> _ScListCache;

	private bool _ScListInited;

	public override ELiveScOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveScOperationType.Send;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ILiveScConfig> ScList
	{
		get
		{
			if (_ScListInited)
			{
				return _ScListCache;
			}
			_ScListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ILiveScConfig> scList = FbInstance.ScList;
				if (scList != null)
				{
					_ScListCache = new List<ILiveScConfig>(scList.Count);
					for (int i = 0; i < scList.Count; i++)
					{
						_ScListCache.Add(ILiveScConfig.Create(scList[i]));
					}
				}
			}
			else
			{
				_ScListCache = PocoInterface?.ScList;
			}
			return _ScListCache;
		}
		set
		{
			GetOrCreatePoco().ScList = value;
			_ScListInited = false;
		}
	}

	private ILiveSendScConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveSendScConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveSendScConfig_SetValue());
	}

	public static ILiveSendScConfig Create(Aki.TDConfigMgr.Action.Fb.ILiveSendScConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveSendScConfig
		{
			FbInstance = instance
		};
	}

	public static ILiveSendScConfig CreateFromSetValue(ILiveSendScConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveSendScConfig
		{
			PocoInterface = value
		};
	}

	public new ILiveSendScConfig_SetValue ToSetValue()
	{
		return new ILiveSendScConfig_SetValue
		{
			Type = Type,
			ScList = ScList
		};
	}
}
