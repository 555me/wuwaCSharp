using System;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollGrabMachineItem
{
	public BP_DollActor_C? ItemActor;

	public readonly Vector OriginLocation = Vector.Create();

	public readonly Rotator OriginRotation = Rotator.Create();

	public bool IsTouchGet;

	public float? AddTime;

	public int DropId;

	public int EndlessScore;

	public string ItemBpPath = "";

	public bool IsEndlessStartItem;

	public int ItemId { get; set; }

	public int CategoryId { get; set; }

	public DollGrabMachineItem(int itemId, int categoryId, BP_DollActor_C? itemActor, Vector? relOriginLocation, Rotator? relOriginRotation)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		ItemId = itemId;
		CategoryId = categoryId;
		ItemActor = itemActor;
		if (relOriginLocation != null)
		{
			OriginLocation.DeepCopy(relOriginLocation);
		}
		if (relOriginRotation != null)
		{
			OriginRotation.DeepCopy(relOriginRotation);
		}
		Nullable config = ConfigDollGrabItemsCsvById.GetConfig(CategoryId, true);
		if (config.HasValue)
		{
			DollGrabItemsCsv value = config.Value;
			IsTouchGet = value.IsTouchGet;
			value = config.Value;
			if (value.AddTime > 0)
			{
				value = config.Value;
				AddTime = value.AddTime;
			}
			value = config.Value;
			EndlessScore = value.InfiniteModeScore;
			value = config.Value;
			ItemBpPath = value.ItemBpPath + "_C";
			value = config.Value;
			DropId = value.DropId;
		}
	}
}
