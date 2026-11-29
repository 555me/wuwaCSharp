namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshSingleComponentT
{
	public bool Disabled { get; set; }

	public int RefreshInterval { get; set; }

	public bool DelayRefresh { get; set; }

	public string TemplateGuid { get; set; }

	public byte NullMask { get; set; }

	public IRefreshSingleComponentT()
	{
		Disabled = false;
		RefreshInterval = 0;
		DelayRefresh = false;
		TemplateGuid = null;
		NullMask = 0;
	}
}
