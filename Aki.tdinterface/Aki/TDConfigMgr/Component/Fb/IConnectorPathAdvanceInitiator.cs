using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorPathAdvanceInitiator
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceInitiator Instance;

	private List<int> _PathsCache;

	private bool _PathsInited;

	private IConnectorPathAdvanceVasePlantVisual? _VisualConfigCache;

	private bool _VisualConfigInited;

	private List<IDynamicEntityMatch>? _KeepConditionsCache;

	private bool _KeepConditionsInited;

	public virtual string ActiveState => Instance.ActiveState;

	public virtual List<int> Paths
	{
		get
		{
			if (_PathsInited)
			{
				return _PathsCache;
			}
			_PathsInited = true;
			int pathsLength = Instance.PathsLength;
			_PathsCache = new List<int>(pathsLength);
			for (int i = 0; i < pathsLength; i++)
			{
				_PathsCache.Add(Instance.Paths(i));
			}
			return _PathsCache;
		}
	}

	public virtual int TargetEntity => Instance.TargetEntity;

	public virtual float AdvanceSpeed => Instance.AdvanceSpeed;

	public virtual EConnectorPathAdvanceVisualType VisualType => (EConnectorPathAdvanceVisualType)Instance.VisualType;

	public virtual IConnectorPathAdvanceVasePlantVisual? VisualConfig
	{
		get
		{
			if (_VisualConfigInited)
			{
				return _VisualConfigCache;
			}
			_VisualConfigInited = true;
			_VisualConfigCache = IConnectorPathAdvanceVasePlantVisual.Create(Instance.VisualConfig);
			return _VisualConfigCache;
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
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int keepConditionsLength = Instance.KeepConditionsLength;
			_KeepConditionsCache = new List<IDynamicEntityMatch>(keepConditionsLength);
			for (int i = 0; i < keepConditionsLength; i++)
			{
				_KeepConditionsCache.Add(IDynamicEntityMatch.Create(Instance.KeepConditions(i)));
			}
			return _KeepConditionsCache;
		}
	}

	public static IConnectorPathAdvanceInitiator Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceInitiator? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorPathAdvanceInitiator
		{
			Instance = instance.Value
		};
	}
}
