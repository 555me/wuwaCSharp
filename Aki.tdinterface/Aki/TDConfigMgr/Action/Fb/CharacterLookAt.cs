using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CharacterLookAt : ActionParams
{
	private ICharacterLookAt Instance;

	private Aki.TDConfigMgr.Action.ICharacterLookAtData _TargetCache;

	private bool _TargetInited;

	public virtual int CharEntityId => Instance.CharEntityId;

	public virtual Aki.TDConfigMgr.Action.ICharacterLookAtData Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadCharacterLookAt_Target(Instance);
			return _TargetCache;
		}
	}

	public static CharacterLookAt Create(ICharacterLookAt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CharacterLookAt
		{
			Instance = instance.Value
		};
	}
}
