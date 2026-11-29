namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityPackageComponentT
{
	public bool Disabled { get; set; }

	public bool BindTemplate { get; set; }

	public IEntityPackageDataT PackageData { get; set; }

	public byte NullMask { get; set; }

	public IEntityPackageComponentT()
	{
		Disabled = false;
		BindTemplate = false;
		PackageData = null;
		NullMask = 0;
	}
}
