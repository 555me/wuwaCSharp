using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class PickInteractComponent : IComponentBase
{
	private IPickInteractComponent Instance;

	private IChessmanPickInteraction? _PickInteractTypeCache;

	private bool _PickInteractTypeInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual IChessmanPickInteraction PickInteractType
	{
		get
		{
			if (_PickInteractTypeInited)
			{
				return _PickInteractTypeCache;
			}
			_PickInteractTypeInited = true;
			_PickInteractTypeCache = IChessmanPickInteraction.Create(Instance.PickInteractType);
			return _PickInteractTypeCache;
		}
	}

	public static PickInteractComponent Create(IPickInteractComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PickInteractComponent
		{
			Instance = instance.Value
		};
	}
}
