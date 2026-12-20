using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.WantedCriminal;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WantedCriminal;

public class WantedCriminalPanel : WorldMapSecondaryUiLayoutA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardsView_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WantedCriminalPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WantedCriminalPanel wantedCriminalPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				UUIVerticalLayout? verticalLayout = wantedCriminalPanel.GetVerticalLayout(7);
				wantedCriminalPanel.RewardLayout = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
				UUIItem? item = wantedCriminalPanel.GetItem(8);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null && ((UnrealObject)val2).IsValid())
				{
					wantedCriminalPanel.RewardsView = new RewardItemBar();
					UniTask val3 = wantedCriminalPanel.RewardsView.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardsView_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				}
				goto end_IL_000e;
				IL_00c4:
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WantedCriminalPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WantedCriminalPanel wantedCriminalPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						((WorldMapSecondaryUiLayoutA)wantedCriminalPanel).OnBeforeStartAsync(),
						wantedCriminalPanel.CreateRewardsView()
					});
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
				UUIVerticalLayout verticalLayout = wantedCriminalPanel.GetVerticalLayout(5);
				if (verticalLayout != null)
				{
					wantedCriminalPanel.ProgressListLayout = new GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>((UUILayoutBase)(object)verticalLayout, () => new MapVerticalLayoutItem());
				}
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

	private const string PROGRESS_TITLE_TEXT_ID = "MapMark_4051301_MarkDesc_estra1";

	private const string PROGRESS_LEFT_TEXT_ID = "MapMark_4051301_MarkDesc_estra2";

	private const string PROGRESS_RIGHT_TEXT_ID = "MapMark_4051301_MarkDesc_estra3";

	private const string REWARD_TITLE_TEXT_ID = "PassReward";

	private RewardItemBar? RewardsView;

	private UUIItem? RewardLayout;

	private GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>? ProgressListLayout;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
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

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is ConfigMarkItem markItem)
		{
			LayoutContext.MarkItem = markItem;
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaAndIconByConfigOrDynamicConfigMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			UpdateTopRightIconActive();
			UpdateEnableFastMoveLayout();
			RefreshProgressRow();
			RefreshProgressTitle();
			RefreshReward(markItem);
		}
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateRewardsView_003Ed__11))]
	private UniTask CreateRewardsView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardsView_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardsView_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshReward(ConfigMarkItem markItem)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RewardConfig instance = RewardConfig.Instance;
		MapMark value = markItem.MarkConfig.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.Reward);
		if (dropPackagePreviewItemList.Count <= 0)
		{
			SetRewardActive(active: false);
			return;
		}
		SetRewardActive(active: true);
		RewardsView?.SetTitleNewTxt("PassReward");
		RewardsView?.RebuildRewardsByLevelRewardData(new CommonLevelPlayPanelRewardData
		{
			FinishRecord = WantedCriminalModel.Instance.IsWantedCriminalFinished(),
			ItemList = dropPackagePreviewItemList
		});
	}

	private void SetRewardActive(bool active)
	{
		UUIItem? rewardLayout = RewardLayout;
		if (rewardLayout != null)
		{
			rewardLayout.SetUIActive(active);
		}
		RewardsView?.SetUiActive(active);
	}

	private void RefreshProgressTitle()
	{
		UUIItem? item = GetItem(26);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(36), "MapMark_4051301_MarkDesc_estra1");
	}

	private void RefreshProgressRow()
	{
		WantedProgressInfo progress = WantedCriminalModel.Instance.GetProgress();
		string rightText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MapMark_4051301_MarkDesc_estra3", (string)null) ?? "{0}/{1}", new string[2]
		{
			progress.Current.ToString(),
			progress.Total.ToString()
		});
		List<IMapSubViewListItemData> data = new List<IMapSubViewListItemData>
		{
			new MapSubViewListItemData
			{
				LeftTextId = "MapMark_4051301_MarkDesc_estra2",
				RightText = rightText,
				ShowBtnHelp = false,
				ShowIcon = false,
				ShowSprite = false,
				ShowScaleIcon = false
			}
		};
		ProgressListLayout?.RefreshByData(data);
	}
}
