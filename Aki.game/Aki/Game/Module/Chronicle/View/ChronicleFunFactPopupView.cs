using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactPopupView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		BtnLeft,
		BtnRight,
		TxtTitle,
		TxtTag,
		PnlLocation,
		TxtLocation,
		SvDescribe,
		PnlPic,
		TxtDescribe,
		PnLock,
		TxtActivated,
		BtnHelp,
		BtnConfirm
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChronicleFunFactPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChronicleFunFactPopupView CS_0024_003C_003E8__locals16 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (CS_0024_003C_003E8__locals16.OpenParam is ChronicleFunFactPopupViewParams chronicleFunFactPopupViewParams)
					{
						CS_0024_003C_003E8__locals16.FunFactData = chronicleFunFactPopupViewParams.FunFactData;
						CS_0024_003C_003E8__locals16.FunFactDataList = chronicleFunFactPopupViewParams.FunFactDataList;
						CS_0024_003C_003E8__locals16.CurIndex = ((CS_0024_003C_003E8__locals16.FunFactData == null) ? (-1) : CS_0024_003C_003E8__locals16.FunFactDataList.FindIndex((ChronicleFunFactData data) => data.FunFactId == CS_0024_003C_003E8__locals16.FunFactData.FunFactId));
					}
					CS_0024_003C_003E8__locals16.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals16.GetItem(0));
					CS_0024_003C_003E8__locals16.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals16.CloseClick);
					CS_0024_003C_003E8__locals16.CaptionItem.SetHelpBtnActive(state: false);
					CS_0024_003C_003E8__locals16.PicItem = new ChronicleFunFactPopupPicItem();
					UniTask val = CS_0024_003C_003E8__locals16.PicItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals16.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals16.Refresh();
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

	private PopupCaptionItem? CaptionItem;

	private ChronicleFunFactPopupPicItem? PicItem;

	private ChronicleFunFactData? FunFactData;

	private List<ChronicleFunFactData> FunFactDataList = new List<ChronicleFunFactData>();

	private int CurIndex;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickBtnLeft));
		num++;
		span2[num] = (2, new Action(OnClickBtnRight));
		num++;
		span2[num] = (12, new Action(OnClickBtnHelp));
		num++;
		span2[num] = (13, new Action(OnClickBtnConfirm));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ChronicleDataUpdated, (Action)Refresh);
		GetText(11).OnSelfLanguageChange.Bind((Action)RefreshUnlockConditionText);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ChronicleDataUpdated, (Action)Refresh);
		((FScriptDelegate)GetText(11).OnSelfLanguageChange).Unbind();
	}

	private void Refresh()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		if (FunFactData == null)
		{
			return;
		}
		Nullable funFactConfig = FunFactData.GetFunFactConfig();
		if (!funFactConfig.HasValue)
		{
			return;
		}
		WanderingTrailsFunFact value = funFactConfig.Value;
		bool flag = FunFactData.State == ChronicleFunFactState.Lock;
		PicItem?.Refresh(FunFactData);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value.Name);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		Nullable contentConfig = FunFactData.GetContentConfig();
		object textStringId;
		if (!contentConfig.HasValue)
		{
			textStringId = null;
		}
		else
		{
			WanderingTrailsContent valueOrDefault = contentConfig.GetValueOrDefault();
			textStringId = valueOrDefault.Name;
		}
		instance.SetLocalTextNew(text, (string?)textStringId);
		string locationName = GetLocationName(value);
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(!string.IsNullOrEmpty(locationName));
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.SetText(locationName, true);
		}
		UUIText text3 = GetText(9);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(!flag);
		}
		if (!flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text3, value.Desc);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIButtonComponent? button = GetButton(12);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag && value.UnlockConditionGroup > 0);
			}
		}
		if (flag)
		{
			RefreshUnlockConditionText();
		}
		UUIButtonComponent? button2 = GetButton(13);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(CanShowConfirm());
			}
		}
		bool uIActive = CanSwitch();
		UUIButtonComponent? button3 = GetButton(1);
		if (button3 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button3).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button4 = GetButton(2);
		if (button4 != null)
		{
			UUIItem val4 = ((ULGUIBehaviour)button4).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshUnlockConditionText()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		ChronicleFunFactData funFactData = FunFactData;
		if (funFactData == null)
		{
			return;
		}
		Nullable funFactConfig = funFactData.GetFunFactConfig();
		if (!funFactConfig.HasValue)
		{
			return;
		}
		WanderingTrailsFunFact valueOrDefault = funFactConfig.GetValueOrDefault();
		UUIText text = GetText(11);
		if (valueOrDefault.UnlockConditionGroup > 0)
		{
			int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(valueOrDefault.UnlockConditionGroup);
			Condition valueOrDefault2 = default;
			foreach (int conditionId in groupConditionIds)
			{
				Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
				int num;
				if (conditionConfig.HasValue)
				{
					valueOrDefault2 = conditionConfig.GetValueOrDefault();
					num = 1;
				}
				else
				{
					num = 0;
				}
				bool flag = num == 0;
				if (!flag)
				{
					string type = valueOrDefault2.Type;
					bool flag2 = ((type == "NewQuestState" || type == "NewQuestStepState") ? true : false);
					flag = !flag2;
				}
				if (flag)
				{
					continue;
				}
				ChronicleUnlockConditionData chronicleUnlockConditionData = new ChronicleUnlockConditionData(valueOrDefault2, () => funFactData.IsUnlockConditionIdFinished(conditionId));
				if (!chronicleUnlockConditionData.IsFinished)
				{
					if (!string.IsNullOrEmpty(valueOrDefault2.Description))
					{
						LguiUtil.Instance.SetLocalTextNew(text, valueOrDefault2.Description);
					}
					else
					{
						LguiUtil.Instance.SetLocalTextNew(text, chronicleUnlockConditionData.TextKey, chronicleUnlockConditionData.TextParams);
					}
					return;
				}
			}
		}
		string textStringId = LevelGeneralCommons.GetConditionGroupHintText(valueOrDefault.UnlockConditionGroup) ?? "";
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
	}

	private string GetLocationName(WanderingTrailsFunFact config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		string areaLocationName = ChronicleModel.Instance.GetAreaLocationName(config.AreaId);
		if (!string.IsNullOrEmpty(areaLocationName))
		{
			return areaLocationName;
		}
		var (num, num2, _) = GetCurrentRoleAccessMark(config);
		if (num <= 0 || num2 <= 0)
		{
			return "";
		}
		Nullable val = MapConfig.Instance.SearchMarkConfig(num);
		if (!val.HasValue)
		{
			return "";
		}
		int valueOrDefault = MapModel.GetEntityConfigAreaId(val.Value.Match<int>((Func<MapMark, int>)((MapMark mark) => mark.MapId), (Func<DynamicMapMark, int>)((DynamicMapMark dynamicMark) => dynamicMark.MapId)), num2).GetValueOrDefault();
		return ChronicleModel.Instance.GetAreaLocationName(valueOrDefault);
	}

	private bool CanSwitch()
	{
		if (FunFactDataList.Count > 1)
		{
			return CurIndex >= 0;
		}
		return false;
	}

	private bool CanShowConfirm()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (FunFactData != null)
		{
			Nullable funFactConfig = FunFactData.GetFunFactConfig();
			if (funFactConfig.HasValue)
			{
				WanderingTrailsFunFact valueOrDefault = funFactConfig.GetValueOrDefault();
				switch (FunFactData.State)
				{
				case ChronicleFunFactState.Lock:
					return false;
				case ChronicleFunFactState.Finished:
					if (!valueOrDefault.CanAccessFinish)
					{
						return false;
					}
					break;
				}
				var (num, num2, _) = GetCurrentAccessMark();
				if (num > 0)
				{
					return num2 > 0;
				}
				return false;
			}
		}
		return false;
	}

	private (int DynamicMarkId, int EntityId, int ConditionGroupId) GetCurrentAccessMark()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = FunFactData?.GetFunFactConfig();
		if (val.HasValue)
		{
			WanderingTrailsFunFact valueOrDefault = val.GetValueOrDefault();
			if (valueOrDefault.AccessConditionsLength > 0 || valueOrDefault.AccessWaysLength > 0)
			{
				return GetCurrentRoleAccessMark(valueOrDefault);
			}
			var (item, item2) = ChronicleConfig.Instance.GetFunFactLevelEggMark(valueOrDefault);
			return (DynamicMarkId: item, EntityId: item2, ConditionGroupId: 0);
		}
		return (DynamicMarkId: 0, EntityId: 0, ConditionGroupId: 0);
	}

	private (int DynamicMarkId, int EntityId, int ConditionGroupId) GetCurrentRoleAccessMark(WanderingTrailsFunFact config)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (FunFactData == null)
		{
			return (DynamicMarkId: 0, EntityId: 0, ConditionGroupId: 0);
		}
		int accessConditionsLength = config.AccessConditionsLength;
		for (int num = Math.Max(accessConditionsLength, config.AccessWaysLength) - 1; num >= 0; num--)
		{
			int num2 = ((num < accessConditionsLength) ? config.AccessConditions(num) : 0);
			if (num2 <= 0 || FunFactData.IsJumpConditionGroupFinished(num2))
			{
				var (item, item2) = ChronicleConfig.Instance.GetFunFactRoleAccessMark(config, num);
				return (DynamicMarkId: item, EntityId: item2, ConditionGroupId: num2);
			}
		}
		return (DynamicMarkId: 0, EntityId: 0, ConditionGroupId: 0);
	}

	private bool CheckAccessTime(int conditionGroupId, Action onTimeAdjusted)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (conditionGroupId <= 0)
		{
			return true;
		}
		Nullable conditionConfigByType = ConditionConfig.Instance.GetConditionConfigByType(conditionGroupId, ELevelGeneralCondition.CheckInTodTimeSpan.ToEnumString());
		if (!conditionConfigByType.HasValue)
		{
			return true;
		}
		Condition value = conditionConfigByType.Value;
		if (int.TryParse(value.GetLimitParams("StartMinute"), out var startMinute))
		{
			value = conditionConfigByType.Value;
			if (int.TryParse(value.GetLimitParams("EndMinute"), out var endMinute))
			{
				if (TimeOfDayController.Instance.CheckInMinuteSpan(startMinute, endMinute))
				{
					return true;
				}
				if (!TimeOfDayController.Instance.CanOpenView(EUiViewName.TimeOfDaySecondView))
				{
					return false;
				}
				string text = TodDayTime.ConvertToHourMinuteString(TodDayTime.ConvertFromMinute(startMinute));
				string text2 = TodDayTime.ConvertToHourMinuteString(TodDayTime.ConvertFromMinute(endMinute));
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ChronicleTimeSwitchConfirm);
				confirmBoxDataNew.CustomContentText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("WanderingTrails_Common_Tips_2", (string)null) ?? "", new string[1] { text + "-" + text2 });
				confirmBoxDataNew.IsEscViewTriggerCallBack = false;
				ConfirmBoxDataNew confirmBoxDataNew2 = confirmBoxDataNew;
				confirmBoxDataNew2.FunctionMap[2] = () =>
				{
					if (!TimeOfDayController.Instance.CheckInMinuteSpan(startMinute, endMinute))
					{
						if (!TimeOfDayController.Instance.CanOpenView(EUiViewName.TimeOfDaySecondView))
						{
							return;
						}
						double num = TodDayTime.ConvertFromMinute(startMinute % 1440);
						uint addDay = ((num - TimeOfDayModel.Instance.GameTime.Second < 1800.0) ? 1u : 0u);
						TimeOfDayController.Instance.AdjustTime(num, (SceneDateUpdateReason)2, addDay);
					}
					onTimeAdjusted();
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
				return false;
			}
		}
		return false;
	}

	private void SwitchFunFact(int offset)
	{
		if (CanSwitch())
		{
			CurIndex = (CurIndex + offset + FunFactDataList.Count) % FunFactDataList.Count;
			FunFactData = FunFactDataList[CurIndex];
			Refresh();
			PlayOrReplaySequence("Switch");
		}
	}

	private void OpenDynamicMark(int dynamicMarkId, int entityId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = MapConfig.Instance.SearchMarkConfig(dynamicMarkId);
		if (val.HasValue)
		{
			EMarkType markType = (EMarkType)val.Value.Match<int>((Func<MapMark, int>)((MapMark mark) => mark.ObjectType), (Func<DynamicMapMark, int>)((DynamicMapMark dynamicMark) => dynamicMark.ObjectType));
			int mapId = val.Value.Match<int>((Func<MapMark, int>)((MapMark mark) => mark.MapId), (Func<DynamicMapMark, int>)((DynamicMapMark dynamicMark) => dynamicMark.MapId));
			int markId = MapModel.Instance.CreateDyMarkByEntity(entityId, markType, dynamicMarkId, mapId);
			MapController.Instance.OpenMapViewAndFocusMark(markType, markId);
		}
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void OnClickBtnLeft()
	{
		SwitchFunFact(-1);
	}

	private void OnClickBtnRight()
	{
		SwitchFunFact(1);
	}

	private void OnClickBtnHelp()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		ChronicleFunFactData funFactData = FunFactData;
		if (funFactData == null)
		{
			return;
		}
		Nullable funFactConfig = funFactData.GetFunFactConfig();
		if (!funFactConfig.HasValue)
		{
			return;
		}
		WanderingTrailsFunFact value = funFactConfig.Value;
		int unlockConditionGroup = value.UnlockConditionGroup;
		if (unlockConditionGroup <= 0)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(unlockConditionGroup);
		foreach (int conditionId in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			if (!conditionConfig.HasValue)
			{
				continue;
			}
			Condition value2 = conditionConfig.Value;
			bool flag = !string.IsNullOrEmpty(value2.Description);
			bool flag2 = !flag;
			if (flag2)
			{
				string type = value2.Type;
				bool flag3 = ((type == "NewQuestState" || type == "NewQuestStepState") ? true : false);
				flag2 = !flag3;
			}
			if (flag2)
			{
				continue;
			}
			ChronicleUnlockConditionData conditionData = new ChronicleUnlockConditionData(value2, () => funFactData.IsUnlockConditionIdFinished(conditionId));
			EChronicleConditionState branchConditionState = ChronicleController.Instance.GetBranchConditionState(conditionData);
			flag2 = (uint)(branchConditionState - 2) <= 1u;
			bool flag4 = flag2;
			int accessType = -1;
			if (branchConditionState == EChronicleConditionState.Tips)
			{
				accessType = 16;
			}
			else if (conditionData.QuestId > 0)
			{
				accessType = 7;
			}
			else if (conditionData.AccessId > 0)
			{
				Nullable configById = GetWayConfig.Instance.GetConfigById(conditionData.AccessId);
				int num;
				if (!configById.HasValue)
				{
					num = -1;
				}
				else
				{
					AccessPath valueOrDefault = configById.GetValueOrDefault();
					num = valueOrDefault.SkipName;
				}
				accessType = num;
			}
			list.Add(new ActivityConditionData
			{
				ConditionId = conditionId,
				ConditionTextId = (flag ? value2.Description : conditionData.TextKey),
				TextParam = (flag ? Array.Empty<object>() : conditionData.TextParams),
				IsFinished = conditionData.IsFinished,
				AccessId = (flag4 ? conditionData.AccessId : 0),
				AccessType = accessType,
				OnJump = (flag4 ? ((Action)(() =>
				{
					ChronicleController.Instance.GotoBranchUnlockCondition(conditionData, funFactData.ZoneId);
				})) : null)
			});
		}
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, new ConditionGroupData(unlockConditionGroup, list));
	}

	private void OnClickBtnConfirm()
	{
		int dynamicMarkId;
		int entityId;
		if (FunFactData != null)
		{
			int conditionGroupId;
			(dynamicMarkId, entityId, conditionGroupId) = GetCurrentAccessMark();
			if (dynamicMarkId > 0 && entityId > 0 && CheckAccessTime(conditionGroupId, GotoMark))
			{
				GotoMark();
			}
		}
		void GotoMark()
		{
			OpenDynamicMark(dynamicMarkId, entityId);
			CloseMe();
		}
	}
}
