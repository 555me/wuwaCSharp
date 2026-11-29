using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICircuitConnectLevelData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectLevelData Instance;

	private Aki.TDConfigMgr.Component.ICircuitConnectModeBase _ModeCache;

	private bool _ModeInited;

	private List<ICircuitConnectLinkageGroup> _LinkageGroupsCache;

	private bool _LinkageGroupsInited;

	private List<ICircuitConnectLayout> _LayoutCache;

	private bool _LayoutInited;

	public virtual Aki.TDConfigMgr.Component.ICircuitConnectModeBase Mode
	{
		get
		{
			if (_ModeInited)
			{
				return _ModeCache;
			}
			_ModeInited = true;
			_ModeCache = ComponentReadHelper.ReadICircuitConnectLevelData_Mode(Instance);
			return _ModeCache;
		}
	}

	public virtual float RotationSpeed => Instance.RotationSpeed;

	public virtual float ConnectTolerance => Instance.ConnectTolerance;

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

	public virtual List<ICircuitConnectLayout> Layout
	{
		get
		{
			if (_LayoutInited)
			{
				return _LayoutCache;
			}
			_LayoutInited = true;
			int layoutLength = Instance.LayoutLength;
			_LayoutCache = new List<ICircuitConnectLayout>(layoutLength);
			for (int i = 0; i < layoutLength; i++)
			{
				_LayoutCache.Add(ICircuitConnectLayout.Create(Instance.Layout(i)));
			}
			return _LayoutCache;
		}
	}

	public static ICircuitConnectLevelData Create(Aki.UniverseEditor.Interface.Fbs.Component.ICircuitConnectLevelData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICircuitConnectLevelData
		{
			Instance = instance.Value
		};
	}
}
