using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedRingBgItem : BigStuffedRingSubItem<ESubItemType>
{
	private class ERingBgItemComponent
	{
		public const int TextureRingLine = 2;

		public const int TextureRedBg = 3;
	}

	private readonly BigStuffedRingInfo? RingInfo;

	public BigStuffedRingBgItem(int ringId, OneOf<BrokenRockRing, BrokenRockRingConfig> config, BigStuffedRingInfo ringInfo)
		: base(ringId, config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Type = ESubItemType.Bg;
		RingInfo = ringInfo;
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		ComponentRegisterInfos.Add((3, typeof(UUITexture)));
	}

	protected override void OnStart()
	{
		base.OnStart();
		TextureRing.SetTextureType((UITextureType)4);
		TextureRing.SetFillMethod((UISpriteFillMethod)4);
		TextureRing.SetFillOrigin((byte)2);
		TextureRing.SetFillDirectionFlip(true);
		GetItem(2).SetUIActive(false);
		SpawnBgByHideArea(TextureRing);
	}

	private void SpawnBgByHideArea(UUITexture texture)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		List<Area> validAreas = RingInfo.GetValidAreas();
		RingInfo.ClearValidAreas();
		List<List<int>> list = null;
		if (RingConfig.IsT1)
		{
			BrokenRockRing asT = RingConfig.AsT1;
			list = new List<List<int>>(asT.InvalidBoxLength);
			int num = 0;
			while (true)
			{
				int num2 = num;
				asT = RingConfig.AsT1;
				if (num2 >= asT.InvalidBoxLength)
				{
					break;
				}
				List<int> list2 = new List<int>();
				asT = RingConfig.AsT1;
				Nullable val = asT.InvalidBox(num);
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					IntArray value = val.Value;
					if (num4 >= value.ArrayIntLength)
					{
						break;
					}
					value = val.Value;
					list2.Add(value.ArrayInt(num3));
					num3++;
				}
				list.Add(list2);
				num++;
			}
		}
		else if (RingConfig.IsT2)
		{
			list = RingConfig.AsT2.InvalidBox;
		}
		List<List<int>> list3 = list;
		UUITexture val2 = GetTexture(3);
		if (list3.Count == 0)
		{
			texture.SetFillAmount(1f);
			val2.SetFillAmount(1f);
			RingInfo.AddValidArea(1, 36);
			return;
		}
		List<int[]> list4 = new List<int[]>();
		foreach (List<int> item2 in list3)
		{
			list4.Add(new int[2]
			{
				item2[0],
				item2[1]
			});
		}
		list4.Sort((int[] a, int[] b) => a[0] - b[0]);
		int num5 = 1;
		int num6 = -1;
		foreach (int[] item3 in list4)
		{
			int num7 = item3[0];
			int num8 = item3[1];
			if (num5 < num7)
			{
				RingInfo.AddValidArea(num5, num7 - 1);
				if (num5 == 1)
				{
					num6 = validAreas.Count - 1;
				}
			}
			num5 = Math.Max(num5, num8 + 1);
		}
		if (num5 <= 36)
		{
			if (num6 != -1)
			{
				Area area = validAreas[num6];
				validAreas.RemoveAt(num6);
				RingInfo.AddValidArea(num5, area.EndCellIndex);
				validAreas.Sort((Area a, Area b) => a.StartCellIndex - b.StartCellIndex);
			}
			else
			{
				RingInfo.AddValidArea(num5, 36);
			}
		}
		UUITexture val3 = GetTexture(1);
		UUIItem item = GetItem(2);
		for (int num9 = 0; num9 < validAreas.Count; num9++)
		{
			int startCellIndex = validAreas[num9].StartCellIndex;
			int endCellIndex = validAreas[num9].EndCellIndex;
			if (num9 != 0)
			{
				UActorComponent componentByClass = LguiUtil.Instance.DuplicateActor(((UActorComponent)val3).GetOwner(), (USceneComponent?)(object)RootItem).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
				val3 = (UUITexture)(object)((componentByClass is UUITexture) ? componentByClass : null);
				UActorComponent componentByClass2 = LguiUtil.Instance.DuplicateActor(((UActorComponent)val2).GetOwner(), (USceneComponent?)(object)RootItem).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
				val2 = (UUITexture)(object)((componentByClass2 is UUITexture) ? componentByClass2 : null);
			}
			float num10 = (float)Math.Max(startCellIndex - 1, 0) * 10f;
			FRotator val4 = Rotator.Create(0f, 0f - num10, 0f).ToUeRotator();
			((UUIItem)val3).SetUIRelativeRotation(ref val4);
			int num11 = BigStuffedDefine.calculateCellSize(startCellIndex, endCellIndex) / 36;
			val3.SetFillAmount((float)num11);
			((UUIItem)val2).SetUIRelativeRotation(ref val4);
			val2.SetFillAmount((float)num11);
			if (list3.Count != 0)
			{
				UUIItem val5 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)RootItem);
				FRotator val6 = Rotator.Create(0f, 0f - num10 + 0.5f, 0f).ToUeRotator();
				val5.SetUIRelativeRotation(ref val6);
				val5.SetUIActive(true);
				val5.SetAsLastHierarchy();
			}
			if (list3.Count != 0)
			{
				UUIItem val7 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)RootItem);
				float num12 = (float)endCellIndex * 10f;
				FRotator val6 = Rotator.Create(0f, 0f - num12 - 0.5f, 0f).ToUeRotator();
				val7.SetUIRelativeRotation(ref val6);
				val7.SetUIActive(true);
				val7.SetAsLastHierarchy();
			}
		}
	}
}
