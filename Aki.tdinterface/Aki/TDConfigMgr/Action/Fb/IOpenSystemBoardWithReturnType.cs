using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenSystemBoardWithReturnType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenSystemBoardWithReturnType Instance;

	public virtual ESystemType Type => (ESystemType)Instance.Type;

	public static IOpenSystemBoardWithReturnType Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenSystemBoardWithReturnType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenSystemBoardWithReturnType
		{
			Instance = instance.Value
		};
	}
}
