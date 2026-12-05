using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TComponentData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.TComponentData Instance;

	private Aki.TDConfigMgr.Component.IComponentBase _ValueCache;

	private bool _ValueInited;

	public virtual string Key => Instance.Key;

	public virtual Aki.TDConfigMgr.Component.IComponentBase Value
	{
		get
		{
			if (_ValueInited)
			{
				return _ValueCache;
			}
			_ValueInited = true;
			_ValueCache = ComponentReadHelper.ReadTComponentData_Value(Instance);
			return _ValueCache;
		}
	}

	public static TComponentData Create(Aki.UniverseEditor.Interface.Fbs.Component.TComponentData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TComponentData
		{
			Instance = instance.Value
		};
	}
}
