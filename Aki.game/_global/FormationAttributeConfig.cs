using System;

public class FormationAttributeConfig : IFormationAttributeConfig
{
	public Nullable RawConfig { get; set; }

	public int?[] ForbidIncreaseTags { get; set; }

	public int?[] ForbidDecreaseTags { get; set; }
}
