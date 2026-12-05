namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHookFetchMoveUniformT
{
	public EHookFetchMoveMode Type { get; set; }

	public float Speed { get; set; }

	public IHookFetchMoveUniformT()
	{
		Type = EHookFetchMoveMode.Uniform;
		Speed = 0f;
	}
}
