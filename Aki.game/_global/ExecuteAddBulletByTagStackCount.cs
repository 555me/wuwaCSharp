using System;

public class ExecuteAddBulletByTagStackCount : PeriodExecution
{
	public string[][]? BulletCreateInfos;

	public EPassiveEffectTargetType BulletPosType;

	public int TagIdGetStackCount;

	public ExecuteAddBulletByTagStackCount(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		TargetType = EExecutionTargetType.Self;
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length < 2)
		{
			return;
		}
		BulletPosType = (EPassiveEffectTargetType)int.Parse(extraEffectParameters_[0]);
		TagIdGetStackCount = GameplayTagUtils.GetTagIdByName(extraEffectParameters_[1]);
		int num = extraEffectParameters_.Length - 2;
		if (num <= 0)
		{
			BulletCreateInfos = Array.Empty<string[]>();
			return;
		}
		BulletCreateInfos = new string[num][];
		for (int i = 2; i < extraEffectParameters_.Length; i++)
		{
			string[] array = extraEffectParameters_[i].Split('#');
			string[] array2 = new string[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = array[j].Trim();
			}
			if (array2.Length < 3)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("BuffId", BuffId);
				buffer[1] = ("参数", extraEffectParameters_);
				instance.Error((ELogModule)110, (ELogAuthor)21, "ExecuteAddBulletByTagStackCount的参数个数错误", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				BulletCreateInfos[i - 2] = array2;
			}
		}
	}

	public override object? OnExecute(params object[] args)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Entity? ownerEntity = OwnerEntity;
		int? num = ((ownerEntity != null) ? ownerEntity.GetComponent<BaseTagComponent>() : null)?.GetTagCount(TagIdGetStackCount);
		if (!num.HasValue || num <= 0)
		{
			return null;
		}
		Nullable initialTransform = GetBulletTarget()?.GetActorComponent()?.ActorTransform;
		if (!initialTransform.HasValue || BulletCreateInfos == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("BuffId", BuffId);
			buffer[1] = ("持有者", Buff?.GetOwnerDebugName());
			buffer[2] = ("BulletCreateInfos", BulletCreateInfos);
			instance.Error((ELogModule)110, (ELogAuthor)21, "ExecuteAddBulletByTagStackCount尝试执行添加子弹的额外效果时找不到对应的buff施加者或接收者", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		long? messageId = Buff.MessageId;
		string[][] bulletCreateInfos = BulletCreateInfos;
		foreach (string[] array in bulletCreateInfos)
		{
			float stackCountNeed = float.Parse(array[0]);
			string text = array[1];
			if (CompareStackCount(text, num.Value, stackCountNeed))
			{
				for (int j = 2; j < array.Length; j++)
				{
					string bulletRowName = array[j];
					BulletController.Instance.CreateBulletCustomTarget(OwnerEntity, bulletRowName, initialTransform, new BulletController.BulletCreateParams
					{
						SyncType = EBulletSyncType.SyncCreate,
						CreateOnAuthority = false
					}, messageId);
				}
			}
		}
		return null;
	}

	protected bool CompareStackCount(string @operator, float stackCountByOwner, float stackCountNeed)
	{
		switch (@operator)
		{
		case ">":
			return stackCountByOwner > stackCountNeed;
		case ">=":
			return stackCountByOwner >= stackCountNeed;
		case "<":
			return stackCountByOwner < stackCountNeed;
		case "<=":
			return stackCountByOwner <= stackCountNeed;
		case "==":
			return stackCountByOwner == stackCountNeed;
		case "!=":
			return stackCountByOwner != stackCountNeed;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("operator", @operator);
			instance.Error((ELogModule)110, (ELogAuthor)21, "ExecuteAddBulletByTagStackCount的比较运算符错误", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		}
	}

	protected IBuffComponent? GetBulletTarget()
	{
		return BulletPosType switch
		{
			EPassiveEffectTargetType.ForSelf => OwnerBuffComponent, 
			EPassiveEffectTargetType.ForTarget => OpponentBuffComponent, 
			EPassiveEffectTargetType.ForBuffInstigator => InstigatorBuffComponent, 
			EPassiveEffectTargetType.ForBuffHolderTarget => GetBuffHolderSkillTarget(), 
			_ => null, 
		};
	}

	protected IBuffComponent? GetBuffHolderSkillTarget()
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		object obj;
		if (ownerBuffComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity? entity = ownerBuffComponent.GetEntity();
			obj = ((entity == null) ? null : entity.CheckGetComponent<CharacterSkillComponent>()?.SkillTarget);
		}
		EntityHandle entityHandle = (EntityHandle)obj;
		if (entityHandle == null)
		{
			return OwnerBuffComponent;
		}
		WorldEntity? entity2 = entityHandle.Entity;
		if (entity2 == null)
		{
			return null;
		}
		return ((Entity)entity2).CheckGetComponent<BaseBuffComponent>();
	}
}
