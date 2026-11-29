using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.AlertArea;

public class AlertAreaBarProgress
{
	private const float PERCENT_TO_PROGRESS = 0.01f;

	private UUISprite? DecreaseBarProgress;

	private UUISprite? BarProgress;

	private UUITexture? BarProgressFx;

	private UUISprite? FrontLight;

	private float BarWidth;

	public void Initialize(UUISprite decreaseBarProgress, UUISprite barProgress, UUITexture barProgressFx, UUISprite frontLight)
	{
		DecreaseBarProgress = decreaseBarProgress;
		BarProgress = barProgress;
		BarProgressFx = barProgressFx;
		FrontLight = frontLight;
		BarWidth = ((UUIItem)BarProgress).GetWidth();
		SetFrontLightActive(active: false);
	}

	public void SetBarProgressByPercent(float percent, bool showFrontLight = false)
	{
		float num = MathUtils.Instance.Clamp(percent, 0f, 100f) * 0.01f;
		UUISprite? barProgress = BarProgress;
		if (barProgress != null)
		{
			barProgress.SetFillAmount(num);
		}
		UUITexture? barProgressFx = BarProgressFx;
		if (barProgressFx != null)
		{
			barProgressFx.SetFillAmount(num);
		}
		SetFrontLightActive(showFrontLight);
		if (showFrontLight)
		{
			UUISprite? frontLight = FrontLight;
			if (frontLight != null)
			{
				((UUIItem)frontLight).SetAnchorOffsetX(BarWidth * (1f - num));
			}
		}
	}

	public void SetDecreaseBarProgressByPercent(float percent)
	{
		float fillAmount = MathUtils.Instance.Clamp(percent, 0f, 100f) * 0.01f;
		UUISprite? decreaseBarProgress = DecreaseBarProgress;
		if (decreaseBarProgress != null)
		{
			decreaseBarProgress.SetFillAmount(fillAmount);
		}
	}

	public void SetFrontLightActive(bool active)
	{
		UUISprite? frontLight = FrontLight;
		if (frontLight != null)
		{
			((UUIItem)frontLight).SetUIActive(active);
		}
	}
}
