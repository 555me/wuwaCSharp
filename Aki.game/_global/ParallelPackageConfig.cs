using System.Collections.Generic;

public class ParallelPackageConfig
{
	public int version;

	public List<ParallelPackageUrlConfig>? packageConfig;

	public Dictionary<string, ParallelPackageLanguageContent>? languageConfig;
}
