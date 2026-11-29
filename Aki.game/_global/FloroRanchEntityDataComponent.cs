using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.FloroRanch;

[FloroRanchEntityComponent(EFloroRanchEntityComponent.FloroRanchEntityDataComponent)]
public class FloroRanchEntityDataComponent : FloroRanchEntityDataBaseComponent
{
	public int EntityId;

	public EFloroRanchEntityType EntityType = EFloroRanchEntityType.Card;

	public int ConfigId;

	public int Point;

	public int LastPoint;

	public int StartStage;

	public int StartDay;

	public int TagId;

	public int Count = 1;

	public long Income;

	public FloroRanchCurrencyData DailySaleData = new FloroRanchCurrencyData(ECurrencyType.Salary);

	public readonly List<FloroRanchBuffData> TipShowBuffList = new List<FloroRanchBuffData>();

	private readonly List<FloroRanchBuffData> EffectShowBuffList = new List<FloroRanchBuffData>();

	public readonly Dictionary<int, FloroRanchBuffData> BuffMap = new Dictionary<int, FloroRanchBuffData>();

	public readonly FloroRanchTagData TagData = new FloroRanchTagData();

	private bool IsRemoveInternal;

	public bool IsValid => !IsRemoveInternal;

	public override void RefreshEntityData(FloroRanchPlayUnit entityData)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		EntityId = entityData.PlayIncId;
		EntityType = (EFloroRanchEntityType)entityData.Type;
		LastPoint = Point;
		Point = entityData.Point;
		ConfigId = entityData.Id;
		StartStage = entityData.StartStage;
		StartDay = entityData.StartDay;
		TagId = entityData.TagId;
		TagData.SetTagId(TagId);
		FRActionSelfDefineValue selfDefineValue = entityData.SelfDefineValue;
		if (selfDefineValue != null)
		{
			TagData.SetDynamicParams((int)MathUtils.Instance.LongToBigInt(selfDefineValue.N), (int)MathUtils.Instance.LongToBigInt(selfDefineValue.M), (int)MathUtils.Instance.LongToBigInt(selfDefineValue.P));
		}
		InitBuffList((IEnumerable<FloroRanchPlayBuff>)entityData.BuffList);
		Count = entityData.Num;
		DailySaleData.SetAmount(entityData.Salary);
	}

	private void InitBuffList(IEnumerable<FloroRanchPlayBuff> buffList)
	{
		BuffMap.Clear();
		TipShowBuffList.Clear();
		EffectShowBuffList.Clear();
		foreach (FloroRanchPlayBuff buff in buffList)
		{
			FloroRanchBuffData floroRanchBuffData = new FloroRanchBuffData();
			floroRanchBuffData.RefreshBuffData(buff);
			BuffMap[floroRanchBuffData.GetInstanceId()] = floroRanchBuffData;
			AddBuffDataToShowList(floroRanchBuffData);
		}
	}

	public void UpdateBuff(FRUnitOperateBuffAction buffAction)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if ((int)buffAction.Type == 0)
		{
			AddBuff(buffAction.Buff);
		}
		else if ((int)buffAction.Type == 1)
		{
			RemoveBuff(buffAction.Buff);
		}
		else
		{
			RefreshBuff(buffAction.Buff);
		}
	}

	public void AddBuff(FloroRanchPlayBuff buff)
	{
		if (BuffMap.TryGetValue(buff.PlayIncId, out FloroRanchBuffData value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Entity", Info());
			buffer[1] = ("BuffId", value.GetConfigId());
			buffer[2] = ("BuffInstanceId", value.GetInstanceId());
			buffer[3] = ("AddBuffInstanceId", buff.PlayIncId);
			instance.Error((ELogModule)249, (ELogAuthor)59, "Buff is already exist!", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			FloroRanchBuffData floroRanchBuffData = new FloroRanchBuffData();
			floroRanchBuffData.RefreshBuffData(buff);
			BuffMap[floroRanchBuffData.GetInstanceId()] = floroRanchBuffData;
			AddBuffDataToShowList(floroRanchBuffData);
		}
	}

	public void RemoveBuff(FloroRanchPlayBuff buff)
	{
		if (!BuffMap.TryGetValue(buff.PlayIncId, out FloroRanchBuffData value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Entity", Info());
			buffer[1] = ("BuffId", buff.Id);
			buffer[2] = ("BuffInstanceId", buff.PlayIncId);
			instance.Error((ELogModule)249, (ELogAuthor)59, "Buff is not exist!", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		BuffMap.Remove(value.GetInstanceId());
		if (value.IsShowOnTip)
		{
			TipShowBuffList.RemoveAt(TipShowBuffList.IndexOf(value));
		}
		if (value.IsShowEffect)
		{
			EffectShowBuffList.RemoveAt(EffectShowBuffList.IndexOf(value));
		}
	}

	public void RefreshBuff(FloroRanchPlayBuff buff)
	{
		if (!BuffMap.TryGetValue(buff.PlayIncId, out FloroRanchBuffData value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Entity", Info());
			buffer[1] = ("BuffId", buff.Id);
			buffer[2] = ("BuffInstanceId", buff.PlayIncId);
			instance.Error((ELogModule)249, (ELogAuthor)59, "Buff is not exist!", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			value.RefreshBuffData(buff);
		}
	}

	public void AddBuffDataToShowList(FloroRanchBuffData buffData)
	{
		if (buffData.IsShowOnTip)
		{
			TipShowBuffList.Add(buffData);
		}
		if (buffData.IsShowEffect)
		{
			EffectShowBuffList.Add(buffData);
		}
	}

	public FloroRanchBuffData? GetMinRemindDayBuff()
	{
		if (EffectShowBuffList.Count == 0)
		{
			return null;
		}
		FloroRanchBuffData floroRanchBuffData = EffectShowBuffList[0];
		foreach (FloroRanchBuffData effectShowBuff in EffectShowBuffList)
		{
			if (effectShowBuff.RemindDay < floroRanchBuffData.RemindDay)
			{
				floroRanchBuffData = effectShowBuff;
			}
		}
		return floroRanchBuffData;
	}

	public override string Info()
	{
		return $"EntityId: {EntityId}, EntityType: {EntityType}, Point: {Point}, TagId: {TagId}";
	}

	public override string DebugInfo()
	{
		return $"EntityId: {EntityId}";
	}

	public void Remove()
	{
		IsRemoveInternal = true;
	}
}
