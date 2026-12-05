namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInitStateBarrierLockT
{
	public EInitStateType Type { get; set; }

	public IInitStateBarrierLockT()
	{
		Type = EInitStateType.Birth;
	}
}
