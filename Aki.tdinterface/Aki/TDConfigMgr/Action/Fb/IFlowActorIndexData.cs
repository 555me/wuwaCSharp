using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowActorIndexData
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowActorIndexData Instance;

	private PosAndRot? _OffsetCache;

	private bool _OffsetInited;

	public virtual int Index => Instance.Index;

	public virtual PosAndRot? Offset
	{
		get
		{
			if (_OffsetInited)
			{
				return _OffsetCache;
			}
			_OffsetInited = true;
			_OffsetCache = PosAndRot.Create(Instance.Offset);
			return _OffsetCache;
		}
	}

	public virtual bool? IsUseFixedPosition
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsUseFixedPosition;
		}
	}

	public static IFlowActorIndexData Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowActorIndexData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowActorIndexData
		{
			Instance = instance.Value
		};
	}
}
