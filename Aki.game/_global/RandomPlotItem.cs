using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Plot.Flow;

public class RandomPlotItem
{
	private class FlowConfig
	{
		public string FlowListName = "";

		public int FlowId;

		public int StateId;
	}

	private float Probability;

	private float Cooldown;

	private readonly List<FlowConfig> FlowConfigs = new List<FlowConfig>();

	private double CooldownFinishStamp;

	public static RandomPlotItem Create(RandomPlot config)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		RandomPlotItem randomPlotItem = new RandomPlotItem();
		randomPlotItem.Probability = (float)config.Probability / 100f;
		randomPlotItem.Cooldown = config.Cooldown * 1000;
		int clientPlotReferenceListLength = config.ClientPlotReferenceListLength;
		for (int i = 0; i < clientPlotReferenceListLength; i++)
		{
			Nullable config2 = ConfigPlotReferenceById.GetConfig(config.ClientPlotReferenceList(i), true);
			if (config2.HasValue)
			{
				PlotReference value = config2.Value;
				string plot = value.Plot;
				if (plot != null)
				{
					string[] array = plot.Split(',');
					randomPlotItem.FlowConfigs.Add(new FlowConfig
					{
						FlowListName = array[0],
						FlowId = int.Parse(array[1]),
						StateId = int.Parse(array[2])
					});
				}
			}
		}
		return randomPlotItem;
	}

	public void PlayRandomPlot()
	{
		double playerTime = Time.Instance.PlayerTime;
		if (playerTime < CooldownFinishStamp)
		{
			return;
		}
		float probability = Probability;
		if (probability != 0f)
		{
			float num = Random.Shared.NextSingle();
			if (!(probability < 1f) || !(num > probability))
			{
				int count = FlowConfigs.Count;
				float num2 = Random.Shared.NextSingle();
				int index = MathUtils.Instance.Clamp((int)Math.Floor(num2 * (float)count), 0, count - 1);
				FlowConfig flowConfig = FlowConfigs[index];
				FlowController.Instance.StartFlow(flowConfig.FlowListName, flowConfig.FlowId, flowConfig.StateId, null, 0L);
				CooldownFinishStamp = playerTime + (double)Cooldown;
			}
		}
	}
}
