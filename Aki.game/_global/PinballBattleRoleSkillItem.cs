using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballBattleRoleSkillItem : UiPanelBase, IStaticVariableResetter
{
	private enum EState
	{
		None,
		Normal,
		Charge,
		Dead
	}

	private static float[]? ChargeBarRange;

	private const int INVALID_VALUE = -1;

	private int RoleId = -1;

	private UUITexture? TexHpBar;

	private UUISprite? ChargeBar;

	private GenericLayout<PinballBattleBuffItem, IBuffView>? BuffLayout;

	private LevelSequencePlayer? SeqPlayer;

	private AKSC_Shape2D_Entity_Player? OwnerEntity;

	private UKSC_SkillComp? OwnerSkillComp;

	private UKSC_AttrSet? OwnerAttrSet;

	private bool IsPlayedChargeTips;

	private EState? CurState;

	private FOnKSCAttrChange? ChargeDelegate;

	private FOnKSCAttrChange? HpDelegate;

	private List<IBuffView>? CurBuffViewList;

	private readonly Nullable NamePercent = FNameUtil.GetDynamicFName("percent");

	public Action<int>? OnSkillClickCallback;

	private double LastSkillClickTime;

	static PinballBattleRoleSkillItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ChargeBarRange = new float[2] { 0.552f, 0.882f };
	}

	public static void ResetStaticDefaultValue()
	{
		ChargeBarRange = null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUILayoutBase));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnSkillClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		TexHpBar = GetTexture(15);
		ChargeBar = GetSprite(12);
		BuffLayout = new GenericLayout<PinballBattleBuffItem, IBuffView>(GetLayoutBase(8), () => new PinballBattleBuffItem());
		SeqPlayer = new LevelSequencePlayer(RootItem);
		EventSystem.Instance.Add<int, bool>(EEventName.OnPinballRoleStateChange, OnRoleStateChange);
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelegate();
		SeqPlayer?.Clear();
		EventSystem.Instance.Remove(EEventName.OnPinballRoleStateChange, (Delegate)new Action<int, bool>(OnRoleStateChange));
	}

	public void Refresh(int roleId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		if (roleId == -1)
		{
			ClearDelegate();
			OwnerEntity = null;
			RefreshPerformanceByState(EState.None);
			return;
		}
		PinballRoleConfig value = PinballConfig.Instance.GetPinballRoleConfigById(roleId).Value;
		SetTextureShowUntilLoaded(value.Icon, GetTexture(0));
		SetSpriteByPath(value.RoleSkillIcon, GetSprite(16), setSize: false);
		SetSpriteByPath(value.RoleSkillIcon, GetSprite(17), setSize: false);
		AKSC_Entity? obj = (KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel)?.GetKscEntityByRoleId(roleId)?.KscEntity;
		AKSC_Shape2D_Entity_Player val = (AKSC_Shape2D_Entity_Player)(object)((obj is AKSC_Shape2D_Entity_Player) ? obj : null);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)335, (ELogAuthor)91, $"找不到角色id对应的实体！RoleId：{roleId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		OwnerEntity = val;
		UKSC_SkillComp skillComp = ((AKSC_Entity)val).GetSkillComp();
		if (skillComp == null)
		{
			Log.Instance.Warn((ELogModule)335, (ELogAuthor)91, $"找不到角色id对应的技能组件！RoleId：{roleId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
		if (attrSet_ == null)
		{
			Log.Instance.Warn((ELogModule)335, (ELogAuthor)91, $"找不到角色id对应的属性集！RoleId：{roleId}", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BindAttrDelegate(attrSet_);
		UpdateHpChange();
		UpdateChargeChange();
		RefreshPerformance();
		BindBuffDelegate(skillComp);
		RefreshBuff();
	}

	private void OnRoleStateChange(int roleId, bool isAlive)
	{
		if (RoleId == roleId)
		{
			RefreshPerformance();
		}
	}

	private void OnSkillClick()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (Time.Instance.ServerTimeStamp - LastSkillClickTime < 500.0)
		{
			return;
		}
		UKSC_AttrSet? ownerAttrSet = OwnerAttrSet;
		int? num;
		if (ownerAttrSet == null)
		{
			num = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_ = ownerAttrSet.Attrs_;
			num = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurChargeType) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		UKSC_AttrSet? ownerAttrSet2 = OwnerAttrSet;
		int? num3;
		if (ownerAttrSet2 == null)
		{
			num3 = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_2 = ownerAttrSet2.Attrs_;
			num3 = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxChargeType) : ((int?)null));
		}
		num2 = num3;
		int valueOrDefault2 = num2.GetValueOrDefault();
		if (valueOrDefault < valueOrDefault2 || !(KuroSimpleCombatController.Instance.CurSubController is PinballBattleSubController { LaunchPhaseController: var launchPhaseController } pinballBattleSubController) || (launchPhaseController != null && launchPhaseController.IsActive()))
		{
			return;
		}
		PinballBattleSubModel model = pinballBattleSubController.GetModel();
		if (model.GetRoleSlotIndex(RoleId).HasValue)
		{
			AKSC_Entity? obj = model.GetKscEntityByRoleId(RoleId)?.KscEntity;
			AKSC_Entity? obj2 = ((obj is AKSC_Shape2D_Entity_Player) ? obj : null);
			if (obj2 != null && ((AKSC_Shape2D_Entity_Player)obj2).IsPlayerAlive)
			{
				OnSkillClickCallback?.Invoke(RoleId);
			}
		}
	}

	public void StartClickCooldown()
	{
		LastSkillClickTime = Time.Instance.ServerTimeStamp;
	}

	public void ClearDelegate()
	{
		UnBindAttrDelegate();
		UnBindBuffDelegate();
	}

	public void BindAttrDelegate(UKSC_AttrSet attrSet)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		UnBindAttrDelegate();
		OwnerAttrSet = attrSet;
		ChargeDelegate = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnChargeChange));
		UKSC_AttrSet? ownerAttrSet = OwnerAttrSet;
		if (ownerAttrSet != null)
		{
			ownerAttrSet.AssignAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurChargeType, ref ChargeDelegate);
		}
		UKSC_AttrSet? ownerAttrSet2 = OwnerAttrSet;
		if (ownerAttrSet2 != null)
		{
			ownerAttrSet2.AssignAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxChargeType, ref ChargeDelegate);
		}
		HpDelegate = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnHpChange));
		UKSC_AttrSet? ownerAttrSet3 = OwnerAttrSet;
		if (ownerAttrSet3 != null)
		{
			ownerAttrSet3.AssignAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurHpType, ref HpDelegate);
		}
		UKSC_AttrSet? ownerAttrSet4 = OwnerAttrSet;
		if (ownerAttrSet4 != null)
		{
			ownerAttrSet4.AssignAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxHpType, ref HpDelegate);
		}
	}

	public void UnBindAttrDelegate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null)
		{
			UKSC_AttrSet? ownerAttrSet = OwnerAttrSet;
			if (ownerAttrSet != null)
			{
				ownerAttrSet.RemoveAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurChargeType, ref ChargeDelegate);
			}
			UKSC_AttrSet? ownerAttrSet2 = OwnerAttrSet;
			if (ownerAttrSet2 != null)
			{
				ownerAttrSet2.RemoveAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxChargeType, ref ChargeDelegate);
			}
			UKSC_AttrSet? ownerAttrSet3 = OwnerAttrSet;
			if (ownerAttrSet3 != null)
			{
				ownerAttrSet3.RemoveAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurHpType, ref HpDelegate);
			}
			UKSC_AttrSet? ownerAttrSet4 = OwnerAttrSet;
			if (ownerAttrSet4 != null)
			{
				ownerAttrSet4.RemoveAttrListen(_003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxHpType, ref HpDelegate);
			}
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnChargeChange));
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnHpChange));
			ChargeDelegate = null;
			HpDelegate = null;
			OwnerAttrSet = null;
		}
	}

	private void OnChargeChange(EKSC_AttrType attrType, int value)
	{
		UpdateChargeChange();
		RefreshPerformance();
	}

	private void OnHpChange(EKSC_AttrType attrType, int value)
	{
		UpdateHpChange();
		RefreshPerformance();
	}

	private void UpdateChargeChange()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		UKSC_AttrSet? ownerAttrSet = OwnerAttrSet;
		int? num;
		if (ownerAttrSet == null)
		{
			num = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_ = ownerAttrSet.Attrs_;
			num = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurChargeType) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		UKSC_AttrSet? ownerAttrSet2 = OwnerAttrSet;
		int? num3;
		if (ownerAttrSet2 == null)
		{
			num3 = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_2 = ownerAttrSet2.Attrs_;
			num3 = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxChargeType) : ((int?)null));
		}
		num2 = num3;
		int valueOrDefault2 = num2.GetValueOrDefault();
		UUISprite? chargeBar = ChargeBar;
		if (chargeBar != null)
		{
			chargeBar.SetFillAmount(MathUtils.Instance.Lerp(ChargeBarRange[0], ChargeBarRange[1], (float)valueOrDefault / (float)valueOrDefault2));
		}
		if (valueOrDefault < valueOrDefault2)
		{
			IsPlayedChargeTips = false;
		}
		else if (!IsPlayedChargeTips)
		{
			IsPlayedChargeTips = true;
			PinballController.Instance?.ShowRoleSkillMaxTips(RoleId);
			EventSystem.Instance.Emit(EEventName.OnPinballRoleChargeMax, RoleId);
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "PinballRoleChargeMax");
		}
	}

	private void UpdateHpChange()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		UKSC_AttrSet? ownerAttrSet = OwnerAttrSet;
		int? num;
		if (ownerAttrSet == null)
		{
			num = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_ = ownerAttrSet.Attrs_;
			num = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurHpType) : ((int?)null));
		}
		int? num2 = num;
		int valueOrDefault = num2.GetValueOrDefault();
		UKSC_AttrSet? ownerAttrSet2 = OwnerAttrSet;
		int? num3;
		if (ownerAttrSet2 == null)
		{
			num3 = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_2 = ownerAttrSet2.Attrs_;
			num3 = ((attrs_2 != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_2, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxHpType) : ((int?)null));
		}
		num2 = num3;
		int valueOrDefault2 = num2.GetValueOrDefault();
		UUITexture? texHpBar = TexHpBar;
		if (texHpBar != null)
		{
			((UUIBatchGeometryRenderable)texHpBar).SetCustomMaterialScalarParameter(NamePercent.Value, (float)valueOrDefault / (float)valueOrDefault2);
		}
	}

	private void BindBuffDelegate(UKSC_SkillComp skillComp)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UnBindBuffDelegate();
		OwnerSkillComp = skillComp;
		TMap<UKSC_DA_Buff, int> val = new TMap<UKSC_DA_Buff, int>();
		skillComp.GetAllBuffs(ref val);
		List<IBuffView> list = new List<IBuffView>(val.Num());
		Enumerator<UKSC_DA_Buff, int> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (buffDa, buffCount) = enumerator.Current;
				int? buffId = GetBuffId(buffDa);
				if (buffId.HasValue)
				{
					BuffView buffView = PinballModel.Instance?.CreateBuffView(buffId.Value, buffCount);
					if (buffView != null)
					{
						list.Add(buffView);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		SetBuffViewList(list);
		skillComp.OnKSCBuffChange.Add((Action<UKSC_DA_Buff, int>)OnBuffChange);
	}

	private void UnBindBuffDelegate()
	{
		if (OwnerSkillComp != null)
		{
			OwnerSkillComp.OnKSCBuffChange.Remove((Action<UKSC_DA_Buff, int>)OnBuffChange);
		}
	}

	private void SetBuffViewList(List<IBuffView> buffIds)
	{
		CurBuffViewList = buffIds;
	}

	public void RefreshBuff()
	{
		if (CurBuffViewList != null)
		{
			List<IBuffView> buffViewList = PinballModel.Instance.GetBuffViewList(CurBuffViewList, 4);
			BuffLayout.RefreshByData(buffViewList);
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(CurBuffViewList.Count > 4);
			}
		}
	}

	private void OnBuffChange(UKSC_DA_Buff? buffDa, int count)
	{
		if (CurBuffViewList == null)
		{
			CurBuffViewList = new List<IBuffView>();
		}
		if (buffDa == null)
		{
			return;
		}
		int? buffId = GetBuffId(buffDa);
		if (!buffId.HasValue)
		{
			return;
		}
		int num = CurBuffViewList.FindIndex((IBuffView buffView2) => buffView2.BuffId == buffId.Value);
		if (count == 0)
		{
			if (num != -1)
			{
				CurBuffViewList = CurBuffViewList.FindAll((IBuffView buffView2) => buffView2.BuffId != buffId.Value);
			}
		}
		else if (num != -1)
		{
			CurBuffViewList[num].BuffCount = count;
		}
		else
		{
			BuffView buffView = PinballModel.Instance?.CreateBuffView(buffId.Value, count);
			if (buffView == null)
			{
				return;
			}
			CurBuffViewList?.Add(buffView);
		}
		RefreshBuff();
	}

	private int? GetBuffId(UKSC_DA_Buff buffDa)
	{
		UKuroSimpleCombatSubsystem? kscSubsystem = KscEnv.Instance.KscSubsystem;
		if (kscSubsystem != null)
		{
			UKSC_World kSCWorld = kscSubsystem.GetKSCWorld();
			int value = default;
			if (((kSCWorld != null) ? new bool?(kSCWorld.LoadedBuffDa.TryGetValue(buffDa, ref value)) : ((bool?)null)) == true)
			{
				return value;
			}
		}
		return null;
	}

	public void RefreshPerformance()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (OwnerAttrSet != null)
		{
			int valueOrDefault = DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)OwnerAttrSet.Attrs_, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.CurChargeType).GetValueOrDefault();
			int valueOrDefault2 = DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)OwnerAttrSet.Attrs_, _003CPinballBattleRoleSkillItem_003EF84489B893D508BEF487B2C64570D01B6752BE307C8FE69A23023DDF42E28A491__RoleSkillConst.MaxChargeType).GetValueOrDefault();
			if (OwnerEntity != null && !OwnerEntity.IsPlayerAlive)
			{
				RefreshPerformanceByState(EState.Dead);
			}
			else if (valueOrDefault2 > 0 && valueOrDefault >= valueOrDefault2)
			{
				RefreshPerformanceByState(EState.Charge);
			}
			else
			{
				RefreshPerformanceByState(EState.Normal);
			}
		}
	}

	private void RefreshPerformanceByState(EState state)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (CurState == state)
		{
			return;
		}
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(state == EState.None);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(state != EState.None);
		}
		if (state != EState.None)
		{
			UUIItem? item3 = GetItem(2);
			if (item3 != null)
			{
				item3.SetUIActive(state == EState.Dead);
			}
			UUIItem? item4 = GetItem(4);
			if (item4 != null)
			{
				item4.SetUIActive(state == EState.Normal || state == EState.Charge);
			}
			UUIItem? item5 = GetItem(6);
			if (item5 != null)
			{
				item5.SetUIActive(state == EState.Charge);
			}
			UUIItem? item6 = GetItem(3);
			if (item6 != null)
			{
				item6.SetUIActive(state == EState.Dead);
			}
			UUIItem? item7 = GetItem(5);
			if (item7 != null)
			{
				item7.SetUIActive(state == EState.Normal);
			}
			UUIItem? item8 = GetItem(7);
			if (item8 != null)
			{
				item8.SetUIActive(state == EState.Charge);
			}
			UUILayoutBase? layoutBase = GetLayoutBase(8);
			if (layoutBase != null)
			{
				((ULGUIBehaviour)layoutBase).RootUIComp.Get().SetUIActive(state != EState.Dead);
			}
			UUITexture? texHpBar = TexHpBar;
			if (texHpBar != null)
			{
				((UUIItem)texHpBar).SetUIActive(state != EState.Dead);
			}
			UUISprite? chargeBar = ChargeBar;
			if (chargeBar != null)
			{
				((UUIItem)chargeBar).SetUIActive(state != EState.Dead);
			}
			UUITexture? texture = GetTexture(0);
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetIsGray(state == EState.Dead);
			}
			RefreshAnimation(state);
			CurState = state;
		}
	}

	private void RefreshAnimation(EState newState)
	{
		SeqPlayer?.StopPlayingSequence();
		if (newState == EState.Charge)
		{
			SeqPlayer?.PlayOrReplaySequenceByName("Charge_Done");
		}
		else if (CurState == EState.Charge)
		{
			SeqPlayer?.PlayOrReplaySequenceByName("Charge_Out");
		}
	}
}
