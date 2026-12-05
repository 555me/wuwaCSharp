using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshGroupT
{
	public bool Disabled { get; set; }

	public int RefreshInterval { get; set; }

	public bool DelayRefresh { get; set; }

	public List<int> EntityIdList { get; set; }

	public ICylinderT IsUesCylinder { get; set; }

	public byte NullMask { get; set; }

	public IRefreshGroupT()
	{
		Disabled = false;
		RefreshInterval = 0;
		DelayRefresh = false;
		EntityIdList = null;
		IsUesCylinder = null;
		NullMask = 0;
	}
}
