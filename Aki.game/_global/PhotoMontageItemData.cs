using System;
using Aki.Config;

public class PhotoMontageItemData
{
	public int Id;

	public Nullable MontageConfig;

	public bool IsDefault => !MontageConfig.HasValue;

	public string Name
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref Nullable montageConfig = ref MontageConfig;
			object obj;
			if (!montageConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				PhotoMontage valueOrDefault = montageConfig.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = "PhotoMontageDefault";
			}
			return (string)obj;
		}
	}

	public static PhotoMontageItemData FromConfig(PhotoMontage cfg)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return new PhotoMontageItemData
		{
			Id = cfg.Id,
			MontageConfig = cfg
		};
	}

	public static PhotoMontageItemData CreateDefault()
	{
		return new PhotoMontageItemData
		{
			Id = 0
		};
	}
}
