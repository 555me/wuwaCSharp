using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PinballBattlePlayerHpBar : PinballBattleHeadStateUiBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattlePlayerHpBar _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattlePlayerHpBar pinballBattlePlayerHpBar = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)pinballBattlePlayerHpBar).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int HP_BAR_DEFAULT_OFFSET_X = -2;

	private const EKSC_AttrType CurShieldType = (EKSC_AttrType)4;

	private const EKSC_AttrType MaxShieldType = (EKSC_AttrType)50;

	private int? RoleId;

	private UUISprite? HpBar;

	private UUISprite? ShieldBar;

	private float HpBarMaxAnchorOffsetX;

	private LguiFloatTween? HpBarTween;

	private LguiFloatTween? ShieldBarTween;

	private UKSC_AttrSet? OwnerAttrSet;

	private FOnKSCAttrChange? DelegateShieldChange;

	private PinballBattleSubController? SubController => KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		HpBar = GetSprite(4);
		ShieldBar = GetSprite(3);
		UUISprite? hpBar = HpBar;
		HpBarMaxAnchorOffsetX = ((hpBar != null) ? ((UUIItem)hpBar).GetWidth() : 0f);
		FRotator val = new FRotator(180f, 0f, 0f);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIRelativeRotation(ref val);
		}
		EventSystem.Instance.Add(EEventName.OnPinballRoleChargeMax, (Delegate)new Action<int>(OnRoleChargeMax));
		EventSystem.Instance.Add(EEventName.OnPinballRoleUseSkill, (Delegate)new Action<int>(OnRoleUseSkill));
		EventSystem.Instance.Add<int, bool>(EEventName.OnPinballRoleStateChange, OnRoleStateChange);
		base.OnStart();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		EventSystem.Instance.Remove(EEventName.OnPinballRoleChargeMax, (Delegate)new Action<int>(OnRoleChargeMax));
		EventSystem.Instance.Remove(EEventName.OnPinballRoleUseSkill, (Delegate)new Action<int>(OnRoleUseSkill));
		EventSystem.Instance.Remove<int, bool>(EEventName.OnPinballRoleStateChange, OnRoleStateChange);
		HpBarTween?.Destroy();
		ShieldBarTween?.Destroy();
		UnBindShieldDelegate();
	}

	protected override void OnUpdateByHeadInfo(FKSC_HeadHpContext headInfo)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleId.HasValue)
		{
			PinballBattleSubModel pinballBattleSubModel = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
			RoleId = pinballBattleSubModel.GetRoleIdByEntityId(headInfo.EntityId);
			pinballBattleSubModel.KscEntities.TryGetValue(headInfo.EntityId, out KscEntityHandle value);
			object ownerAttrSet;
			if (value == null)
			{
				ownerAttrSet = null;
			}
			else
			{
				AKSC_Entity? kscEntity = value.KscEntity;
				if (kscEntity == null)
				{
					ownerAttrSet = null;
				}
				else
				{
					UKSC_SkillComp skillComp_ = kscEntity.SkillComp_;
					ownerAttrSet = ((skillComp_ != null) ? skillComp_.AttrSet_ : null);
				}
			}
			UKSC_AttrSet val = (OwnerAttrSet = (UKSC_AttrSet?)ownerAttrSet);
			if (val != null)
			{
				BindShieldDelegate(val);
			}
		}
		UpdateHeadStateLocation(headInfo.Location);
		float hpPercent = (float)headInfo.CurHp / (float)headInfo.MaxHp;
		float targetAnchorOffsetX = CalculateHpBarAnchorOffsetX(hpPercent);
		PlayHpBarTween(targetAnchorOffsetX);
	}

	private float CalculateHpBarAnchorOffsetX(float hpPercent)
	{
		return MathUtils.Instance.Lerp(0f - HpBarMaxAnchorOffsetX, -2f, hpPercent);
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

	public void BindShieldDelegate(UKSC_AttrSet attrSet)
	{
		UnBindShieldDelegate();
		DelegateShieldChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnShieldChange));
		attrSet.AssignAttrListen((EKSC_AttrType)4, ref DelegateShieldChange);
		attrSet.AssignAttrListen((EKSC_AttrType)50, ref DelegateShieldChange);
		UpdateShieldBar(disableTween: true);
	}

	public void UnBindShieldDelegate()
	{
		if (OwnerAttrSet != null)
		{
			OwnerAttrSet.RemoveAttrListen((EKSC_AttrType)4, ref DelegateShieldChange);
			OwnerAttrSet.RemoveAttrListen((EKSC_AttrType)50, ref DelegateShieldChange);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnShieldChange));
			DelegateShieldChange = null;
		}
	}

	private void OnShieldChange(EKSC_AttrType attrType, int value)
	{
		UpdateShieldBar();
	}

	private void PlayShieldBarTween(float targetFillAmount, float duration = 0.3f)
	{
		if (ShieldBar == null)
		{
			return;
		}
		if (ShieldBarTween == null)
		{
			ShieldBarTween = new LguiFloatTween();
		}
		float fillAmount = ShieldBar.GetFillAmount();
		if (Math.Abs(fillAmount - targetFillAmount) < 0.001f)
		{
			return;
		}
		ShieldBarTween.BindUpdateTween((float value) =>
		{
			UUISprite? shieldBar = ShieldBar;
			if (shieldBar != null)
			{
				shieldBar.SetFillAmount(value);
			}
		});
		ShieldBarTween.PlayTween(fillAmount, targetFillAmount, duration);
	}

	private void UpdateShieldBar(bool disableTween = false)
	{
		if (OwnerAttrSet != null && ShieldBar != null)
		{
			TMap<EKSC_AttrType, int> attrs_ = OwnerAttrSet.Attrs_;
			int valueOrDefault = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, (EKSC_AttrType)4) : ((int?)null)).GetValueOrDefault();
			TMap<EKSC_AttrType, int> attrs_2 = OwnerAttrSet.Attrs_;
			int num = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, (EKSC_AttrType)50) : ((int?)null)) ?? 1;
			float num2 = (float)valueOrDefault / (float)num;
			if (disableTween)
			{
				ShieldBar.SetFillAmount(num2);
			}
			else
			{
				PlayShieldBarTween(num2);
			}
		}
	}

	private void OnRoleStateChange(int roleId, bool isAlive)
	{
		if (RoleId == roleId)
		{
			SetUiActive(isAlive);
		}
	}

	private void OnRoleChargeMax(int roleId)
	{
		if (RoleId == roleId)
		{
			SubController?.AddRoleChargeMaxEffectBuff(roleId);
		}
	}

	private void OnRoleUseSkill(int roleId)
	{
		if (RoleId == roleId)
		{
			SubController?.RemoveRoleChargeMaxEffectBuff(roleId);
		}
	}
}
