using System;
using System.Collections.Generic;

public class ExtraEffectDestroyBullet : BuffEffect
{
	private string[]? BulletRowNames;

	private EBulletOwner BulletOwner;

	private bool SummonChildBullet;

	private EDestroyRangeTargetType RangeTargetType;

	private float RadiusSquared;

	public ExtraEffectDestroyBullet(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "销毁子弹额外效果参数为空", new ReadOnlySpan<(string, object)>(("Buff", (object)BuffId)));
			return;
		}
		int num = (int.TryParse((extraEffectParameters_.Length != 0) ? extraEffectParameters_[0] : string.Empty, out var result) ? result : 0);
		if (num == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Buff", BuffId);
			buffer[1] = ("Param", num);
			instance.Error((ELogModule)35, (ELogAuthor)21, "第一个参数错误", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		string text = ((extraEffectParameters_.Length > 1) ? extraEffectParameters_[1] : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)21, "第二个参数为空", new ReadOnlySpan<(string, object)>(("Buff", (object)BuffId)));
			return;
		}
		BulletOwner = (EBulletOwner)num;
		BulletRowNames = text.Split('#');
		string text2 = ((extraEffectParameters_.Length > 2) ? extraEffectParameters_[2] : string.Empty);
		if (!string.IsNullOrEmpty(text2))
		{
			SummonChildBullet = int.Parse(text2) == 1;
		}
		string text3 = ((extraEffectParameters_.Length > 3) ? extraEffectParameters_[3] : string.Empty);
		if (!string.IsNullOrEmpty(text3))
		{
			float num2 = float.Parse(text3);
			RadiusSquared = num2 * num2;
		}
		string text4 = ((extraEffectParameters_.Length > 4) ? extraEffectParameters_[4] : string.Empty);
		if (!string.IsNullOrEmpty(text4))
		{
			RangeTargetType = (EDestroyRangeTargetType)int.Parse(text4);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		if (BulletOwner == EBulletOwner.None || BulletRowNames == null)
		{
			return;
		}
		Entity val = (Entity)(object)((BulletOwner != EBulletOwner.Instigator) ? ((WorldEntity?)(object)OwnerEntity) : InstigatorEntity?.Entity);
		int? num = ((ObjectBase)(val?)).Id;
		if (!num.HasValue)
		{
			return;
		}
		BulletModel instance = BulletModel.Instance;
		IReadOnlyCollection<BulletEntity> bulletSetByAttacker = instance.GetBulletSetByAttacker(num.Value);
		if (bulletSetByAttacker == null)
		{
			return;
		}
		object obj;
		if (RangeTargetType == EDestroyRangeTargetType.BulletOwner)
		{
			obj = ((val == null) ? null : val.GetComponent<BaseActorComponent>()?.ActorLocationProxy);
		}
		else
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.ActorLocationProxy);
			}
		}
		Vector val2 = (Vector)obj;
		List<int> list = new List<int>();
		if (RadiusSquared <= 0f || val2 == null)
		{
			foreach (BulletEntity item in bulletSetByAttacker)
			{
				if (item == null || !((ObjectBase)item).Valid)
				{
					continue;
				}
				string bulletRowName = item.GetBulletInfo().BulletRowName;
				bool flag = false;
				for (int i = 0; i < BulletRowNames.Length; i++)
				{
					if (BulletRowNames[i] == bulletRowName)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					list.Add(((ObjectBase)item).Id);
				}
			}
			{
				foreach (int item2 in list)
				{
					instance.DestroyBullet(item2, SummonChildBullet, EBulletDestroyReason.BuffEffect);
				}
				return;
			}
		}
		foreach (BulletEntity item3 in bulletSetByAttacker)
		{
			if (item3 == null || !((ObjectBase)item3).Valid)
			{
				continue;
			}
			string bulletRowName2 = item3.GetBulletInfo().BulletRowName;
			bool flag2 = false;
			for (int j = 0; j < BulletRowNames.Length; j++)
			{
				if (BulletRowNames[j] == bulletRowName2)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				Vector val3 = ((Entity)item3).GetComponent<BaseActorComponent>()?.ActorLocationProxy;
				if (val3 != null && Vector.DistSquared(val3, val2) <= (double)RadiusSquared)
				{
					list.Add(((ObjectBase)item3).Id);
				}
			}
		}
		foreach (int item4 in list)
		{
			instance.DestroyBullet(item4, SummonChildBullet, EBulletDestroyReason.BuffEffect);
		}
	}
}
