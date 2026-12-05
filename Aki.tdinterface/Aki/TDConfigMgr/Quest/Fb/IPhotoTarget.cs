using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPhotoTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPhotoTarget Instance;

	private SetVar? _SetVarCache;

	private bool _SetVarInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual string TidDescription => Instance.TidDescription;

	public virtual bool? IsOptionalTarget
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsOptionalTarget;
		}
	}

	public virtual SetVar? SetVar
	{
		get
		{
			if (_SetVarInited)
			{
				return _SetVarCache;
			}
			_SetVarInited = true;
			_SetVarCache = Aki.TDConfigMgr.Action.Fb.SetVar.Create(Instance.SetVar);
			return _SetVarCache;
		}
	}

	public virtual string? EdTidDescription => null;

	public static IPhotoTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPhotoTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotoTarget
		{
			Instance = instance.Value
		};
	}
}
