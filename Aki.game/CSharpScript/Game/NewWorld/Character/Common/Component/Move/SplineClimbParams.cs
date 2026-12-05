using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Level.SplineClimb;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class SplineClimbParams
{
	public IList<int> Tags = new List<int>();

	public List<long> InterruptSkills = new List<long>();

	public float SampleLength = 200f;

	public double SampleInterval = 50.0;

	public double TraceLength = 1500.0;

	public double TraceStartOffset = -200.0;

	public double ExtraWallRadius = 2.5;

	public bool DebugDraw;

	public SplineClimbParams(BP_SplineClimbConfig_C? asset = null)
	{
		if (asset != null)
		{
			Tags = GameplayTagUtils.ConvertFromUeContainer(asset.期间Tag);
			for (int i = 0; i < asset.打断技能.Num(); i++)
			{
				InterruptSkills.Add(asset.打断技能.Get(i));
			}
			SampleLength = asset.采样长度;
			SampleInterval = asset.采样间隔;
			TraceLength = asset.检测距离;
			TraceStartOffset = asset.检测起始偏移;
			ExtraWallRadius = asset.离墙额外距离;
			DebugDraw = asset.DebugDraw;
		}
	}
}
