using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnect : ITurntableConnectorGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnect Instance;

	private Aki.TDConfigMgr.Component.ICircuitConnectModeBase _ModeCache;

	private bool _ModeInited;

	private Aki.TDConfigMgr.Component.ICircuitConnectPowerOutputDirectionBase _PowerOutputDirectionCache;

	private bool _PowerOutputDirectionInited;

	private List<ICircuitConnectLinkageGroup> _LinkageGroupsCache;

	private bool _LinkageGroupsInited;

	public override ETurntableConnectorGameplayType Type => (ETurntableConnectorGameplayType)Instance.Type;

	public virtual Aki.TDConfigMgr.Component.ICircuitConnectModeBase Mode
	{
		get
		{
			if (_ModeInited)
			{
				return _ModeCache;
			}
			_ModeInited = true;
			_ModeCache = ComponentReadHelper.ReadICircuitConnect_Mode(Instance);
			return _ModeCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.ICircuitConnectPowerOutputDirectionBase PowerOutputDirection
	{
		get
		{
			if (_PowerOutputDirectionInited)
			{
				return _PowerOutputDirectionCache;
			}
			_PowerOutputDirectionInited = true;
			_PowerOutputDirectionCache = ComponentReadHelper.ReadICircuitConnect_PowerOutputDirection(Instance);
			return _PowerOutputDirectionCache;
		}
	}

	public virtual float RotationSpeed => Instance.RotationSpeed;

	public virtual float ConnectTolerance => Instance.ConnectTolerance;

	public virtual float? AngleTolerance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.AngleTolerance;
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
			int linkageGroupsLength = Instance.LinkageGroupsLength;
			_LinkageGroupsCache = new List<ICircuitConnectLinkageGroup>(linkageGroupsLength);
			for (int i = 0; i < linkageGroupsLength; i++)
			{
				_LinkageGroupsCache.Add(ICircuitConnectLinkageGroup.Create(Instance.LinkageGroups(i)));
			}
			return _LinkageGroupsCache;
		}
	}

	public static ICircuitConnect Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnect
		{
			Instance = instance.Value
		};
	}
}
