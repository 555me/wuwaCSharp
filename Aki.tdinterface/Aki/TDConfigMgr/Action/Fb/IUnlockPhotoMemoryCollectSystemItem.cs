using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUnlockPhotoMemoryCollectSystemItem : IUnlockSystemItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUnlockPhotoMemoryCollectSystemItem Instance;

	public override EUnlockSystemItemType Type => (EUnlockSystemItemType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IUnlockPhotoMemoryCollectSystemItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IUnlockPhotoMemoryCollectSystemItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUnlockPhotoMemoryCollectSystemItem
		{
			Instance = instance.Value
		};
	}
}
