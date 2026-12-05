using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ExploreLevel;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.Common;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.GeneralPanel;

public class GeneralPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int GeneralPanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeneralPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeneralPanel generalPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					generalPanel.RewardsView = new RewardItemBar();
					val2 = generalPanel.RewardsView.CreateThenShowByActorAsync(((UActorComponent)generalPanel.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0111;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0111:
					val.GetResult();
					val2 = ((WorldMapSecondaryUiLayoutA)generalPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					generalPanel._popupListItemPanel = new PopupListItemPanel();
					val2 = generalPanel._popupListItemPanel.CreateThenShowByActorAsync(((UActorComponent)generalPanel.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0111;
				}
				val.GetResult();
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

	private MarkItem? _selectedMarkItem;

	private GenericLayout<DifficultyItem, DarkCoastDeliveryLevelData>? _difficultyView;

	protected RewardItemBar? RewardsView;

	private PopupListItemPanel? _popupListItemPanel;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		_difficultyView = new GenericLayout<DifficultyItem, DarkCoastDeliveryLevelData>((UUILayoutBase)(object)GetVerticalLayout(16), OnCreateDifficultyItem);
		_difficultyView?.SetActive(bActive: false);
		base.OnStart();
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
		}
		_popupListItemPanel?.SetUiActive(visibility: false);
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(5);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(36);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(25);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is MarkItem markItem)
		{
			_selectedMarkItem = markItem;
			LayoutContext.MarkItem = markItem;
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaAndIconByConfigOrDynamicConfigMarkItem(LayoutContext);
			UpdateTopRightIconActive();
			_popupListItemPanel?.SetTxtRTxtColor("#ac8839");
			UpdateEnableFastMoveLayout();
			UpdateSubTypeView();
		}
	}

	protected DifficultyItem OnCreateDifficultyItem()
	{
		return new DifficultyItem();
	}

	protected override void OnConfirmBtnClick(int index)
	{
		HandleFastMoveAndTrack();
	}

	private void UpdateSubTypeView()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		MarkItem selectedMarkItem = _selectedMarkItem;
		int relativeType;
		int relativeSubType;
		if (selectedMarkItem is ConfigMarkItem { MarkConfig: var markConfig } configMarkItem)
		{
			if (!markConfig.HasValue)
			{
				return;
			}
			MapMark value = configMarkItem.MarkConfig.Value;
			relativeType = value.RelativeType;
			value = configMarkItem.MarkConfig.Value;
			relativeSubType = value.RelativeSubType;
		}
		else
		{
			if (!(selectedMarkItem is DynamicConfigMarkItem { MarkConfig: not null } dynamicConfigMarkItem))
			{
				return;
			}
			DynamicMapMark value2 = dynamicConfigMarkItem.MarkConfig.Value;
			relativeType = value2.RelativeType;
			value2 = dynamicConfigMarkItem.MarkConfig.Value;
			relativeSubType = value2.RelativeSubType;
		}
		if (relativeType == 1 && relativeSubType == 5)
		{
			SetupToDarkCoastLayoutAndRefresh();
		}
		if (_selectedMarkItem.TrackTarget is TTrackTarget_Int { Value: 109002516 })
		{
			SetupToExploreLayoutAndRefresh();
		}
	}

	private void SetupToDarkCoastLayoutAndRefresh()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = (_selectedMarkItem as ConfigMarkItem)?.MarkConfig;
		if (!val.HasValue)
		{
			return;
		}
		MapMark value = val.Value;
		int relativeId = value.RelativeId;
		DarkCoastDeliveryLevelData darkCoastDeliveryDataByLevelPlayId = MingSuModel.Instance.GetDarkCoastDeliveryDataByLevelPlayId(relativeId);
		if (darkCoastDeliveryDataByLevelPlayId == null)
		{
			return;
		}
		MingSuDefine.EDarkCoastDeliveryLevelDataState darkCoastDeliveryGuardState = darkCoastDeliveryDataByLevelPlayId.GetDarkCoastDeliveryGuardState();
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		_difficultyView?.SetActive(bActive: true);
		_difficultyView?.RefreshByData(new _003C_003Ez__ReadOnlySingleElementList<DarkCoastDeliveryLevelData>(darkCoastDeliveryDataByLevelPlayId));
		bool flag = darkCoastDeliveryGuardState == MingSuDefine.EDarkCoastDeliveryLevelDataState.Passed;
		bool flag2 = darkCoastDeliveryGuardState == MingSuDefine.EDarkCoastDeliveryLevelDataState.Received;
		UUIItem? item2 = GetItem(25);
		if (item2 != null)
		{
			item2.SetUIActive(flag | flag2);
		}
		UUIText? text = GetText(36);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(30), "DarkShoreBossRewardNotGet");
			UUIText? text2 = GetText(30);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(FColor.FromHex("#51340CFF"));
			}
			UUISprite? sprite = GetSprite(34);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(FColor.FromHex("#FFC9367F"));
			}
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_ComIconSign");
			if (!string.IsNullOrEmpty(resourcePath))
			{
				SetSpriteByPath(resourcePath, GetSprite(35), setSize: false);
			}
		}
		if (flag2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(30), "DarkShoreBossRewardGet");
			UUIText? text3 = GetText(30);
			if (text3 != null)
			{
				((UUIItem)text3).SetColor(FColor.FromHex("#00000099"));
			}
			UUISprite? sprite2 = GetSprite(34);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetColor(FColor.FromHex("#3EC79C7F"));
			}
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_AgreeFriend");
			if (!string.IsNullOrEmpty(resourcePath2))
			{
				SetSpriteByPath(resourcePath2, GetSprite(35), setSize: false);
			}
		}
	}

	private void SetupToExploreLayoutAndRefresh()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		}
		_popupListItemPanel?.SetUiActive(visibility: true);
		_popupListItemPanel?.SetBtnHelpA2Active(active: false);
		_popupListItemPanel?.SetIconActive(active: false);
		CountryExploreLevelData countryExploreLevelData = ExploreLevelModel.Instance.GetCountryExploreLevelData(1);
		bool uIActive = countryExploreLevelData?.CanLevelUp() ?? false;
		UUIItem? item2 = GetItem(25);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		if (countryExploreLevelData != null)
		{
			CountryExploreLevelRewardData currentExploreLevelRewardData = countryExploreLevelData.GetCurrentExploreLevelRewardData();
			_popupListItemPanel?.SetTxtLActive(active: true);
			_popupListItemPanel?.SetTxtLNewTxt("ExploreLv_Text");
			_popupListItemPanel?.SetTexIconActive(active: false);
			_popupListItemPanel?.SetIconActive(active: true);
			_popupListItemPanel?.SetIconSprite("SP_ComRoleMapLevel");
			_popupListItemPanel?.SetTxtRActive(active: true);
			_popupListItemPanel?.SetTxtRNewTxt("ExploreLv_Value", currentExploreLevelRewardData?.GetExploreLevel().ToString() ?? "0");
			_popupListItemPanel?.SetTxtRTxtColor("#ac8839");
			LguiUtil.Instance.SetLocalTextNew(GetText(30), "ExploreRewardGet_Text");
			RefreshExploreRewardScrollView();
		}
	}

	private void RefreshExploreRewardScrollView()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		CountryExploreLevelData countryExploreLevelData = ExploreLevelModel.Instance.GetCountryExploreLevelData(1);
		if (countryExploreLevelData == null)
		{
			return;
		}
		CountryExploreLevelRewardData currentExploreLevelRewardData = countryExploreLevelData.GetCurrentExploreLevelRewardData();
		if (currentExploreLevelRewardData == null)
		{
			return;
		}
		CountryExploreLevelRewardData exploreLevelRewardData = countryExploreLevelData.GetExploreLevelRewardData(currentExploreLevelRewardData.GetExploreLevel() + 1);
		if (exploreLevelRewardData == null)
		{
			RewardsView?.RebuildRewardsByData(new List<TItem>());
			RewardsView?.SetTitleNewTxt("ExploreLvFull_Text");
			return;
		}
		Dictionary<int, int> dropItemNumMap = exploreLevelRewardData.GetDropItemNumMap();
		List<TItem> list = new List<TItem>();
		if (dropItemNumMap != null)
		{
			foreach (KeyValuePair<int, int> item3 in dropItemNumMap)
			{
				TItem item2 = new TItem
				{
					ItemData = new InventoryDefine.GetItemData(item3.Key, 0),
					Count = item3.Value
				};
				list.Add(item2);
			}
		}
		RewardsView?.RebuildRewardsByData(list);
		RewardsView?.SetTitleNewTxt("ExploreNextLv_Text");
	}

	protected override void OnBeforeDestroy()
	{
		_difficultyView?.ClearChildren();
		base.OnBeforeDestroy();
	}
}
