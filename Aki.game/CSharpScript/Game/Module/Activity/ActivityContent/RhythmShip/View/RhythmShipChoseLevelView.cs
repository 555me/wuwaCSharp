using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipChoseLevelView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipChoseLevelView _003C_003E4__this;

		private RhythmShipChoseLevelItem _003Clevel1Item_003E5__2;

		private RhythmShipChoseLevelItem _003Clevel2Item_003E5__3;

		private RhythmShipChoseLevelItem _003Clevel3Item_003E5__4;

		private RhythmShipChoseLevelItem _003Clevel4Item_003E5__5;

		private RhythmShipChoseLevelItem _003Clevel5Item_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipChoseLevelView rhythmShipChoseLevelView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02d0;
					}
					UUIItem item = rhythmShipChoseLevelView.GetItem(0);
					rhythmShipChoseLevelView.CaptionItem = new PopupCaptionItem();
					val2 = rhythmShipChoseLevelView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				rhythmShipChoseLevelView.CaptionItem.SetCloseCallBack(rhythmShipChoseLevelView.OnClickCloseBtn);
				List<UniTask> list = new List<UniTask>();
				_003Clevel1Item_003E5__2 = new RhythmShipChoseLevelItem();
				list.Add(_003Clevel1Item_003E5__2.CreateByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(19)).GetOwner()));
				_003Clevel2Item_003E5__3 = new RhythmShipChoseLevelItem();
				list.Add(_003Clevel2Item_003E5__3.CreateByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(20)).GetOwner()));
				_003Clevel3Item_003E5__4 = new RhythmShipChoseLevelItem();
				list.Add(_003Clevel3Item_003E5__4.CreateByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(21)).GetOwner()));
				_003Clevel4Item_003E5__5 = new RhythmShipChoseLevelItem();
				list.Add(_003Clevel4Item_003E5__5.CreateByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(22)).GetOwner()));
				_003Clevel5Item_003E5__6 = new RhythmShipChoseLevelItem();
				list.Add(_003Clevel5Item_003E5__6.CreateByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(23)).GetOwner()));
				rhythmShipChoseLevelView.RhythmShipChoseLevelItemMap[1] = _003Clevel1Item_003E5__2;
				rhythmShipChoseLevelView.RhythmShipChoseLevelItemMap[2] = _003Clevel2Item_003E5__3;
				rhythmShipChoseLevelView.RhythmShipChoseLevelItemMap[3] = _003Clevel3Item_003E5__4;
				rhythmShipChoseLevelView.RhythmShipChoseLevelItemMap[4] = _003Clevel4Item_003E5__5;
				rhythmShipChoseLevelView.RhythmShipChoseLevelItemMap[5] = _003Clevel5Item_003E5__6;
				RhythmShipChoseLevelItem rhythmShipChoseLevelItem = new RhythmShipChoseLevelItem();
				list.Add(rhythmShipChoseLevelItem.CreateByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(28)).GetOwner()));
				rhythmShipChoseLevelView.RhythmShipChoseLevelDetailItem = rhythmShipChoseLevelItem;
				rhythmShipChoseLevelView.LevelDetailPanel = new RhythmShipLevelDetailPanel();
				list.Add(rhythmShipChoseLevelView.LevelDetailPanel.CreateByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(16)).GetOwner()));
				rhythmShipChoseLevelView.RhythmShipLinkageItem = new RhythmShipLinkageBtnItem();
				list.Add(rhythmShipChoseLevelView.RhythmShipLinkageItem.CreateThenShowByActorAsync(((UActorComponent)rhythmShipChoseLevelView.GetItem(13)).GetOwner()));
				list.Add(RhythmShipController.Instance.RhythmMainLineInfoRequest());
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_02d0;
				IL_02d0:
				val.GetResult();
				AActor? rootActor = _003Clevel1Item_003E5__2.GetRootActor();
				((AUIBaseActor)((rootActor is AUIBaseActor) ? rootActor : null)).OnSequencePlayEvent.Bind((Action<string, string>)rhythmShipChoseLevelView.SequenceEvent);
				AActor? rootActor2 = _003Clevel2Item_003E5__3.GetRootActor();
				((AUIBaseActor)((rootActor2 is AUIBaseActor) ? rootActor2 : null)).OnSequencePlayEvent.Bind((Action<string, string>)rhythmShipChoseLevelView.SequenceEvent);
				AActor? rootActor3 = _003Clevel3Item_003E5__4.GetRootActor();
				((AUIBaseActor)((rootActor3 is AUIBaseActor) ? rootActor3 : null)).OnSequencePlayEvent.Bind((Action<string, string>)rhythmShipChoseLevelView.SequenceEvent);
				AActor? rootActor4 = _003Clevel4Item_003E5__5.GetRootActor();
				((AUIBaseActor)((rootActor4 is AUIBaseActor) ? rootActor4 : null)).OnSequencePlayEvent.Bind((Action<string, string>)rhythmShipChoseLevelView.SequenceEvent);
				AActor? rootActor5 = _003Clevel5Item_003E5__6.GetRootActor();
				((AUIBaseActor)((rootActor5 is AUIBaseActor) ? rootActor5 : null)).OnSequencePlayEvent.Bind((Action<string, string>)rhythmShipChoseLevelView.SequenceEvent);
				_003Clevel1Item_003E5__2.OnClickToggleCallBack = rhythmShipChoseLevelView.OnClickLevelItem;
				_003Clevel2Item_003E5__3.OnClickToggleCallBack = rhythmShipChoseLevelView.OnClickLevelItem;
				_003Clevel3Item_003E5__4.OnClickToggleCallBack = rhythmShipChoseLevelView.OnClickLevelItem;
				_003Clevel4Item_003E5__5.OnClickToggleCallBack = rhythmShipChoseLevelView.OnClickLevelItem;
				_003Clevel5Item_003E5__6.OnClickToggleCallBack = rhythmShipChoseLevelView.OnClickLevelItem;
				rhythmShipChoseLevelView.RhythmShipLinkageItem.OnClickLinkageBtnCallBack = rhythmShipChoseLevelView.OnClickLinkageBtn;
				rhythmShipChoseLevelView.StartLevelSequencePlayer = new LevelSequencePlayer(rhythmShipChoseLevelView.RootItem);
				rhythmShipChoseLevelView.SwitchLevelSequencePlayer = new LevelSequencePlayer(rhythmShipChoseLevelView.RootItem);
				rhythmShipChoseLevelView.TipsLevelSequencePlayer = new LevelSequencePlayer(rhythmShipChoseLevelView.RootItem);
				rhythmShipChoseLevelView.BgMaskLevelSequencePlayer = new LevelSequencePlayer(rhythmShipChoseLevelView.GetItem(34));
				rhythmShipChoseLevelView.BgMaskLevelSequencePlayer?.BindSequenceCloseEvent(rhythmShipChoseLevelView.BgMaskLevelSequencePlayerEnd);
				rhythmShipChoseLevelView.SwitchLevelSequencePlayer?.BindSequenceCloseEvent(rhythmShipChoseLevelView.SwitchSequenceEnd);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Clevel1Item_003E5__2 = null;
				_003Clevel2Item_003E5__3 = null;
				_003Clevel3Item_003E5__4 = null;
				_003Clevel4Item_003E5__5 = null;
				_003Clevel5Item_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Clevel1Item_003E5__2 = null;
			_003Clevel2Item_003E5__3 = null;
			_003Clevel3Item_003E5__4 = null;
			_003Clevel4Item_003E5__5 = null;
			_003Clevel5Item_003E5__6 = null;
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

	private PopupCaptionItem? CaptionItem;

	private ERhythmShipPlanetType CurrentShowType = ERhythmShipPlanetType.Normal;

	private List<int> PlanetList = new List<int>();

	private List<int> LevelList = new List<int>();

	private int CurrentShowPlanetIndex;

	private int CurrentShowDetailLevel;

	private LevelSequencePlayer? StartLevelSequencePlayer;

	private LevelSequencePlayer? SwitchLevelSequencePlayer;

	private LevelSequencePlayer? TipsLevelSequencePlayer;

	private LevelSequencePlayer? BgMaskLevelSequencePlayer;

	private readonly Dictionary<int, RhythmShipChoseLevelItem> RhythmShipChoseLevelItemMap = new Dictionary<int, RhythmShipChoseLevelItem>();

	private RhythmShipChoseLevelItem? RhythmShipChoseLevelDetailItem;

	private RhythmShipLevelDetailPanel? LevelDetailPanel;

	private RhythmShipLinkageBtnItem? RhythmShipLinkageItem;

	private float RefreshTime;

	private bool DoNotPlayStartSequence = true;

	private double NextCanClickTime;

	private bool HandleOpenQuickSelectLevelView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIDraggableComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem)),
			(30, typeof(UUIItem)),
			(31, typeof(UUIItem)),
			(32, typeof(UUIItem)),
			(33, typeof(UUIItem)),
			(34, typeof(UUIItem)),
			(35, typeof(UUIItem)),
			(36, typeof(UUINiagara)),
			(37, typeof(UUITexture)),
			(38, typeof(UUIItem)),
			(39, typeof(UUIItem)),
			(40, typeof(UUIButtonComponent)),
			(41, typeof(UUIButtonComponent)),
			(42, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickKeyBindingsBtn)),
			(4, new Action(OnClickLeftBtn)),
			(5, new Action(OnClickRightBtn)),
			(11, new Action(OnClickTaskBtn)),
			(8, new Action(OnClickLimitTaskBtn)),
			(15, new Action(OnClickFastTravelBtn)),
			(40, new Action(OnClickLevelDetailLeftBtn)),
			(41, new Action(OnClickLevelDetailRightBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRhythmShipJumpLevel, (Delegate)new Action<int, int, int>(OnRhythmShipJumpLevel));
		EventSystem.Instance.Add(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRhythmShipJumpLevel, (Delegate)new Action<int, int, int>(OnRhythmShipJumpLevel));
		EventSystem.Instance.Remove(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	protected override void OnStart()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		PlayMainViewMusic();
		IRhythmShipChoseLevelViewData rhythmShipChoseLevelViewData = OpenParam as IRhythmShipChoseLevelViewData;
		CurrentShowType = rhythmShipChoseLevelViewData.OpenShowType;
		if (CurrentShowType == ERhythmShipPlanetType.MainLine)
		{
			GetItem(38).SetUIActive(false);
			GetItem(13).SetUIActive(false);
			((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(false);
			GetItem(42).SetUIActive(false);
			RhythmShipLinkageItem.GetRootItem().SetUIActive(false);
		}
		PlanetList = RhythmShipConfig.Instance.GetRhythmShipPlanetIdListByType((int)CurrentShowType, RhythmShipModel.Instance.ActivityId);
		LevelDetailPanel?.SetUiActive(visibility: false);
		RefreshView(rhythmShipChoseLevelViewData.PlanetId);
		RefreshBgItem();
		RefreshTimeText();
		RefreshLinkageRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		StopLastMusic();
	}

	protected override void OnBeforeShow()
	{
		GetText(12).SetText(RhythmShipModel.Instance.GetTaskProgressString(0), true);
		GetText(9).SetText(RhythmShipModel.Instance.GetTaskProgressString(1), true);
		RedDotController.Instance.BindRedDot(ERedDotName.RhythmShipTask, GetItem(31));
		RedDotController.Instance.BindRedDot(ERedDotName.RhythmShipTimeLimitTask, GetItem(30));
		foreach (KeyValuePair<int, RhythmShipChoseLevelItem> item in RhythmShipChoseLevelItemMap)
		{
			item.Value.SetToggleSelect(isSelect: false);
		}
	}

	private void PlayMainViewMusic()
	{
		RhythmShipController.Instance.PlayLoopAudioEvent("play_ui_jiezoufeichuan_interface");
	}

	private void StopLastMusic()
	{
		RhythmShipController.Instance.StopLoopAudioEvent();
	}

	protected override void OnAfterPlayStartSequence()
	{
		IRhythmShipChoseLevelViewData rhythmShipChoseLevelViewData = OpenParam as IRhythmShipChoseLevelViewData;
		if (rhythmShipChoseLevelViewData.LevelId.HasValue && rhythmShipChoseLevelViewData.SubLevelId.HasValue)
		{
			OnClickLevelItem(rhythmShipChoseLevelViewData.LevelId.Value, rhythmShipChoseLevelViewData.SubLevelId.Value);
		}
	}

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RhythmShipTask, GetItem(31));
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RhythmShipTimeLimitTask, GetItem(30));
	}

	protected override void OnTick(float delta)
	{
		if (RefreshTime > 500f)
		{
			RefreshTimeText();
			RefreshTime = 0f;
		}
		RefreshTime += delta;
	}

	private void RefreshTimeText()
	{
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData != null)
		{
			bool uIActive = activityData.CheckIfInLimitTime();
			GetItem(39).SetUIActive(uIActive);
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(activityData.EndRewardTime, "{0}");
			GetText(10).SetText(remainTimeText ?? "", true);
		}
	}

	private void RefreshLevelItem()
	{
		List<int> rhythmShipLevelIdListByPlanet = RhythmShipConfig.Instance.GetRhythmShipLevelIdListByPlanet(PlanetList[CurrentShowPlanetIndex]);
		LevelList = rhythmShipLevelIdListByPlanet ?? new List<int>();
		if (rhythmShipLevelIdListByPlanet == null)
		{
			return;
		}
		int count = rhythmShipLevelIdListByPlanet.Count;
		if (!RhythmShipChoseLevelViewDefine.rhythmShipLevelItemShow.TryGetValue(count, out List<int> value))
		{
			return;
		}
		for (int i = 0; i < rhythmShipLevelIdListByPlanet.Count; i++)
		{
			int key = value[i];
			RhythmShipChoseLevelItemMap.TryGetValue(key, out RhythmShipChoseLevelItem value2);
			value2?.RefreshItem(rhythmShipLevelIdListByPlanet[i], playTinyAni: false);
		}
		foreach (KeyValuePair<int, RhythmShipChoseLevelItem> item in RhythmShipChoseLevelItemMap)
		{
			int key2 = item.Key;
			RhythmShipChoseLevelItem value3 = item.Value;
			if (value3 != null)
			{
				UUIItem parentAsUIItem = value3.GetRootItem().GetParentAsUIItem();
				if (parentAsUIItem != null)
				{
					parentAsUIItem.SetUIActive(value.Contains(key2));
				}
			}
		}
	}

	private void RefreshNextBgView()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		int id = PlanetList[CurrentShowPlanetIndex];
		Nullable rhythmShipPlanetById = RhythmShipConfig.Instance.GetRhythmShipPlanetById(id);
		if (!rhythmShipPlanetById.HasValue)
		{
			return;
		}
		RhythmShipConfig instance = RhythmShipConfig.Instance;
		RhythmShipPlanet value = rhythmShipPlanetById.Value;
		Nullable rhythmShipBgById = instance.GetRhythmShipBgById(value.BgId);
		if (!rhythmShipBgById.HasValue)
		{
			return;
		}
		GetItem(35).SetUIActive(true);
		UUIItem? item = GetItem(35);
		RhythmBg value2 = rhythmShipBgById.Value;
		item.SetColor(FColor.FromHex(value2.BgItemColor));
		SwitchLevelSequencePlayer?.StopCurrentSequence();
		SwitchLevelSequencePlayer?.PlayLevelSequenceByName("Sle");
		value2 = rhythmShipBgById.Value;
		if (StringUtils.IsEmpty(value2.BgMaskItemColor))
		{
			if (GetItem(34).IsUIActiveSelf())
			{
				BgMaskLevelSequencePlayer?.PlayLevelSequenceByName("Out");
			}
		}
		else
		{
			GetItem(34).SetUIActive(true);
			UUIItem? item2 = GetItem(34);
			value2 = rhythmShipBgById.Value;
			item2.SetColor(FColor.FromHex(value2.BgMaskItemColor));
			BgMaskLevelSequencePlayer?.PlayLevelSequenceByName("In");
		}
	}

	private void RefreshView(int? targetPlanet = null)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		if (targetPlanet.HasValue)
		{
			CurrentShowPlanetIndex = PlanetList.IndexOf(targetPlanet.Value);
		}
		int num = PlanetList[CurrentShowPlanetIndex];
		Nullable rhythmShipPlanetById = RhythmShipConfig.Instance.GetRhythmShipPlanetById(num);
		if (!rhythmShipPlanetById.HasValue)
		{
			return;
		}
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData != null)
		{
			RhythmRedDotPb? redDotInfo = activityData.RedDotInfo;
			if (redDotInfo == null || !redDotInfo.ReadPlanet.Contains(num))
			{
				RhythmShipController.Instance.RhythmSetRedDotRequest(new List<int> { num });
			}
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		RhythmShipPlanet value = rhythmShipPlanetById.Value;
		instance.SetLocalTextNew(text, value.Name);
		bool flag = CurrentShowType == ERhythmShipPlanetType.Linkage;
		GetItem(24).SetUIActive(flag);
		RhythmShipLinkageItem.RefreshItem(!flag);
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(CurrentShowType == ERhythmShipPlanetType.Normal);
		GetItem(2).SetUIActive(CurrentShowType != ERhythmShipPlanetType.Linkage);
		((UUIItem)GetText(3)).SetUIActive(!flag);
		RefreshLevelItem();
		RefreshLeftAndRightBtnActive();
		RhythmShipConfig instance2 = RhythmShipConfig.Instance;
		value = rhythmShipPlanetById.Value;
		Nullable rhythmShipBgById = instance2.GetRhythmShipBgById(value.BgId);
		if (rhythmShipBgById.HasValue && !DoNotPlayStartSequence)
		{
			LevelSequencePlayer? startLevelSequencePlayer = StartLevelSequencePlayer;
			if (startLevelSequencePlayer != null)
			{
				RhythmBg value2 = rhythmShipBgById.Value;
				startLevelSequencePlayer.PlayLevelSequenceByName(value2.StartLevelSequence);
			}
			DoNotPlayStartSequence = true;
		}
	}

	private void RefreshBgItem()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		int id = PlanetList[CurrentShowPlanetIndex];
		Nullable rhythmShipPlanetById = RhythmShipConfig.Instance.GetRhythmShipPlanetById(id);
		if (!rhythmShipPlanetById.HasValue)
		{
			return;
		}
		RhythmShipConfig instance = RhythmShipConfig.Instance;
		RhythmShipPlanet value = rhythmShipPlanetById.Value;
		Nullable rhythmShipBgById = instance.GetRhythmShipBgById(value.BgId);
		if (rhythmShipBgById.HasValue)
		{
			UUIItem? item = GetItem(17);
			RhythmBg value2 = rhythmShipBgById.Value;
			item.SetColor(FColor.FromHex(value2.BgItemColor));
			GetItem(35).SetUIActive(false);
			value2 = rhythmShipBgById.Value;
			if (StringUtils.IsEmpty(value2.BgMaskItemColor))
			{
				GetItem(34).SetUIActive(false);
			}
			else
			{
				GetItem(34).SetUIActive(true);
				UUIItem? item2 = GetItem(34);
				value2 = rhythmShipBgById.Value;
				item2.SetColor(FColor.FromHex(value2.BgMaskItemColor));
			}
			ResourceSystem instance2 = ResourceSystem.Instance;
			value2 = rhythmShipBgById.Value;
			instance2.LoadAsync<UMaterialInterface>(value2.GlowItemMaterial, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
			{
				((UUIBatchGeometryRenderable)GetTexture(37)).SetCustomUIMaterial(material);
			}), (EResourceLoadPriority)102, MemoryTag);
			value2 = rhythmShipBgById.Value;
			SetTextureByPath(value2.GlowItemTexture, GetTexture(37));
			value2 = rhythmShipBgById.Value;
			FColor val = FColor.FromHex(value2.NiaSphereParWhiteColor);
			GetUiNiagara(36).ColorParameter.Get("Color_01").Constant = FLinearColor.FromSRGBColor(ref val);
		}
	}

	private void RefreshLeftAndRightBtnActive()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurrentShowPlanetIndex < PlanetList.Count - 1;
		bool flag2 = CurrentShowPlanetIndex > 0;
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(flag2);
		if (flag2)
		{
			bool planetRedDotActive = RhythmShipModel.Instance.GetPlanetRedDotActive(PlanetList[CurrentShowPlanetIndex - 1]);
			GetItem(32).SetUIActive(planetRedDotActive);
		}
		if (flag)
		{
			bool planetRedDotActive2 = RhythmShipModel.Instance.GetPlanetRedDotActive(PlanetList[CurrentShowPlanetIndex + 1]);
			GetItem(33).SetUIActive(planetRedDotActive2);
		}
	}

	private void OnClickKeyBindingsBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipSetView);
	}

	private void OnClickLeftBtn()
	{
		CurrentShowPlanetIndex--;
		RefreshNextBgView();
		RefreshView();
	}

	private void OnClickRightBtn()
	{
		CurrentShowPlanetIndex++;
		RefreshNextBgView();
		RefreshView();
	}

	private void OnClickLevelDetailLeftBtn()
	{
		int num = LevelList.IndexOf(CurrentShowDetailLevel);
		int levelId = LevelList[num - 1];
		RefreshPanelOnLevelDetailBtnClick(levelId);
	}

	private void OnClickLevelDetailRightBtn()
	{
		int num = LevelList.IndexOf(CurrentShowDetailLevel);
		int levelId = LevelList[num + 1];
		RefreshPanelOnLevelDetailBtnClick(levelId);
	}

	private void RefreshPanelOnLevelDetailBtnClick(int levelId)
	{
		LevelDetailPanel?.RefreshPanelByLevelId(levelId);
		LevelDetailPanel?.SetUiActive(visibility: true);
		CurrentShowDetailLevel = levelId;
		RefreshDetailLevel();
		RefreshLevelDetailBtn();
	}

	private void OnClickTaskBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipTaskView);
	}

	private void OnClickLimitTaskBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipLimitTaskView);
	}

	private void OnClickLinkageBtn()
	{
		if (!(TimeUtil.Instance.GetServerTime() < NextCanClickTime))
		{
			NextCanClickTime = TimeUtil.Instance.GetServerTime() + 1.0;
			DoNotPlayStartSequence = false;
			if (CurrentShowType != ERhythmShipPlanetType.Linkage)
			{
				CurrentShowType = ERhythmShipPlanetType.Linkage;
			}
			else
			{
				CurrentShowType = ERhythmShipPlanetType.Normal;
			}
			PlanetList = RhythmShipConfig.Instance.GetRhythmShipPlanetIdListByType((int)CurrentShowType, RhythmShipModel.Instance.ActivityId);
			CurrentShowPlanetIndex = 0;
			RefreshView();
			RefreshBgItem();
			RefreshLinkageRedDot();
		}
	}

	private void OnClickFastTravelBtn()
	{
		RhythmShipQuickSelectLevelViewData param = new RhythmShipQuickSelectLevelViewData
		{
			OpenShowType = CurrentShowType
		};
		UiManager.Instance.OpenView(EUiViewName.RhythmShipQuickSelectLevelView, param);
	}

	private void OnClickLevelItem(int levelId)
	{
		OnClickLevelItem(levelId, null);
	}

	private void OnClickLevelItem(int levelId, int? subLevelId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (LevelPreQuestHandle(levelId))
		{
			LevelDetailPanel?.RefreshPanelByLevelId(levelId, subLevelId);
			LevelDetailPanel?.SetUiActive(visibility: true);
			TipsLevelSequencePlayer?.PlayLevelSequenceByName("TipStart");
			((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(false);
			CurrentShowDetailLevel = levelId;
			GetItem(18).SetUIActive(false);
			GetItem(25).SetUIActive(true);
			RefreshDetailLevel();
		}
	}

	private bool LevelPreQuestHandle(int levelId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!RhythmShipModel.Instance.GetLevelPreQuestFinish(levelId))
		{
			if (RhythmShipModel.Instance.GetIsInRhythmShipLevel())
			{
				RhythmShipModel.Instance.TrackLevelPreQuest(levelId);
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
				return false;
			}
			int levelUnFinishPreQuestId = RhythmShipModel.Instance.GetLevelUnFinishPreQuestId(levelId);
			UiManager.Instance.OpenView(EUiViewName.QuestView, levelUnFinishPreQuestId);
			return false;
		}
		return true;
	}

	private void OnRhythmShipJumpLevel(int showType, int planetId, int levelId)
	{
		CurrentShowType = (ERhythmShipPlanetType)showType;
		RefreshView(planetId);
		RefreshBgItem();
		if (!RhythmShipModel.Instance.GetLevelIsUnlock(levelId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(RhythmShipModel.Instance.GetLevelLockTips(levelId) ?? "RhythmShipLevelLockTips");
			return;
		}
		OnClickLevelItem(levelId);
		HandleOpenQuickSelectLevelView = true;
	}

	private void OnClickDetailPanelMask()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		LevelDetailPanel?.SetUiActive(visibility: false);
		PlayMainViewMusic();
		TipsLevelSequencePlayer?.PlayLevelSequenceByName("TipClose");
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(CurrentShowType == ERhythmShipPlanetType.Normal);
		CurrentShowDetailLevel = 0;
		GetItem(18).SetUIActive(true);
		GetItem(25).SetUIActive(false);
	}

	private void RefreshDetailLevel()
	{
		RhythmShipChoseLevelDetailItem?.SetToggleSelect(isSelect: true);
		RhythmShipChoseLevelDetailItem?.RefreshItem(CurrentShowDetailLevel, playTinyAni: true);
		foreach (KeyValuePair<int, RhythmShipChoseLevelItem> item in RhythmShipChoseLevelItemMap)
		{
			item.Value.SetToggleSelect(isSelect: false);
		}
		RefreshLevelDetailBtn();
	}

	private void RefreshLinkageRedDot()
	{
		if (CurrentShowType == ERhythmShipPlanetType.Normal)
		{
			GetItem(14).SetUIActive(RhythmShipModel.Instance.GetPlanetRedDotActive(5));
		}
		else
		{
			if (CurrentShowType != ERhythmShipPlanetType.Linkage)
			{
				return;
			}
			List<int> rhythmShipPlanetIdListByType = RhythmShipConfig.Instance.GetRhythmShipPlanetIdListByType(1, RhythmShipModel.Instance.ActivityId);
			bool uIActive = false;
			foreach (int item in rhythmShipPlanetIdListByType)
			{
				if (RhythmShipModel.Instance.GetPlanetRedDotActive(item))
				{
					uIActive = true;
					break;
				}
			}
			GetItem(14).SetUIActive(uIActive);
		}
	}

	private void OnRhythmShipRedDotRefresh(List<int>? planet, List<int>? subLevel, List<int>? role)
	{
		RefreshLinkageRedDot();
	}

	private void SequenceEvent(string seqName, string eventName)
	{
		if (RhythmShipChoseLevelViewDefine.rhythmShipLevelItemSequenceName.TryGetValue(LevelList.Count, out List<string> value))
		{
			int num = int.Parse(eventName[eventName.Length - 1].ToString());
			string text = value[num - 1];
			if (!StringUtils.IsEmpty(text))
			{
				RhythmShipChoseLevelItemMap.TryGetValue(num, out RhythmShipChoseLevelItem value2);
				value2?.LevelSequencePlayerPlay(text);
			}
		}
	}

	private void SwitchSequenceEnd(string seqName)
	{
		if (seqName == "Sle")
		{
			RefreshBgItem();
		}
	}

	private void BgMaskLevelSequencePlayerEnd(string seqName)
	{
		if (seqName == "Out")
		{
			GetItem(34).SetUIActive(false);
		}
	}

	private void OnClickCloseBtn()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (HandleOpenQuickSelectLevelView)
		{
			OnClickDetailPanelMask();
			OnClickFastTravelBtn();
			HandleOpenQuickSelectLevelView = false;
		}
		else if (CurrentShowDetailLevel == 0)
		{
			if (CurrentShowType == ERhythmShipPlanetType.Linkage)
			{
				OnClickLinkageBtn();
				return;
			}
			CloseMe();
			if (RhythmShipModel.Instance.GetIsInRhythmShipLevel())
			{
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
			}
		}
		else
		{
			OnClickDetailPanelMask();
		}
	}

	private void RefreshLevelDetailBtn()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentShowDetailLevel == 0)
		{
			UUIButtonComponent? button = GetButton(40);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			UUIButtonComponent? button2 = GetButton(41);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
			return;
		}
		int num = LevelList.IndexOf(CurrentShowDetailLevel);
		int num2 = num - 1;
		UUIButtonComponent? button3 = GetButton(40);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(num2 >= 0 && RhythmShipModel.Instance.GetLevelIsUnlock(LevelList[num2]));
		}
		int num3 = num + 1;
		UUIButtonComponent? button4 = GetButton(41);
		if (button4 != null)
		{
			((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(num3 < LevelList.Count && RhythmShipModel.Instance.GetLevelIsUnlock(LevelList[num3]));
		}
	}
}
