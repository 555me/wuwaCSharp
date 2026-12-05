using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay;

public class CustomContext : GeneralContext
{
	private readonly Dictionary<string, object>? CustomProperty;

	public CustomContext()
	{
		Type = EGeneralContextType.Custom;
		CustomProperty = new Dictionary<string, object>();
	}

	public void SetValueRestricted<T>(string key, T value)
	{
		CustomProperty[key] = value;
	}

	public T? GetValueRestricted<T>(string key)
	{
		if (CustomProperty == null || !CustomProperty.ContainsKey(key))
		{
			return default;
		}
		object obj = CustomProperty[key];
		if (obj is T)
		{
			return (T)obj;
		}
		return default;
	}

	public static CustomContext Create()
	{
		return GeneralContext.GetObj(EGeneralContextType.Custom, null, () => new CustomContext()) as CustomContext;
	}
}
