using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISlopeSlidePerform : ISlidePerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISlopeSlidePerform Instance;

	public override ESlidePerformType Type => (ESlidePerformType)Instance.Type;

	public virtual int? TriggerLandingDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TriggerLandingDistance;
		}
	}

	public virtual int? FallbackLandingPointId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.FallbackLandingPointId;
		}
	}

	public virtual bool? IsAllowJump
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsAllowJump;
		}
	}

	public static ISlopeSlidePerform Create(Aki.UniverseEditor.Interface.Fbs.Component.ISlopeSlidePerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlopeSlidePerform
		{
			Instance = instance.Value
		};
	}
}
