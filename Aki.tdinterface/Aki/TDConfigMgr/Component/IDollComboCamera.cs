using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollComboCamera
{
	protected Aki.TDConfigMgr.Component.Fb.IDollComboCamera? FbInstance;

	protected IDollComboCamera_SetValue? PocoInterface;

	private List<IDollComboCameraConfig> _ComboCamerasCache;

	private bool _ComboCamerasInited;

	public virtual float Fov
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Fov;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Fov;
		}
		set
		{
			GetOrCreatePoco().Fov = value;
		}
	}

	public virtual List<IDollComboCameraConfig> ComboCameras
	{
		get
		{
			if (_ComboCamerasInited)
			{
				return _ComboCamerasCache;
			}
			_ComboCamerasInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDollComboCameraConfig> comboCameras = FbInstance.ComboCameras;
				if (comboCameras != null)
				{
					_ComboCamerasCache = new List<IDollComboCameraConfig>(comboCameras.Count);
					for (int i = 0; i < comboCameras.Count; i++)
					{
						_ComboCamerasCache.Add(IDollComboCameraConfig.Create(comboCameras[i]));
					}
				}
			}
			else
			{
				_ComboCamerasCache = PocoInterface?.ComboCameras;
			}
			return _ComboCamerasCache;
		}
		set
		{
			GetOrCreatePoco().ComboCameras = value;
			_ComboCamerasInited = false;
		}
	}

	private IDollComboCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollComboCamera 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollComboCamera_SetValue());
	}

	public static IDollComboCamera Create(Aki.TDConfigMgr.Component.Fb.IDollComboCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollComboCamera
		{
			FbInstance = instance
		};
	}

	public static IDollComboCamera CreateFromSetValue(IDollComboCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollComboCamera
		{
			PocoInterface = value
		};
	}

	public IDollComboCamera_SetValue ToSetValue()
	{
		return new IDollComboCamera_SetValue
		{
			Fov = Fov,
			ComboCameras = ComboCameras
		};
	}
}
