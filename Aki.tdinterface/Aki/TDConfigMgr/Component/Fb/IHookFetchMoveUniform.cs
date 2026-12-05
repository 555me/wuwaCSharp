using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHookFetchMoveUniform : IHookFetchMoveModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHookFetchMoveUniform Instance;

	public override EHookFetchMoveMode Type => (EHookFetchMoveMode)Instance.Type;

	public virtual float Speed => Instance.Speed;

	public static IHookFetchMoveUniform Create(Aki.UniverseEditor.Interface.Fbs.Component.IHookFetchMoveUniform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHookFetchMoveUniform
		{
			Instance = instance.Value
		};
	}
}
