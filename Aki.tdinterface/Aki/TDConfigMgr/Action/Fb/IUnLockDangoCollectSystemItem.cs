using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUnLockDangoCollectSystemItem : IUnlockSystemItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUnLockDangoCollectSystemItem Instance;

	public override EUnlockSystemItemType Type => (EUnlockSystemItemType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IUnLockDangoCollectSystemItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IUnLockDangoCollectSystemItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUnLockDangoCollectSystemItem
		{
			Instance = instance.Value
		};
	}
}
