using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollComboCamera
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollComboCamera Instance;

	private List<IDollComboCameraConfig> _ComboCamerasCache;

	private bool _ComboCamerasInited;

	public virtual float Fov => Instance.Fov;

	public virtual List<IDollComboCameraConfig> ComboCameras
	{
		get
		{
			if (_ComboCamerasInited)
			{
				return _ComboCamerasCache;
			}
			_ComboCamerasInited = true;
			int comboCamerasLength = Instance.ComboCamerasLength;
			_ComboCamerasCache = new List<IDollComboCameraConfig>(comboCamerasLength);
			for (int i = 0; i < comboCamerasLength; i++)
			{
				_ComboCamerasCache.Add(IDollComboCameraConfig.Create(Instance.ComboCameras(i)));
			}
			return _ComboCamerasCache;
		}
	}

	public static IDollComboCamera Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollComboCamera? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollComboCamera
		{
			Instance = instance.Value
		};
	}
}
