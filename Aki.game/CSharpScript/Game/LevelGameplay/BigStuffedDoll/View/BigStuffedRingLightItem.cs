using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedRingLightItem : BigStuffedRingSubItem<ESubItemType>
{
	private readonly FName ProgressParamName = new FName("Progress");

	public BigStuffedRingLightItem(int ringId, OneOf<BrokenRockRing, BrokenRockRingConfig> config)
		: base(ringId, config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Type = ESubItemType.Light;
	}

	protected override void OnStart()
	{
		base.OnStart();
		((UUIItem)TextureRing).SetUIActive(false);
		((UUIItem)TextureRing).SetAlpha(0f);
	}

	public void SpawnLightByArea(ContinuousArea area)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		int startCellIndex = area.StartCellIndex;
		int endCellIndex = area.EndCellIndex;
		float num = (float)Math.Max(startCellIndex - 1, 0) * 10f;
		UUITexture? textureRing = TextureRing;
		FRotator val = Rotator.Create(0f, 0f - num, 0f).ToUeRotator();
		((UUIItem)textureRing).SetUIRelativeRotation(ref val);
		float num2 = (float)BigStuffedDefine.calculateCellSize(startCellIndex, endCellIndex) / 36f;
		((UUIBatchGeometryRenderable)TextureRing).SetCustomMaterialScalarParameter(ProgressParamName, num2);
		((UUIItem)TextureRing).SetUIActive(true);
	}
}
