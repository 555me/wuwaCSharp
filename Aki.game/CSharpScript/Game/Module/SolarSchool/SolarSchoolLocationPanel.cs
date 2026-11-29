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

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLocationPanel : SolarSchoolChildViewBase
{
	private class EComponents
	{
		public const int ScorePanel = 0;

		public const int TogLayout = 1;

		public const int TogItem = 2;

		public const int PnlDoubleCheck = 3;

		public const int DoubleCheckRightItem = 4;

		public const int PnlDialogue = 5;

		public const int TxtDialogue = 6;

		public const int FavorPanel = 7;

		public const int DoubleCheckCenterItem = 8;

		public const int PnlCenterBtn = 9;

		public const int PnlTypeLineTwo = 10;

		public const int PnlTypeLineThree = 11;

		public const int TogGift = 12;

		public const int TogDating = 13;

		public const int TogSpecial = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolLocationPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolLocationPanel solarSchoolLocationPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolLocationPanel.ScorePanel = new SolarSchoolAttrPanel();
					solarSchoolLocationPanel.FavorPanel = new SolarSchoolFavorPanel();
					solarSchoolLocationPanel.DoubleCheckRight = new SolarSchoolDoubleCheckItem();
					solarSchoolLocationPanel.DoubleCheckCenter = new SolarSchoolDoubleCheckItem();
					solarSchoolLocationPanel.GiftTog = new SolarSchoolRoleTogItem
					{
						ClickCallback = solarSchoolLocationPanel.OnGiftClick
					};
					solarSchoolLocationPanel.DatingTog = new SolarSchoolRoleTogItem
					{
						ClickCallback = solarSchoolLocationPanel.OnDatingClick
					};
					solarSchoolLocationPanel.SpecialTog = new SolarSchoolRoleTogItem
					{
						ClickCallback = solarSchoolLocationPanel.OnSpecialClick
					};
					UniTask val = UniTask.WhenAll(new UniTask[7]
					{
						solarSchoolLocationPanel.ScorePanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLocationPanel.GetItem(0)).GetOwner()),
						solarSchoolLocationPanel.FavorPanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLocationPanel.GetItem(7)).GetOwner()),
						solarSchoolLocationPanel.DoubleCheckRight.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLocationPanel.GetItem(4)).GetOwner()),
						solarSchoolLocationPanel.DoubleCheckCenter.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLocationPanel.GetItem(8)).GetOwner()),
						solarSchoolLocationPanel.GiftTog.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLocationPanel.GetItem(12)).GetOwner()),
						solarSchoolLocationPanel.DatingTog.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLocationPanel.GetItem(13)).GetOwner()),
						solarSchoolLocationPanel.SpecialTog.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLocationPanel.GetItem(14)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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

	private SolarSchoolAttrPanel? ScorePanel;

	private SolarSchoolFavorPanel? FavorPanel;

	private SolarSchoolDoubleCheckItem? DoubleCheckRight;

	private SolarSchoolDoubleCheckItem? DoubleCheckCenter;

	private SolarSchoolRoleTogItem? GiftTog;

	private SolarSchoolRoleTogItem? DatingTog;

	private SolarSchoolRoleTogItem? SpecialTog;

	private GenericLayout<SolarSchoolTogItem, SolarSchoolTogItemData>? TogLayout;

	private UUIItem? DoubleCheckMask;

	private int FrozenTalkRoleId;

	private int FrozenTalkSpineId;

	private readonly EEventName[] RefreshEvents = new EEventName[7]
	{
		EEventName.SolarSchoolAttrChanged,
		EEventName.SolarSchoolFavorChanged,
		EEventName.SolarSchoolItemChanged,
		EEventName.SolarSchoolBehaviorSettled,
		EEventName.SolarSchoolSpecialStateChanged,
		EEventName.SolarSchoolExamScoreChanged,
		EEventName.SolarSchoolAvgParamChanged
	};

	private int CurrentLocationId => SolarSchoolViewModel.CurLocationId;

	private int CurrentRoleId => SolarSchoolGamePlayModel.Instance.MapData.GetLocationRole(CurrentLocationId).RoleId;

	protected override SolarSchoolRootUiParams CreateRootUiParams()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable location = SolarSchoolConfig.Instance.GetLocation(CurrentLocationId);
		object obj;
		if (!location.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolLocation valueOrDefault = location.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string text = (string)obj;
		return new SolarSchoolRootUiParams
		{
			Caption = new SolarSchoolCaptionParams
			{
				BackVisible = true,
				SetVisible = true,
				TipCostVisible = true,
				HelpGroupId = 732
			},
			FestivalTips = (instance.IsFestivalInstance ? new SolarSchoolFestivalTipsParams(instance.FestivalName) : null),
			LocationName = (string.IsNullOrEmpty(text) ? null : new SolarSchoolLocationNameParams(text))
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnDoubleCheckMaskClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<SolarSchoolTogItem> gridProxyCreateFunction = CreateTogItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		TogLayout = new GenericLayout<SolarSchoolTogItem, SolarSchoolTogItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		FavorPanel?.SetHelpCallback(OnFavorHelpClick);
		UUIButtonComponent? button = GetButton(3);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)button).GetOwner();
			obj = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		DoubleCheckMask = (UUIItem?)((obj is UUIItem) ? obj : null);
	}

	protected override void OnBeforeShow()
	{
		RefreshAll();
	}

	public override void OnReopen()
	{
		RefreshAll();
	}

	protected override void OnBeforeHide()
	{
		SetDoubleCheckVisible(visible: false);
	}

	private void RefreshAll()
	{
		SolarSchoolViewModel.SetBackgroundByLocationId(CurrentLocationId);
		SolarSchoolViewModel.RefreshDate?.Invoke();
		SetDoubleCheckVisible(visible: false);
		ScorePanel?.RefreshAttr();
		RefreshConditionStates();
		RefreshDialogue(CurrentRoleId);
	}

	private void RefreshConditionStates()
	{
		RefreshOptions();
		RefreshRoleEntries();
		FavorPanel?.SetRole(CurrentRoleId, SolarSchoolGamePlayModel.Instance.IsFavorLevelUpPending(CurrentRoleId));
	}

	protected override void OnAddEventListener()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)RefreshConditionStates);
		EEventName[] refreshEvents = RefreshEvents;
		foreach (EEventName name in refreshEvents)
		{
			EventSystem.Instance.Add(name, OnConditionRelatedEventChanged);
		}
	}

	protected override void OnRemoveEventListener()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)RefreshConditionStates);
		EEventName[] refreshEvents = RefreshEvents;
		foreach (EEventName name in refreshEvents)
		{
			EventSystem.Instance.Remove(name, OnConditionRelatedEventChanged);
		}
	}

	private void OnConditionRelatedEventChanged(params object[] args)
	{
		RefreshConditionStates();
	}

	private SolarSchoolTogItem CreateTogItem()
	{
		return new SolarSchoolTogItem
		{
			ClickCallback = OnOptionClick
		};
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length >= 2 && configParams[0] == "RoleTog")
		{
			UUIItem val = (configParams[1] switch
			{
				"1" => GiftTog, 
				"2" => DatingTog, 
				"3" => SpecialTog, 
				_ => null, 
			})?.GetGuideToggleItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (configParams.Length < 2 || configParams[0] != "MainTog" || !int.TryParse(configParams[1], out var result) || result <= 0)
		{
			return null;
		}
		UUIItem val2 = TogLayout?.GetLayoutItemByIndex(result - 1)?.GetGuideTogItem();
		if (val2 == null)
		{
			return null;
		}
		return new UUIItem[2] { val2, val2 };
	}

	private void RefreshOptions()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SolarSchoolGamePlayModel.Instance.CanPlayerFreeChoose();
		List<SolarSchoolTogItemData> list = new List<SolarSchoolTogItemData>();
		foreach (SolarSchoolOptionInfo locationOption in SolarSchoolGamePlayModel.Instance.MapData.GetLocationOptions(CurrentLocationId))
		{
			SolarSchoolTogItemData solarSchoolTogItemData = new SolarSchoolTogItemData();
			SolarSchoolOptions row = locationOption.Row;
			solarSchoolTogItemData.OptionId = row.Id;
			row = locationOption.Row;
			solarSchoolTogItemData.Text = SolarSchoolUtils.GetTextWithPlaceholder(row.TextKey);
			row = locationOption.Row;
			solarSchoolTogItemData.IconPath = row.OptionIcon;
			solarSchoolTogItemData.CanClick = locationOption.CanClick & flag;
			string lockHint;
			if (!locationOption.CanClick)
			{
				row = locationOption.Row;
				lockHint = SolarSchoolUtils.GetConditionHintText(row.ConditionId);
			}
			else
			{
				lockHint = string.Empty;
			}
			solarSchoolTogItemData.LockHint = lockHint;
			list.Add(solarSchoolTogItemData);
		}
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		foreach (int locationBehavior in SolarSchoolGamePlayModel.Instance.GetLocationBehaviors(CurrentLocationId))
		{
			Nullable currentLevelRow = playerData.GetCurrentLevelRow(locationBehavior);
			SolarSchoolTogItemData solarSchoolTogItemData2 = new SolarSchoolTogItemData
			{
				BehaviorId = locationBehavior,
				Text = playerData.GetBehaviorName(locationBehavior)
			};
			object iconPath;
			SolarSchoolBehavior valueOrDefault;
			if (!currentLevelRow.HasValue)
			{
				iconPath = null;
			}
			else
			{
				valueOrDefault = currentLevelRow.GetValueOrDefault();
				iconPath = valueOrDefault.OptionIcon;
			}
			solarSchoolTogItemData2.IconPath = (string?)iconPath;
			solarSchoolTogItemData2.CanClick = flag;
			int level;
			if (!currentLevelRow.HasValue)
			{
				level = 0;
			}
			else
			{
				valueOrDefault = currentLevelRow.GetValueOrDefault();
				level = valueOrDefault.Level;
			}
			solarSchoolTogItemData2.Level = level;
			solarSchoolTogItemData2.OccupySlot = SolarSchoolGamePlayModel.Instance.GetBehaviorOccupySlot(currentLevelRow);
			list.Add(solarSchoolTogItemData2);
		}
		TogLayout?.RefreshByData(list);
	}

	private void RefreshDialogue(int roleId)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRootViewModel solarSchoolViewModel = SolarSchoolViewModel;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(roleId != 0);
		}
		if (roleId == 0)
		{
			FrozenTalkRoleId = 0;
			FrozenTalkSpineId = 0;
			solarSchoolViewModel.RefreshLocationRole();
			return;
		}
		bool flag = solarSchoolViewModel.ConsumeLocationEnterPending();
		if (flag || FrozenTalkRoleId != roleId)
		{
			SolarSchoolRoleTalkInfo solarSchoolRoleTalkInfo = SolarSchoolGamePlayModel.Instance.FriendData.PickTalk(roleId);
			FrozenTalkRoleId = roleId;
			FrozenTalkSpineId = solarSchoolRoleTalkInfo.RoleSpineId;
		}
		int frozenTalkSpineId = FrozenTalkSpineId;
		UUIText? text = GetText(6);
		if (text != null)
		{
			Nullable roleSpine = SolarSchoolConfig.Instance.GetRoleSpine(frozenTalkSpineId);
			object textId;
			if (!roleSpine.HasValue)
			{
				textId = null;
			}
			else
			{
				SolarSchoolRoleSpine valueOrDefault = roleSpine.GetValueOrDefault();
				textId = valueOrDefault.TextKey;
			}
			text.SetText(SolarSchoolUtils.GetTextWithPlaceholder((string?)textId), true);
		}
		solarSchoolViewModel.LocationRoleSpineId = frozenTalkSpineId;
		solarSchoolViewModel.LocationRolePlayVoice = flag;
		solarSchoolViewModel.RefreshLocationRole();
	}

	private void RefreshRoleEntries()
	{
		int currentRoleId = CurrentRoleId;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(currentRoleId != 0);
		}
		if (currentRoleId == 0)
		{
			GiftTog?.Refresh(null);
			DatingTog?.Refresh(null);
			SpecialTog?.Refresh(null);
			RefreshCenterLineType(0);
			return;
		}
		bool canFreeChoose = SolarSchoolGamePlayModel.Instance.CanPlayerFreeChoose();
		SolarSchoolTogItemData giftData = GetGiftData(currentRoleId, canFreeChoose);
		SolarSchoolTogItemData datingData = GetDatingData(currentRoleId, canFreeChoose);
		SolarSchoolTogItemData specialData = GetSpecialData(currentRoleId, canFreeChoose);
		GiftTog?.Refresh(giftData);
		DatingTog?.Refresh(datingData);
		SpecialTog?.Refresh(specialData);
		int count = ((giftData != null) ? 1 : 0) + ((datingData != null) ? 1 : 0) + ((specialData != null) ? 1 : 0);
		RefreshCenterLineType(count);
	}

	private void RefreshCenterLineType(int count)
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(count == 2);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(count >= 3);
		}
	}

	private SolarSchoolTogItemData? GetGiftData(int roleId, bool canFreeChoose)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolOptionInfo> roleOptions = SolarSchoolGamePlayModel.Instance.FriendData.GetRoleOptions(roleId);
		if (roleOptions.Count == 0)
		{
			return null;
		}
		if (roleOptions.Count > 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("count", roleOptions.Count);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 角色选项只有送礼一个槽位，配了多条只取第一条", (ReadOnlySpan<(string, object)>)buffer);
		}
		SolarSchoolOptionInfo solarSchoolOptionInfo = roleOptions[0];
		SolarSchoolTogItemData solarSchoolTogItemData = new SolarSchoolTogItemData();
		SolarSchoolOptions row = solarSchoolOptionInfo.Row;
		solarSchoolTogItemData.OptionId = row.Id;
		solarSchoolTogItemData.CanClick = solarSchoolOptionInfo.CanClick & canFreeChoose;
		return solarSchoolTogItemData;
	}

	private SolarSchoolTogItemData? GetDatingData(int roleId, bool canFreeChoose)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		List<int> roleBehaviors = SolarSchoolGamePlayModel.Instance.GetRoleBehaviors(roleId);
		if (roleBehaviors.Count == 0)
		{
			return null;
		}
		if (roleBehaviors.Count > 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("count", roleBehaviors.Count);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 角色行为只有约会一个槽位，配了多条只取第一条", (ReadOnlySpan<(string, object)>)buffer);
		}
		int behaviorId = roleBehaviors[0];
		if (!SolarSchoolGamePlayModel.Instance.CanExecuteBehavior(behaviorId))
		{
			return null;
		}
		Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(behaviorId);
		SolarSchoolTogItemData solarSchoolTogItemData = new SolarSchoolTogItemData
		{
			BehaviorId = behaviorId,
			CanClick = canFreeChoose
		};
		int level;
		if (!currentLevelRow.HasValue)
		{
			level = 0;
		}
		else
		{
			SolarSchoolBehavior valueOrDefault = currentLevelRow.GetValueOrDefault();
			level = valueOrDefault.Level;
		}
		solarSchoolTogItemData.Level = level;
		solarSchoolTogItemData.OccupySlot = SolarSchoolGamePlayModel.Instance.GetBehaviorOccupySlot(currentLevelRow);
		return solarSchoolTogItemData;
	}

	private SolarSchoolTogItemData? GetSpecialData(int roleId, bool canFreeChoose)
	{
		if (!SolarSchoolSpecialBehaviorCenter.Instance.ShowAcceptEntry(roleId))
		{
			return null;
		}
		return new SolarSchoolTogItemData
		{
			CanClick = canFreeChoose,
			IsExtraEntry = true,
			ShowRedDot = SolarSchoolSpecialBehaviorCenter.Instance.HasUnviewedSpecialBehavior(roleId)
		};
	}

	private void OpenSpecialBehaviorAcceptView()
	{
		int appearedBehaviorIdByRole = SolarSchoolSpecialBehaviorCenter.Instance.GetAppearedBehaviorIdByRole(CurrentRoleId);
		if (appearedBehaviorIdByRole != 0)
		{
			SolarSchoolSpecialBehaviorCenter.Instance.MarkSpecialTalkViewed(appearedBehaviorIdByRole);
			RefreshRoleEntries();
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolSpecialBehaviorAcceptView, new SolarSchoolSpecialBehaviorAcceptParam
			{
				BehaviorId = appearedBehaviorIdByRole,
				OnAccepted = RefreshRoleEntries
			});
		}
	}

	private void SetDoubleCheckVisible(bool visible, bool isCenter = false)
	{
		UUIItem? doubleCheckMask = DoubleCheckMask;
		if (doubleCheckMask != null)
		{
			doubleCheckMask.SetUIActive(visible);
		}
		DoubleCheckRight?.SetUiActive(visible && !isCenter);
		DoubleCheckCenter?.SetUiActive(visible & isCenter);
		ScorePanel?.SetAboveMask(visible);
		if (!visible)
		{
			SolarSchoolViewModel.ClearFatiguePreview();
			ScorePanel?.ClearBehaviorPreview();
			TogLayout?.DeselectCurrentGridProxy();
			DatingTog?.SetAboveMask(above: false);
			DatingTog?.SetSelected(selected: false);
		}
	}

	private void OnDoubleCheckMaskClick()
	{
		SetDoubleCheckVisible(visible: false);
		DoubleCheckRight?.CancelCheck();
		DoubleCheckCenter?.CancelCheck();
	}

	private void OnOptionClick(SolarSchoolTogItemData data)
	{
		if (!data.CanClick)
		{
			return;
		}
		if (data.BehaviorId == 0)
		{
			SolarSchoolGamePlayModel.Instance.PlayerChooseOption(CurrentLocationId, data.OptionId);
			RefreshOptions();
			return;
		}
		SetDoubleCheckVisible(visible: true);
		SolarSchoolViewModel.SetFatiguePreview(SolarSchoolGamePlayModel.Instance.GetFatigueAfterBehavior(data.BehaviorId));
		ScorePanel?.SetBehaviorPreview(data.BehaviorId);
		TogLayout?.GetSelectedProxy()?.SetAboveMask(above: true);
		DoubleCheckRight?.ShowBehaviorCheck(data.BehaviorId, () =>
		{
			SetDoubleCheckVisible(visible: false);
			if (SolarSchoolGamePlayModel.Instance.CanPlayerFreeChoose())
			{
				SolarSchoolViewModel.HoldFatigueUntilSettled(SolarSchoolGamePlayModel.Instance.GetFatigueAfterBehavior(data.BehaviorId));
				SolarSchoolGamePlayModel.Instance.PlayerChooseBehavior(data.BehaviorId);
			}
			RefreshOptions();
		});
	}

	private void OnGiftClick(SolarSchoolTogItemData data)
	{
		if (data.CanClick)
		{
			SolarSchoolGamePlayModel.Instance.PlayerChooseRoleOption(CurrentRoleId, data.OptionId);
			RefreshRoleEntries();
		}
	}

	private void OnDatingClick(SolarSchoolTogItemData data)
	{
		if (!data.CanClick)
		{
			return;
		}
		SolarSchoolFriendData friendData = SolarSchoolGamePlayModel.Instance.FriendData;
		if (friendData.IsFavorFrozen(CurrentRoleId))
		{
			ScrollingTipsController.Instance.ShowTipsByText(SolarSchoolUtils.GetConditionHintText(friendData.GetNextLevelPreUnlockConditionId(CurrentRoleId)));
			return;
		}
		SetDoubleCheckVisible(visible: true, isCenter: true);
		SolarSchoolViewModel.SetFatiguePreview(SolarSchoolGamePlayModel.Instance.GetFatigueAfterBehavior(data.BehaviorId));
		ScorePanel?.SetBehaviorPreview(data.BehaviorId);
		DatingTog?.SetAboveMask(above: true);
		DatingTog?.SetSelected(selected: true);
		DoubleCheckCenter?.ShowBehaviorCheck(data.BehaviorId, () =>
		{
			SetDoubleCheckVisible(visible: false);
			if (SolarSchoolGamePlayModel.Instance.CanPlayerFreeChoose())
			{
				SolarSchoolViewModel.HoldFatigueUntilSettled(SolarSchoolGamePlayModel.Instance.GetFatigueAfterBehavior(data.BehaviorId));
				SolarSchoolGamePlayModel.Instance.PlayerChooseBehavior(data.BehaviorId);
			}
			RefreshRoleEntries();
		});
	}

	private void OnSpecialClick(SolarSchoolTogItemData data)
	{
		if (data.CanClick)
		{
			OpenSpecialBehaviorAcceptView();
		}
	}

	private void OnFavorHelpClick(int roleId)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolInfoOverviewView, new SolarSchoolInfoOverviewViewParam
		{
			TargetTabViewName = EUiTabViewName.SolarSchoolInfoFriendTabView,
			TargetRoleId = roleId
		});
	}
}
