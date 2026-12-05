using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetBlendAnim : ActionParams
{
	private ISetBlendAnim Instance;

	private IPlayerBlendAnimTarget? _TargetCache;

	private bool _TargetInited;

	private Aki.TDConfigMgr.Action.IBlendAnimTypeBase _BlendTypeCache;

	private bool _BlendTypeInited;

	public virtual IPlayerBlendAnimTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = IPlayerBlendAnimTarget.Create(Instance.Target);
			return _TargetCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IBlendAnimTypeBase BlendType
	{
		get
		{
			if (_BlendTypeInited)
			{
				return _BlendTypeCache;
			}
			_BlendTypeInited = true;
			_BlendTypeCache = ActionReadHelper.ReadSetBlendAnim_BlendType(Instance);
			return _BlendTypeCache;
		}
	}

	public static SetBlendAnim Create(ISetBlendAnim? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetBlendAnim
		{
			Instance = instance.Value
		};
	}
}
