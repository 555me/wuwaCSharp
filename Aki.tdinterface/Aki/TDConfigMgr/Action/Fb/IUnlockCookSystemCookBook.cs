using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IUnlockCookSystemCookBook : IUnlockCookSystemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IUnlockCookSystemCookBook Instance;

	public override EUnlockCookSystemType Type => (EUnlockCookSystemType)Instance.Type;

	public virtual int CookBookId => Instance.CookBookId;

	public static IUnlockCookSystemCookBook Create(Aki.UniverseEditor.Interface.Fbs.Action.IUnlockCookSystemCookBook? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUnlockCookSystemCookBook
		{
			Instance = instance.Value
		};
	}
}
