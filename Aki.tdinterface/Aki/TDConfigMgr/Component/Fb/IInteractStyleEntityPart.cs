using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractStyleEntityPart : IInteractStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractStyleEntityPart Instance;

	private Aki.TDConfigMgr.Component.IInteractEntityPartBindBase _BindCache;

	private bool _BindInited;

	public override EInteractStyleType Type => (EInteractStyleType)Instance.Type;

	public virtual Aki.TDConfigMgr.Component.IInteractEntityPartBindBase Bind
	{
		get
		{
			if (_BindInited)
			{
				return _BindCache;
			}
			_BindInited = true;
			_BindCache = ComponentReadHelper.ReadIInteractStyleEntityPart_Bind(Instance);
			return _BindCache;
		}
	}

	public virtual float ShowAngle => Instance.ShowAngle;

	public virtual float TriggerAngle => Instance.TriggerAngle;

	public static IInteractStyleEntityPart Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractStyleEntityPart? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractStyleEntityPart
		{
			Instance = instance.Value
		};
	}
}
