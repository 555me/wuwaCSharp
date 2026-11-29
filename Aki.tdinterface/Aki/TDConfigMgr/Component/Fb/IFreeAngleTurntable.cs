using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFreeAngleTurntable : ITurntableControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFreeAngleTurntable Instance;

	private List<IFreeAngleItem> _ItemConfigCache;

	private bool _ItemConfigInited;

	public override EControllerType Type => (EControllerType)Instance.Type;

	public override int RotationSpeed => Instance.RotationSpeed;

	public virtual List<IFreeAngleItem> ItemConfig
	{
		get
		{
			if (_ItemConfigInited)
			{
				return _ItemConfigCache;
			}
			_ItemConfigInited = true;
			int itemConfigLength = Instance.ItemConfigLength;
			_ItemConfigCache = new List<IFreeAngleItem>(itemConfigLength);
			for (int i = 0; i < itemConfigLength; i++)
			{
				_ItemConfigCache.Add(IFreeAngleItem.Create(Instance.ItemConfig(i)));
			}
			return _ItemConfigCache;
		}
	}

	public virtual int IntervalAngle => Instance.IntervalAngle;

	public static IFreeAngleTurntable Create(Aki.UniverseEditor.Interface.Fbs.Component.IFreeAngleTurntable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFreeAngleTurntable
		{
			Instance = instance.Value
		};
	}
}
