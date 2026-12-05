using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public interface IRoleDevelopConfigData
{
	List<IRoleDevPropsConfig> DevPropsList { get; set; }
}
