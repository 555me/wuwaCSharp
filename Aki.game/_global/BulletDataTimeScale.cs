using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataTimeScale
{
	private readonly SReBulletDataTime Data;

	private bool? AreaTimeScaleInternal;

	private STimeScale? TimeScaleOnHitInternal;

	private bool? ForceBulletTimeScaleInAreaInternal;

	private STimeScale? TimeScaleOnAttackInternal;

	private bool? TimeScaleOnAttackIgnoreAttackerInternal;

	private float? TimeScaleEffectImmuneInternal;

	private bool? TimeScaleWithAttackerInternal;

	private bool CharacterCustomKeyTimeScaleInit;

	private string[]? CharacterCustomKeyTimeScaleInternal;

	private STimeScale? AttackerTimeScaleOnHitWeakPointInternal;

	private STimeScale? VictimTimeScaleOnHitWeakPointInternal;

	private bool? RemoveTimeScaleOnDestroyInternal;

	public bool AreaTimeScale
	{
		get
		{
			if (!AreaTimeScaleInternal.HasValue)
			{
				AreaTimeScaleInternal = Data.区域受击者时间膨胀;
			}
			return AreaTimeScaleInternal.Value;
		}
	}

	public STimeScale TimeScaleOnHit
	{
		get
		{
			if ((UnrealScriptStructProxy)(object)TimeScaleOnHitInternal == (UnrealScriptStructProxy)null)
			{
				TimeScaleOnHitInternal = Data.受击顿帧;
			}
			return TimeScaleOnHitInternal;
		}
	}

	public bool ForceBulletTimeScaleInArea
	{
		get
		{
			if (!ForceBulletTimeScaleInAreaInternal.HasValue)
			{
				ForceBulletTimeScaleInAreaInternal = Data.强制影响区域内子弹;
			}
			return ForceBulletTimeScaleInAreaInternal.Value;
		}
	}

	public STimeScale TimeScaleOnAttack
	{
		get
		{
			if ((UnrealScriptStructProxy)(object)TimeScaleOnAttackInternal == (UnrealScriptStructProxy)null)
			{
				TimeScaleOnAttackInternal = Data.攻击顿帧;
			}
			return TimeScaleOnAttackInternal;
		}
	}

	public bool TimeScaleOnAttackIgnoreAttacker
	{
		get
		{
			if (!TimeScaleOnAttackIgnoreAttackerInternal.HasValue)
			{
				TimeScaleOnAttackIgnoreAttackerInternal = Data.攻击顿帧忽略攻击者;
			}
			return TimeScaleOnAttackIgnoreAttackerInternal.Value;
		}
	}

	public float TimeScaleEffectImmune
	{
		get
		{
			if (!TimeScaleEffectImmuneInternal.HasValue)
			{
				TimeScaleEffectImmuneInternal = Data.时间膨胀失效;
			}
			return TimeScaleEffectImmuneInternal.Value;
		}
	}

	public bool TimeScaleWithAttacker
	{
		get
		{
			if (!TimeScaleWithAttackerInternal.HasValue)
			{
				TimeScaleWithAttackerInternal = Data.是否跟随攻击者顿帧;
			}
			return TimeScaleWithAttackerInternal.Value;
		}
	}

	public string[]? CharacterCustomKeyTimeScale
	{
		get
		{
			if (!CharacterCustomKeyTimeScaleInit)
			{
				CharacterCustomKeyTimeScaleInit = true;
				string 自定义连携顿帧单位key = Data.自定义连携顿帧单位key;
				if (!string.IsNullOrEmpty(自定义连携顿帧单位key))
				{
					string[] array = 自定义连携顿帧单位key.Split(',');
					if (array.Length != 0)
					{
						CharacterCustomKeyTimeScaleInternal = array;
					}
				}
			}
			return CharacterCustomKeyTimeScaleInternal;
		}
	}

	public STimeScale AttackerTimeScaleOnHitWeakPoint
	{
		get
		{
			if ((UnrealScriptStructProxy)(object)AttackerTimeScaleOnHitWeakPointInternal == (UnrealScriptStructProxy)null)
			{
				AttackerTimeScaleOnHitWeakPointInternal = Data.命中弱点攻击者顿帧;
			}
			return AttackerTimeScaleOnHitWeakPointInternal;
		}
	}

	public STimeScale VictimTimeScaleOnHitWeakPoint
	{
		get
		{
			if ((UnrealScriptStructProxy)(object)VictimTimeScaleOnHitWeakPointInternal == (UnrealScriptStructProxy)null)
			{
				VictimTimeScaleOnHitWeakPointInternal = Data.命中弱点受击者顿帧;
			}
			return VictimTimeScaleOnHitWeakPointInternal;
		}
	}

	public bool RemoveHitTimeScaleOnDestroy
	{
		get
		{
			if (!RemoveTimeScaleOnDestroyInternal.HasValue)
			{
				RemoveTimeScaleOnDestroyInternal = Data.子弹销毁时移除受击顿帧;
			}
			return RemoveTimeScaleOnDestroyInternal.Value;
		}
	}

	public BulletDataTimeScale(SReBulletDataTime data)
	{
		Data = data;
	}
}
