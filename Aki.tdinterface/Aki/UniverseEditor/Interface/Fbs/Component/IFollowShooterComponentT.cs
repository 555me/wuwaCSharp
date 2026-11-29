using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowShooterComponentT
{
	public bool Disabled { get; set; }

	public string Config { get; set; }

	public IFollowShooterJellyFishConfigT TypeConfig { get; set; }

	public List<IEntityCategoryT> LockableCategories { get; set; }

	public byte NullMask { get; set; }

	public IFollowShooterComponentT()
	{
		Disabled = false;
		Config = null;
		TypeConfig = null;
		LockableCategories = null;
		NullMask = 0;
	}
}
