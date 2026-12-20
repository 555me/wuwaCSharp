using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Darts;

public class DartsPanel : WorldMapSecondaryUiLayoutA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPanel dartsPanel = _003C_003E4__this;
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
						goto IL_0118;
					}
					val2 = ((WorldMapSecondaryUiLayoutA)dartsPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				UUIVerticalLayout? verticalLayout = dartsPanel.GetVerticalLayout(7);
				dartsPanel.RewardLayout = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
				UUIItem? item = dartsPanel.GetItem(8);
				AActor val3 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val3 != null)
				{
					dartsPanel.RewardView = new RewardItemBar();
					val2 = dartsPanel.RewardView.CreateThenShowByActorAsync(val3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_0118;
				}
				goto end_IL_000e;
				IL_0118:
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
	private struct _003CRefreshRewardsAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsMapMarkDisplayData displayData;

		public DartsPanel _003C_003E4__this;

		public int mapMarkId;

		private DartsMapModeDisplayData _003Cmode301_003E5__2;

		private Awaiter<DartsValueResult<bool>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPanel dartsPanel = _003C_003E4__this;
			try
			{
				Awaiter<DartsValueResult<bool>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				_003Cmode301_003E5__2 = displayData.Modes.Find((DartsMapModeDisplayData mode) => mode.Mode == EDartsMode.M301);
				if (_003Cmode301_003E5__2 != null && dartsPanel.RewardView != null)
				{
					dartsPanel.SetRewardActive(active: false);
					val = DartsController.Instance.QueryLevelCompleted(displayData.LevelGroupId, _003Cmode301_003E5__2.LevelId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<bool>>, _003CRefreshRewardsAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				dartsPanel.SetRewardActive(active: false);
				goto end_IL_000e;
				IL_00e1:
				DartsValueResult<bool> result = val.GetResult();
				if (dartsPanel.IsUiOpen && !dartsPanel.IsDestroyOrDestroying && dartsPanel.LayoutContext?.MarkItem is ConfigMarkItem configMarkItem && configMarkItem.MarkConfigId == mapMarkId)
				{
					if (!result.Success)
					{
						Log.Instance.Error((ELogModule)47, (ELogAuthor)105, result.Message, default(ReadOnlySpan<(string, object)>));
					}
					dartsPanel.SetRewardActive(active: true);
					dartsPanel.RewardItems.Clear();
					List<DartsRewardItem>.Enumerator enumerator = _003Cmode301_003E5__2.RewardPreview.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DartsRewardItem current = enumerator.Current;
							dartsPanel.RewardItems.Add(new TItem(new InventoryDefine.GetItemData(current.ItemId, 0), current.Count));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					dartsPanel.RewardView.SetTitleNewTxt("Dart_MapRewardTitle1");
					dartsPanel.RewardView.RebuildRewardsByLevelRewardData(new CommonLevelPlayPanelRewardData
					{
						FinishRecord = (result.Success && result.Value),
						ItemList = dartsPanel.RewardItems
					});
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmode301_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmode301_003E5__2 = null;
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

	private const string REWARD_TITLE_KEY = "Dart_MapRewardTitle1";

	private RewardItemBar? RewardView;

	private UUIItem? RewardLayout;

	private readonly List<TItem> RewardItems = new List<TItem>();

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(40);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIItem? item3 = GetItem(14);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(56);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		SetRewardActive(active: false);
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] parameters)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (parameters.Length != 0 && parameters[0] is ConfigMarkItem configMarkItem)
		{
			LayoutContext.MarkItem = configMarkItem;
			DartsValueResult<DartsMapMarkDisplayData> mapMarkDisplayData = DartsController.Instance.GetMapMarkDisplayData(configMarkItem.MarkConfigId);
			if (!mapMarkDisplayData.Success)
			{
				Log.Instance.Error((ELogModule)47, (ELogAuthor)105, mapMarkDisplayData.Message, default(ReadOnlySpan<(string, object)>));
			}
			DartsMapMarkDisplayData dartsMapMarkDisplayData = (mapMarkDisplayData.Success ? mapMarkDisplayData.Value : null);
			if (dartsMapMarkDisplayData == null)
			{
				SetRewardActive(active: false);
			}
			else
			{
				UniTaskExtensions.Forget(RefreshRewardsAsync(dartsMapMarkDisplayData, configMarkItem.MarkConfigId));
			}
			UpdateEnableFastMoveLayout();
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRewardsAsync_003Ed__8))]
	private UniTask RefreshRewardsAsync(DartsMapMarkDisplayData displayData, int mapMarkId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRewardsAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.displayData = displayData;
		obj.mapMarkId = mapMarkId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRewardsAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetRewardActive(bool active)
	{
		UUIItem? rewardLayout = RewardLayout;
		if (rewardLayout != null)
		{
			rewardLayout.SetUIActive(active);
		}
		RewardView?.SetActive(active);
	}
}
