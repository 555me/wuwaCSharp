using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ILookAtTargetPlayer : ILookAtTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ILookAtTargetPlayer Instance;

	public override ELookAtTargetType Type => (ELookAtTargetType)Instance.Type;

	public static ILookAtTargetPlayer Create(Aki.UniverseEditor.Interface.Fbs.Component.ILookAtTargetPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILookAtTargetPlayer
		{
			Instance = instance.Value
		};
	}
}
