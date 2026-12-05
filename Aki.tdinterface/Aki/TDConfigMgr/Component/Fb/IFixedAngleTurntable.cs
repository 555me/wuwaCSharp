using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFixedAngleTurntable : ITurntableControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFixedAngleTurntable Instance;

	private List<IFixedAngleItem> _ItemConfigCache;

	private bool _ItemConfigInited;

	public override EControllerType Type => (EControllerType)Instance.Type;

	public override int RotationSpeed => Instance.RotationSpeed;

	public virtual List<IFixedAngleItem> ItemConfig
	{
		get
		{
			if (_ItemConfigInited)
			{
				return _ItemConfigCache;
			}
			_ItemConfigInited = true;
			int itemConfigLength = Instance.ItemConfigLength;
			_ItemConfigCache = new List<IFixedAngleItem>(itemConfigLength);
			for (int i = 0; i < itemConfigLength; i++)
			{
				_ItemConfigCache.Add(IFixedAngleItem.Create(Instance.ItemConfig(i)));
			}
			return _ItemConfigCache;
		}
	}

	public static IFixedAngleTurntable Create(Aki.UniverseEditor.Interface.Fbs.Component.IFixedAngleTurntable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixedAngleTurntable
		{
			Instance = instance.Value
		};
	}
}
