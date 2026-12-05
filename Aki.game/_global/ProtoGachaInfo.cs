using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class ProtoGachaInfo
{
	public readonly int Id;

	public int TodayTimes;

	public int TotalTimes;

	public readonly int ItemId;

	public readonly GachaConsume[]? GachaConsumes;

	public int UsePoolId;

	private readonly ProtoGachaPoolInfo[] Pools = Array.Empty<ProtoGachaPoolInfo>();

	public readonly double BeginTime;

	public readonly double EndTime;

	public readonly int DailyLimitTimes;

	public readonly int TotalLimitTimes;

	public readonly string ResourcesId = "";

	public int GroupId;

	public int Sort;

	public int GachaAccumulateId;

	public GachaDiscountInfo[] GachaDiscountInfos = Array.Empty<GachaDiscountInfo>();

	public bool OnlyViewDiscount;

	public bool IsShowProgress;

	public Dictionary<int, string> DiscountTagDetails = new Dictionary<int, string>();

	public ProtoGachaInfo(GachaInfo gachaInfo)
	{
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		Id = gachaInfo.Id;
		TodayTimes = gachaInfo.TodayTimes;
		TotalTimes = gachaInfo.TotalTimes;
		ItemId = gachaInfo.ItemId;
		GachaConsume[] array = new GachaConsume[gachaInfo.GachaConsumes.Count];
		gachaInfo.GachaConsumes.CopyTo(array, 0);
		GachaConsumes = array;
		UsePoolId = gachaInfo.UsePoolId;
		GachaAccumulateId = gachaInfo.GachaAccumulateId;
		GachaDiscountInfo[] array2 = new GachaDiscountInfo[gachaInfo.GachaDiscountInfos.Count];
		gachaInfo.GachaDiscountInfos.CopyTo(array2, 0);
		GachaDiscountInfos = array2;
		OnlyViewDiscount = gachaInfo.OnlyViewDiscount;
		IsShowProgress = gachaInfo.IsShowProgress;
		foreach (KeyValuePair<int, string> discountTagDetail in gachaInfo.DiscountTagDetails)
		{
			DiscountTagDetails[discountTagDetail.Key] = discountTagDetail.Value;
		}
		RepeatedField<GachaPoolInfo> pools = gachaInfo.Pools;
		if (pools != null)
		{
			List<ProtoGachaPoolInfo> list = new List<ProtoGachaPoolInfo>();
			foreach (GachaPoolInfo item in pools)
			{
				list.Add(new ProtoGachaPoolInfo(item));
			}
			Pools = list.ToArray();
		}
		BeginTime = MathUtils.Instance.LongToNumber(gachaInfo.BeginTime);
		EndTime = MathUtils.Instance.LongToNumber(gachaInfo.EndTime);
		DailyLimitTimes = gachaInfo.DailyLimitTimes;
		TotalLimitTimes = gachaInfo.TotalLimitTimes;
		ResourcesId = gachaInfo.ResourcesId;
		Nullable gachaConfig = GachaConfig.Instance.GetGachaConfig(Id);
		if (gachaConfig.HasValue)
		{
			Gacha value = gachaConfig.Value;
			Sort = value.Sort;
			value = gachaConfig.Value;
			GroupId = value.RuleGroupId;
		}
	}

	public ProtoGachaPoolInfo? GetFirstValidPool()
	{
		ProtoGachaPoolInfo[] validPoolList = GetValidPoolList();
		if (validPoolList != null && validPoolList.Length != 0)
		{
			return validPoolList[0];
		}
		return null;
	}

	public ProtoGachaPoolInfo? GetPoolInfo(int poolId)
	{
		ProtoGachaPoolInfo result = null;
		ProtoGachaPoolInfo[] pools = Pools;
		foreach (ProtoGachaPoolInfo protoGachaPoolInfo in pools)
		{
			if (protoGachaPoolInfo.Id == poolId)
			{
				result = protoGachaPoolInfo;
			}
		}
		return result;
	}

	public ProtoGachaPoolInfo? GetCurrentPoolInfo()
	{
		if (UsePoolId == 0)
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)35, "ProtoGachaInfo.GetCurrentPoolInfo UsePoolId is 0!", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return GetPoolInfo(UsePoolId);
	}

	public double GetPoolEndTimeByPoolId(int poolId)
	{
		ProtoGachaPoolInfo poolInfo = GetPoolInfo(poolId);
		return GetPoolEndTimeByPoolInfo(poolInfo);
	}

	public double GetPoolEndTimeByPoolInfo(ProtoGachaPoolInfo? poolInfo)
	{
		double endTime = EndTime;
		if (poolInfo == null)
		{
			return endTime;
		}
		double endTime2 = poolInfo.EndTime;
		if (endTime2 == 0.0)
		{
			return endTime;
		}
		if (endTime == 0.0)
		{
			return endTime2;
		}
		if (!(endTime < endTime2))
		{
			return endTime2;
		}
		return endTime;
	}

	public ProtoGachaPoolInfo[]? GetValidPoolList()
	{
		ProtoGachaPoolInfo[] pools = Pools;
		if (pools == null)
		{
			return null;
		}
		List<ProtoGachaPoolInfo> list = new List<ProtoGachaPoolInfo>();
		ProtoGachaPoolInfo[] array = pools;
		foreach (ProtoGachaPoolInfo protoGachaPoolInfo in array)
		{
			if (IsPoolValid(protoGachaPoolInfo))
			{
				list.Add(protoGachaPoolInfo);
			}
		}
		list.Sort((ProtoGachaPoolInfo a, ProtoGachaPoolInfo b) => a.Sort - b.Sort);
		return list.ToArray();
	}

	public bool IsPoolValid(ProtoGachaPoolInfo poolInfo)
	{
		double poolEndTimeByPoolInfo = GetPoolEndTimeByPoolInfo(poolInfo);
		if (poolEndTimeByPoolInfo != 0.0)
		{
			return poolEndTimeByPoolInfo >= TimeUtil.Instance.GetServerTime();
		}
		return true;
	}
}
