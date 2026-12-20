using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaResultView(UiViewInfo viewInfo) : GachaSceneView(viewInfo)
{
	private enum EComponent
	{
		ExtraRewardRootItem,
		ExtraRewardGridLayout,
		AdditionalRewardRootItem,
		AdditionalRewardGridLayout,
		NextBtn,
		ContentRootItem,
		ShareBtn,
		ShareReward,
		ShareRewardTip
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleMultiGacha_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaResultView _003C_003E4__this;

		public GachaResult[] dataList;

		private GachaMultipleResultItem _003CgachaMultipleResultItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaResultView gachaResultView = _003C_003E4__this;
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
						goto IL_0203;
					}
					_003CgachaMultipleResultItem_003E5__2 = new GachaMultipleResultItem();
					val2 = _003CgachaMultipleResultItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_MultiGacha", gachaResultView.GetItem(5));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleMultiGacha_003Ed__22>(ref val, ref this);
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
				UUIGridLayout gachaResultItemLayout = _003CgachaMultipleResultItem_003E5__2.GetGachaResultItemLayout();
				gachaResultView.GachaResultLayout = new GenericLayout<GachaResultItemNew, GachaResult>((UUILayoutBase)(object)gachaResultItemLayout, gachaResultView.InitGachaResultItem);
				Dictionary<int, int> rewardMap = new Dictionary<int, int>();
				Dictionary<int, int> rewardMap2 = new Dictionary<int, int>();
				GachaResult[] array = dataList;
				foreach (GachaResult gachaResult in array)
				{
					if (gachaResult.Proto_ExtraRewards != null && gachaResult.Proto_ExtraRewards.Count > 0)
					{
						gachaResultView.CoverRewardListToMap(gachaResult.Proto_ExtraRewards, rewardMap);
					}
					GachaReward proto_BottomExtraReward = gachaResult.Proto_BottomExtraReward;
					if (proto_BottomExtraReward != null && proto_BottomExtraReward.ItemId > 0 && proto_BottomExtraReward.ItemCount > 0)
					{
						gachaResultView.CoverRewardToMap(proto_BottomExtraReward, rewardMap2);
					}
				}
				List<TItem> rewardArray = gachaResultView.CoverRewardMapToItemList(rewardMap);
				gachaResultView.RefreshExtraReward(rewardArray);
				List<TItem> rewardArray2 = gachaResultView.CoverRewardMapToItemList(rewardMap2);
				gachaResultView.RefreshAdditionalReward(rewardArray2);
				List<GachaResult> list = new List<GachaResult>(dataList);
				list.Sort((GachaResult a, GachaResult b) =>
				{
					int num2 = InventoryConfig.Instance.GetItemConfigData(a.Proto_GachaReward.ItemId)?.QualityId ?? 0;
					int num3 = InventoryConfig.Instance.GetItemConfigData(b.Proto_GachaReward.ItemId)?.QualityId ?? 0;
					if (num2 == num3)
					{
						int num4 = _003CHandleMultiGacha_003Eg__RevertType_007C22_0(GachaConfig.Instance.GetItemIdType(a.Proto_GachaReward.ItemId));
						return _003CHandleMultiGacha_003Eg__RevertType_007C22_0(GachaConfig.Instance.GetItemIdType(b.Proto_GachaReward.ItemId)) - num4;
					}
					return num3 - num2;
				});
				val2 = gachaResultView.GachaResultLayout.RefreshByDataAsync(list.ToArray());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleMultiGacha_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_0203;
				IL_0203:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgachaMultipleResultItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgachaMultipleResultItem_003E5__2 = null;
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
	private struct _003CHandleSingleGacha_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaResultView _003C_003E4__this;

		public GachaResult data;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaResultView gachaResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0107;
					}
					val2 = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_SingleGacha", gachaResultView.GetItem(5), null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CHandleSingleGacha_003Ed__23>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				if (result != null)
				{
					gachaResultView.SingleGachaResultItem = new GachaResultItemNew();
					UniTask val3 = gachaResultView.SingleGachaResultItem.CreateThenShowByActorAsync(result);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleSingleGacha_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0107;
				}
				goto end_IL_000e;
				IL_0107:
				val.GetResult();
				gachaResultView.SingleGachaResultItem.Update(data);
				Dictionary<int, int> rewardMap = new Dictionary<int, int>();
				Dictionary<int, int> rewardMap2 = new Dictionary<int, int>();
				if (data.Proto_ExtraRewards != null && data.Proto_ExtraRewards.Count > 0)
				{
					gachaResultView.CoverRewardListToMap(data.Proto_ExtraRewards, rewardMap);
				}
				GachaReward proto_BottomExtraReward = data.Proto_BottomExtraReward;
				if (proto_BottomExtraReward != null && proto_BottomExtraReward.ItemId > 0 && proto_BottomExtraReward.ItemCount > 0)
				{
					gachaResultView.CoverRewardToMap(proto_BottomExtraReward, rewardMap2);
				}
				List<TItem> rewardArray = gachaResultView.CoverRewardMapToItemList(rewardMap);
				gachaResultView.RefreshExtraReward(rewardArray);
				List<TItem> rewardArray2 = gachaResultView.CoverRewardMapToItemList(rewardMap2);
				gachaResultView.RefreshAdditionalReward(rewardArray2);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaResultView gachaResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011c;
				}
				GachaResult[] curGachaResult = GachaModel.Instance.CurGachaResult;
				if (curGachaResult != null && curGachaResult.Length != 0)
				{
					gachaResultView.ExtraRewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)gachaResultView.GetGridLayout(1), gachaResultView.InitRewardItem);
					gachaResultView.AdditionalRewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)gachaResultView.GetGridLayout(3), gachaResultView.InitRewardItem);
					gachaResultView.ShareRewardInfo = new ShareRewardInfo();
					List<UniTask> list = new List<UniTask> { gachaResultView.ShareRewardInfo.OnlyCreateByActorAsync(((UActorComponent)gachaResultView.GetItem(8)).GetOwner()) };
					if (curGachaResult.Length == 1)
					{
						list.Add(gachaResultView.HandleSingleGacha(curGachaResult[0]));
					}
					else
					{
						list.Add(gachaResultView.HandleMultiGacha(curGachaResult));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_011c;
				}
				goto end_IL_000e;
				IL_011c:
				val.GetResult();
				gachaResultView.AddChild(gachaResultView.ShareRewardInfo);
				UUIButtonComponent? button = gachaResultView.GetButton(6);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
				}
				UUIItem? item = gachaResultView.GetItem(7);
				if (item != null)
				{
					item.SetUIActive(false);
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

	private bool HideExtraReward;

	private GachaResultItemNew? SingleGachaResultItem;

	private GenericLayout<GachaResultItemNew, GachaResult>? GachaResultLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? ExtraRewardLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? AdditionalRewardLayout;

	private ShareRewardInfo? ShareRewardInfo;

	private readonly Action NextBtn = () =>
	{
		if (UiManager.Instance.IsViewHide(EUiViewName.GachaScanView) || UiManager.Instance.IsViewHide(EUiViewName.DrawMainView))
		{
			Log.Instance.Info((ELogModule)160, (ELogAuthor)35, "点击过快，之前界面仍未关闭", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.CloseGachaSceneView);
		}
	};

	private readonly Action OnClickShare = () =>
	{
		ChannelController.Instance.ShareGacha(GachaModel.Instance.CurGachaResult);
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(1, typeof(UUIGridLayout)),
			(5, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIGridLayout)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, NextBtn),
			(6, OnClickShare)
		};
	}

	protected override void OnAfterInitComponentsData()
	{
		HideExtraReward = (OpenParam as IGachaViewOpenData)?.ResultViewHideExtraReward ?? false;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		BlackScreenController.Instance.RemoveBlackScreen("Close", "GachaSkip");
		RefreshShare();
	}

	protected override void OnAfterShow()
	{
		KuroSdkController.Instance.TryOpenReview();
	}

	protected override void OnBeforeDestroy()
	{
		CameraController.Instance.SetViewTarget((AActor?)(object)UiCameraModel.Instance.UiCamera?.GetCameraActor(), "GachaResultView.OnBeforeDestroy", 0f, (EViewTargetBlendFunction)0);
		MenuController.Instance.OpenAllFilter();
	}

	protected override void AfterAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFirstShare, (Action)RefreshShare);
	}

	protected override void AfterRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFirstShare, (Action)RefreshShare);
	}

	private void RefreshShare()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (!ChannelController.Instance.CouldShare())
		{
			return;
		}
		GachaResult[] curGachaResult = GachaModel.Instance.CurGachaResult;
		int num = 0;
		if (curGachaResult.Length == 1)
		{
			if (GetItemQuality(curGachaResult[0].Proto_GachaReward.ItemId) < 5)
			{
				return;
			}
			num = ((GachaConfig.Instance.GetItemIdType(curGachaResult[0].Proto_GachaReward.ItemId) == InventoryDefine.EItemDataType.WeaponItem) ? 4 : 3);
		}
		else
		{
			num = 5;
		}
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
		Nullable config = ConfigShareRewardById.GetConfig(num, true);
		if (!config.HasValue)
		{
			return;
		}
		bool flag = ChannelModel.Instance.CouldGetShareReward((EShareActionId)num);
		Log.Instance.Info((ELogModule)160, (ELogAuthor)28, "刷新分享按钮", new ReadOnlySpan<(string, object)>(("showShareReward", (object)flag)));
		GetItem(7).SetUIActive(flag);
		if (!flag)
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>();
		ShareReward value = config.Value;
		foreach (KeyValuePair<int, int> item in value.Reward())
		{
			list.Add((item.Key, item.Value));
		}
		(int, int) tuple = list[0];
		ShareRewardInfo?.SetItemInfo(tuple.Item1, tuple.Item2);
	}

	private int RewardItemSort(TItem a, TItem b)
	{
		int itemId = a.ItemData.ItemId;
		int itemId2 = b.ItemData.ItemId;
		int? num = InventoryConfig.Instance.GetItemConfigData(itemId)?.QualityId;
		int? num2 = InventoryConfig.Instance.GetItemConfigData(itemId2)?.QualityId;
		if (num == num2)
		{
			return itemId - itemId2;
		}
		return num2.Value - num.Value;
	}

	private void RefreshExtraReward(List<TItem>? rewardArray)
	{
		if (rewardArray != null && rewardArray.Count > 0 && !HideExtraReward)
		{
			GetItem(0).SetUIActive(true);
			ExtraRewardLayout.RefreshByData(rewardArray);
		}
		else
		{
			GetItem(0).SetUIActive(false);
		}
	}

	private void RefreshAdditionalReward(List<TItem>? rewardArray)
	{
		if (rewardArray != null && rewardArray.Count > 0 && !HideExtraReward)
		{
			GetItem(2).SetUIActive(true);
			AdditionalRewardLayout.RefreshByData(rewardArray);
		}
		else
		{
			GetItem(2).SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CHandleMultiGacha_003Ed__22))]
	public UniTask HandleMultiGacha(GachaResult[] dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleMultiGacha_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleMultiGacha_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleSingleGacha_003Ed__23))]
	private UniTask HandleSingleGacha(GachaResult data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleSingleGacha_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleSingleGacha_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CoverRewardListToMap(IReadOnlyList<GachaReward> rewardList, Dictionary<int, int> rewardMap)
	{
		foreach (GachaReward reward in rewardList)
		{
			CoverRewardToMap(reward, rewardMap);
		}
	}

	private void CoverRewardToMap(GachaReward reward, Dictionary<int, int> rewardMap)
	{
		int num = (rewardMap.TryGetValue(reward.ItemId, out var value) ? value : 0);
		int value2 = reward.ItemCount + num;
		if (rewardMap.ContainsKey(reward.ItemId))
		{
			rewardMap[reward.ItemId] = value2;
		}
		else
		{
			rewardMap.Add(reward.ItemId, value2);
		}
	}

	private List<TItem>? CoverRewardMapToItemList(Dictionary<int, int> rewardMap)
	{
		if (rewardMap == null || rewardMap.Count == 0)
		{
			return null;
		}
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in rewardMap)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			list.Add(item);
		}
		list.Sort(RewardItemSort);
		return list;
	}

	public int GetItemQuality(int itemId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		switch (GachaConfig.Instance.GetItemIdType(itemId))
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(itemId);
			if (roleInfoById.HasValue)
			{
				RoleInfo value2 = roleInfoById.Value;
				result = value2.QualityId;
			}
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId);
			if (weaponConfigByItemId.HasValue)
			{
				WeaponConf value = weaponConfigByItemId.Value;
				result = value.QualityId;
			}
			break;
		}
		}
		return result;
	}

	private GachaResultItemNew InitGachaResultItem()
	{
		return new GachaResultItemNew();
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	[CompilerGenerated]
	internal static int _003CHandleMultiGacha_003Eg__RevertType_007C22_0(InventoryDefine.EItemDataType type)
	{
		return type switch
		{
			InventoryDefine.EItemDataType.RoleItem => 2, 
			InventoryDefine.EItemDataType.WeaponItem => 1, 
			_ => 0, 
		};
	}
}
