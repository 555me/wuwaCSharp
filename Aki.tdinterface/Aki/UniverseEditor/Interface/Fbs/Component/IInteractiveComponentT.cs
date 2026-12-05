namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractiveComponentT
{
	public bool Disabled { get; set; }

	public string Content { get; set; }

	public string Icon { get; set; }

	public byte NullMask { get; set; }

	public IInteractiveComponentT()
	{
		Disabled = false;
		Content = null;
		Icon = null;
		NullMask = 0;
	}
}
