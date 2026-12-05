using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoRewardItemData
{
	public int Id { get; set; }

	public int Current { get; set; }

	public int Target { get; set; }

	public EKurotatoRewardStatus Status { get; set; }

	public Nullable NormalConfig { get; set; }

	public Nullable LimitConfig { get; set; }

	public KurotatoRewardItemData(int id, int current, int target, int status)
	{
		Id = id;
		Current = current;
		Target = target;
		Status = (EKurotatoRewardStatus)status;
	}

	public void Refresh(ConditionTask data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		Current = data.Current;
		Target = data.Target;
		Status = (EKurotatoRewardStatus)data.Status;
	}

	public virtual string GetTitle()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (NormalConfig.HasValue)
		{
			KurotatoResAward value = NormalConfig.Value;
			return value.Desc;
		}
		KurotatoLimitAward value2 = LimitConfig.Value;
		return value2.Desc;
	}

	public virtual int GetDropId()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (NormalConfig.HasValue)
		{
			KurotatoResAward value = NormalConfig.Value;
			return value.DropId;
		}
		KurotatoLimitAward value2 = LimitConfig.Value;
		return value2.DropId;
	}
}
