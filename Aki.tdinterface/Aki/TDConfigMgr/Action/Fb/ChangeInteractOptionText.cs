using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeInteractOptionText : ActionParams
{
	private IChangeInteractOptionText Instance;

	public virtual string? TidContent => Instance.TidContent;

	public virtual string? EdTidContent => null;

	public static ChangeInteractOptionText Create(IChangeInteractOptionText? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeInteractOptionText
		{
			Instance = instance.Value
		};
	}
}
