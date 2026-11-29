using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoSaveGrid : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoSaveGrid? FbInstance;

	protected new IWuWaGoSaveGrid_SetValue? PocoInterface;

	private IWuWaGoGridLinkData _LinkDataCache;

	private bool _LinkDataInited;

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

	public virtual List<IWuWaGoHintStepBase>? HintSteps
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HintSteps;
			}
			return PocoInterface?.HintSteps;
		}
		set
		{
			GetOrCreatePoco().HintSteps = value;
		}
	}

	private IWuWaGoSaveGrid_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoSaveGrid 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoSaveGrid_SetValue());
	}

	public static IWuWaGoSaveGrid Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoSaveGrid? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoSaveGrid
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoSaveGrid CreateFromSetValue(IWuWaGoSaveGrid_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoSaveGrid
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoSaveGrid_SetValue ToSetValue()
	{
		return new IWuWaGoSaveGrid_SetValue
		{
			Type = Type,
			LinkData = LinkData,
			HintSteps = HintSteps
		};
	}
}
