using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRenderFlowerBridge : IRenderSpecifiedRangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRenderFlowerBridge Instance;

	private ITargetEntityType _CenterTargetCache;

	private bool _CenterTargetInited;

	public override ERenderSpecifiedRangeType Type => (ERenderSpecifiedRangeType)Instance.Type;

	public virtual int Radius => Instance.Radius;

	public virtual ITargetEntityType CenterTarget
	{
		get
		{
			if (_CenterTargetInited)
			{
				return _CenterTargetCache;
			}
			_CenterTargetInited = true;
			_CenterTargetCache = ComponentReadHelper.ReadIRenderFlowerBridge_CenterTarget(Instance);
			return _CenterTargetCache;
		}
	}

	public virtual string AkEvent => Instance.AkEvent;

	public static IRenderFlowerBridge Create(Aki.UniverseEditor.Interface.Fbs.Component.IRenderFlowerBridge? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenderFlowerBridge
		{
			Instance = instance.Value
		};
	}
}
