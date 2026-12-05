namespace CSharpScript.Game.Module.MovieMode;

public class MovieModeUtil
{
	public static void ApplyAspectOffsetToUi(IUiItemAspectOffsetConfig config, bool isApply, IMovieModeAspectOffset? aspectOffset)
	{
		if (aspectOffset == null || !isApply)
		{
			config.UiItem.SetAnchorOffsetX((float)config.OriginalOffset.X);
			config.UiItem.SetAnchorOffsetY((float)config.OriginalOffset.Y);
			return;
		}
		float offset = aspectOffset.Offset;
		bool isWidthBlend = aspectOffset.IsWidthBlend;
		float num = CalculateOffset(config.OriginalOffset, isWidthBlend, offset, config.OffsetWidthDirection, config.OffsetHeightDirection);
		if (isWidthBlend)
		{
			config.UiItem.SetAnchorOffsetX(num);
		}
		else
		{
			config.UiItem.SetAnchorOffsetY(num);
		}
	}

	private static float CalculateOffset(Vector2D baseOffset, bool isWidthBlend, float offset, float offsetWidthDirection, float offsetHeightDirection)
	{
		float num = (isWidthBlend ? ((float)baseOffset.X) : ((float)baseOffset.Y));
		float num2 = (isWidthBlend ? (offsetWidthDirection * offset) : (offsetHeightDirection * offset));
		return num + num2;
	}
}
