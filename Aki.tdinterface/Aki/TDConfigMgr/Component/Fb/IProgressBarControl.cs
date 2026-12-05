using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IProgressBarControl
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IProgressBarControl Instance;

	public virtual EProgressBarControlType Type => (EProgressBarControlType)Instance.Type;

	public virtual int MaxValue => Instance.MaxValue;

	public virtual int InitValue => Instance.InitValue;

	public virtual int? ProgressPerformanceAttribute
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ProgressPerformanceAttribute;
		}
	}

	public static IProgressBarControl Create(Aki.UniverseEditor.Interface.Fbs.Component.IProgressBarControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProgressBarControl
		{
			Instance = instance.Value
		};
	}
}
