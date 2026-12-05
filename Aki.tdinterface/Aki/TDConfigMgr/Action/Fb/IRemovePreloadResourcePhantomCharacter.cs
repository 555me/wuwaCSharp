using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemovePreloadResourcePhantomCharacter : IRemovePreloadResourceCharacterType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadResourcePhantomCharacter Instance;

	private IDelayRemoveAfterSkillFinish? _DelayReMoveCache;

	private bool _DelayReMoveInited;

	public override ERemovePreloadResourceObjectType Type => (ERemovePreloadResourceObjectType)Instance.Type;

	public virtual int Id => Instance.Id;

	public virtual IDelayRemoveAfterSkillFinish? DelayReMove
	{
		get
		{
			if (_DelayReMoveInited)
			{
				return _DelayReMoveCache;
			}
			_DelayReMoveInited = true;
			_DelayReMoveCache = IDelayRemoveAfterSkillFinish.Create(Instance.DelayReMove);
			return _DelayReMoveCache;
		}
	}

	public static IRemovePreloadResourcePhantomCharacter Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemovePreloadResourcePhantomCharacter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemovePreloadResourcePhantomCharacter
		{
			Instance = instance.Value
		};
	}
}
