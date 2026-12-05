using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class KurotatoMainPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int PanelLowHpEffect = 0;

		public const int BtnQuit = 1;

		public const int TextCurrencyNum = 2;

		public const int PanelCurrencyExtra = 3;

		public const int TextSpareGoldNum = 4;

		public const int PanelSpareGoldAdd = 5;

		public const int TextSpareGoldAdd = 6;

		public const int TextComboNum = 7;

		public const int BtnMonster = 8;

		public const int BtnInfo = 9;

		public const int PanelSaveTip = 10;

		public const int TextSaveTip = 11;

		public const int TextureRoleHead = 12;

		public const int SpriteExpBar = 13;

		public const int TextLevel = 14;

		public const int SpriteHpBuffer = 15;

		public const int SpriteHpBar = 16;

		public const int TextHpNum = 17;

		public const int PanelHpMask = 18;

		public const int TextHpNum2 = 19;

		public const int ItemLevelUpCount = 20;

		public const int ItemChestCount = 21;

		public const int SpriteLowHpBar = 22;

		public const int PanelKillNum = 23;

		public const int PanelGoldAdd = 24;

		public const int PanelRoleInfo = 25;

		public const int TextureFxGlow = 26;

		public const int Content = 27;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDesktopSkillPanel_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainPanel _003C_003E4__this;

		private Awaiter<KurotatoSkillPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainPanel kurotatoMainPanel = _003C_003E4__this;
			try
			{
				Awaiter<KurotatoSkillPanel> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (!Info.Instance.IsInTouch() && kurotatoMainPanel.DesktopSkillPanel == null)
				{
					val = kurotatoMainPanel.CreateSkillPanel("PC_DynKurotatoSkill", EBattleUiChild.DesktopSkillButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<KurotatoSkillPanel>, _003CCreateDesktopSkillPanel_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_008b;
				}
				goto end_IL_000e;
				IL_008b:
				KurotatoSkillPanel result = val.GetResult();
				kurotatoMainPanel.DesktopSkillPanel = result;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMobileSkillPanel_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainPanel _003C_003E4__this;

		private Awaiter<KurotatoSkillPanel> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainPanel kurotatoMainPanel = _003C_003E4__this;
			try
			{
				Awaiter<KurotatoSkillPanel> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (Info.Instance.IsInTouch() && kurotatoMainPanel.MobileSkillPanel == null)
				{
					val = kurotatoMainPanel.CreateSkillPanel("DynKurotatoSkill", EBattleUiChild.MobileSkillButton).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<KurotatoSkillPanel>, _003CCreateMobileSkillPanel_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_008b;
				}
				goto end_IL_000e;
				IL_008b:
				KurotatoSkillPanel result = val.GetResult();
				kurotatoMainPanel.MobileSkillPanel = result;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSkillPanel_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<KurotatoSkillPanel> _003C_003Et__builder;

		public EBattleUiChild childType;

		public string resourceId;

		public KurotatoMainPanel _003C_003E4__this;

		private KurotatoSkillPanel _003Cpanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainPanel kurotatoMainPanel = _003C_003E4__this;
			KurotatoSkillPanel result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cpanel_003E5__2 = new KurotatoSkillPanel();
					_003Cpanel_003E5__2.OpenParam = childType;
					UniTask val = _003Cpanel_003E5__2.CreateThenShowByResourceIdAsync(resourceId, kurotatoMainPanel.GetItem(27));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSkillPanel_003Ed__46>(ref val2, ref this);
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
				result = _003Cpanel_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoMainPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoMainPanel kurotatoMainPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						kurotatoMainPanel.ChestCountPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainPanel.GetItem(21)).GetOwner()),
						kurotatoMainPanel.LevelUpCountPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoMainPanel.GetItem(20)).GetOwner()),
						kurotatoMainPanel.CreateMobileSkillPanel(),
						kurotatoMainPanel.CreateDesktopSkillPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val2, ref this);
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

	private const float EXP_BAR_FILL_MIN = 0.1f;

	private const float EXP_BAR_FILL_MAX = 0.68f;

	private UUISprite SpriteExpBar;

	private UUISprite SpriteLowHpBar;

	private UUISprite SpriteHpBar;

	private UUISprite HpBufferSprite;

	private UUIText TextHpNum;

	private UUIText TextHpNum2;

	private ULGUICanvas HpTextMask;

	private UUIText ComboNumText;

	private UUIItem PanelKillNum;

	private float HpTextWidth;

	private FMargin UeMargin;

	private List<int> ConsecutiveKillStartShowNumArray = new List<int>();

	private float ConsecutiveKillHoldDuration;

	private float KillHoldTimeRemainMs = -1f;

	private readonly KurotatoCountItemPanel ChestCountPanel = new KurotatoCountItemPanel();

	private readonly KurotatoCountItemPanel LevelUpCountPanel = new KurotatoCountItemPanel();

	private KurotatoSkillPanel? MobileSkillPanel;

	private KurotatoSkillPanel? DesktopSkillPanel;

	private LevelSequencePlayer SeqPlayer;

	private TMap<EKSC_AttrType, int>? AttrMap;

	private float CurrentBarPercent = -1f;

	private float TargetBarPercent;

	private float SourceBarPercent;

	private float HpBufferAnimTime = -1f;

	private float HpBufferAnimDuration;

	private float LastValidMaxHp = -1f;

	private float CurHp
	{
		get
		{
			if (AttrMap == null)
			{
				return 0f;
			}
			int valueOrDefault = ((IReadOnlyDictionary<EKSC_AttrType, int>)AttrMap).GetValueOrDefault((EKSC_AttrType)3, 0);
			if (valueOrDefault > 0)
			{
				return valueOrDefault;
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
			int valueOrDefault = ((IReadOnlyDictionary<EKSC_AttrType, int>)AttrMap).GetValueOrDefault((EKSC_AttrType)2, 0);
			if (valueOrDefault > 0)
			{
				LastValidMaxHp = valueOrDefault;
				return valueOrDefault;
			}
			return LastValidMaxHp;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUITexture)),
			(13, typeof(UUISprite)),
			(14, typeof(UUIText)),
			(15, typeof(UUISprite)),
			(16, typeof(UUISprite)),
			(17, typeof(UUIText)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(21, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(22, typeof(UUISprite)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUITexture)),
			(27, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnBtnQuitClicked)),
			(8, new Action(OnBtnMonsterClicked)),
			(9, new Action(OnBtnInfoClicked))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__35))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		SpriteExpBar = GetSprite(13);
		SpriteLowHpBar = GetSprite(22);
		SpriteHpBar = GetSprite(16);
		HpBufferSprite = GetSprite(15);
		TextHpNum = GetText(17);
		TextHpNum2 = GetText(19);
		ComboNumText = GetText(7);
		PanelKillNum = GetItem(23);
		PanelKillNum.SetUIActive(false);
		UActorComponent componentByClass = ((UActorComponent)GetItem(18)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		HpTextMask = (ULGUICanvas)(object)((componentByClass is ULGUICanvas) ? componentByClass : null);
		HpTextWidth = ((UUIItem)TextHpNum).GetWidth();
		HpBufferAnimDuration = ConfigCommonParamById.GetIntConfig("PlayerHPAttenuateBufferSpeed").GetValueOrDefault();
		ChestCountPanel.SetUiActive(visibility: false);
		LevelUpCountPanel.SetUiActive(visibility: false);
		GetItem(5).SetUIActive(false);
		GetItem(10).SetUIActive(false);
		GetItem(24).SetUIActive(false);
		GetItem(25).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		InitActivityConfig();
		InitHpBar();
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
		SeqPlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnBeforeShow()
	{
		OnAddEventListener();
		RefreshAll();
		SeqPlayer.PlayOrReplaySequenceByName("Start");
		if (KurotatoModel.Instance.ConsumeNeedShowSaveTip())
		{
			GetItem(10).SetUIActive(true);
			SeqPlayer.PlayOrReplaySequenceByName("Save");
		}
		GetActiveSkillPanel()?.ShowBattleChildViewPanel();
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
		SeqPlayer.StopPlayingSequence(needEvent: false, toLastFrame: false);
		KillHoldTimeRemainMs = -1f;
		UUIItem panelKillNum = PanelKillNum;
		if (panelKillNum != null)
		{
			panelKillNum.SetUIActive(false);
		}
		GetItem(10).SetUIActive(false);
		GetActiveSkillPanel()?.HideBattleChildViewPanel();
	}

	protected override void OnBeforeDestroy()
	{
		GetActiveSkillPanel()?.Reset();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnRefreshText);
		EventSystem.Instance.Add(EEventName.OnKscPlayerHpChanged, (Action)OnKscPlayerHpChanged);
		EventSystem.Instance.Add(EEventName.SurvivorsRoguePlayerEntityCreated, (Action)OnPlayerEntityCreated);
		EventSystem.Instance.Add(EEventName.KurotatoOnSystemInfoUpdate, (Action)OnSystemInfoUpdate);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnRefreshText));
		EventSystem.Instance.Remove(EEventName.OnKscPlayerHpChanged, (Action)OnKscPlayerHpChanged);
		EventSystem.Instance.Remove(EEventName.SurvivorsRoguePlayerEntityCreated, (Action)OnPlayerEntityCreated);
		EventSystem.Instance.Remove(EEventName.KurotatoOnSystemInfoUpdate, (Action)OnSystemInfoUpdate);
	}

	public void OnTick(float delta)
	{
		LerpBarPercent(delta);
		TickKillHold(delta);
		KurotatoSkillPanel activeSkillPanel = GetActiveSkillPanel();
		if (activeSkillPanel != null && activeSkillPanel.GetVisible())
		{
			activeSkillPanel.OnTickBattleChildViewPanel(delta);
		}
	}

	private void TickKillHold(float delta)
	{
		if (!(KillHoldTimeRemainMs < 0f))
		{
			KillHoldTimeRemainMs -= delta;
			if (KillHoldTimeRemainMs <= 0f)
			{
				KillHoldTimeRemainMs = -1f;
				SeqPlayer.PlayOrReplaySequenceByName("KillClose");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateMobileSkillPanel_003Ed__44))]
	private UniTask CreateMobileSkillPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMobileSkillPanel_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMobileSkillPanel_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateDesktopSkillPanel_003Ed__45))]
	private UniTask CreateDesktopSkillPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDesktopSkillPanel_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDesktopSkillPanel_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSkillPanel_003Ed__46))]
	private UniTask<KurotatoSkillPanel> CreateSkillPanel(string resourceId, EBattleUiChild childType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSkillPanel_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<KurotatoSkillPanel>.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj.childType = childType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSkillPanel_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private KurotatoSkillPanel? GetActiveSkillPanel()
	{
		return MobileSkillPanel ?? DesktopSkillPanel;
	}

	private void OnBtnQuitClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoPauseView);
	}

	private void OnBtnMonsterClicked()
	{
		KurotatoModel instance = KurotatoModel.Instance;
		if (instance.GetIsSpecialWave())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip");
			return;
		}
		KurotatoEnemyDetailBookMainViewOpenParam param = new KurotatoEnemyDetailBookMainViewOpenParam
		{
			TargetLevel = instance.GetCurLevelId(),
			TargetWave = instance.CurWaveNum
		};
		UiManager.Instance.OpenView(EUiViewName.KurotatoEnemyDetailBookMainView, param);
	}

	private void OnBtnInfoClicked()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoTabMainView);
	}

	private void OnRefreshText(string oldLang, string newLang)
	{
		RefreshHpAndShield();
	}

	private void OnKscPlayerHpChanged()
	{
		RefreshHpAndShield(bPlayBarAnimation: true);
	}

	private void OnPlayerEntityCreated()
	{
		InitPlayerData();
	}

	private void OnSystemInfoUpdate()
	{
		RefreshAll();
	}

	public void RefreshAll()
	{
		InitPlayerData();
		RefreshRoleHead();
		RefreshExp();
		RefreshChestCount(KurotatoModel.Instance.BattleData.GetChestCount());
		RefreshLevelUpCount(KurotatoModel.Instance.BattleData.GetUpgradeCount());
		RefreshCurrencyNum(KurotatoModel.Instance.BattleData.GetCurrencyCount());
		RefreshSpareGold(KurotatoModel.Instance.BattleData.GetSpareGold());
	}

	public void RefreshRoleHead()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		int roleId = KurotatoModel.Instance.GetRoleId();
		RoleDataBase roleDataByKurotatoRoleId = KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(roleId);
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleDataByKurotatoRoleId.GetRoleSkinId());
		RoleSkin value = roleSkinConfig.Value;
		SetTextureByPath(value.RoleHeadIconCircle, GetTexture(12));
	}

	public void RefreshExp()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		KurotatoConfig instance2 = KurotatoConfig.Instance;
		int curLevelId = instance.GetCurLevelId();
		if (curLevelId == 0)
		{
			SetExpBarFill(0f);
			return;
		}
		int roleLevel = instance.BattleData.GetRoleLevel();
		int roleExp = instance.BattleData.GetRoleExp();
		KurotatoLevel value = instance2.GetLevelConfig(curLevelId).Value;
		int maxLevel = instance2.GetMaxLevel(value.ActivityId);
		if (roleLevel <= 0)
		{
			SetExpBarFill(0f);
		}
		else if (roleLevel >= maxLevel)
		{
			SetExpBarFill(1f);
		}
		else
		{
			int expByLevel = instance2.GetExpByLevel(roleLevel, value.ActivityId);
			int expByLevel2 = instance2.GetExpByLevel(roleLevel + 1, value.ActivityId);
			float expBarFill = (float)(roleExp - expByLevel) / (float)(expByLevel2 - expByLevel);
			SetExpBarFill(expBarFill);
		}
		GetText(14).SetText(roleLevel.ToString(), true);
	}

	private void SetExpBarFill(float percent)
	{
		float fillAmount = MathUtils.Instance.Lerp(0.1f, 0.68f, percent);
		SpriteExpBar.SetFillAmount(fillAmount);
		GetTexture(26).SetFillAmount(fillAmount);
	}

	public void PlayLvUpAnim()
	{
		SeqPlayer.PlayOrReplaySequenceByName("LvUp");
	}

	public void RefreshCurrencyNum(int currencyNum, int increment = 0)
	{
		GetText(2).SetText(currencyNum.ToString(), true);
		if (increment > 0)
		{
			SeqPlayer.PlayOrReplaySequenceByName("Coin");
			SeqPlayer.PlayOrReplaySequenceByName("Coin02");
		}
	}

	public void RefreshSpareGold(int spareGold, int increment = 0)
	{
		GetText(4).SetText(spareGold.ToString(), true);
		GetItem(24).SetUIActive(spareGold > 0);
		if (increment > 0)
		{
			GetText(6).SetText($"+{increment}", true);
			SeqPlayer.PlayOrReplaySequenceByName("Coin02");
		}
		GetItem(3).SetUIActive(increment < 0);
		if (increment < 0)
		{
			SeqPlayer.PlayOrReplaySequenceByName("CoinX2");
		}
	}

	public void RefreshComboNum(int comboNum)
	{
		if (ConsecutiveKillStartShowNumArray.Contains(comboNum))
		{
			ComboNumText.SetText(comboNum.ToString(), true);
			if (SeqPlayer.IsPlayingSequence("KillStart") || SeqPlayer.IsPlayingSequence("KillMore") || SeqPlayer.IsPlayingSequence("KillClose") || KillHoldTimeRemainMs >= 0f)
			{
				KillHoldTimeRemainMs = -1f;
				SeqPlayer.PlayOrReplaySequenceByName("KillMore");
			}
			else
			{
				PanelKillNum.SetUIActive(true);
				SeqPlayer.PlayOrReplaySequenceByName("KillStart");
			}
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "KillStart" || sequenceName == "KillMore")
		{
			KillHoldTimeRemainMs = ConsecutiveKillHoldDuration;
		}
	}

	public void RefreshChestCount(int count, bool bPlayAcquireAnim = false)
	{
		ChestCountPanel.SetUiActive(count > 0);
		ChestCountPanel.Refresh(count);
		if (bPlayAcquireAnim)
		{
			ChestCountPanel.PlayAcquireAnim();
		}
	}

	public void RefreshLevelUpCount(int count, bool bPlayAcquireAnim = false)
	{
		LevelUpCountPanel.SetUiActive(count > 0);
		LevelUpCountPanel.Refresh(count);
		if (bPlayAcquireAnim)
		{
			LevelUpCountPanel.PlayAcquireAnim();
		}
	}

	public void InitPlayerData()
	{
		AKSC_Entity val = KuroSimpleCombatController.Instance.CurSubModel?.KscPlayerEntity;
		if (val != null)
		{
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
			if (val2 != null)
			{
				AttrMap = val2;
				RefreshHpAndShield();
				GetItem(25).SetUIActive(true);
			}
		}
	}

	private void InitActivityConfig()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = KurotatoModel.Instance.GetActivityConfig();
		if (!activityConfig.HasValue)
		{
			return;
		}
		ConsecutiveKillStartShowNumArray.Clear();
		KurotatoActivityConfig value = activityConfig.Value;
		int[] consecutiveKillStartShowNumArrayArray = value.GetConsecutiveKillStartShowNumArrayArray();
		foreach (int num in consecutiveKillStartShowNumArrayArray)
		{
			if (num > 0)
			{
				ConsecutiveKillStartShowNumArray.Add(num);
			}
		}
		ConsecutiveKillStartShowNumArray.Sort();
		value = activityConfig.Value;
		ConsecutiveKillHoldDuration = value.ConsecutiveKillHoldDuration;
	}

	private void InitHpBar()
	{
		((UUIItem)SpriteLowHpBar).SetUIActive(false);
		((UUIItem)SpriteHpBar).SetUIActive(true);
	}

	private void RefreshHpAndShield(bool bPlayBarAnimation = false)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (AttrMap != null)
		{
			float num = CurHp / MaxHp;
			UeMargin.Right = (0f - (1f - num)) * HpTextWidth;
			HpTextMask.SetRectClipOffset(UeMargin);
			string text = $"{(int)Math.Ceiling(CurHp)}/{(int)Math.Ceiling(MaxHp)}";
			TextHpNum.SetText(text, true);
			TextHpNum2.SetText(text, true);
			SetHpBarPercent(num);
			if (bPlayBarAnimation)
			{
				PlayBarAnimation();
			}
			else
			{
				StopBarLerpAnimation();
			}
			CurrentBarPercent = num;
		}
	}

	private void SetHpBarPercent(float percent)
	{
		if (percent <= 0.2f)
		{
			((UUIItem)SpriteLowHpBar).SetUIActive(true);
			((UUIItem)SpriteHpBar).SetUIActive(false);
			SpriteLowHpBar.SetFillAmount(percent);
		}
		else
		{
			((UUIItem)SpriteLowHpBar).SetUIActive(false);
			((UUIItem)SpriteHpBar).SetUIActive(true);
			SpriteHpBar.SetFillAmount(percent);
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

	private void LerpBarPercent(float delta)
	{
		if (HpBufferAnimTime != -1f)
		{
			if (HpBufferAnimTime >= HpBufferAnimDuration)
			{
				StopBarLerpAnimation();
			}
			else if (!(TargetBarPercent >= SourceBarPercent))
			{
				float num = HpBufferAnimTime / HpBufferAnimDuration;
				float fillAmount = MathUtils.Instance.Lerp(SourceBarPercent, TargetBarPercent, num);
				HpBufferSprite.SetFillAmount(fillAmount);
				((UUIItem)HpBufferSprite).SetUIActive(true);
				HpBufferAnimTime += delta;
			}
		}
	}
}
