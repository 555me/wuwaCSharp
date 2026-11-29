using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using UnrealEngine;

public class CameraFollowInputConfig
{
	public int TriggerTagId;

	public float ForwardAngle = 50f;

	public bool DashInForwardAngle = true;

	public List<int> FirstPersonTagList = new List<int>();

	public List<int> ForbidRotationTagList = new List<int>();

	public void Init(BP_FirstPersonConfig_C asset, int triggerTagId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		TriggerTagId = triggerTagId;
		ForwardAngle = asset.ForwardAngle;
		DashInForwardAngle = asset.DashInForwardAngle;
		for (int i = 0; i < ((asset != null) ? new int?(asset.FirstPersonTagList.GameplayTags.Num()) : ((int?)null)); i++)
		{
			FirstPersonTagList.Add(GameplayTagExtensions.TagId(asset.FirstPersonTagList.GameplayTags.Get(i)));
		}
		for (int j = 0; j < ((asset != null) ? new int?(asset.ForbidRotationTagList.GameplayTags.Num()) : ((int?)null)); j++)
		{
			ForbidRotationTagList.Add(GameplayTagExtensions.TagId(asset.ForbidRotationTagList.GameplayTags.Get(j)));
		}
	}
}
