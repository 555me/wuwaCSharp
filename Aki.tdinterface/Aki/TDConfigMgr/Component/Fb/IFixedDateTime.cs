using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFixedDateTime
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFixedDateTime Instance;

	public virtual int Hours => Instance.Hours;

	public virtual int Minutes => Instance.Minutes;

	public virtual int Seconds => Instance.Seconds;

	public static IFixedDateTime Create(Aki.UniverseEditor.Interface.Fbs.Component.IFixedDateTime? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFixedDateTime
		{
			Instance = instance.Value
		};
	}
}
