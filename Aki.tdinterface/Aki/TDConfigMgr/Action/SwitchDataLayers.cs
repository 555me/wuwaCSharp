using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SwitchDataLayers : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SwitchDataLayers? FbInstance;

	protected SwitchDataLayers_SetValue? PocoInterface;

	private ISwitchDataLayersTransitionWithSequence _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual List<int> LoadDataLayers
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoadDataLayers;
			}
			return PocoInterface?.LoadDataLayers;
		}
		set
		{
			GetOrCreatePoco().LoadDataLayers = value;
		}
	}

	public virtual List<int> UnloadDataLayers
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UnloadDataLayers;
			}
			return PocoInterface?.UnloadDataLayers;
		}
		set
		{
			GetOrCreatePoco().UnloadDataLayers = value;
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
			if (FbInstance != null)
			{
				_TransitionOptionCache = ISwitchDataLayersTransitionWithSequence.Create(FbInstance.TransitionOption);
			}
			else
			{
				_TransitionOptionCache = PocoInterface?.TransitionOption;
			}
			return _TransitionOptionCache;
		}
		set
		{
			GetOrCreatePoco().TransitionOption = value;
			_TransitionOptionInited = false;
		}
	}

	public virtual string? MaterialDataForLoadedLayers
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaterialDataForLoadedLayers;
			}
			return PocoInterface?.MaterialDataForLoadedLayers;
		}
		set
		{
			GetOrCreatePoco().MaterialDataForLoadedLayers = value;
		}
	}

	public virtual string? MaterialDataForUnloadLayers
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaterialDataForUnloadLayers;
			}
			return PocoInterface?.MaterialDataForUnloadLayers;
		}
		set
		{
			GetOrCreatePoco().MaterialDataForUnloadLayers = value;
		}
	}

	private SwitchDataLayers_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SwitchDataLayers 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SwitchDataLayers_SetValue());
	}

	public static SwitchDataLayers Create(Aki.TDConfigMgr.Action.Fb.SwitchDataLayers? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SwitchDataLayers
		{
			FbInstance = instance
		};
	}

	public static SwitchDataLayers CreateFromSetValue(SwitchDataLayers_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SwitchDataLayers
		{
			PocoInterface = value
		};
	}

	public SwitchDataLayers_SetValue ToSetValue()
	{
		return new SwitchDataLayers_SetValue
		{
			LoadDataLayers = LoadDataLayers,
			UnloadDataLayers = UnloadDataLayers,
			TransitionOption = TransitionOption,
			MaterialDataForLoadedLayers = MaterialDataForLoadedLayers,
			MaterialDataForUnloadLayers = MaterialDataForUnloadLayers
		};
	}
}
