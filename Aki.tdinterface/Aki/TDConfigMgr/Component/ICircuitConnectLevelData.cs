using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectLevelData
{
	protected Aki.TDConfigMgr.Component.Fb.ICircuitConnectLevelData? FbInstance;

	protected ICircuitConnectLevelData_SetValue? PocoInterface;

	private List<ICircuitConnectLinkageGroup> _LinkageGroupsCache;

	private bool _LinkageGroupsInited;

	private List<ICircuitConnectLayout> _LayoutCache;

	private bool _LayoutInited;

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

	public virtual List<ICircuitConnectLayout> Layout
	{
		get
		{
			if (_LayoutInited)
			{
				return _LayoutCache;
			}
			_LayoutInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ICircuitConnectLayout> layout = FbInstance.Layout;
				if (layout != null)
				{
					_LayoutCache = new List<ICircuitConnectLayout>(layout.Count);
					for (int i = 0; i < layout.Count; i++)
					{
						_LayoutCache.Add(ICircuitConnectLayout.Create(layout[i]));
					}
				}
			}
			else
			{
				_LayoutCache = PocoInterface?.Layout;
			}
			return _LayoutCache;
		}
		set
		{
			GetOrCreatePoco().Layout = value;
			_LayoutInited = false;
		}
	}

	private ICircuitConnectLevelData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectLevelData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectLevelData_SetValue());
	}

	public static ICircuitConnectLevelData Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectLevelData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectLevelData
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectLevelData CreateFromSetValue(ICircuitConnectLevelData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectLevelData
		{
			PocoInterface = value
		};
	}

	public ICircuitConnectLevelData_SetValue ToSetValue()
	{
		return new ICircuitConnectLevelData_SetValue
		{
			Mode = Mode,
			RotationSpeed = RotationSpeed,
			ConnectTolerance = ConnectTolerance,
			LinkageGroups = LinkageGroups,
			Layout = Layout
		};
	}
}
