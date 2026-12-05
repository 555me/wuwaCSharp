using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConnectorPathAdvanceInitiator
{
	protected Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceInitiator? FbInstance;

	protected IConnectorPathAdvanceInitiator_SetValue? PocoInterface;

	private IConnectorPathAdvanceVasePlantVisual _VisualConfigCache;

	private bool _VisualConfigInited;

	private List<IDynamicEntityMatch>? _KeepConditionsCache;

	private bool _KeepConditionsInited;

	public virtual string ActiveState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActiveState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActiveState;
		}
		set
		{
			GetOrCreatePoco().ActiveState = value;
		}
	}

	public virtual List<int> Paths
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Paths;
			}
			return PocoInterface?.Paths;
		}
		set
		{
			GetOrCreatePoco().Paths = value;
		}
	}

	public virtual int TargetEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetEntity;
		}
		set
		{
			GetOrCreatePoco().TargetEntity = value;
		}
	}

	public virtual float AdvanceSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AdvanceSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.AdvanceSpeed;
		}
		set
		{
			GetOrCreatePoco().AdvanceSpeed = value;
		}
	}

	public virtual EConnectorPathAdvanceVisualType VisualType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisualType;
			}
			if (PocoInterface == null)
			{
				return EConnectorPathAdvanceVisualType.VasePlant;
			}
			return PocoInterface.VisualType;
		}
		set
		{
			GetOrCreatePoco().VisualType = value;
		}
	}

	public virtual IConnectorPathAdvanceVasePlantVisual? VisualConfig
	{
		get
		{
			if (_VisualConfigInited)
			{
				return _VisualConfigCache;
			}
			_VisualConfigInited = true;
			if (FbInstance != null)
			{
				_VisualConfigCache = IConnectorPathAdvanceVasePlantVisual.Create(FbInstance.VisualConfig);
			}
			else
			{
				_VisualConfigCache = PocoInterface?.VisualConfig;
			}
			return _VisualConfigCache;
		}
		set
		{
			GetOrCreatePoco().VisualConfig = value;
			_VisualConfigInited = false;
		}
	}

	public virtual List<IDynamicEntityMatch>? KeepConditions
	{
		get
		{
			if (_KeepConditionsInited)
			{
				return _KeepConditionsCache;
			}
			_KeepConditionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDynamicEntityMatch> keepConditions = FbInstance.KeepConditions;
				if (keepConditions != null)
				{
					_KeepConditionsCache = new List<IDynamicEntityMatch>(keepConditions.Count);
					for (int i = 0; i < keepConditions.Count; i++)
					{
						_KeepConditionsCache.Add(IDynamicEntityMatch.Create(keepConditions[i]));
					}
				}
			}
			else
			{
				_KeepConditionsCache = PocoInterface?.KeepConditions;
			}
			return _KeepConditionsCache;
		}
		set
		{
			GetOrCreatePoco().KeepConditions = value;
			_KeepConditionsInited = false;
		}
	}

	private IConnectorPathAdvanceInitiator_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConnectorPathAdvanceInitiator 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConnectorPathAdvanceInitiator_SetValue());
	}

	public static IConnectorPathAdvanceInitiator Create(Aki.TDConfigMgr.Component.Fb.IConnectorPathAdvanceInitiator? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceInitiator
		{
			FbInstance = instance
		};
	}

	public static IConnectorPathAdvanceInitiator CreateFromSetValue(IConnectorPathAdvanceInitiator_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConnectorPathAdvanceInitiator
		{
			PocoInterface = value
		};
	}

	public IConnectorPathAdvanceInitiator_SetValue ToSetValue()
	{
		return new IConnectorPathAdvanceInitiator_SetValue
		{
			ActiveState = ActiveState,
			Paths = Paths,
			TargetEntity = TargetEntity,
			AdvanceSpeed = AdvanceSpeed,
			VisualType = VisualType,
			VisualConfig = VisualConfig,
			KeepConditions = KeepConditions
		};
	}
}
