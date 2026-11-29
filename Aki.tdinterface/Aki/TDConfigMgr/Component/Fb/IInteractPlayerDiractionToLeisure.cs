using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractPlayerDiractionToLeisure : IInteractPlayerDiractionType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractPlayerDiractionToLeisure Instance;

	public override EInteractPlayerDiractionType Type => (EInteractPlayerDiractionType)Instance.Type;

	public virtual int Begin => Instance.Begin;

	public virtual int End => Instance.End;

	public static IInteractPlayerDiractionToLeisure Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractPlayerDiractionToLeisure? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractPlayerDiractionToLeisure
		{
			Instance = instance.Value
		};
	}
}
