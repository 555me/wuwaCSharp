using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AdjustTodTime : ActionParams
{
	private IAdjustTodTime Instance;

	public virtual int Hour => Instance.Hour;

	public virtual int Min => Instance.Min;

	public virtual bool ShowUi => Instance.ShowUi;

	public static AdjustTodTime Create(IAdjustTodTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AdjustTodTime
		{
			Instance = instance.Value
		};
	}
}
