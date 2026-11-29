using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRtSize
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRtSize Instance;

	public virtual int Length => Instance.Length;

	public virtual int Width => Instance.Width;

	public static IRtSize Create(Aki.UniverseEditor.Interface.Fbs.Component.IRtSize? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRtSize
		{
			Instance = instance.Value
		};
	}
}
