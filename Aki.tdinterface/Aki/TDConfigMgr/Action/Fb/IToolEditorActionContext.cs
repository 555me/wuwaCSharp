using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IToolEditorActionContext : IActionContextType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IToolEditorActionContext Instance;

	public new virtual string Type => Instance.Type;

	public static IToolEditorActionContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IToolEditorActionContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IToolEditorActionContext
		{
			Instance = instance.Value
		};
	}
}
