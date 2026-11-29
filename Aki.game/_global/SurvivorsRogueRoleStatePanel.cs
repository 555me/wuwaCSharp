using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueRoleStatePanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int RoleGrid = 0;

		public const int WeaponLayout = 1;

		public const int WeaponGrid = 2;

		public const int RoleHpBar = 3;

		public const int RoleShieldBar = 4;

		public const int RoleHpNumber = 5;

		public const int RoleHpBufferBar = 6;

		public const int RoleHpMask = 7;

		public const int RoleHpNumber2 = 8;

		public const int RoleLowHpBar = 9;

		public const int RoleHpBarItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueRoleStatePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueRoleStatePanel survivorsRogueRoleStatePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					survivorsRogueRoleStatePanel.RoleGrid = new SurvivorsRogueRoleInfoGrid();
					list.Add(survivorsRogueRoleStatePanel.RoleGrid.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueRoleStatePanel.GetItem(0)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val2, ref this);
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

	private const float LOW_HP_PERCENT = 0.2f;

	private const string DEAD_SEQUENCE_NAME = "Dead";

	private TMap<EKSC_AttrType, int>? AttrMap;

	private UUISprite ShieldBarSprite;

	private UUISprite HpBarSprite;

	private UUISprite LowHpBarSprite;

	private UUISprite HpBufferSprite;

	private UUIText HpText;

	private UUIText HpText2;

	private ULGUICanvas HpTextMask;

	private UUIItem RoleHpBarItem;

	private float HpTextWidth;

	private FMargin UeMargin;

	private float CurrentBarPercent = -1f;

	private float TargetBarPercent;

	private float SourceBarPercent;

	private float HpBufferAnimTime = -1f;

	private float HpBufferAnimDuration;

	private float LastValidMaxHp = -1f;

	private LevelSequencePlayer? ShieldBarPlayer;

	private bool ExistShieldBar;

	private LevelSequencePlayer? DeadEffectPlayer;

	private GenericLayout<SurvivorsRogueWeaponStateGrid, ISurvivorsWeaponGridData>? WeaponGridList;

	public SurvivorsRogueRoleInfoGrid? RoleGrid;

	private readonly bool NeedRoleUpdate = true;

	private readonly bool NeedWeaponUpdate = true;

	private float CurHp
	{
		get
		{
			if (AttrMap == null)
			{
				return 0f;
			}
			int num = AttrMap.Get((EKSC_AttrType)3);
			if (num > 0)
			{
				return num;
			}
			return 0f;
		}
	}

	private float MaxHp
	{
		get
		{
			if (AttrMap == null)
			{
				return LastValidMaxHp;
			}
			int num = AttrMap.Get((EKSC_AttrType)2);
			if (num > 0)
			{
				LastValidMaxHp = num;
				return num;
			}
			return LastValidMaxHp;
		}
	}

	public SurvivorsRogueRoleStatePanel()
	{
	}

	public SurvivorsRogueRoleStatePanel(bool NeedRoleUpdate, bool NeedWeaponUpdate)
	{
		this.NeedRoleUpdate = NeedRoleUpdate;
		this.NeedWeaponUpdate = NeedWeaponUpdate;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUISprite)),
			(10, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		ShieldBarSprite = GetSprite(4);
		HpBarSprite = GetSprite(3);
		LowHpBarSprite = GetSprite(9);
		HpBufferSprite = GetSprite(6);
		HpText = GetText(5);
		HpText2 = GetText(8);
		UActorComponent componentByClass = ((UActorComponent)GetItem(7)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		HpTextMask = (ULGUICanvas)(object)((componentByClass is ULGUICanvas) ? componentByClass : null);
		RoleHpBarItem = GetItem(10);
		HpTextWidth = ((UUIItem)HpText).GetWidth();
		WeaponGridList = new GenericLayout<SurvivorsRogueWeaponStateGrid, ISurvivorsWeaponGridData>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateWeaponItem);
		HpBufferAnimDuration = ConfigCommonParamById.GetIntConfig("PlayerHPAttenuateBufferSpeed").GetValueOrDefault();
		ShieldBarPlayer = new LevelSequencePlayer((UUIItem?)(object)GetSprite(4));
		DeadEffectPlayer = new LevelSequencePlayer(GetRootItem());
	}

	private SurvivorsRogueWeaponStateGrid CreateWeaponItem()
	{
		return new SurvivorsRogueWeaponStateGrid();
	}

	protected override void OnBeforeShow()
	{
		RefreshRoleGain();
		RefreshWeaponGain();
		OnAddEventListener();
		InitPlayerData();
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnRefreshText);
		EventSystem.Instance.Add(EEventName.OnKscPlayerHpChanged, (Action)OnKscPlayerHpChanged);
		EventSystem.Instance.Add(EEventName.SurvivorsRoguePlayerEntityCreated, (Action)OnPlayerEntityCreated);
		if (NeedRoleUpdate)
		{
			EventSystem.Instance.Add<int>(EEventName.SurvivorsRogueRoleGainUpdate, EventRefreshRoleGain);
		}
		if (NeedWeaponUpdate)
		{
			EventSystem.Instance.Add<int, bool>(EEventName.SurvivorsRogueWeaponGainUpdate, EventRefreshWeaponGain);
		}
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnRefreshText));
		EventSystem.Instance.Remove(EEventName.OnKscPlayerHpChanged, (Action)OnKscPlayerHpChanged);
		EventSystem.Instance.Remove(EEventName.SurvivorsRoguePlayerEntityCreated, (Action)OnPlayerEntityCreated);
		if (NeedRoleUpdate)
		{
			EventSystem.Instance.Remove(EEventName.SurvivorsRogueRoleGainUpdate, (Delegate)new Action<int>(EventRefreshRoleGain));
		}
		if (NeedWeaponUpdate)
		{
			EventSystem.Instance.Remove(EEventName.SurvivorsRogueWeaponGainUpdate, (Delegate)new Action<int, bool>(EventRefreshWeaponGain));
		}
	}

	private void OnPlayerEntityCreated()
	{
		InitPlayerData();
	}

	public void InitPlayerData()
	{
		AKSC_Entity val = KuroSimpleCombatController.Instance.CurSubModel?.KscPlayerEntity;
		if (val == null)
		{
			RoleHpBarItem.SetUIActive(false);
			return;
		}
		UKSC_SkillComp skillComp = val.GetSkillComp();
		object obj;
		if (skillComp == null)
		{
			obj = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
			obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
		}
		TMap<EKSC_AttrType, int> val2 = (TMap<EKSC_AttrType, int>)obj;
		if (val2 == null)
		{
			RoleHpBarItem.SetUIActive(false);
			return;
		}
		AttrMap = val2;
		RefreshHpAndShield();
		RoleHpBarItem.SetUIActive(true);
	}

	public void OnTick(float delta)
	{
		LerpBarPercent(delta);
	}

	private void RefreshRoleGain()
	{
		RoleGrid.Refresh(SurvivorsRogueModel.Instance.CurRoleId, SurvivorsRogueModel.Instance.CurRoleLevel);
	}

	private void EventRefreshRoleGain(int roleId)
	{
		RefreshRoleGain();
	}

	private void RefreshWeaponGain()
	{
		WeaponGridList.RefreshByData(SurvivorsRogueModel.Instance.GainData.GetWeaponGridDataList());
	}

	private void EventRefreshWeaponGain(int weaponId, bool isLevelUp)
	{
		RefreshWeaponGain();
	}

	private void OnRefreshText(string oldLang, string newLang)
	{
		RefreshHpAndShield();
	}

	private void OnKscPlayerHpChanged()
	{
		RefreshHpAndShield(bPlayBarAnimation: true);
	}

	private void RefreshHpAndShield(bool bPlayBarAnimation = false)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (AttrMap != null)
		{
			float num = AttrMap.Get((EKSC_AttrType)4);
			float num2 = CurHp / MaxHp;
			float shieldBarPercent = Math.Min(num / MaxHp, 1f);
			UeMargin.Right = (0f - (1f - num2)) * HpTextWidth;
			HpTextMask.SetRectClipOffset(UeMargin);
			string text = $"{(int)Math.Ceiling(CurHp)}/{(int)Math.Ceiling(MaxHp)}";
			HpText.SetText(text, true);
			HpText2.SetText(text, true);
			SetHpBarPercent(num2);
			SetShieldBarPercent(shieldBarPercent);
			UeMargin.Right = (0f - (1f - num2)) * HpTextWidth;
			HpTextMask.SetRectClipOffset(UeMargin);
			if (bPlayBarAnimation)
			{
				PlayBarAnimation();
			}
			else
			{
				StopBarLerpAnimation();
			}
			CurrentBarPercent = num2;
			if (num2 <= 0f)
			{
				DeadEffectPlayer.PlayOrReplaySequenceByName("Dead");
			}
		}
	}

	private void SetShieldBarPercent(float percent)
	{
		bool flag = percent > 0f;
		((UUIItem)ShieldBarSprite).SetUIActive(flag);
		if (flag)
		{
			ShieldBarSprite.SetFillAmount(percent);
		}
		if (ExistShieldBar != flag)
		{
			ExistShieldBar = flag;
			if (flag)
			{
				ShieldBarPlayer.PlayLevelSequenceByName("Start");
			}
		}
	}

	private void SetHpBarPercent(float percent)
	{
		if (percent <= 0.2f)
		{
			((UUIItem)LowHpBarSprite).SetUIActive(true);
			((UUIItem)HpBarSprite).SetUIActive(false);
			LowHpBarSprite.SetFillAmount(percent);
		}
		else
		{
			((UUIItem)LowHpBarSprite).SetUIActive(false);
			((UUIItem)HpBarSprite).SetUIActive(true);
			HpBarSprite.SetFillAmount(percent);
		}
	}

	private void PlayBarAnimation()
	{
		if (AttrMap != null)
		{
			float num = CurHp / MaxHp;
			float currentBarPercent = CurrentBarPercent;
			if (!(num >= currentBarPercent))
			{
				TargetBarPercent = num;
				SourceBarPercent = currentBarPercent;
				HpBufferAnimTime = 0f;
			}
		}
	}

	private void StopBarLerpAnimation()
	{
		TargetBarPercent = 0f;
		SourceBarPercent = 0f;
		HpBufferAnimTime = -1f;
		((UUIItem)HpBufferSprite).SetUIActive(false);
	}

	private void SetBarBufferPercent(float percent)
	{
		HpBufferSprite.SetFillAmount(percent);
		((UUIItem)HpBufferSprite).SetUIActive(true);
	}

	private void LerpBarPercent(float delta)
	{
		if (HpBufferAnimTime != -1f)
		{
			if (HpBufferAnimTime >= HpBufferAnimDuration)
			{
				StopBarLerpAnimation();
			}
			if (!(TargetBarPercent >= SourceBarPercent))
			{
				float num = HpBufferAnimTime / HpBufferAnimDuration;
				float barBufferPercent = MathUtils.Instance.Lerp(SourceBarPercent, TargetBarPercent, num);
				SetBarBufferPercent(barBufferPercent);
				HpBufferAnimTime += delta;
			}
		}
	}

	public SurvivorsRogueWeaponStateGrid? GetWeaponGrid(int weaponId)
	{
		return WeaponGridList.GetLayoutItemByKey(weaponId);
	}

	public SurvivorsRogueWeaponStateGrid? GetWeaponGridByIndex(int index)
	{
		return WeaponGridList.GetLayoutItemByIndex(index);
	}

	public List<SurvivorsRogueWeaponStateGrid> GetAllWeaponGrid()
	{
		return WeaponGridList.GetLayoutItemList();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length <= 2)
		{
			return null;
		}
		string text = configParams[2];
		if (text == "FirstWeapon")
		{
			return (WeaponGridList?.GetLayoutItemByIndex(0))?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		if (text == "FirstTwoWeapon")
		{
			UUIItem guideUiItem = GetGuideUiItem("1");
			if (guideUiItem == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		return null;
	}
}
