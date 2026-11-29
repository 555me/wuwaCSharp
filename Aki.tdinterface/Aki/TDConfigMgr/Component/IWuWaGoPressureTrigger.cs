using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoPressureTrigger : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoPressureTrigger? FbInstance;

	protected new IWuWaGoPressureTrigger_SetValue? PocoInterface;

	private IWuWaGoGridLinkData _LinkDataCache;

	private bool _LinkDataInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _EnterActionListCache;

	private bool _EnterActionListInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ExitActionListCache;

	private bool _ExitActionListInited;

	public override EWuWaGoEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IWuWaGoGridLinkData LinkData
	{
		get
		{
			if (_LinkDataInited)
			{
				return _LinkDataCache;
			}
			_LinkDataInited = true;
			if (FbInstance != null)
			{
				_LinkDataCache = IWuWaGoGridLinkData.Create(FbInstance.LinkData);
			}
			else
			{
				_LinkDataCache = PocoInterface?.LinkData;
			}
			return _LinkDataCache;
		}
		set
		{
			GetOrCreatePoco().LinkData = value;
			_LinkDataInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> EnterActionList
	{
		get
		{
			if (_EnterActionListInited)
			{
				return _EnterActionListCache;
			}
			_EnterActionListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> enterActionList = FbInstance.EnterActionList;
				if (enterActionList != null)
				{
					_EnterActionListCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(enterActionList.Count);
					for (int i = 0; i < enterActionList.Count; i++)
					{
						_EnterActionListCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(enterActionList[i]));
					}
				}
			}
			else
			{
				_EnterActionListCache = PocoInterface?.EnterActionList;
			}
			return _EnterActionListCache;
		}
		set
		{
			GetOrCreatePoco().EnterActionList = value;
			_EnterActionListInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> ExitActionList
	{
		get
		{
			if (_ExitActionListInited)
			{
				return _ExitActionListCache;
			}
			_ExitActionListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> exitActionList = FbInstance.ExitActionList;
				if (exitActionList != null)
				{
					_ExitActionListCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(exitActionList.Count);
					for (int i = 0; i < exitActionList.Count; i++)
					{
						_ExitActionListCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(exitActionList[i]));
					}
				}
			}
			else
			{
				_ExitActionListCache = PocoInterface?.ExitActionList;
			}
			return _ExitActionListCache;
		}
		set
		{
			GetOrCreatePoco().ExitActionList = value;
			_ExitActionListInited = false;
		}
	}

	private IWuWaGoPressureTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoPressureTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoPressureTrigger_SetValue());
	}

	public static IWuWaGoPressureTrigger Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoPressureTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoPressureTrigger
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoPressureTrigger CreateFromSetValue(IWuWaGoPressureTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoPressureTrigger
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoPressureTrigger_SetValue ToSetValue()
	{
		return new IWuWaGoPressureTrigger_SetValue
		{
			Type = Type,
			LinkData = LinkData,
			EnterActionList = EnterActionList,
			ExitActionList = ExitActionList
		};
	}
}
