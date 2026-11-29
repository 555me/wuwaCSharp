using System.Collections.Generic;

public class DebugInfo
{
	public string 场景模式;

	public bool 是否场景主;

	public int 场景号;

	public float 时间流速;

	public int 玩家Id;

	public IReadOnlyList<string> 玩家位置;

	public bool 是否联机;

	public IReadOnlyList<int> 编队玩家;

	public IReadOnlyList<string> 队伍buff;

	public string 队伍属性;

	public IReadOnlyList<FormationRoleInfo> 编队角色;

	public IReadOnlyList<SkillButtonDebugInfo> 技能按钮;

	public DebugInfo(string 场景模式, bool 是否场景主, int 场景号, float 时间流速, int 玩家Id, IReadOnlyList<string> 玩家位置, bool 是否联机, IReadOnlyList<int> 编队玩家, IReadOnlyList<string> 队伍buff, string 队伍属性, IReadOnlyList<FormationRoleInfo> 编队角色, IReadOnlyList<SkillButtonDebugInfo> 技能按钮)
	{
		this.场景模式 = 场景模式;
		this.是否场景主 = 是否场景主;
		this.场景号 = 场景号;
		this.时间流速 = 时间流速;
		this.玩家Id = 玩家Id;
		this.玩家位置 = 玩家位置;
		this.是否联机 = 是否联机;
		this.编队玩家 = 编队玩家;
		this.队伍buff = 队伍buff;
		this.队伍属性 = 队伍属性;
		this.编队角色 = 编队角色;
		this.技能按钮 = 技能按钮;
	}
}
