using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPlayerHavingItemCount : IBindingProgressType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPlayerHavingItemCount Instance;

	public override EBindingProgressType Type => (EBindingProgressType)Instance.Type;

	public virtual int ItemId => Instance.ItemId;

	public static IPlayerHavingItemCount Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPlayerHavingItemCount? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerHavingItemCount
		{
			Instance = instance.Value
		};
	}
}
