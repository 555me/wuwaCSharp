using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerBuffView : UiViewBase
{
	private enum EChildType
	{
		ScrollViewBuffList,
		ItemBuffList,
		ItemCaption,
		ItemBuffDesc
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerBuffView _003C_003E4__this;

		private int _003CjumpIndex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Expected Obj, but got Unknown
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerBuffView CS_0024_003C_003E8__locals24 = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				List<ShipTowerBuffQuality> buffQualityList;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals24.InitDataParam();
					CS_0024_003C_003E8__locals24.PopupCaption = new PopupCaptionItem(CS_0024_003C_003E8__locals24.GetItem(2));
					CS_0024_003C_003E8__locals24.PopupCaption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals24.CloseMe();
					});
					CS_0024_003C_003E8__locals24.PopupCaption.SetHelpBtnActive(state: false);
					CS_0024_003C_003E8__locals24.ScrollView = new GenericScrollViewNew<ShipTowerBuffListItem, ShipTowerBuffQuality>(CS_0024_003C_003E8__locals24.GetScrollViewWithScrollbar(0), CS_0024_003C_003E8__locals24.CreateBuffListItem, null, isRefreshAsync: true);
					CS_0024_003C_003E8__locals24.ItemTipsComponent = new ItemTipsWithButtonComponent();
					val3 = CS_0024_003C_003E8__locals24.ItemTipsComponent.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(3)).GetOwner());
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
						return;
					}
					goto IL_00f5;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f5;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0259;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02c8;
					}
					IL_0259:
					val2.GetResult();
					if (CS_0024_003C_003E8__locals24.LoadedBuffPromise == null)
					{
						break;
					}
					val = CS_0024_003C_003E8__locals24.LoadedBuffPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_02c8;
					IL_00f5:
					val2.GetResult();
					TimerSystem.Instance.Delay((TTimerAction)CS_0024_003C_003E8__locals24.TimerFinishLoadedBuffPromise, 5000f, (Stat)null, (string)null, true, 1f);
					buffQualityList = ShipTowerModel.Instance.GetBuffQualityList(isSortData: true);
					_003CjumpIndex_003E5__2 = -1;
					for (int num2 = 0; num2 < buffQualityList.Count; num2++)
					{
						ShipTowerBuffQuality shipTowerBuffQuality = buffQualityList[num2];
						for (int num3 = 0; num3 < shipTowerBuffQuality.BuffList.Count; num3++)
						{
							if (shipTowerBuffQuality.BuffList[num3].IsSelected)
							{
								_003CjumpIndex_003E5__2 = num2;
								break;
							}
						}
						if (_003CjumpIndex_003E5__2 >= 0)
						{
							break;
						}
					}
					CS_0024_003C_003E8__locals24.LoadedBuffSumNum = 0;
					for (int num4 = 0; num4 < buffQualityList.Count; num4++)
					{
						CS_0024_003C_003E8__locals24.LoadedBuffSumNum += buffQualityList[num4].BuffList.Count;
					}
					if (CS_0024_003C_003E8__locals24.LoadedBuffSumNum > 0)
					{
						CS_0024_003C_003E8__locals24.LoadedBuffPromise = new CustomPromise<bool>();
						val3 = CS_0024_003C_003E8__locals24.ScrollView.RefreshByDataAsync(buffQualityList);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
							return;
						}
						goto IL_0259;
					}
					CS_0024_003C_003E8__locals24.ScrollView.RefreshByData(buffQualityList);
					goto end_IL_000e;
					IL_02c8:
					val.GetResult();
					break;
				}
				List<ShipTowerBuffListItem> scrollItemList = CS_0024_003C_003E8__locals24.ScrollView.GetScrollItemList();
				if (scrollItemList != null)
				{
					for (int num5 = 0; num5 < scrollItemList.Count; num5++)
					{
						scrollItemList[num5].UpdateBuffInfo();
					}
				}
				UUIItem itemByIndex = CS_0024_003C_003E8__locals24.ScrollView.GetItemByIndex((_003CjumpIndex_003E5__2 >= 0) ? _003CjumpIndex_003E5__2 : 0);
				if (itemByIndex != null)
				{
					CS_0024_003C_003E8__locals24.ScrollView.LateScrollTo(itemByIndex);
				}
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

	private PopupCaptionItem? PopupCaption;

	private GenericScrollViewNew<ShipTowerBuffListItem, ShipTowerBuffQuality>? ScrollView;

	private ItemTipsWithButtonComponent? ItemTipsComponent;

	private ShipTowerBuffData? SelectedData;

	private int LoadedBuffNum;

	private int LoadedBuffSumNum;

	private CustomPromise<bool>? LoadedBuffPromise;

	public ShipTowerBuffView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void InitDataParam()
	{
		ShipTowerBuffViewParams shipTowerBuffViewParams = OpenParam as ShipTowerBuffViewParams;
		int? num = shipTowerBuffViewParams?.BuffId;
		if (num.HasValue && num.GetValueOrDefault() != 0)
		{
			ShipTowerModel.Instance.GetBuffDataByBuffId(num.Value)?.SetSelected(isSelected: true);
			return;
		}
		int? stageId = shipTowerBuffViewParams?.StageId;
		ShipTowerModel.Instance.SelectDefaultBuff(stageId);
	}

	private static void InvokeOnUseBuff(object openParam, ShipTowerBuffData buffData, object? teamData)
	{
		if (openParam != null)
		{
			(openParam as ShipTowerBuffViewParams).OnUseBuff?.Invoke(buffData, teamData as ShipTowerTeamData);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		FinishLoadedBuffPromise();
		ItemTipsComponent?.Destroy();
		ItemTipsComponent = null;
		PopupCaption = null;
	}

	private void TimerFinishLoadedBuffPromise(float _)
	{
		FinishLoadedBuffPromise();
	}

	private void FinishLoadedBuffPromise()
	{
		if (LoadedBuffPromise != null && !LoadedBuffPromise.IsFulfilled)
		{
			LoadedBuffPromise.SetResult(true);
		}
	}

	private void OnClickBtnSelect(int _)
	{
		object? openParam = OpenParam;
		InvokeOnUseBuff(teamData: (openParam as ShipTowerBuffViewParams).TeamData, openParam: openParam, buffData: SelectedData);
	}

	private ShipTowerBuffListItem CreateBuffListItem()
	{
		return new ShipTowerBuffListItem
		{
			OnItemClickCallback = OnItemClickCallback,
			GetStageIdCallback = GetStageIdCallback,
			BuffComponentLoadedCallback = BuffComponentLoadedCallback
		};
	}

	private void BuffComponentLoadedCallback()
	{
		LoadedBuffNum++;
		if (LoadedBuffNum >= LoadedBuffSumNum)
		{
			FinishLoadedBuffPromise();
		}
	}

	private int? GetStageIdCallback()
	{
		return (OpenParam as ShipTowerBuffViewParams)?.TeamData?.StageId;
	}

	private void OnItemClickCallback(ShipTowerBuffData data)
	{
		SelectedData = data;
		UpdateButton();
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(SelectedData.ItemId);
		int? stageId = (OpenParam as ShipTowerBuffViewParams).StageId;
		tipsDataById.UpdateShowNumCallback = () => data.CanUseCount;
		tipsDataById.IsShowNumTextCallback = () => data.IsShowNumTextCallback(stageId);
		ItemTipsComponent.RefreshTips(tipsDataById);
		ItemTipsComponent.SetVisible(isShow: true);
		bool flag = data.AddToGetState();
		List<ShipTowerBuffListItem> list = ScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		for (int num = 0; num < list.Count; num++)
		{
			ShipTowerBuffListItem shipTowerBuffListItem = list[num];
			if (flag)
			{
				shipTowerBuffListItem.UpdateBuffInfo();
			}
			shipTowerBuffListItem.UpdateBuffSelected();
		}
	}

	private void UpdateButton()
	{
		ItemTipsComponent.ClearButtonList();
		ItemTipsComponent.SetLockStateVisible();
		object openParam = OpenParam;
		if ((openParam as ShipTowerBuffViewParams).OperationType != EShipTowerBuffOperationType.Use)
		{
			return;
		}
		ShipTowerBuffData? selectedData = SelectedData;
		if (selectedData == null || !selectedData.IsUnlock)
		{
			ItemTipsComponent.SetLockStateData(new ItemTipsLockStateData
			{
				TipsTextKey = "GhostShipItemLock_Text"
			});
			return;
		}
		int? stageId = (openParam as ShipTowerBuffViewParams).StageId;
		if (SelectedData != null && !SelectedData.IsCanUse(stageId))
		{
			ItemTipsComponent.SetLockStateData(new ItemTipsLockStateData
			{
				TipsTextKey = "GhostShipItemLimit_Text"
			});
			return;
		}
		List<IButtonInfo> list = new List<IButtonInfo>();
		ButtonInfo item = new ButtonInfo
		{
			Function = OnClickBtnSelect,
			Text = "GhostShipEquipBuff_Text",
			Index = 0
		};
		list.Add(item);
		ItemTipsComponent.RefreshButton(list);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		List<ShipTowerBuffQuality> buffQualityList = ShipTowerModel.Instance.GetBuffQualityList(isSortData: true);
		if (buffQualityList.Count == 0)
		{
			return null;
		}
		if (configParams.Length != 3)
		{
			return null;
		}
		if (!int.TryParse(configParams[1], out var result) || result < 0 || result >= buffQualityList.Count)
		{
			return null;
		}
		return (ScrollView?.GetScrollItemByIndex(result))?.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
