using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CustomJson : ActionParams
{
	private ICustomJson Instance;

	public virtual string Name => Instance.Name;

	public virtual string JsonString => Instance.JsonString;

	public static CustomJson Create(ICustomJson? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CustomJson
		{
			Instance = instance.Value
		};
	}
}
