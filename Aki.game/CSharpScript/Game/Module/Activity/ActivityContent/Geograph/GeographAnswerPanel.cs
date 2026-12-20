using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographAnswerPanel : WorldMapSecondaryUiLayoutA
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public RewardItemBar panel;

		public UUIItem template;

		internal UniTask _003COnBeforeStartAsync_003Eb__0()
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			return panel.CreateThenShowByActorAsync(((UActorComponent)template).GetOwner());
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographAnswerPanel _003C_003E4__this;

		private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

		private UiAsyncTask _003Ctask_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographAnswerPanel geographAnswerPanel = _003C_003E4__this;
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
						goto IL_013b;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass3_0();
					val2 = ((WorldMapSecondaryUiLayoutA)geographAnswerPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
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
				_003C_003E8__1.template = geographAnswerPanel.GetItem(8);
				if (_003C_003E8__1.template != null)
				{
					_003C_003E8__1.panel = new RewardItemBar
					{
						SkipDestroyActor = true
					};
					_003Ctask_003E5__2 = new UiAsyncTask("GeographAnswerPanel.InitReward", () =>
					{
						//IL_0013: Unknown result type (might be due to invalid IL or missing references)
						return _003C_003E8__1.panel.CreateThenShowByActorAsync(((UActorComponent)_003C_003E8__1.template).GetOwner());
					});
					val2 = geographAnswerPanel.RunAsyncTask(_003Ctask_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_013b;
				}
				goto end_IL_000e;
				IL_013b:
				val.GetResult();
				if (geographAnswerPanel.IsDestroyOrDestroying || geographAnswerPanel.WaitToDestroy)
				{
					_003C_003E8__1.panel.Destroy();
				}
				else if (_003Ctask_003E5__2.Status != EUiAsyncTaskStatus.Completed)
				{
					_003C_003E8__1.panel.Destroy();
					_003C_003E8__1.template.SetUIActive(false);
					Log.Instance.Error((ELogModule)202, (ELogAuthor)124, "图寻地图详情奖励初始化失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					_003C_003E8__1.panel.SetTitleNewTxt("FirstPassReward");
					_003C_003E8__1.panel.SetUiActive(visibility: false);
					geographAnswerPanel._rewardPanel = _003C_003E8__1.panel;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Ctask_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Ctask_003E5__2 = null;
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
	private struct _003CRefreshPhotoAsync_003Ed__7 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPhotoAsync_003Ed__7>(ref val, ref this);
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

	private RewardItemBar? _rewardPanel;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		base.SetupWorldMapSecondaryUiLayout();
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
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

	[AsyncStateMachine(typeof(_003CRefreshPhotoAsync_003Ed__7))]
	private UniTask RefreshPhotoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPhotoAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPhotoAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		_rewardPanel?.Destroy();
		_rewardPanel = null;
		base.OnBeforeDestroy();
	}

	private void RefreshReward()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RewardItemBar rewardPanel = _rewardPanel;
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		UUIItem val = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
		if (rewardPanel == null || val == null)
		{
			return;
		}
		int rewardDrop = ActivityGeographConfig.Instance.GetRewardDrop(_levelId);
		List<TItem> list = ((rewardDrop != 0) ? RewardConfig.Instance.GetDropPackagePreviewItemList(rewardDrop) : new List<TItem>());
		val.SetUIActive(false);
		rewardPanel.SetUiActive(visibility: false);
		rewardPanel.RebuildRewardsByLevelRewardData(new CommonLevelPlayPanelRewardData
		{
			ItemList = list,
			FinishRecord = ActivityGeographModel.Instance.IsRewarded(_levelId)
		});
		bool flag = list.Count > 0;
		rewardPanel.SetUiActive(flag);
		val.SetUIActive(flag);
		if (!flag)
		{
			return;
		}
		UUIItem val2 = val;
		while (val2 != null && val2 != RootItem)
		{
			if (!val2.IsUIActiveSelf())
			{
				val2.SetUIActive(true);
			}
			val2 = val2.GetParentAsUIItem();
		}
	}
}
