using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnect : ITurntableConnectorGameplayBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnect? FbInstance;

	protected new ICircuitConnect_SetValue? PocoInterface;

	private List<ICircuitConnectLinkageGroup> _LinkageGroupsCache;

	private bool _LinkageGroupsInited;

	public override ETurntableConnectorGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETurntableConnectorGameplayType.CircuitConnect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICircuitConnectModeBase Mode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mode;
			}
			return PocoInterface?.Mode;
		}
		set
		{
			GetOrCreatePoco().Mode = value;
		}
	}

	public virtual ICircuitConnectPowerOutputDirectionBase? PowerOutputDirection
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PowerOutputDirection;
			}
			return PocoInterface?.PowerOutputDirection;
		}
		set
		{
			GetOrCreatePoco().PowerOutputDirection = value;
		}
	}

	public virtual float RotationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotationSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RotationSpeed;
		}
		set
		{
			GetOrCreatePoco().RotationSpeed = value;
		}
	}

	public virtual float ConnectTolerance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ConnectTolerance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ConnectTolerance;
		}
		set
		{
			GetOrCreatePoco().ConnectTolerance = value;
		}
	}

	public virtual float? AngleTolerance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AngleTolerance;
			}
			return PocoInterface?.AngleTolerance;
		}
		set
		{
			GetOrCreatePoco().AngleTolerance = value;
		}
	}

	public virtual List<ICircuitConnectLinkageGroup> LinkageGroups
	{
		get
		{
			if (_LinkageGroupsInited)
			{
				return _LinkageGroupsCache;
			}
			_LinkageGroupsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ICircuitConnectLinkageGroup> linkageGroups = FbInstance.LinkageGroups;
				if (linkageGroups != null)
				{
					_LinkageGroupsCache = new List<ICircuitConnectLinkageGroup>(linkageGroups.Count);
					for (int i = 0; i < linkageGroups.Count; i++)
					{
						_LinkageGroupsCache.Add(ICircuitConnectLinkageGroup.Create(linkageGroups[i]));
					}
				}
			}
			else
			{
				_LinkageGroupsCache = PocoInterface?.LinkageGroups;
			}
			return _LinkageGroupsCache;
		}
		set
		{
			GetOrCreatePoco().LinkageGroups = value;
			_LinkageGroupsInited = false;
		}
	}

	private ICircuitConnect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnect_SetValue());
	}

	public static ICircuitConnect Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnect
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnect CreateFromSetValue(ICircuitConnect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnect
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnect_SetValue ToSetValue()
	{
		return new ICircuitConnect_SetValue
		{
			Type = Type,
			Mode = Mode,
			PowerOutputDirection = PowerOutputDirection,
			RotationSpeed = RotationSpeed,
			ConnectTolerance = ConnectTolerance,
			AngleTolerance = AngleTolerance,
			LinkageGroups = LinkageGroups
		};
	}
}
