using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.AberrantWeather;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.SubViews.AberrantWeather;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.WorldMap.SubViews.AberrantWeather;

public class AberrantWeatherSwitchPanel : WorldMapSecondaryUi
{
	private enum EChildType
	{
		ItemCaption,
		ScrollViewWithScrollbar,
		ItemWeather,
		ButtonConfirm,
		PanelTips
	}

	private enum ESwitchTipType
	{
		None,
		Multiplayer,
		ButtonLocked,
		Transitioning,
		OutsideAberrantWeatherArea,
		SeasonNotUnlocked
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AberrantWeatherSwitchPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AberrantWeatherSwitchPanel aberrantWeatherSwitchPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					aberrantWeatherSwitchPanel.SelectedSeasonId = AberrantWeatherModel.Instance.CurrentSeasonId;
					LogSeasonCountdown();
					UniTask val = aberrantWeatherSwitchPanel.RefreshWeatherListAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__20>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AberrantWeatherSwitchPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AberrantWeatherSwitchPanel aberrantWeatherSwitchPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = aberrantWeatherSwitchPanel.GetScrollViewWithScrollbar(1);
					Func<AberrantWeatherSwitchItem> gridProxyCreateFunction = aberrantWeatherSwitchPanel.CreateWeatherItem;
					AActor owner = ((UActorComponent)aberrantWeatherSwitchPanel.GetItem(2)).GetOwner();
					aberrantWeatherSwitchPanel.ScrollView = new GenericScrollViewNew<AberrantWeatherSwitchItem, AberrantWeatherSwitchItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					aberrantWeatherSwitchPanel.ConfirmButton = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)aberrantWeatherSwitchPanel.GetButton(3)).RootUIComp));
					aberrantWeatherSwitchPanel.ConfirmButton.SetFunction(aberrantWeatherSwitchPanel.OnConfirmButtonClick);
					aberrantWeatherSwitchPanel.ConfirmButton.SetLocalTextNew("SeasonControl_ChangeBtn_Text");
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						aberrantWeatherSwitchPanel.PopupCaption.CreateThenShowByActorAsync(((UActorComponent)aberrantWeatherSwitchPanel.GetItem(0)).GetOwner()),
						aberrantWeatherSwitchPanel.TipsPanel.CreateByActorAsync(((UActorComponent)aberrantWeatherSwitchPanel.GetItem(4)).GetOwner()),
						((WorldMapSecondaryUi)aberrantWeatherSwitchPanel).OnBeforeStartAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshWeatherListAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AberrantWeatherSwitchPanel _003C_003E4__this;

		private List<AberrantWeatherSwitchItemData> _003CdataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AberrantWeatherSwitchPanel CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0179;
				}
				if (CS_0024_003C_003E8__locals9.ScrollView != null && CS_0024_003C_003E8__locals9.IsUiOpen)
				{
					SeasonPanelInfo seasonPanelInfo = AberrantWeatherModel.Instance.GetSeasonPanelInfo();
					_003CdataList_003E5__2 = new List<AberrantWeatherSwitchItemData>();
					IEnumerator<SeasonSwitchInfo> enumerator = seasonPanelInfo.Seasons.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SeasonSwitchInfo current = enumerator.Current;
							_003CdataList_003E5__2.Add(new AberrantWeatherSwitchItemData
							{
								SeasonId = current.SeasonId,
								IsCurrent = (current.SeasonId == seasonPanelInfo.CurrentSeasonId),
								IsUnlocked = current.IsUnlocked,
								IsSelected = (current.SeasonId == CS_0024_003C_003E8__locals9.SelectedSeasonId)
							});
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003CdataList_003E5__2.Sort((AberrantWeatherSwitchItemData left, AberrantWeatherSwitchItemData right) =>
					{
						//IL_001f: Unknown result type (might be due to invalid IL or missing references)
						//IL_0024: Unknown result type (might be due to invalid IL or missing references)
						//IL_004c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0051: Unknown result type (might be due to invalid IL or missing references)
						Nullable seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(left.SeasonId);
						int num2;
						SeasonWeather valueOrDefault;
						if (!seasonConfig.HasValue)
						{
							num2 = 0;
						}
						else
						{
							valueOrDefault = seasonConfig.GetValueOrDefault();
							num2 = valueOrDefault.SortId;
						}
						int num3 = num2;
						seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(right.SeasonId);
						int num4;
						if (!seasonConfig.HasValue)
						{
							num4 = 0;
						}
						else
						{
							valueOrDefault = seasonConfig.GetValueOrDefault();
							num4 = valueOrDefault.SortId;
						}
						int num5 = num4;
						return (num3 == num5) ? left.SeasonId.CompareTo(right.SeasonId) : num3.CompareTo(num5);
					});
					UniTask val2 = CS_0024_003C_003E8__locals9.ScrollView.RefreshByDataAsync(_003CdataList_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshWeatherListAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0179;
				}
				goto end_IL_000e;
				IL_0179:
				val.GetResult();
				if (CS_0024_003C_003E8__locals9.IsUiOpen && !CS_0024_003C_003E8__locals9.IsDestroyOrDestroying)
				{
					CS_0024_003C_003E8__locals9.ScrollView.SelectGridProxy(_003CdataList_003E5__2.FindIndex((AberrantWeatherSwitchItemData data) => data.SeasonId == CS_0024_003C_003E8__locals9.SelectedSeasonId));
					CS_0024_003C_003E8__locals9.RefreshBottomBar();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdataList_003E5__2 = null;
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

	private const string BUTTON_LOCKED_TIP_TEXT_ID = "SeasonControl_ButtonLock_Tips";

	private const string OUTSIDE_AREA_TIP_TEXT_ID = "SeasonControl_OutsideArea_Tips";

	private const string MULTIPLAYER_TIP_TEXT_ID = "SeasonControl_MultiPlayer_Tips";

	private const string GAMEPLAY_LOCKED_TIP_TEXT_ID = "SeasonControl_GamePlayLocked_Tips";

	private const string ALREADY_CURRENT_TIP_TEXT_ID = "SeasonControl_AlreadyCurrent_Tips";

	private const string TRANSITIONING_TIP_TEXT_ID = "SeasonControl_ChangeForbid_Text";

	private const string CONFIRM_BUTTON_TEXT_ID = "SeasonControl_ChangeBtn_Text";

	private readonly PopupCaptionItem PopupCaption = new PopupCaptionItem();

	private readonly MapTipsActivateTipPanel TipsPanel = new MapTipsActivateTipPanel();

	private ButtonItem? ConfirmButton;

	private GenericScrollViewNew<AberrantWeatherSwitchItem, AberrantWeatherSwitchItemData>? ScrollView;

	private int? SelectedSeasonId;

	public override string GetResourceId()
	{
		return "UiView_WeatherSwitchPopup";
	}

	protected override bool GetNeedBgItem()
	{
		return false;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PopupCaption.SetCloseCallBack(Close);
		PopupCaption.SetHelpBtnActive(state: false);
		EventSystem.Instance.Add(EEventName.OnAberrantWeatherInfoUpdated, (Action)OnAberrantWeatherInfoUpdated);
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeArea);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnAberrantWeatherInfoUpdated, (Action)OnAberrantWeatherInfoUpdated);
		EventSystem.Instance.Remove<int?, int>(EEventName.ChangeArea, OnChangeArea);
		ConfirmButton?.Destroy();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__20))]
	protected override UniTask OnBeforeShowWorldMapSecondaryUiAsync(params object[] parameters)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void LogSeasonCountdown()
	{
		SeasonCycleInfo? seasonCycleInfo = AberrantWeatherModel.Instance.GetSeasonCycleInfo();
		if (seasonCycleInfo.HasValue)
		{
			seasonCycleInfo.GetValueOrDefault();
		}
	}

	private AberrantWeatherSwitchItem CreateWeatherItem()
	{
		return new AberrantWeatherSwitchItem
		{
			OnSelectCb = OnWeatherItemSelected,
			OnLockCb = OnSeasonLockChanged
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshWeatherListAsync_003Ed__23))]
	private UniTask RefreshWeatherListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshWeatherListAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshWeatherListAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWeatherItemSelected(AberrantWeatherSwitchItemData data)
	{
		SelectedSeasonId = data.SeasonId;
		RefreshBottomBar();
	}

	private ESeasonSwitchBlockReason? GetSelectedBlockReason()
	{
		foreach (SeasonSwitchInfo season in AberrantWeatherModel.Instance.GetSeasonPanelInfo().Seasons)
		{
			if (season.SeasonId == SelectedSeasonId)
			{
				return season.BlockReason;
			}
		}
		return null;
	}

	private void RefreshBottomBar()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ESwitchTipType switchTipType = GetSwitchTipType();
		ESeasonSwitchBlockReason? selectedBlockReason = GetSelectedBlockReason();
		RefreshTips(switchTipType);
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(switchTipType == ESwitchTipType.None);
			}
		}
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(selectedBlockReason == ESeasonSwitchBlockReason.None);
		}
		if (button != null)
		{
			((UUISelectableComponent)button).SetCanClickWhenDisable(selectedBlockReason == ESeasonSwitchBlockReason.AlreadyCurrent);
		}
	}

	private ESwitchTipType GetSwitchTipType()
	{
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		if (!AberrantWeatherController.IsLocalSeasonAuthority())
		{
			return ESwitchTipType.Multiplayer;
		}
		if (instance.IsSeasonLocked)
		{
			return ESwitchTipType.ButtonLocked;
		}
		if (instance.IsTransitioning || instance.IsSwitchRequestPending)
		{
			return ESwitchTipType.Transitioning;
		}
		if (!instance.IsInSeasonRegion)
		{
			return ESwitchTipType.OutsideAberrantWeatherArea;
		}
		if (SelectedSeasonId.HasValue && !instance.IsSeasonUnlocked(SelectedSeasonId.Value))
		{
			return ESwitchTipType.SeasonNotUnlocked;
		}
		return ESwitchTipType.None;
	}

	private void RefreshTips(ESwitchTipType tipType)
	{
		bool flag = tipType != ESwitchTipType.None;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			string textId = tipType switch
			{
				ESwitchTipType.Multiplayer => "SeasonControl_MultiPlayer_Tips", 
				ESwitchTipType.ButtonLocked => "SeasonControl_ButtonLock_Tips", 
				ESwitchTipType.Transitioning => "SeasonControl_ChangeForbid_Text", 
				ESwitchTipType.OutsideAberrantWeatherArea => "SeasonControl_OutsideArea_Tips", 
				ESwitchTipType.SeasonNotUnlocked => GetSeasonUnlockHintTextId(SelectedSeasonId.Value), 
				_ => string.Empty, 
			};
			TipsPanel.SetActivatedTip(textId, tipType == ESwitchTipType.SeasonNotUnlocked);
			TipsPanel.SetFunctionButtonCallBack((tipType == ESwitchTipType.SeasonNotUnlocked) ? new Action(OpenSeasonUnlockConditionView) : null);
		}
	}

	private static string GetSeasonUnlockHintTextId(int seasonId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(seasonId);
		int inConditionGroupId;
		if (!seasonConfig.HasValue)
		{
			inConditionGroupId = 0;
		}
		else
		{
			SeasonWeather valueOrDefault = seasonConfig.GetValueOrDefault();
			inConditionGroupId = valueOrDefault.UnlockCondition;
		}
		return LevelGeneralCommons.GetConditionGroupHintText(inConditionGroupId) ?? string.Empty;
	}

	private void OpenSeasonUnlockConditionView()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		int? selectedSeasonId = SelectedSeasonId;
		if (!selectedSeasonId.HasValue)
		{
			return;
		}
		int valueOrDefault = selectedSeasonId.GetValueOrDefault();
		Nullable seasonConfig = AberrantWeatherConfig.Instance.GetSeasonConfig(valueOrDefault);
		int num;
		if (!seasonConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			SeasonWeather valueOrDefault2 = seasonConfig.GetValueOrDefault();
			num = valueOrDefault2.UnlockCondition;
		}
		int num2 = num;
		if (num2 == 0)
		{
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(num2);
		foreach (int conditionId in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			if (!conditionConfig.HasValue)
			{
				continue;
			}
			Condition valueOrDefault3 = conditionConfig.GetValueOrDefault();
			if (string.IsNullOrEmpty(valueOrDefault3.Description))
			{
				continue;
			}
			int accessType = -1;
			if (valueOrDefault3.AccessId != 0)
			{
				Nullable configById = GetWayConfig.Instance.GetConfigById(valueOrDefault3.AccessId);
				if (configById.HasValue)
				{
					AccessPath valueOrDefault4 = configById.GetValueOrDefault();
					accessType = valueOrDefault4.SkipName;
				}
			}
			list.Add(new ActivityConditionData
			{
				ConditionId = conditionId,
				ConditionTextId = valueOrDefault3.Description,
				IsFinished = false,
				AccessId = valueOrDefault3.AccessId,
				AccessType = accessType
			});
		}
		ConditionGroupData param = new ConditionGroupData(num2, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private void OnConfirmButtonClick(int _)
	{
		if (SelectedSeasonId.HasValue)
		{
			ESeasonSwitchBlockReason? selectedBlockReason = GetSelectedBlockReason();
			if (selectedBlockReason == ESeasonSwitchBlockReason.AlreadyCurrent)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SeasonControl_AlreadyCurrent_Tips");
			}
			else if (selectedBlockReason == ESeasonSwitchBlockReason.None && AberrantWeatherController.Instance.RequestSwitchSeason(SelectedSeasonId.Value))
			{
				WorldMapController.Instance.CloseWorldMap();
			}
		}
	}

	private void OnSeasonLockChanged(AberrantWeatherSwitchItemData data, bool locked)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		AberrantWeatherModel instance = AberrantWeatherModel.Instance;
		if (instance.CurrentSeasonId != data.SeasonId)
		{
			UniTaskExtensions.Forget(RefreshWeatherListAsync());
		}
		else if (instance.IsGameplayLocked)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SeasonControl_GamePlayLocked_Tips");
		}
		else if (instance.IsInSeasonRegion && instance.IsAuthority && instance.CurrentSeasonId.HasValue && !instance.IsTransitioning && !instance.IsSwitchRequestPending)
		{
			AberrantWeatherController.Instance.SetPlayerSeasonLocked(locked);
		}
	}

	private void OnAberrantWeatherInfoUpdated()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int? selectedSeasonId = SelectedSeasonId;
		if (!selectedSeasonId.HasValue)
		{
			SelectedSeasonId = AberrantWeatherModel.Instance.CurrentSeasonId;
		}
		UniTaskExtensions.Forget(RefreshWeatherListAsync());
	}

	private void OnChangeArea(int? preAreaId, int areaId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshWeatherListAsync());
	}
}
