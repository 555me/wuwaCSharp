using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public interface IRoleDevProsConfig
{
	int Id { get; set; }

	long ProspectBeginTime { get; set; }

	long ProspectEndTime { get; set; }

	int TypeId { get; set; }

	int GachaId { get; set; }

	List<IRoleDevProsSpecialGachaConfig> SpecialGachaId { get; set; }

	int SortId { get; set; }
}
