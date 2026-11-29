using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop;

public class RoleDevProsConfig : IRoleDevProsConfig
{
	public int Id { get; set; }

	public long ProspectBeginTime { get; set; }

	public long ProspectEndTime { get; set; }

	public int TypeId { get; set; }

	public int GachaId { get; set; }

	public List<IRoleDevProsSpecialGachaConfig> SpecialGachaId { get; set; } = new List<IRoleDevProsSpecialGachaConfig>();

	public int SortId { get; set; }
}
