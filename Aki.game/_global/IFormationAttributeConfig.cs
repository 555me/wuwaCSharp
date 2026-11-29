using System;

public interface IFormationAttributeConfig
{
	Nullable RawConfig { get; set; }

	int?[] ForbidIncreaseTags { get; set; }

	int?[] ForbidDecreaseTags { get; set; }
}
