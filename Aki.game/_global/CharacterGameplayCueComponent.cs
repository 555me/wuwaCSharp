using System.Collections.Generic;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Utils;

public class CharacterGameplayCueComponent : BaseGameplayCueComponent
{
	private readonly struct CueEffectInfo(ETimeScaleType timeScaleType, ECueHideRule hideRule)
	{
		public ETimeScaleType TimeScaleType { get; } = timeScaleType;

		public ECueHideRule HideRule { get; } = hideRule;
	}

	private PawnTimeScaleComponent? TimeScaleComponent;

	private readonly Dictionary<int, CueEffectInfo> EffectMap = new Dictionary<int, CueEffectInfo>();

	private readonly HashSet<EEffectHiddenReason> HiddenReasons = new HashSet<EEffectHiddenReason>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnStart()
	{
		base.OnStart();
		TimeScaleComponent = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>();
		return true;
	}

	protected override void OnEnable()
	{
		SetHidden(hidden: false, EEffectHiddenReason.EntityDisable);
	}

	protected override void OnDisable(string reason)
	{
		SetHidden(hidden: true, EEffectHiddenReason.EntityDisable);
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		int[] array = new int[EffectMap.Count];
		EffectMap.Keys.CopyTo(array, 0);
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (EffectSystem.Instance.IsValid(num))
			{
				if (TimeScaleComponent != null)
				{
					CueEffectInfo cueEffectInfo = EffectMap[num];
					EffectUtil.SetEffectTimeScale(num, TimeScaleComponent, timeDilation, cueEffectInfo.TimeScaleType);
				}
			}
			else
			{
				EffectMap.Remove(num);
			}
		}
	}

	protected override EntityHandle? GetEntityHandle()
	{
		return CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
	}

	public override void AddCueEffectToSet(int effectViewHandle, ETimeScaleType timeScaleType, ECueHideRule hideRule)
	{
		EffectMap[effectViewHandle] = new CueEffectInfo(timeScaleType, hideRule);
		EffectSystem.Instance.AddFinishCallback(effectViewHandle, (int finishedHandle) =>
		{
			EffectMap.Remove(finishedHandle);
		});
		if (TimeScaleComponent != null)
		{
			EffectUtil.SetEffectTimeScale(effectViewHandle, TimeScaleComponent, ((EntityComponent)this).Entity.TimeDilation, timeScaleType);
		}
		if ((!((EntityComponent)this).Active || HiddenReasons.Count > 0) && hideRule != ECueHideRule.NotFollowEntity)
		{
			EffectSystem.Instance.SetEffectHidden(effectViewHandle, bHidden: true, "CharacterGameplayCueComponent.AddCueEffectToSet");
		}
	}

	public void SetHidden(bool hidden, EEffectHiddenReason reason)
	{
		bool flag = HiddenReasons.Count > 0;
		if (hidden)
		{
			HiddenReasons.Add(reason);
		}
		else
		{
			HiddenReasons.Remove(reason);
		}
		bool flag2 = HiddenReasons.Count > 0;
		if (flag == flag2)
		{
			return;
		}
		foreach (GameplayCueBase item in GetAllCurrentCueRef())
		{
			if (flag2)
			{
				item.OnDisable();
			}
			else
			{
				item.OnEnable();
			}
		}
		int[] array = new int[EffectMap.Count];
		EffectMap.Keys.CopyTo(array, 0);
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (EffectSystem.Instance.IsValid(num))
			{
				if (EffectMap[num].HideRule != ECueHideRule.NotFollowEntity)
				{
					EffectSystem.Instance.SetEffectHidden(num, flag2, "CharacterGameplayCueComponent.SetHidden");
				}
			}
			else
			{
				EffectMap.Remove(num);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterGameplayCueComponent characterGameplayCueComponent = (CharacterGameplayCueComponent)(object)componentTemplate;
		if (characterGameplayCueComponent.TimeScaleComponent == null)
		{
			TimeScaleComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComponent), "TimeScaleComponent"))
		{
			return false;
		}
		if (characterGameplayCueComponent.EffectMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EffectMap), "EffectMap"))
		{
			return false;
		}
		if (characterGameplayCueComponent.HiddenReasons != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EEffectHiddenReason>(HiddenReasons), "HiddenReasons"))
		{
			return false;
		}
		return true;
	}
}
