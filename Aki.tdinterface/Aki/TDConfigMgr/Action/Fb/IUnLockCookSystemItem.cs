using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUnLockCookSystemItem : IUnlockSystemItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUnLockCookSystemItem Instance;

	private IUnlockCookSystemCookBook? _UnlockOptionCache;

	private bool _UnlockOptionInited;

	public override EUnlockSystemItemType Type => (EUnlockSystemItemType)Instance.Type;

	public virtual IUnlockCookSystemCookBook UnlockOption
	{
		get
		{
			if (_UnlockOptionInited)
			{
				return _UnlockOptionCache;
			}
			_UnlockOptionInited = true;
			_UnlockOptionCache = IUnlockCookSystemCookBook.Create(Instance.UnlockOption);
			return _UnlockOptionCache;
		}
	}

	public static IUnLockCookSystemItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IUnLockCookSystemItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUnLockCookSystemItem
		{
			Instance = instance.Value
		};
	}
}
