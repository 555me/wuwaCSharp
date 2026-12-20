using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public abstract class QuickHackViewBase : UiTickViewBase, IUiProhibitRefreshData
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public QuickHackViewBase _003C_003E4__this;

		public CustomPromise promise;

		internal void _003COnBeforeStartAsync_003Eb__0(UCurveFloat? result, string _)
		{
			_003C_003E4__this.RamBar = new QuickHackRamBar();
			_003C_003E4__this.RamBar.Init(_003C_003E4__this.GetSprite(_003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteDarkBlue)), _003C_003E4__this.GetSprite(_003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteBlue)), _003C_003E4__this.GetSprite(_003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteRedA)), _003C_003E4__this.GetSprite(_003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteRedB)), _003C_003E4__this.GetItem(_003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamItem)), result);
			promise.SetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuickHackViewBase _003C_003E4__this;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected Obj, but got Unknown
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuickHackViewBase quickHackViewBase = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					quickHackViewBase.TargetItem = new QuickHackTargetItem();
					val2 = quickHackViewBase.TargetItem.CreateThenShowByActorAsync(((UActorComponent)quickHackViewBase.GetItem(quickHackViewBase.GetUiComponentType(EQuickHackUiType.TargetItem))).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00b8;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0158;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0158:
					val.GetResult();
					quickHackViewBase.SkillPanel = new QuickHackSkillPanel();
					val2 = quickHackViewBase.SkillPanel.InitSkillItemsAsync(quickHackViewBase.GetSkillItems(), quickHackViewBase.CanRespondToPlayerInput);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
					IL_00b8:
					val.GetResult();
					_003C_003E8__1.promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UCurveFloat>("/Game/Aki/UI/UIResources/UiLevel/Curve/CyberSynergy/Curve_BarPawY.Curve_BarPawY", (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
					{
						_003C_003E8__1._003C_003E4__this.RamBar = new QuickHackRamBar();
						_003C_003E8__1._003C_003E4__this.RamBar.Init(_003C_003E8__1._003C_003E4__this.GetSprite(_003C_003E8__1._003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteDarkBlue)), _003C_003E8__1._003C_003E4__this.GetSprite(_003C_003E8__1._003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteBlue)), _003C_003E8__1._003C_003E4__this.GetSprite(_003C_003E8__1._003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteRedA)), _003C_003E8__1._003C_003E4__this.GetSprite(_003C_003E8__1._003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamSpriteRedB)), _003C_003E8__1._003C_003E4__this.GetItem(_003C_003E8__1._003C_003E4__this.GetUiComponentType(EQuickHackUiType.RamItem)), result);
						_003C_003E8__1.promise.SetResult();
					}), 100, "js_undefined");
					val2 = _003C_003E8__1.promise.Promise;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0158;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private UiSequencePlayer? SequencePlayer;

	private QuickHackRamBar? RamBar;

	private QuickHackSkillPanel? SkillPanel;

	private int TargetItemEntityId;

	private QuickHackTargetItem? TargetItem;

	private bool HasTarget;

	private QuickHackSkillInstance? CurrentSkill;

	private bool SkillPanelVisible;

	private UUIInturnAnimController? SkillPanelAnim;

	private int CurrentUploadTime = -1;

	private bool HasUploadTimeInfo;

	private bool HasDurationInfo;

	public QuickHackViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer = new UiSequencePlayer(RootItem);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		UUIVerticalLayout verticalLayout = GetVerticalLayout(GetUiComponentType(EQuickHackUiType.SkillPanelLayout));
		UActorComponent componentByClass = ((UActorComponent)verticalLayout).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		SkillPanelAnim = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
	}

	protected override void OnBeforeShow()
	{
		QuickHackModel instance = QuickHackModel.Instance;
		QuickHackRamManager ramManager = instance.RamManager;
		if (ramManager != null)
		{
			double durationLimitTotalTime = instance.DurationLimitTotalTime;
			bool flag = durationLimitTotalTime > 0.0;
			GetItem(GetUiComponentType(EQuickHackUiType.DurationLimitItem)).SetUIActive(flag);
			if (flag)
			{
				UpdateDurationLimit(instance.DurationLimitRemainTime, durationLimitTotalTime);
			}
			int currentRam = (int)Math.Floor(ramManager.GetCurrentRam());
			int maxRam = (int)Math.Floor(ramManager.GetMaxRam());
			RefreshRam(currentRam, maxRam);
			UpdateInfoLine();
			QuickHackController.Instance.UpdateLockTarget(0f);
			UpdateSkillInfo(allSkillChange: true, isInit: true);
			UpdateLockTarget();
			UpdateKeyItem();
			EventSystem.Instance.Add<bool>(EEventName.OnShowMouseCursor, OnShowMouseCursor);
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			EventSystem.Instance.Add(EEventName.OnQuickHackAllSkillChange, (Action)OnAllSkillChange);
			EventSystem.Instance.Add(EEventName.OnQuickHackSelectSkillChange, (Action)OnSelectSkillChange);
			EventSystem.Instance.Add<double, double>(EEventName.OnQuickHackDurationLimitChange, UpdateDurationLimit);
			EventSystem.Instance.Add(EEventName.OnQuickHackCurrentRamChange, (Action)OnCurrentRamChange);
			EventSystem.Instance.Add(EEventName.OnQuickHackMaxRamChange, (Action)OnMxRamChange);
			UiProhibitFightInputCenter.Instance.RegisterExtraRefreshData(ViewInfo.Name, this);
			InputDistributeController.Instance.RefreshInputTag();
			RefreshInput(enable: true);
		}
	}

	protected override void OnBeforeHide()
	{
		CurrentSkill?.UnRegisterOnCheckSkillCanUse(OnCheckCurrentSkillCanUse);
		CurrentSkill = null;
		EventSystem.Instance.Remove(EEventName.OnShowMouseCursor, (Delegate)new Action<bool>(OnShowMouseCursor));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnQuickHackAllSkillChange, (Action)OnAllSkillChange);
		EventSystem.Instance.Remove(EEventName.OnQuickHackSelectSkillChange, (Action)OnSelectSkillChange);
		EventSystem.Instance.Remove(EEventName.OnQuickHackDurationLimitChange, (Delegate)new Action<double, double>(UpdateDurationLimit));
		EventSystem.Instance.Remove(EEventName.OnQuickHackCurrentRamChange, (Action)OnCurrentRamChange);
		EventSystem.Instance.Remove(EEventName.OnQuickHackMaxRamChange, (Action)OnMxRamChange);
		UiProhibitFightInputCenter.Instance.UnRegisterExtraRefreshData(ViewInfo.Name);
		InputDistributeController.Instance.RefreshInputTag();
		RefreshInput(enable: false);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		UpdateKeyItem();
	}

	private void UpdateDurationLimit(double remainTime, double totalTime)
	{
		double num = MathUtils.Instance.Clamp(remainTime, 0.0, totalTime);
		double num2 = num / totalTime;
		double num3 = MathUtils.Instance.Clamp(num * 0.0010000000474974513, 0.0, TimeUtil.Instance.Minute);
		int num4 = (int)Math.Floor(num3);
		int num5 = (int)Math.Floor((num3 - (double)num4) * 100.0);
		string text = num4.ToString().PadLeft(2, '0');
		string text2 = num5.ToString().PadLeft(2, '0');
		GetSprite(GetUiComponentType(EQuickHackUiType.DurationLimitBarSprite)).SetFillAmount((float)num2);
		LguiUtil.Instance.SetLocalTextNew(GetText(GetUiComponentType(EQuickHackUiType.DurationLimitText)), "QuickHack_Desc_2", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text, text2 }));
	}

	protected virtual bool UseCurrentSkill()
	{
		QuickHackModel instance = QuickHackModel.Instance;
		List<QuickHackSkillInstance> currentSkillList = instance.CurrentSkillList;
		QuickHackSkillInstance currentSelectSkill = instance.CurrentSelectSkill;
		if (currentSelectSkill == null || currentSkillList == null)
		{
			return false;
		}
		int num = currentSkillList.IndexOf(currentSelectSkill);
		if (num < 0)
		{
			return false;
		}
		if (!currentSelectSkill.GetSkillCanUseInfo().IsSuccess)
		{
			SkillPanel?.GetItem(num)?.PlayDisableSequence();
			return false;
		}
		if (QuickHackController.Instance.UseCurrentSkill())
		{
			SkillPanel?.GetItem(num)?.PlayUseSkillSequence();
			return true;
		}
		return false;
	}

	protected abstract void RefreshInput(bool enable);

	protected virtual bool CanRespondToPlayerInput()
	{
		return true;
	}

	protected abstract int GetUiComponentType(EQuickHackUiType uiType);

	protected abstract List<UUIItem> GetSkillItems();

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		RamBar?.Clear();
		RamBar = null;
		SkillPanel = null;
		SkillPanelAnim = null;
	}

	protected override void OnTick(float delta)
	{
		QuickHackController.Instance.UpdateLockTarget(delta);
		UpdateLockTarget();
		UpdateUploadTime();
		RamBar?.TickRamBar(delta);
	}

	private void OnCurrentRamChange()
	{
		QuickHackRamManager? ramManager = QuickHackModel.Instance.RamManager;
		int currentRam = (int)Math.Floor(ramManager?.GetCurrentRam() ?? 0f);
		int maxRam = (int)Math.Floor(ramManager?.GetMaxRam() ?? 0f);
		RefreshRam(currentRam, maxRam, playReduceAnim: true);
	}

	private void OnMxRamChange()
	{
		QuickHackRamManager? ramManager = QuickHackModel.Instance.RamManager;
		int currentRam = (int)Math.Floor(ramManager?.GetCurrentRam() ?? 0f);
		int maxRam = (int)Math.Floor(ramManager?.GetMaxRam() ?? 0f);
		RefreshRam(currentRam, maxRam);
	}

	private void RefreshRam(int currentRam, int maxRam, bool playReduceAnim = false)
	{
		RamBar?.RefreshRam(currentRam, maxRam, playReduceAnim);
		LguiUtil.Instance.SetLocalTextNew(GetText(GetUiComponentType(EQuickHackUiType.RamTitleText)), "QuickHack_Desc_1", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentRam, maxRam }));
	}

	private void UpdateLockTarget()
	{
		EntityHandle closestOnScreenTarget = QuickHackController.Instance.GetClosestOnScreenTarget();
		bool flag = closestOnScreenTarget != null;
		if (flag != HasTarget)
		{
			HasTarget = flag;
			if (flag)
			{
				SequencePlayer.StopSequenceByKey("CheckOut");
				SequencePlayer.PlaySequencePurely("CheckIn");
			}
			else
			{
				SequencePlayer.StopSequenceByKey("CheckIn");
				SequencePlayer.PlaySequencePurely("CheckOut");
			}
		}
		if (TargetItem == null)
		{
			return;
		}
		if (!ShouldShowTargetItem() || !flag)
		{
			TargetItemEntityId = 0;
			TargetItem.SetActive(visibility: false);
			return;
		}
		int id = closestOnScreenTarget.Id;
		if (id == TargetItemEntityId)
		{
			return;
		}
		TargetItemEntityId = id;
		CreatureDataComponent component = ((Entity)closestOnScreenTarget.Entity).GetComponent<CreatureDataComponent>();
		string entityTidName = component.GetEntityTidName();
		if (entityTidName == null)
		{
			TargetItem.SetActive(visibility: false);
			return;
		}
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(entityTidName);
		if (StringUtils.IsBlank(configTextByKey))
		{
			TargetItem.SetActive(visibility: false);
			return;
		}
		MonsterComponent? monsterComponent = component.GetMonsterComponent();
		object obj;
		if (monsterComponent == null)
		{
			obj = null;
		}
		else
		{
			IBossStateViewConfig bossViewConfig = monsterComponent.BossViewConfig;
			obj = ((bossViewConfig != null) ? bossViewConfig.TidBossSubTitle : null);
		}
		string text = (string)obj;
		string title = ((text != null) ? (configTextByKey + PublicUtil.Instance.GetConfigTextByKey(text)) : configTextByKey);
		TargetItem.SetActive(visibility: true);
		TargetItem.RefreshTitle(title);
	}

	protected virtual bool ShouldShowTargetItem()
	{
		return true;
	}

	private void UpdateUploadTime()
	{
		int uploadTime = GetUploadTime();
		if (uploadTime != CurrentUploadTime)
		{
			CurrentUploadTime = uploadTime;
			bool flag = uploadTime > 0;
			if (HasUploadTimeInfo != flag)
			{
				HasUploadTimeInfo = flag;
				UpdateInfoLine();
			}
			UUIText text = GetText(GetUiComponentType(EQuickHackUiType.InfoUploadText));
			((UUIItem)text).SetUIActive(flag);
			if (flag)
			{
				LguiUtil.Instance.SetLocalTextNew(text, "QuickHack_SkillMessage_2", new _003C_003Ez__ReadOnlySingleElementList<object>(((float)uploadTime * 0.001f).ToString("F1")));
			}
		}
	}

	private int GetUploadTime()
	{
		IQuickHackLockTargetInfo quickHackLockTargetInfo = QuickHackModel.Instance.TargetSelector?.GetLockTargetInfo();
		if (quickHackLockTargetInfo == null || !quickHackLockTargetInfo.HackType.HasValue)
		{
			return 0;
		}
		using (IEnumerator<EntityHandle> enumerator = quickHackLockTargetInfo.Targets.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				WorldEntity? entity = enumerator.Current.Entity;
				return ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<SceneItemQuickHackComponent>()?.GetUploadTime()).GetValueOrDefault();
			}
		}
		return 0;
	}

	private void OnAllSkillChange()
	{
		UpdateSkillInfo(allSkillChange: true);
	}

	private void OnSelectSkillChange()
	{
		UpdateSkillInfo(allSkillChange: false);
	}

	private void UpdateSkillInfo(bool allSkillChange, bool isInit = false)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		RefreshSelectRam();
		QuickHackModel instance = QuickHackModel.Instance;
		List<QuickHackSkillInstance> currentSkillList = instance.CurrentSkillList;
		QuickHackSkillInstance currentSelectSkill = instance.CurrentSelectSkill;
		if (SkillPanel == null || currentSkillList == null || (currentSkillList != null && currentSkillList.Count == 0) || currentSelectSkill == null)
		{
			CurrentSkill?.UnRegisterOnCheckSkillCanUse(OnCheckCurrentSkillCanUse);
			CurrentSkill = null;
			RefreshSkillPanelVisible(visible: false, isInit);
			return;
		}
		if (allSkillChange)
		{
			SkillPanel.RefreshByData(currentSkillList);
			RefreshSkillPanelVisible(visible: true, isInit);
		}
		CurrentSkill?.UnRegisterOnCheckSkillCanUse(OnCheckCurrentSkillCanUse);
		CurrentSkill = currentSelectSkill;
		UpdateCurrentSkillCanUse(currentSelectSkill.GetSkillCanUseInfo());
		currentSelectSkill.RegisterOnCheckSkillCanUse(OnCheckCurrentSkillCanUse);
		int num = currentSkillList.IndexOf(currentSelectSkill);
		if (num >= 0)
		{
			SkillPanel.Select(num);
		}
		QuickHackSkill config = currentSelectSkill.GetConfig();
		LguiUtil.Instance.SetLocalTextNew(GetText(GetUiComponentType(EQuickHackUiType.InfoTitleText)), config.SkillName);
		LguiUtil.Instance.SetLocalTextNew(GetText(GetUiComponentType(EQuickHackUiType.InfoTagText)), config.SkillTag);
		LguiUtil.Instance.SetLocalTextNew(GetText(GetUiComponentType(EQuickHackUiType.InfoDescText)), config.SkillDescribe);
		int duration = config.Duration;
		bool flag = duration > 0;
		if (HasDurationInfo != flag)
		{
			HasDurationInfo = flag;
			UpdateInfoLine();
		}
		UUIText text = GetText(GetUiComponentType(EQuickHackUiType.InfoDurationText));
		((UUIItem)text).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "QuickHack_SkillMessage_1", new _003C_003Ez__ReadOnlySingleElementList<object>(((float)duration * 0.001f).ToString("F1")));
		}
	}

	private void UpdateInfoLine()
	{
		if (HasUploadTimeInfo || HasDurationInfo)
		{
			GetItem(GetUiComponentType(EQuickHackUiType.InfoLineItem)).SetUIActive(true);
		}
		else
		{
			GetItem(GetUiComponentType(EQuickHackUiType.InfoLineItem)).SetUIActive(false);
		}
	}

	private void RefreshSkillPanelVisible(bool visible, bool isInit = false)
	{
		if (!isInit && visible == SkillPanelVisible && !visible)
		{
			return;
		}
		SkillPanelVisible = visible;
		if (visible)
		{
			SequencePlayer.StopSequenceByKey("Close01", needEvent: false, toLastFrame: true);
			SequencePlayer.StopSequenceByKey("Start02", needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely("Start02");
			return;
		}
		SequencePlayer.StopSequenceByKey("Start02");
		SequencePlayer.PlaySequencePurely("Close01");
		if (isInit)
		{
			SequencePlayer.StopSequenceByKey("Close01", needEvent: false, toLastFrame: true);
		}
	}

	protected abstract string GetSelectSkillAudioPath();

	public bool CheckCondition()
	{
		if (InputManager.Instance.IsShowMouseCursor() && Info.Instance.IsInKeyBoard())
		{
			return false;
		}
		return true;
	}

	public string[] GetDistributeTags()
	{
		return GetInputDistributeTags();
	}

	protected virtual string[] GetInputDistributeTags()
	{
		return new string[3] { "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" };
	}

	private void OnCheckCurrentSkillCanUse(QuickHackSkillConditionResult canUseInfo)
	{
		UpdateCurrentSkillCanUse(canUseInfo);
		RefreshSelectRam();
	}

	private void UpdateCurrentSkillCanUse(QuickHackSkillConditionResult canUseInfo)
	{
		bool isSuccess = canUseInfo.IsSuccess;
		bool flag = !isSuccess;
		GetItem(GetUiComponentType(EQuickHackUiType.TipItem)).SetUIActive(flag);
		if (flag)
		{
			string failTextIdByCondition = QuickHackUtil.GetFailTextIdByCondition(canUseInfo.FailConditionType);
			LguiUtil.Instance.SetLocalTextNew(GetText(GetUiComponentType(EQuickHackUiType.TipText)), failTextIdByCondition);
		}
		OnUpdateCurrentSkillCanUse(isSuccess);
	}

	protected virtual void OnUpdateCurrentSkillCanUse(bool canUse)
	{
	}

	private void RefreshSelectRam()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (RamBar == null)
		{
			return;
		}
		QuickHackSkillInstance currentSelectSkill = QuickHackModel.Instance.CurrentSelectSkill;
		if (currentSelectSkill == null)
		{
			RamBar.SelectRam(0);
			return;
		}
		QuickHackSkillConditionResult skillCanUseInfo = currentSelectSkill.GetSkillCanUseInfo();
		QuickHackRamBar? ramBar = RamBar;
		int value;
		if (!skillCanUseInfo.IsSuccess)
		{
			value = 0;
		}
		else
		{
			QuickHackSkill config = currentSelectSkill.GetConfig();
			value = config.RamCost;
		}
		ramBar.SelectRam(value);
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		UUIInturnAnimController? skillPanelAnim = SkillPanelAnim;
		if (skillPanelAnim != null && ((UnrealObject)skillPanelAnim).IsValid() && eventName == "Sequence_Start")
		{
			SkillPanelAnim.Play("", -1, false);
		}
	}

	protected void OnShowMouseCursor(bool value)
	{
		UpdateKeyItem();
	}

	protected void UpdateKeyItem()
	{
		GetItem(GetUiComponentType(EQuickHackUiType.UseSkillKeyItem)).SetUIActive(Info.Instance.IsInKeyBoard() && !InputManager.Instance.IsShowMouseCursor());
	}
}
