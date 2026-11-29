public readonly struct RoleTowerDataTableConfig : IRoleTowerDataTableConfig
{
	public string Path { get; }

	public string PropertyName { get; }

	public RoleTowerDataTableConfig(string path, string propertyName)
	{
		Path = path;
		PropertyName = propertyName;
	}
}
