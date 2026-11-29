using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueRewardView(UiViewInfo info) : UiViewBase(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueRewardView mapRogueRewardView = _003C_003E4__this;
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
						goto IL_0107;
					}
					mapRogueRewardView.BgItem = new MapRoguePopupBase();
					val2 = mapRogueRewardView.BgItem.CreateThenShowByActorAsync(((UActorComponent)mapRogueRewardView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				mapRogueRewardView.BtnConfirmInstance = new ButtonItem();
				val2 = mapRogueRewardView.BtnConfirmInstance.CreateThenShowByActorAsync(((UActorComponent)mapRogueRewardView.GetItem(5)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0107;
				IL_0107:
				val.GetResult();
				mapRogueRewardView.BtnConfirmInstance.SetFunction(mapRogueRewardView.OnConfirmBtnClick);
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

	private const string START_ANIM_EVENT = "InturnPlay";

	private int OpIncId;

	protected MapRoguePopupBase? BgItem;

	protected GenericLayout<RewardItemToggle, MapRogueRewardItemData>? RewardLayout;

	protected ButtonItem? BtnConfirmInstance;

	protected MapRogueOpSelectView? OpData;

	protected int CurrentSelectIndex = -1;

	private bool IsAllSelect;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnGiveUpBtnClick)) };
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

	protected override void OnStart()
	{
		OpIncId = (int)OpenParam;
		RewardLayout = new GenericLayout<RewardItemToggle, MapRogueRewardItemData>((UUILayoutBase)(object)GetHorizontalLayout(2), OnCreateRewardItem);
		OpData = MapRogueModel.Instance.GetOpData(OpIncId) as MapRogueOpSelectView;
		OpData.CloseViewFunc = CloseSelf;
		OpData.UpdateViewFunc = Refresh;
		IList<RogueResGainData> gainDataList = OpData.GetGainDataList();
		IsAllSelect = gainDataList.Count == OpData.MaxSelectCount;
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected void Refresh()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (OpData != null)
		{
			if (CurrentSelectIndex >= 0)
			{
				RewardLayout.GetLayoutItemByKey(CurrentSelectIndex)?.SetToggleState(bSelectOn: false, bFireEvent: true);
			}
			if (IsAllSelect)
			{
				((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
				BtnConfirmInstance?.SetLocalTextNew("RogueRes_FightGetAllItem_Desc");
				BtnConfirmInstance?.SetEnableClick(state: true);
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueRes_FightBooty_Desc");
			}
			else
			{
				((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(OpData.CanGiveUp);
				((UUISelectableComponent)GetButton(4)).SetSelfInteractive(!OpData.IsMax);
				BtnConfirmInstance?.SetLocalTextNew("RogueRes_FightGetItem_Desc");
				BtnConfirmInstance?.SetEnableClick(state: false);
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueRes_Event_Rewards_3", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { OpData.CurrentSelectCount, OpData.MaxSelectCount }));
			}
			RefreshLayout();
		}
	}

	private void RefreshLayout()
	{
		if (OpData != null)
		{
			List<MapRogueRewardItemData> data = CreateRewardItemDataList();
			RewardLayout.RefreshByData(data, null, playGridAnim: true);
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if ("InturnPlay" == param)
		{
			RefreshLayout();
		}
	}

	private int SortRewardData(MapRogueRewardItemData a, MapRogueRewardItemData b)
	{
		int isRole = (a.IsRole ? 1 : 0);
		int isRole2 = (b.IsRole ? 1 : 0);
		if (isRole != isRole2)
		{
			return isRole2 - isRole;
		}
		if (isRole == 1 && isRole2 == 1)
		{
			return 0;
		}
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ConfigId);
		ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.ConfigId);
		if (itemConfigData.QualityId != itemConfigData2.QualityId)
		{
			return itemConfigData2.QualityId - itemConfigData.QualityId;
		}
		return 0;
	}

	private RewardItemToggle OnCreateRewardItem()
	{
		return new RewardItemToggle
		{
			IsAllSelect = IsAllSelect,
			OnExtendToggleClicked = OnExtendToggleClicked,
			OnCanExecuteChangeFunc = OnCanExecuteChangeFunc
		};
	}

	public override void CloseSelf()
	{
		if (OpData != null)
		{
			OpData.CloseViewFunc = null;
			OpData.UpdateViewFunc = null;
		}
		CloseMe();
	}

	private void OnGiveUpBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MapRogueGiveUpReward);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			OpData.Select(-2);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnConfirmBtnClick(int _)
	{
		if (IsAllSelect)
		{
			List<MapRogueRewardItemData> list = CreateRewardItemDataList();
			List<int> list2 = new List<int>();
			foreach (MapRogueRewardItemData item in list)
			{
				list2.Add(item.Index);
			}
			OpData.SelectAll(list2);
		}
		else
		{
			OpData.Select(CurrentSelectIndex);
		}
	}

	private List<MapRogueRewardItemData> CreateRewardItemDataList()
	{
		IList<RogueResGainData> gainDataList = OpData.GetGainDataList();
		List<MapRogueRewardItemData> list = new List<MapRogueRewardItemData>();
		for (int i = 0; i < gainDataList.Count; i++)
		{
			RogueResComplex rogueResComplex = gainDataList[i].RogueResComplex;
			if (rogueResComplex != null)
			{
				MapRogueRewardItemData item = new MapRogueRewardItemData
				{
					Index = i,
					ConfigId = rogueResComplex.ItemId,
					Count = rogueResComplex.Count,
					IsSelect = (!IsAllSelect && rogueResComplex.IsSelect),
					IsRole = rogueResComplex.IsRole
				};
				list.Add(item);
			}
		}
		list.Sort(SortRewardData);
		return list;
	}

	private void UnSelect()
	{
		CurrentSelectIndex = -1;
		((UUISelectableComponent)GetButton(5)).SetSelfInteractive(false);
	}

	private void Select(MapRogueRewardItemData data)
	{
		if (CurrentSelectIndex >= 0)
		{
			RewardLayout.GetLayoutItemByKey(CurrentSelectIndex)?.SetToggleState(bSelectOn: false);
		}
		CurrentSelectIndex = data.Index;
		((UUISelectableComponent)GetButton(5)).SetSelfInteractive(!data.IsSelect);
	}

	private void OnExtendToggleClicked(bool state, MapRogueRewardItemData data)
	{
		if (state)
		{
			Select(data);
		}
		else if (CurrentSelectIndex == data.Index)
		{
			UnSelect();
		}
	}

	private bool OnCanExecuteChangeFunc(bool state, MapRogueRewardItemData data)
	{
		if (!state)
		{
			if (OpData.IsMax)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
