using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SwitchDataLayers : ActionParams
{
	private ISwitchDataLayers Instance;

	private List<int> _LoadDataLayersCache;

	private bool _LoadDataLayersInited;

	private List<int> _UnloadDataLayersCache;

	private bool _UnloadDataLayersInited;

	private ISwitchDataLayersTransitionWithSequence? _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual List<int> LoadDataLayers
	{
		get
		{
			if (_LoadDataLayersInited)
			{
				return _LoadDataLayersCache;
			}
			_LoadDataLayersInited = true;
			int loadDataLayersLength = Instance.LoadDataLayersLength;
			_LoadDataLayersCache = new List<int>(loadDataLayersLength);
			for (int i = 0; i < loadDataLayersLength; i++)
			{
				_LoadDataLayersCache.Add(Instance.LoadDataLayers(i));
			}
			return _LoadDataLayersCache;
		}
	}

	public virtual List<int> UnloadDataLayers
	{
		get
		{
			if (_UnloadDataLayersInited)
			{
				return _UnloadDataLayersCache;
			}
			_UnloadDataLayersInited = true;
			int unloadDataLayersLength = Instance.UnloadDataLayersLength;
			_UnloadDataLayersCache = new List<int>(unloadDataLayersLength);
			for (int i = 0; i < unloadDataLayersLength; i++)
			{
				_UnloadDataLayersCache.Add(Instance.UnloadDataLayers(i));
			}
			return _UnloadDataLayersCache;
		}
	}

	public virtual ISwitchDataLayersTransitionWithSequence? TransitionOption
	{
		get
		{
			if (_TransitionOptionInited)
			{
				return _TransitionOptionCache;
			}
			_TransitionOptionInited = true;
			_TransitionOptionCache = ISwitchDataLayersTransitionWithSequence.Create(Instance.TransitionOption);
			return _TransitionOptionCache;
		}
	}

	public virtual string? MaterialDataForLoadedLayers => Instance.MaterialDataForLoadedLayers;

	public virtual string? MaterialDataForUnloadLayers => Instance.MaterialDataForUnloadLayers;

	public static SwitchDataLayers Create(ISwitchDataLayers? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SwitchDataLayers
		{
			Instance = instance.Value
		};
	}
}
