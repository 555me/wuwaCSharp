using System.Collections.Generic;
using Aki.Config;

public static class ChannelConfigExtension
{
	public static IEnumerable<string> ToLanguageEnumerable(this Community config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.LanguageLength)
		{
			yield return config.Language(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<int> ToChannelEnumerable(this Community config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.ChannelLength)
		{
			yield return config.Channel(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<string> ToPackageIdEnumerable(this Community config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.PackageIdLength)
		{
			yield return config.PackageId(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<string> ToLanguageEnumerable(this SetAccount config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.LanguageLength)
		{
			yield return config.Language(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<int> ToChannelEnumerable(this SetAccount config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.ChannelLength)
		{
			yield return config.Channel(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<string> ToPackageIdEnumerable(this SetAccount config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.PackageIdLength)
		{
			yield return config.PackageId(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<string> ToLanguageEnumerable(this CustomerService config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.LanguageLength)
		{
			yield return config.Language(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<int> ToChannelEnumerable(this CustomerService config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.ChannelLength)
		{
			yield return config.Channel(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<string> ToPackageIdEnumerable(this CustomerService config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.PackageIdLength)
		{
			yield return config.PackageId(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<string> ToLanguageEnumerable(this SharePlatform config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.LanguageLength)
		{
			yield return config.Language(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<int> ToChannelEnumerable(this SharePlatform config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.ChannelLength)
		{
			yield return config.Channel(i);
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<string> ToPackageIdEnumerable(this SharePlatform config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		while (i < config.PackageIdLength)
		{
			yield return config.PackageId(i);
			int num = i + 1;
			i = num;
		}
	}
}
