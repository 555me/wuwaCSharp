using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFixedPos : ITeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFixedPos Instance;

	private PosA? _TargetPosCache;

	private bool _TargetPosInited;

	public override ETeleportType Type => (ETeleportType)Instance.Type;

	public virtual PosA TargetPos
	{
		get
		{
			if (_TargetPosInited)
			{
				return _TargetPosCache;
			}
			_TargetPosInited = true;
			_TargetPosCache = PosA.Create(Instance.TargetPos);
			return _TargetPosCache;
		}
	}

	public static IFixedPos Create(Aki.UniverseEditor.Interface.Fbs.Action.IFixedPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixedPos
		{
			Instance = instance.Value
		};
	}
}
