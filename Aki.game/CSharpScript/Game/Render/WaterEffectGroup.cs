using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;

namespace CSharpScript.Game.Render;

public class WaterEffectGroup
{
	public double WaterDepthThreshold;

	public List<WaterEffectItem> EffectItems = new List<WaterEffectItem>();

	public WaterEffectItem? FindEffectAtSpeed(double speed)
	{
		int i;
		for (i = 0; i < EffectItems.Count && !(speed < EffectItems[i].SpeedThreshold); i++)
		{
		}
		if (i == 0)
		{
			return null;
		}
		return EffectItems[i - 1];
	}

	public void Init(SWaterEffectGroup configData)
	{
		WaterDepthThreshold = configData.WaterDepth;
		int num = configData.EffectConfig.Num();
		EffectItems.Clear();
		for (int i = 0; i < num; i++)
		{
			WaterEffectItem waterEffectItem = new WaterEffectItem();
			waterEffectItem.Init(configData.EffectConfig.Get(i));
			EffectItems.Add(waterEffectItem);
		}
	}
}
