using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedRingSpecialAreaItem : BigStuffedRingSubItem<ESubItemType>
{
	private enum EAreaType
	{
		GoodArea,
		PerfectArea,
		BonusArea
	}

	private readonly Dictionary<int, UUITexture> GoodAreaTextures = new Dictionary<int, UUITexture>();

	private readonly Dictionary<int, UUITexture> PerfectAreaTextures = new Dictionary<int, UUITexture>();

	private readonly Dictionary<int, UUITexture> BonusAreaTextures = new Dictionary<int, UUITexture>();

	private readonly FName ProgressParamName = new FName("Progress");

	private ContinuousArea? LastGoodArea;

	private readonly List<UUITexture> CachedTexture = new List<UUITexture>();

	private readonly BigStuffedRingInfo? RingInfo;

	public BigStuffedRingSpecialAreaItem(int ringId, OneOf<BrokenRockRing, BrokenRockRingConfig> config, BigStuffedRingInfo ringInfo)
		: base(ringId, config)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Type = ESubItemType.SpecialArea;
		RingInfo = ringInfo;
	}

	protected override void OnStart()
	{
		base.OnStart();
		((UUIItem)TextureRing).SetUIActive(false);
		SpawnAllContinuousArea();
	}

	protected override void OnBeforeDestroy()
	{
		GoodAreaTextures.Clear();
		PerfectAreaTextures.Clear();
		BonusAreaTextures.Clear();
		CachedTexture.Clear();
		base.OnBeforeDestroy();
	}

	public void SpawnAllContinuousArea()
	{
		ClearAndRecycleAllTextures();
		SpawnAllGoodAreas();
		SpawnAllPerfectOrBonusAreas();
		AdjustAllTexturesHierarchy();
	}

	public void SpawnSingleContinuousArea(int continuousIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ClearAndRecycleTextures(continuousIndex);
		bool bMultiBox = false;
		if (RingConfig.HasValue)
		{
			if (RingConfig.IsT1)
			{
				BrokenRockRing asT = RingConfig.AsT1;
				bMultiBox = asT.MultiBoxGroup != 1;
			}
			else if (RingConfig.IsT2)
			{
				bMultiBox = RingConfig.AsT2.MultiBoxGroup != 1;
			}
		}
		SpawnSingleGoodArea(continuousIndex, bMultiBox);
		SpawnPerfectOrBonusArea(continuousIndex);
		AdjustTexturesHierarchy(continuousIndex);
	}

	private void SpawnAllGoodAreas()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		List<Area> validAreas = RingInfo.GetValidAreas();
		RingInfo.GetGoodAreas().Clear();
		bool flag = false;
		BrokenRockRing asT;
		if (RingConfig.HasValue)
		{
			if (RingConfig.IsT1)
			{
				asT = RingConfig.AsT1;
				flag = asT.InvalidBoxLength == 0;
			}
			else if (RingConfig.IsT2)
			{
				flag = RingConfig.AsT2.InvalidBox.Count == 0;
			}
		}
		if (flag)
		{
			if (!RingConfig.HasValue)
			{
				return;
			}
			if (RingConfig.IsT1)
			{
				asT = RingConfig.AsT1;
				int multiBoxGroup = asT.MultiBoxGroup;
				for (int i = 0; i < multiBoxGroup; i++)
				{
					SpawnSingleGoodArea(i, multiBoxGroup != 1);
				}
			}
			else if (RingConfig.IsT2)
			{
				int multiBoxGroup2 = RingConfig.AsT2.MultiBoxGroup;
				for (int j = 0; j < multiBoxGroup2; j++)
				{
					SpawnSingleGoodArea(j, multiBoxGroup2 != 1);
				}
			}
		}
		else
		{
			for (int k = 0; k < validAreas.Count; k++)
			{
				SpawnSingleGoodArea(k, bMultiBox: false);
			}
		}
	}

	private void SpawnSingleGoodArea(int continuousIndex, bool bMultiBox)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		RingInfo.RemoveGoodArea(continuousIndex);
		List<Area> validAreas = RingInfo.GetValidAreas();
		bool flag = false;
		BrokenRockRing asT;
		if (RingConfig.HasValue)
		{
			if (RingConfig.IsT1)
			{
				asT = RingConfig.AsT1;
				flag = asT.InvalidBoxLength == 0;
			}
			else if (RingConfig.IsT2)
			{
				flag = RingConfig.AsT2.InvalidBox.Count == 0;
			}
		}
		if (flag)
		{
			if (!bMultiBox)
			{
				if (LastGoodArea != null)
				{
					int startIndex = (LastGoodArea.StartCellIndex + 18) % 36;
					int areaSize = 0;
					if (RingConfig.HasValue)
					{
						if (RingConfig.IsT1)
						{
							asT = RingConfig.AsT1;
							areaSize = GetGoodAreaRandomSize(asT.GetRandomBoxBytes());
						}
						else if (RingConfig.IsT2)
						{
							areaSize = GetGoodAreaRandomSize(RingConfig.AsT2.RandomBox);
						}
					}
					SetUpRing(continuousIndex, EAreaType.GoodArea, startIndex, areaSize);
				}
				else
				{
					SpawnGoodAreaAtValidArea(continuousIndex, validAreas[continuousIndex]);
				}
				ContinuousArea goodArea = RingInfo.GetGoodArea(continuousIndex);
				LastGoodArea = new ContinuousArea(continuousIndex, goodArea.StartCellIndex, goodArea.EndCellIndex, goodArea.ArrowDirection);
				return;
			}
			int num = 1;
			if (RingConfig.HasValue)
			{
				if (RingConfig.IsT1)
				{
					asT = RingConfig.AsT1;
					num = asT.MultiBoxGroup;
				}
				else if (RingConfig.IsT2)
				{
					num = RingConfig.AsT2.MultiBoxGroup;
				}
			}
			if (36 % num != 0)
			{
				Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]格子扩展配置有误：不可被等分", new ReadOnlySpan<(string, object)>(("配置组数", (object)num)));
				return;
			}
			int num2 = 0;
			if (RingConfig.HasValue)
			{
				if (RingConfig.IsT1)
				{
					asT = RingConfig.AsT1;
					num2 = GetGoodAreaRandomSize(asT.GetRandomBoxBytes());
				}
				else if (RingConfig.IsT2)
				{
					num2 = GetGoodAreaRandomSize(RingConfig.AsT2.RandomBox);
				}
			}
			int num3 = 36 / num;
			int start = continuousIndex * num3 + continuousIndex + 1;
			int num4 = continuousIndex * num3;
			int startIndex2 = RandomRangeInt(start, num4 - num2);
			SetUpRing(continuousIndex, EAreaType.GoodArea, startIndex2, num2);
		}
		else if (continuousIndex < validAreas.Count)
		{
			SpawnGoodAreaAtValidArea(continuousIndex, validAreas[continuousIndex]);
		}
	}

	private void SpawnGoodAreaAtValidArea(int continuousIndex, Area validArea)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int startCellIndex = validArea.StartCellIndex;
		int endCellIndex = validArea.EndCellIndex;
		int num = BigStuffedDefine.calculateCellSize(startCellIndex, endCellIndex);
		int num2 = 0;
		if (RingConfig.HasValue)
		{
			if (RingConfig.IsT1)
			{
				BrokenRockRing asT = RingConfig.AsT1;
				num2 = GetGoodAreaRandomSize(asT.GetRandomBoxBytes());
			}
			else if (RingConfig.IsT2)
			{
				num2 = GetGoodAreaRandomSize(RingConfig.AsT2.RandomBox);
			}
		}
		if (num < num2)
		{
			SetUpRing(continuousIndex, EAreaType.GoodArea, startCellIndex, num);
		}
		else if (endCellIndex >= startCellIndex)
		{
			int startIndex = RandomRangeInt(startCellIndex, endCellIndex - num2 + 1);
			SetUpRing(continuousIndex, EAreaType.GoodArea, startIndex, num2);
		}
		else
		{
			int num3 = startCellIndex + num - 1;
			int startIndex2 = RandomRangeInt(startCellIndex, num3 - num2 + 1) % 36;
			SetUpRing(continuousIndex, EAreaType.GoodArea, startIndex2, num2);
		}
	}

	private void SpawnAllPerfectOrBonusAreas()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		RingInfo.GetPerfectAreas().Clear();
		int num = 0;
		if (RingConfig.HasValue)
		{
			if (RingConfig.IsT1)
			{
				BrokenRockRing asT = RingConfig.AsT1;
				num = asT.PerfectBox;
			}
			else if (RingConfig.IsT2)
			{
				num = RingConfig.AsT2.PerfectBox;
			}
		}
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ContinuousArea> goodArea in RingInfo.GetGoodAreas())
		{
			int key = goodArea.Key;
			SpawnPerfectOrBonusArea(key);
		}
	}

	private void SpawnPerfectOrBonusArea(int continuousIndex)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		RingInfo.RemovePerfectArea(continuousIndex);
		int num = 0;
		if (RingConfig.HasValue)
		{
			if (RingConfig.IsT1)
			{
				BrokenRockRing asT = RingConfig.AsT1;
				num = asT.PerfectBox;
			}
			else if (RingConfig.IsT2)
			{
				num = RingConfig.AsT2.PerfectBox;
			}
		}
		int num2 = num;
		if (num2 == 0)
		{
			return;
		}
		ContinuousArea goodArea = RingInfo.GetGoodArea(continuousIndex);
		if (goodArea == null)
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)19, "[BigStuffedDoll]生成完美格子错误：找不到连续区域", new ReadOnlySpan<(string, object)>(("连续区域索引", (object)continuousIndex)));
			return;
		}
		int startCellIndex = goodArea.StartCellIndex;
		int endCellIndex = goodArea.EndCellIndex;
		int num3 = BigStuffedDefine.calculateCellSize(startCellIndex, endCellIndex);
		int startIndex = RandomRangeInt(startCellIndex, startCellIndex + num3 - num2) % 36;
		if (!CheckCanLevelUpToBonus())
		{
			SetUpRing(goodArea.ContinuousIndex, EAreaType.PerfectArea, startIndex, num2);
		}
		else
		{
			SetUpRing(goodArea.ContinuousIndex, EAreaType.BonusArea, startIndex, num2);
		}
	}

	private bool CheckCanLevelUpToBonus()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		float currentScore = BigStuffedDollModel.Instance.CurrentScore;
		float num = 0f;
		if (RingConfig.HasValue)
		{
			if (RingConfig.IsT1)
			{
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					BrokenRockRing asT = RingConfig.AsT1;
					if (num3 < asT.BonusRateLength)
					{
						asT = RingConfig.AsT1;
						Nullable val = asT.BonusRate(num2);
						DicIntInt value = val.Value;
						int key = value.Key;
						value = val.Value;
						int value2 = value.Value;
						if (!(currentScore >= (float)key))
						{
							break;
						}
						num = value2;
						num2++;
						continue;
					}
					break;
				}
			}
			else if (RingConfig.IsT2)
			{
				foreach (KeyValuePair<int, int> item in RingConfig.AsT2.BonusRate)
				{
					int key2 = item.Key;
					int value3 = item.Value;
					if (currentScore >= (float)key2)
					{
						num = value3;
						continue;
					}
					break;
				}
			}
		}
		if (num == 0f)
		{
			return false;
		}
		return (float)RandomRangeInt(0, 100) <= num;
	}

	private void AdjustAllTexturesHierarchy()
	{
		foreach (KeyValuePair<int, UUITexture> perfectAreaTexture in PerfectAreaTextures)
		{
			((UUIItem)perfectAreaTexture.Value).SetAsLastHierarchy();
		}
		foreach (KeyValuePair<int, UUITexture> bonusAreaTexture in BonusAreaTextures)
		{
			((UUIItem)bonusAreaTexture.Value).SetAsLastHierarchy();
		}
	}

	private void AdjustTexturesHierarchy(int continuousIndex)
	{
		if (PerfectAreaTextures.TryGetValue(continuousIndex, out UUITexture value) && value != null)
		{
			((UUIItem)value).SetAsLastHierarchy();
		}
		if (BonusAreaTextures.TryGetValue(continuousIndex, out UUITexture value2) && value2 != null)
		{
			((UUIItem)value2).SetAsLastHierarchy();
		}
	}

	private void SetUpRing(int continuousIndex, EAreaType areaType, int startIndex, int areaSize)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture val = null;
		if (CachedTexture.Count > 0)
		{
			val = CachedTexture[CachedTexture.Count - 1];
			CachedTexture.RemoveAt(CachedTexture.Count - 1);
		}
		if (val == null)
		{
			UActorComponent componentByClass = LguiUtil.Instance.DuplicateActor(((UActorComponent)TextureRing).GetOwner(), (USceneComponent?)(object)RootItem).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITexture.StaticClass()));
			val = (UUITexture)(object)((componentByClass is UUITexture) ? componentByClass : null);
		}
		float num = (float)(startIndex - 1) * 10f;
		UUITexture val2 = val;
		FRotator val3 = Rotator.Create(0f, 0f - num, 0f).ToUeRotator();
		((UUIItem)val2).SetUIRelativeRotation(ref val3);
		val.SetFillAmount((float)areaSize / 36f);
		((UUIBatchGeometryRenderable)val).SetCustomMaterialScalarParameter(ProgressParamName, (float)areaSize / 36f);
		int endCellIndex = (startIndex + areaSize - 1) % 36;
		switch (areaType)
		{
		case EAreaType.GoodArea:
			RingInfo.AddGoodArea(continuousIndex, startIndex, endCellIndex);
			GoodAreaTextures[continuousIndex] = val;
			((UUIItem)val).SetColor(FColor.FromHex("#ECEACF"));
			break;
		case EAreaType.PerfectArea:
			RingInfo.AddPerfectArea(continuousIndex, startIndex, endCellIndex);
			PerfectAreaTextures[continuousIndex] = val;
			((UUIItem)val).SetColor(FColor.FromHex("#FFBF3E"));
			break;
		case EAreaType.BonusArea:
			RingInfo.AddBonusArea(continuousIndex, startIndex, endCellIndex);
			BonusAreaTextures[continuousIndex] = val;
			((UUIItem)val).SetColor(FColor.FromHex("#FC6F07"));
			break;
		}
		((UUIItem)val).SetUIActive(true);
	}

	private int GetGoodAreaRandomSize(Span<int> rangeConfig)
	{
		int result = 3;
		if (rangeConfig.Length == 2)
		{
			result = RandomRangeInt(rangeConfig[0], rangeConfig[1]);
		}
		return result;
	}

	private int GetGoodAreaRandomSize(int[] rangeConfig)
	{
		int result = 3;
		if (rangeConfig.Length == 2)
		{
			result = RandomRangeInt(rangeConfig[0], rangeConfig[1]);
		}
		return result;
	}

	private int RandomRangeInt(int start, int end)
	{
		return Math.Min(end, (int)Math.Floor(MathUtils.Instance.GetRandomRange((double)start, (double)(end + 1))));
	}

	private void ClearAndRecycleAllTextures()
	{
		foreach (KeyValuePair<int, UUITexture> goodAreaTexture in GoodAreaTextures)
		{
			UUITexture value = goodAreaTexture.Value;
			CachedTexture.Add(value);
			((UUIItem)value).SetUIActive(false);
		}
		GoodAreaTextures.Clear();
		foreach (KeyValuePair<int, UUITexture> perfectAreaTexture in PerfectAreaTextures)
		{
			UUITexture value2 = perfectAreaTexture.Value;
			CachedTexture.Add(value2);
			((UUIItem)value2).SetUIActive(false);
		}
		PerfectAreaTextures.Clear();
		foreach (KeyValuePair<int, UUITexture> bonusAreaTexture in BonusAreaTextures)
		{
			UUITexture value3 = bonusAreaTexture.Value;
			CachedTexture.Add(value3);
			((UUIItem)value3).SetUIActive(false);
		}
		BonusAreaTextures.Clear();
	}

	private void ClearAndRecycleTextures(int continuousIndex)
	{
		if (GoodAreaTextures.TryGetValue(continuousIndex, out UUITexture value))
		{
			CachedTexture.Add(value);
			((UUIItem)value).SetUIActive(false);
			GoodAreaTextures.Remove(continuousIndex);
		}
		if (PerfectAreaTextures.TryGetValue(continuousIndex, out UUITexture value2))
		{
			CachedTexture.Add(value2);
			((UUIItem)value2).SetUIActive(false);
			PerfectAreaTextures.Remove(continuousIndex);
		}
		if (BonusAreaTextures.TryGetValue(continuousIndex, out UUITexture value3))
		{
			CachedTexture.Add(value3);
			((UUIItem)value3).SetUIActive(false);
			BonusAreaTextures.Remove(continuousIndex);
		}
	}
}
