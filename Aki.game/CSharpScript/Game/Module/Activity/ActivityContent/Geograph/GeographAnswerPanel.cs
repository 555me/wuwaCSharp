using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.WorldMap.SubViews.SceneGameplayPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographAnswerPanel : WorldMapSecondaryUiLayoutA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshPhotoAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographAnswerPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographAnswerPanel geographAnswerPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				if (geographAnswerPanel._photoItem != null)
				{
					goto IL_00a6;
				}
				UUIItem item = geographAnswerPanel.GetItem(43);
				if (item != null)
				{
					item.SetUIActive(true);
					geographAnswerPanel._photoItem = new GeographPhotoItem();
					UniTask val2 = geographAnswerPanel._photoItem.InitAsync("UiItem_MapTipsAPic", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPhotoAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				goto end_IL_000e;
				IL_00a6:
				geographAnswerPanel._photoItem.SetLevel(geographAnswerPanel._levelId);
				goto end_IL_000e;
				IL_009f:
				val.GetResult();
				goto IL_00a6;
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

	private int _levelId;

	private GeographPhotoItem? _photoItem;

	private SceneGameplayTipGrid? _rewardGrid;

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length != 0 && param[0] is GeographAnswerMarkItem geographAnswerMarkItem)
		{
			LayoutContext.MarkItem = geographAnswerMarkItem;
			_levelId = ActivityGeographModel.Instance.GetLevelIdByAnswerMarkId(geographAnswerMarkItem.MarkId);
			ActivityGeographModel.Instance.SetPendingPhotoLevelId(_levelId);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaAndIconByConfigOrDynamicConfigMarkItem(LayoutContext);
			UpdateTopRightIconActive();
			string descriptionTextId = ActivityGeographConfig.Instance.GetDescriptionTextId(_levelId);
			LguiUtil.Instance.TrySetLocalTextNew(LayoutContext.DescriptionText, descriptionTextId);
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			UpdateEnableFastMoveLayout();
			UniTaskExtensions.Forget(RefreshPhotoAsync());
			RefreshReward();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshPhotoAsync_003Ed__6))]
	private UniTask RefreshPhotoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPhotoAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPhotoAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshReward()
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		int rewardDrop = ActivityGeographConfig.Instance.GetRewardDrop(_levelId);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (rewardDrop != 0)
		{
			foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(rewardDrop))
			{
				dictionary[dropPackagePreviewItem.ItemData.ItemId] = dropPackagePreviewItem.Count;
			}
		}
		if (_rewardGrid == null)
		{
			UUIItem? item = GetItem(8);
			AActor val = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
			Nullable val2 = ((verticalLayout != null) ? new Nullable(((ULGUIBehaviour)verticalLayout).RootUIComp) : ((Nullable)null));
			if (val == null || !val2.HasValue)
			{
				return;
			}
			_rewardGrid = new SceneGameplayTipGrid();
			SceneGameplayTipGrid? rewardGrid = _rewardGrid;
			LguiUtil instance = LguiUtil.Instance;
			Nullable val3 = val2;
			rewardGrid.Initialize(instance.DuplicateActor(val, (USceneComponent?)(object)(val3.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val3.GetValueOrDefault()) : null)));
			_rewardGrid.SetBtnPreviewVisible(visible: false);
		}
		if (dictionary.Count == 0)
		{
			_rewardGrid.SetUiActive(visibility: false);
			return;
		}
		_rewardGrid.Refresh(dictionary, "FirstReward", useNew: false, ActivityGeographModel.Instance.IsRewarded(_levelId));
		_rewardGrid.SetUiActive(visibility: true);
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(7);
		if (verticalLayout2 != null)
		{
			UUIItem val4 = ((ULGUIBehaviour)verticalLayout2).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(true);
			}
		}
	}
}
