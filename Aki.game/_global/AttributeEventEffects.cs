using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class AttributeEventEffects(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public EPassiveEffectTargetType TargetType;

	public EPassiveEffectGoalType GoalType;

	public string[] Ids = Array.Empty<string>();

	public double[]? Times;

	private AttributeIntervalCheck? IntervalTrigger;

	private BaseAttributeComponent? ListenAttributeComponent;

	private bool RemoveBuffAndTagIfOutOfBound;

	private bool IsActivated;

	private readonly Dictionary<int, int> AddedTagCounts = new Dictionary<int, int>();

	private readonly List<int> TriggeredActiveHandles = new List<int>();

	private EPassiveEffectTargetType ListenTargetType;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		float[]? extraEffectGrowParameters = parameters.ExtraEffectGrowParameters1;
		float[] extraEffectGrowParameters2 = parameters.ExtraEffectGrowParameters2;
		int level = Level;
		EAttributeType listenId = (EAttributeType)int.Parse(extraEffectParameters_[0]);
		bool isPerTenThousandth = int.Parse(extraEffectParameters_[1]) == 1;
		float lowerBound = AbilityUtils.GetLevelValue(extraEffectGrowParameters, level, -1f);
		float upperBound = AbilityUtils.GetLevelValue(extraEffectGrowParameters2, level, -1f);
		IntervalTrigger = new AttributeIntervalCheck(listenId, lowerBound, upperBound, isPerTenThousandth);
		GoalType = (EPassiveEffectGoalType)int.Parse(extraEffectParameters_[2]);
		Ids = extraEffectParameters_[3].Split('#');
		int result = 0;
		if (extraEffectParameters_.Length > 4)
		{
			int.TryParse(extraEffectParameters_[4], out result);
		}
		RemoveBuffAndTagIfOutOfBound = result == 1;
		int result2 = 0;
		if (extraEffectParameters_.Length > 5)
		{
			int.TryParse(extraEffectParameters_[5], out result2);
		}
		EAttributeEventTargetType eAttributeEventTargetType = (EAttributeEventTargetType)result2;
		if (eAttributeEventTargetType != EAttributeEventTargetType.Owner && eAttributeEventTargetType == EAttributeEventTargetType.Instigator)
		{
			ListenTargetType = EPassiveEffectTargetType.ForBuffInstigator;
		}
		else
		{
			ListenTargetType = EPassiveEffectTargetType.ForSelf;
		}
		int result3 = 0;
		if (extraEffectParameters_.Length > 6)
		{
			int.TryParse(extraEffectParameters_[6], out result3);
		}
		EAttributeEventTargetType eAttributeEventTargetType2 = (EAttributeEventTargetType)result3;
		if (eAttributeEventTargetType2 != EAttributeEventTargetType.Owner && eAttributeEventTargetType2 == EAttributeEventTargetType.Instigator)
		{
			TargetType = EPassiveEffectTargetType.ForBuffInstigator;
		}
		else
		{
			TargetType = EPassiveEffectTargetType.ForSelf;
		}
	}

	public override void OnCreated()
	{
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		Entity listenTarget = GetListenTarget();
		if (listenTarget == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("handle", ActiveHandleId);
			buffer[1] = ("instigator id", InstigatorEntityId);
			buffer[2] = ("instigator name", InstigatorBuffComponent?.GetActorComponent()?.Owner);
			buffer[3] = ("owner id", ((ObjectBase)(OwnerEntity?)).Id);
			buffer[4] = ("owner name", OwnerBuffComponent?.GetActorComponent()?.Owner);
			buffer[5] = ("listen type", ListenTargetType);
			instance.Error((ELogModule)29, (ELogAuthor)20, "Invalid listen target when add extra effect attribute event", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		ListenAttributeComponent = listenTarget.GetComponent<BaseAttributeComponent>();
		if (ListenAttributeComponent != null)
		{
			if (IntervalTrigger.IsPerTenThousand && !IntervalTrigger.MaxAttributeId.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("buff Id", BuffId);
				buffer2[1] = ("属性Id", IntervalTrigger.ListenAttributeId);
				instance2.Error((ELogModule)29, (ELogAuthor)20, "Buff额外效果6 监听属性变化到特定区间，基于相对最大值的万分比，但是监听的属性没有对应的最大值属性，该效果无效", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				EAttributeType listenAttributeId = IntervalTrigger.ListenAttributeId;
				float currentValue = ListenAttributeComponent.GetCurrentValue(listenAttributeId);
				OnAttributeChanged(listenAttributeId, currentValue, currentValue);
				ListenAttributeComponent.AddListener(listenAttributeId, OnAttributeChanged, "ExtraEffectAttributeEvent");
			}
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (ListenAttributeComponent != null)
		{
			ListenAttributeComponent.RemoveListener(IntervalTrigger.ListenAttributeId, OnAttributeChanged);
		}
		if (GoalType != EPassiveEffectGoalType.AddTag || AddedTagCounts.Count <= 0)
		{
			return;
		}
		Entity? ownerEntity = OwnerEntity;
		BaseTagComponent baseTagComponent = ((ownerEntity != null) ? ownerEntity.CheckGetComponent<BaseTagComponent>() : null);
		foreach (KeyValuePair<int, int> addedTagCount in AddedTagCounts)
		{
			baseTagComponent?.TagContainer.UpdateExactTag(ETagChannel.BattleBuff, addedTagCount.Key, -addedTagCount.Value);
		}
		AddedTagCounts.Clear();
	}

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	public override object? OnExecute(params object[] parameters)
	{
		if (!IsActivated)
		{
			return null;
		}
		switch (GoalType)
		{
		case EPassiveEffectGoalType.Bullet:
			ExecuteAddBullet();
			break;
		case EPassiveEffectGoalType.Buff:
			ExecuteAddBuffs();
			break;
		case EPassiveEffectGoalType.AddTag:
			ExecuteAddOrRemoveTags(isAdd: true);
			break;
		}
		return null;
	}

	private Entity? GetListenTarget()
	{
		EPassiveEffectTargetType listenTargetType = ListenTargetType;
		if (listenTargetType != EPassiveEffectTargetType.ForSelf && listenTargetType == EPassiveEffectTargetType.ForBuffInstigator)
		{
			return (Entity?)(object)InstigatorEntity?.Entity;
		}
		return OwnerEntity;
	}

	protected IBuffComponent? GetEffectTarget()
	{
		EPassiveEffectTargetType targetType = TargetType;
		if (targetType != EPassiveEffectTargetType.ForSelf && targetType == EPassiveEffectTargetType.ForBuffInstigator)
		{
			return InstigatorBuffComponent;
		}
		return OwnerBuffComponent;
	}

	private void ExecuteInactive()
	{
		switch (GoalType)
		{
		case EPassiveEffectGoalType.Buff:
			if (RemoveBuffAndTagIfOutOfBound)
			{
				foreach (int triggeredActiveHandle in TriggeredActiveHandles)
				{
					GetEffectTarget()?.RemoveBuffByHandle(triggeredActiveHandle, -1, $"因为其它buff属性监听额外效果而移除（前置buff Id={BuffId}, handle={ActiveHandleId}）");
				}
			}
			TriggeredActiveHandles.Clear();
			break;
		case EPassiveEffectGoalType.AddTag:
			if (RemoveBuffAndTagIfOutOfBound)
			{
				ExecuteAddOrRemoveTags(isAdd: false);
			}
			break;
		case EPassiveEffectGoalType.Bullet:
		case EPassiveEffectGoalType.RemoveBuff:
			break;
		}
	}

	protected void ExecuteAddBuffs()
	{
		IBuffComponent effectTarget = GetEffectTarget();
		if (!CheckExecutable() || effectTarget == null)
		{
			return;
		}
		for (int i = 0; i < Ids.Length; i++)
		{
			long buffId = long.Parse(Ids[i]);
			int value = (int)AbilityUtils.GetArrayValue(Times, i, 0.0);
			int num = effectTarget.AddBuffLocal(buffId, new AddBuffParam
			{
				InstigatorId = InstigatorBuffComponent.CreatureDataId,
				Level = Level,
				OuterStackCount = value,
				PreMessageId = Buff.MessageId,
				ServerId = ServerId,
				Reason = $"因为其它buff额外效果而添加（前置buff Id={BuffId}, handle={ActiveHandleId}）"
			});
			if (RemoveBuffAndTagIfOutOfBound && num > 0)
			{
				TriggeredActiveHandles.Add(num);
			}
		}
	}

	protected void ExecuteAddBullet()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent? baseActorComponent = GetEffectTarget()?.GetActorComponent();
		Nullable initialTransform = baseActorComponent?.ActorTransform;
		EntityHandle instigatorEntity = InstigatorEntity;
		Entity val = ((baseActorComponent != null) ? ((EntityComponent)baseActorComponent).Entity : null);
		if (!initialTransform.HasValue || instigatorEntity == null || val == null)
		{
			return;
		}
		for (int i = 0; i < Ids.Length; i++)
		{
			string bulletRowName = Ids[i];
			int num = (int)AbilityUtils.GetArrayValue(Times, i, 1.0);
			long? messageId = Buff.MessageId;
			for (int j = 0; j < num; j++)
			{
				BulletController.Instance.CreateBulletCustomTarget(val, bulletRowName, initialTransform, new BulletController.BulletCreateParams
				{
					SyncType = EBulletSyncType.SyncCreate,
					CreateOnAuthority = false
				}, messageId);
			}
		}
	}

	protected void ExecuteAddOrRemoveTags(bool isAdd)
	{
		IBuffComponent effectTarget = GetEffectTarget();
		if (!CheckExecutable() || effectTarget == null)
		{
			return;
		}
		int num = (isAdd ? 1 : (-1));
		for (int i = 0; i < Ids.Length; i++)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(Ids[i]);
			Entity? ownerEntity = OwnerEntity;
			((ownerEntity != null) ? ownerEntity.CheckGetComponent<BaseTagComponent>() : null)?.TagContainer.UpdateExactTag(ETagChannel.BattleBuff, tagIdByName, num);
			int num2 = (AddedTagCounts.TryGetValue(tagIdByName, out var value) ? value : 0) + num;
			if (num2 <= 0)
			{
				AddedTagCounts.Remove(tagIdByName);
			}
			else
			{
				AddedTagCounts[tagIdByName] = num2;
			}
		}
	}

	private void OnAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		bool isActivated = IsActivated;
		IsActivated = IntervalTrigger.CheckListenActiveness(newValue, ListenAttributeComponent);
		if (isActivated != IsActivated)
		{
			if (IsActivated)
			{
				TryExecute(new Partial_RequirementPayload(), OwnerBuffComponent);
			}
			else
			{
				ExecuteInactive();
			}
		}
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}
}
