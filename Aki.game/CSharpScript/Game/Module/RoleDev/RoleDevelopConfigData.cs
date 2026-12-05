using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public class RoleDevelopConfigData : IRoleDevelopConfigData
{
	public List<IRoleDevPropsConfig> DevPropsList { get; set; }
}
