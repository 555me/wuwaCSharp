using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IHealthAttributeToTarget : IAttributeToTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IHealthAttributeToTarget Instance;

	public override EAttributeToTarget Type => (EAttributeToTarget)Instance.Type;

	public virtual float Min => Instance.Min;

	public virtual float Max => Instance.Max;

	public virtual bool? ZeroHealthOnDeath
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ZeroHealthOnDeath;
		}
	}

	public static IHealthAttributeToTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.IHealthAttributeToTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHealthAttributeToTarget
		{
			Instance = instance.Value
		};
	}
}
