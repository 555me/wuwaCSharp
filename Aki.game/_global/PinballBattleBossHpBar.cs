using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballBattleBossHpBar : UiPanelBase
{
	private int EntityId;

	private UKSC_AttrSet? OwnerAttrSet;

	private UUISprite? HpBar;

	private UUISprite? ShieldBar;

	private float HpBarMaxAnchorOffsetX;

	private LguiFloatTween? HpBarTween;

	private float ShieldBarMaxAnchorOffsetX;

	private LguiFloatTween? ShieldBarTween;

	private FOnKSCAttrChange? DelegateHpChange;

	private FOnKSCAttrChange? DelegateShieldChange;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUILayoutBase));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		HpBar = GetSprite(0);
		UUISprite? hpBar = HpBar;
		HpBarMaxAnchorOffsetX = ((hpBar != null) ? ((UUIItem)hpBar).GetWidth() : 0f);
		ShieldBar = GetSprite(1);
		UUISprite? shieldBar = ShieldBar;
		ShieldBarMaxAnchorOffsetX = ((shieldBar != null) ? ((UUIItem)shieldBar).GetWidth() : 0f);
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelegate();
		HpBarTween?.Destroy();
		ShieldBarTween?.Destroy();
	}

	private float CalculateHpBarAnchorOffsetX(float hpPercent)
	{
		return MathUtils.Instance.Lerp(0f - HpBarMaxAnchorOffsetX, 0f, hpPercent);
	}

	private void PlayHpBarTween(float targetAnchorOffsetX, float duration = 0.3f)
	{
		if (HpBar == null)
		{
			return;
		}
		if (HpBarTween == null)
		{
			HpBarTween = new LguiFloatTween();
		}
		float anchorOffsetX = ((UUIItem)HpBar).GetAnchorOffsetX();
		if (Math.Abs(anchorOffsetX - targetAnchorOffsetX) < 0.01f)
		{
			return;
		}
		HpBarTween.BindUpdateTween((float value) =>
		{
			UUISprite? hpBar = HpBar;
			if (hpBar != null)
			{
				((UUIItem)hpBar).SetAnchorOffsetX(value);
			}
		});
		HpBarTween.PlayTween(anchorOffsetX, targetAnchorOffsetX, duration);
	}

	public void Refresh(FKSC_HeadHpContext hpContext)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		EKSC_HeadHpContextType actionType = hpContext.ActionType;
		if ((int)actionType > 1)
		{
			if ((int)actionType == 2)
			{
				UnInit(hpContext.EntityId);
			}
		}
		else if (EntityId == 0)
		{
			Init(hpContext.EntityId);
		}
	}

	private void Init(int entityId)
	{
		PinballBattleSubModel obj = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
		AKSC_Entity val = ((obj != null && obj.KscEntities.TryGetValue(entityId, out KscEntityHandle value)) ? value : null)?.KscEntity;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)91, "未根据ksc实体id找到指定Ksc实体，无法绑定Boss血条！", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityId = entityId;
		UKSC_SkillComp skillComp_ = val.SkillComp_;
		OwnerAttrSet = ((skillComp_ != null) ? skillComp_.AttrSet_ : null);
		SetUiActive(visibility: true);
		if (OwnerAttrSet != null)
		{
			BindHpDelegate(OwnerAttrSet);
			BindShieldDelegate(OwnerAttrSet);
		}
	}

	private void UnInit(int entityId)
	{
		if (entityId == EntityId)
		{
			ClearDelegate();
			EntityId = 0;
			OwnerAttrSet = null;
			SetUiActive(visibility: false);
		}
	}

	private void ClearDelegate()
	{
		UnBindHpDelegate();
		UnBindShieldDelegate();
	}

	public void BindHpDelegate(UKSC_AttrSet attrSet)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UnBindHpDelegate();
		DelegateHpChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnHpChange));
		attrSet.AssignAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.CurHpType, ref DelegateHpChange);
		attrSet.AssignAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.MaxHpType, ref DelegateHpChange);
		UpdateHpBar(disableTween: true);
	}

	public void UnBindHpDelegate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null)
		{
			OwnerAttrSet.RemoveAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.CurHpType, ref DelegateHpChange);
			OwnerAttrSet.RemoveAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.MaxHpType, ref DelegateHpChange);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnHpChange));
			DelegateHpChange = null;
		}
	}

	private void OnHpChange(EKSC_AttrType attrType, int value)
	{
		UpdateHpBar();
	}

	private void UpdateHpBar(bool disableTween = false)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null && HpBar != null)
		{
			TMap<EKSC_AttrType, int> attrs_ = OwnerAttrSet.Attrs_;
			int valueOrDefault = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, _003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.CurHpType) : ((int?)null)).GetValueOrDefault();
			TMap<EKSC_AttrType, int> attrs_2 = OwnerAttrSet.Attrs_;
			int num = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, _003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.MaxHpType) : ((int?)null)) ?? 1;
			float hpPercent = (float)valueOrDefault / (float)num;
			float num2 = CalculateHpBarAnchorOffsetX(hpPercent);
			if (disableTween)
			{
				((UUIItem)HpBar).SetAnchorOffsetX(num2);
			}
			else
			{
				PlayHpBarTween(num2);
			}
		}
	}

	public void BindShieldDelegate(UKSC_AttrSet attrSet)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UnBindShieldDelegate();
		DelegateShieldChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnShieldChange));
		attrSet.AssignAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.CurShieldType, ref DelegateShieldChange);
		attrSet.AssignAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.MaxShieldType, ref DelegateShieldChange);
		UpdateShieldBar(disableTween: true);
	}

	public void UnBindShieldDelegate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null)
		{
			OwnerAttrSet.RemoveAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.CurShieldType, ref DelegateShieldChange);
			OwnerAttrSet.RemoveAttrListen(_003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.MaxShieldType, ref DelegateShieldChange);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnShieldChange));
			DelegateShieldChange = null;
		}
	}

	private void OnShieldChange(EKSC_AttrType attrType, int value)
	{
		UpdateShieldBar();
	}

	private float CalculateShieldBarAnchorOffsetX(float shieldPercent)
	{
		return MathUtils.Instance.Lerp(0f - ShieldBarMaxAnchorOffsetX, 0f, shieldPercent);
	}

	private void PlayShieldBarTween(float targetAnchorOffsetX, float duration = 0.3f)
	{
		if (ShieldBar == null)
		{
			return;
		}
		if (ShieldBarTween == null)
		{
			ShieldBarTween = new LguiFloatTween();
		}
		float anchorOffsetX = ((UUIItem)ShieldBar).GetAnchorOffsetX();
		if (Math.Abs(anchorOffsetX - targetAnchorOffsetX) < 0.01f)
		{
			return;
		}
		ShieldBarTween.BindUpdateTween((float value) =>
		{
			UUISprite? shieldBar = ShieldBar;
			if (shieldBar != null)
			{
				((UUIItem)shieldBar).SetAnchorOffsetX(value);
			}
		});
		ShieldBarTween.PlayTween(anchorOffsetX, targetAnchorOffsetX, duration);
	}

	private void UpdateShieldBar(bool disableTween = false)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null && ShieldBar != null)
		{
			TMap<EKSC_AttrType, int> attrs_ = OwnerAttrSet.Attrs_;
			int valueOrDefault = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, _003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.CurShieldType) : ((int?)null)).GetValueOrDefault();
			TMap<EKSC_AttrType, int> attrs_2 = OwnerAttrSet.Attrs_;
			int num = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, _003CPinballBattleBossHpBar_003EF2C55DEDC3641F2EF332E79ACAE76522F2D64CFC6C1E139BC29C88C68355FA4FF__BossHpConst.MaxShieldType) : ((int?)null)) ?? 1;
			float shieldPercent = (float)valueOrDefault / (float)num;
			float num2 = CalculateShieldBarAnchorOffsetX(shieldPercent);
			if (disableTween)
			{
				((UUIItem)ShieldBar).SetAnchorOffsetX(num2);
			}
			else
			{
				PlayShieldBarTween(num2);
			}
		}
	}
}
