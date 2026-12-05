namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IItemLockingConfigT
{
	public string EffectPath { get; set; }

	public ETeleControlLockingPerform TeleControlPerform { get; set; }

	public byte NullMask { get; set; }

	public IItemLockingConfigT()
	{
		EffectPath = null;
		TeleControlPerform = ETeleControlLockingPerform.RightMatch;
		NullMask = 0;
	}
}
