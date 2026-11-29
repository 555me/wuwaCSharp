using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Camera;

public class DamageBornPositionHandle
{
	private const double GROUP_INFO_LIFETIME = 5000.0;

	private const float GROUP_INFO_CLEANUP_INTERVAL = 10000f;

	private float GridWidth;

	private float GridHeight;

	private int GridTotalCount;

	private float GridRandomOffsetMax;

	private double GroupUpdateTime;

	private double ScaleMinDistSquared;

	private double ScaleMaxDistSquared;

	private float MinScaleByDist;

	private readonly Dictionary<int, DamageViewOffsetInfo> DamageViewOffsetMap = new Dictionary<int, DamageViewOffsetInfo>();

	private readonly List<float[]> RandomGrids = new List<float[]>();

	private readonly List<DamageViewOffsetInfo> DamageViewOffsetInfoPool = new List<DamageViewOffsetInfo>();

	private TimerHandle? Timer;

	private readonly Dictionary<int, DamageTextArea> DamageTextAreaMap = new Dictionary<int, DamageTextArea>();

	private DamageViewOffsetInfo SpawnDamageViewOffsetInfo()
	{
		if (DamageViewOffsetInfoPool.Count > 0)
		{
			int index = DamageViewOffsetInfoPool.Count - 1;
			DamageViewOffsetInfo result = DamageViewOffsetInfoPool[index];
			DamageViewOffsetInfoPool.RemoveAt(index);
			return result;
		}
		return new DamageViewOffsetInfo();
	}

	private void RecycleDamageViewOffsetInfo(DamageViewOffsetInfo info)
	{
		info.Reset();
		DamageViewOffsetInfoPool.Add(info);
	}

	public void Init()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		GridWidth = ConfigCommonParamById.GetFloatConfig("DamageUiGridWidth") ?? 100f;
		GridHeight = ConfigCommonParamById.GetFloatConfig("DamageUiGridHeight") ?? 50f;
		GridRandomOffsetMax = ConfigCommonParamById.GetFloatConfig("DamageUiGridRandomOffsetMax") ?? 1f;
		GroupUpdateTime = ConfigCommonParamById.GetFloatConfig("DamageUiGroupUpdateTime") ?? 2000f;
		float num = ConfigCommonParamById.GetFloatConfig("DamageUiScaleMinDist") ?? 1000f;
		ScaleMinDistSquared = num * num;
		float num2 = ConfigCommonParamById.GetFloatConfig("DamageUiScaleMaxDist") ?? 3000f;
		ScaleMaxDistSquared = num2 * num2;
		MinScaleByDist = ConfigCommonParamById.GetFloatConfig("DamageUiMinScaleByDist") ?? 0.5f;
		InitRandomGrids();
		Timer = TimerSystem.FlowTimeInstance.Forever((TTimerAction)OnTimer, 10000f, 1f, (Stat)null, (string)null, true);
		IReadOnlyList<DamageTextArea> allDamageTextArea = DamageUiConfig.Instance.GetAllDamageTextArea();
		if (allDamageTextArea == null)
		{
			return;
		}
		foreach (DamageTextArea item in allDamageTextArea)
		{
			DamageTextArea current = item;
			DamageTextAreaMap.Add(current.Id, current);
		}
	}

	public void Clear()
	{
		foreach (DamageViewOffsetInfo value in DamageViewOffsetMap.Values)
		{
			RecycleDamageViewOffsetInfo(value);
		}
		DamageViewOffsetMap.Clear();
		if (Timer != null && TimerSystem.FlowTimeInstance.Has(Timer))
		{
			TimerSystem.FlowTimeInstance.Remove(Timer);
			Timer = null;
		}
	}

	private void InitRandomGrids()
	{
		RandomGrids.Clear();
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("DamageUiGridPos");
		if (floatArrayConfig == null || floatArrayConfig.Count == 0)
		{
			int num = ConfigCommonParamById.GetIntConfig("DamageUiGridCount") ?? 3;
			float num2 = (float)(-(num - 1)) * 0.5f;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num; j++)
				{
					RandomGrids.Add(new float[2]
					{
						(float)i - num2,
						(float)j - num2
					});
				}
			}
		}
		else
		{
			for (int k = 1; k < floatArrayConfig.Count; k += 2)
			{
				RandomGrids.Add(new float[2]
				{
					floatArrayConfig[k - 1],
					floatArrayConfig[k]
				});
			}
		}
		GridTotalCount = RandomGrids.Count;
		if (ConfigCommonParamById.GetBoolConfig("DamageUiRandomGridIndex") == true)
		{
			for (int num3 = RandomGrids.Count - 1; num3 > 0; num3--)
			{
				int index = (int)Math.Floor(MathUtils.Instance.Random.NextDouble() * (double)(num3 + 1));
				float[] value = RandomGrids[num3];
				RandomGrids[num3] = RandomGrids[index];
				RandomGrids[index] = value;
			}
		}
	}

	private void OnTimer(float delta)
	{
		CleanupExpiredGroupInfo();
	}

	private void CleanupExpiredGroupInfo()
	{
		double num = Time.Instance.FlowTime - 5000.0;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DamageViewOffsetInfo> item in DamageViewOffsetMap)
		{
			if (item.Value.LastUpdateTime < num)
			{
				list.Add(item.Key);
				RecycleDamageViewOffsetInfo(item.Value);
			}
		}
		foreach (int item2 in list)
		{
			DamageViewOffsetMap.Remove(item2);
		}
	}

	public Nullable GetDamageTextAreaById(int id)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (DamageTextAreaMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void GetRandomOffset(int entityId, int damageTextAreaId, DamageViewData damageViewData, Vector damageLocation, Vector2D outV)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (!DamageViewOffsetMap.TryGetValue(entityId, out DamageViewOffsetInfo value))
		{
			value = SpawnDamageViewOffsetInfo();
			DamageViewOffsetMap.Add(entityId, value);
		}
		if (Time.Instance.FlowTime - value.LastUpdateTime > GroupUpdateTime || damageTextAreaId != value.DamageTextAreaId)
		{
			value.DamageTextAreaId = damageTextAreaId;
			Nullable damageTextAreaById = GetDamageTextAreaById(damageTextAreaId);
			if (damageTextAreaById.HasValue)
			{
				DamageViewOffsetInfo damageViewOffsetInfo = value;
				MathUtils instance = MathUtils.Instance;
				DamageTextArea value2 = damageTextAreaById.Value;
				float num = value2.MinDeviationX;
				value2 = damageTextAreaById.Value;
				damageViewOffsetInfo.OffsetX = instance.GetRandomFloatNumber(num, (float)value2.MaxDeviationX);
				DamageViewOffsetInfo damageViewOffsetInfo2 = value;
				MathUtils instance2 = MathUtils.Instance;
				value2 = damageTextAreaById.Value;
				float num2 = value2.MinDeviationY;
				value2 = damageTextAreaById.Value;
				damageViewOffsetInfo2.OffsetY = instance2.GetRandomFloatNumber(num2, (float)value2.MaxDeviationY);
			}
			else
			{
				value.OffsetX = MathUtils.Instance.GetRandomFloatNumber(damageViewData.MinRandomOffsetX, damageViewData.MaxRandomOffsetX);
				value.OffsetY = MathUtils.Instance.GetRandomFloatNumber(damageViewData.MinRandomOffsetY, damageViewData.MaxRandomOffsetY);
			}
			double num3 = Vector.DistSquared(CameraController.Instance.MainModel.CameraLocation, damageLocation);
			if (num3 <= ScaleMinDistSquared)
			{
				value.DistanceScale = 1f;
			}
			else if (num3 >= ScaleMaxDistSquared)
			{
				value.DistanceScale = MinScaleByDist;
			}
			else
			{
				value.DistanceScale = 1f - (float)((num3 - ScaleMinDistSquared) / (ScaleMaxDistSquared - ScaleMinDistSquared)) * (1f - MinScaleByDist);
			}
			value.LastUpdateTime = Time.Instance.FlowTime;
		}
		if (MathUtils.Instance.Random.NextDouble() > 0.5)
		{
			value.Index++;
		}
		else
		{
			value.Index += 2;
		}
		value.Index %= GridTotalCount;
		float[] array = RandomGrids[value.Index];
		outV.X = (float)(((double)array[0] + MathUtils.Instance.Random.NextDouble() * (double)GridRandomOffsetMax) * (double)GridWidth + (double)value.OffsetX);
		outV.Y = (float)(((double)array[1] + MathUtils.Instance.Random.NextDouble() * (double)GridRandomOffsetMax) * (double)GridHeight + (double)value.OffsetY);
		outV.X *= (double)value.DistanceScale;
		outV.Y *= (double)value.DistanceScale;
	}
}
