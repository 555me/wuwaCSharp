using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicActionByHitType : IHitLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitLogicActionByHitType? FbInstance;

	protected new IHitLogicActionByHitType_SetValue? PocoInterface;

	private List<IActionByHitTypeConfig> _ConfigsCache;

	private bool _ConfigsInited;

	public override EHitLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHitLogicType.ChangeNextState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IActionByHitTypeConfig> Configs
	{
		get
		{
			if (_ConfigsInited)
			{
				return _ConfigsCache;
			}
			_ConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IActionByHitTypeConfig> configs = FbInstance.Configs;
				if (configs != null)
				{
					_ConfigsCache = new List<IActionByHitTypeConfig>(configs.Count);
					for (int i = 0; i < configs.Count; i++)
					{
						_ConfigsCache.Add(IActionByHitTypeConfig.Create(configs[i]));
					}
				}
			}
			else
			{
				_ConfigsCache = PocoInterface?.Configs;
			}
			return _ConfigsCache;
		}
		set
		{
			GetOrCreatePoco().Configs = value;
			_ConfigsInited = false;
		}
	}

	private IHitLogicActionByHitType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicActionByHitType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicActionByHitType_SetValue());
	}

	public static IHitLogicActionByHitType Create(Aki.TDConfigMgr.Component.Fb.IHitLogicActionByHitType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicActionByHitType
		{
			FbInstance = instance
		};
	}

	public static IHitLogicActionByHitType CreateFromSetValue(IHitLogicActionByHitType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicActionByHitType
		{
			PocoInterface = value
		};
	}

	public new IHitLogicActionByHitType_SetValue ToSetValue()
	{
		return new IHitLogicActionByHitType_SetValue
		{
			Type = Type,
			Configs = Configs
		};
	}
}
