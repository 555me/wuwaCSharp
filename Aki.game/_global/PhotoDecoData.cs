using System;
using Aki.Config;

public class PhotoDecoData
{
	public int Id;

	public EPhotoDecorationSubTabType DecoType;

	public Nullable FrameConfig;

	public Nullable StickerConfig;

	public int RelativeItem
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (DecoType != EPhotoDecorationSubTabType.Frame)
			{
				ref Nullable stickerConfig = ref StickerConfig;
				if (!stickerConfig.HasValue)
				{
					return 0;
				}
				PhotoSticker valueOrDefault = stickerConfig.GetValueOrDefault();
				return valueOrDefault.RelativeItem;
			}
			ref Nullable frameConfig = ref FrameConfig;
			if (!frameConfig.HasValue)
			{
				return 0;
			}
			PhotoFrame valueOrDefault2 = frameConfig.GetValueOrDefault();
			return valueOrDefault2.RelativeItem;
		}
	}

	public bool IsDefault
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (DecoType != EPhotoDecorationSubTabType.Frame)
			{
				ref Nullable stickerConfig = ref StickerConfig;
				if (!stickerConfig.HasValue)
				{
					return false;
				}
				PhotoSticker valueOrDefault = stickerConfig.GetValueOrDefault();
				return valueOrDefault.IsDefault;
			}
			ref Nullable frameConfig = ref FrameConfig;
			if (!frameConfig.HasValue)
			{
				return false;
			}
			PhotoFrame valueOrDefault2 = frameConfig.GetValueOrDefault();
			return valueOrDefault2.Mode == 0;
		}
	}

	public static PhotoDecoData FromFrame(PhotoFrame cfg)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new PhotoDecoData
		{
			DecoType = EPhotoDecorationSubTabType.Frame,
			Id = cfg.Id,
			FrameConfig = cfg
		};
	}

	public static PhotoDecoData FromSticker(PhotoSticker cfg)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new PhotoDecoData
		{
			DecoType = EPhotoDecorationSubTabType.Sticker,
			Id = cfg.Id,
			StickerConfig = cfg
		};
	}
}
