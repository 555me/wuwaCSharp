using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDirectionFill : IFillType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDirectionFill Instance;

	public override EFillType Type => (EFillType)Instance.Type;

	public virtual bool W => Instance.W;

	public virtual bool S => Instance.S;

	public virtual bool A => Instance.A;

	public virtual bool D => Instance.D;

	public static IDirectionFill Create(Aki.UniverseEditor.Interface.Fbs.Component.IDirectionFill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDirectionFill
		{
			Instance = instance.Value
		};
	}
}
