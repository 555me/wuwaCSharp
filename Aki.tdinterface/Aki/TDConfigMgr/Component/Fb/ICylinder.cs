using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICylinder
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICylinder Instance;

	private PosA? _CylinderPosCache;

	private bool _CylinderPosInited;

	public virtual bool IsUse => Instance.IsUse;

	public virtual int Radius => Instance.Radius;

	public virtual int Height => Instance.Height;

	public virtual PosA CylinderPos
	{
		get
		{
			if (_CylinderPosInited)
			{
				return _CylinderPosCache;
			}
			_CylinderPosInited = true;
			_CylinderPosCache = PosA.Create(Instance.CylinderPos);
			return _CylinderPosCache;
		}
	}

	public static ICylinder Create(Aki.UniverseEditor.Interface.Fbs.Component.ICylinder? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICylinder
		{
			Instance = instance.Value
		};
	}
}
