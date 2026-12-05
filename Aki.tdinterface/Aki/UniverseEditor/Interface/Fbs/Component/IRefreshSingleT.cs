namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshSingleT
{
	public int RefreshInterval { get; set; }

	public int MaxRefreshTimes { get; set; }

	public bool DelayRefresh { get; set; }

	public ITempleGuidT TemplateGuid { get; set; }

	public IRefreshSingleT()
	{
		RefreshInterval = 0;
		MaxRefreshTimes = 0;
		DelayRefresh = false;
		TemplateGuid = null;
	}
}
