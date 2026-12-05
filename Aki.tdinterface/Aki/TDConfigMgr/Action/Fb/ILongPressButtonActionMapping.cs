using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressButtonActionMapping
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressButtonActionMapping Instance;

	public virtual int Id => Instance.Id;

	public virtual string ActionName => Instance.ActionName;

	public static ILongPressButtonActionMapping Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressButtonActionMapping? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressButtonActionMapping
		{
			Instance = instance.Value
		};
	}
}
