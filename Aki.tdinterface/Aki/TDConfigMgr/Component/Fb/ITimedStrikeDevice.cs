using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimedStrikeDevice : IProgressBarControl
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimedStrikeDevice Instance;

	public override EProgressBarControlType Type => (EProgressBarControlType)Instance.Type;

	public override int MaxValue => Instance.MaxValue;

	public override int InitValue => Instance.InitValue;

	public override int? ProgressPerformanceAttribute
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

	public virtual int AddValue => Instance.AddValue;

	public virtual int Timeout => Instance.Timeout;

	public virtual int FallbackValue => Instance.FallbackValue;

	public virtual int FallbackInterval => Instance.FallbackInterval;

	public virtual int? ZeroValuePerformanceAttribute
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ZeroValuePerformanceAttribute;
		}
	}

	public virtual int? AscendPerformanceAttribute
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.AscendPerformanceAttribute;
		}
	}

	public virtual int? DescendPerformanceAttribute
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.DescendPerformanceAttribute;
		}
	}

	public static ITimedStrikeDevice Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimedStrikeDevice? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimedStrikeDevice
		{
			Instance = instance.Value
		};
	}
}
