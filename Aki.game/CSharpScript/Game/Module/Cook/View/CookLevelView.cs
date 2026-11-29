using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookLevelView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public enum ECookLevelDefine
	{
		NameText,
		InfoText,
		SumExpText,
		ExpBarSprite,
		ConfirmItem,
		LeftButton,
		RightButton,
		RewardItemHorizontalLayout,
		RewardLayoutItem,
		TypeIconTexture,
		RewardItem,
		PnlStar,
		TxtConfirm
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CookLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CookLevelView cookLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					cookLevelView.ConfirmItem = new ConfirmItem();
					UniTask val = cookLevelView.ConfirmItem.Initialize(cookLevelView.GetItem(4));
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
				cookLevelView.ConfirmItem.BindOnClickedCallback(cookLevelView.OnClick);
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

	private GenericLayout<LevelRewardItem, IRewardData>? RewardItemLayout;

	private List<IRewardData>? TmpRewardItem;

	private ConfirmItem? ConfirmItem;

	private GenericLayoutNew<StarItem>? StarLayout;

	private readonly Func<LevelRewardItem> InitReward = () => new LevelRewardItem();

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, (Action)(() =>
		{
			OnLeft();
		}));
		num++;
		span2[num] = (6, (Action)(() =>
		{
			OnRight();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		DisableRedDot();
		if (RewardItemLayout != null)
		{
			RewardItemLayout.ClearChildren();
			RewardItemLayout = null;
		}
		StarLayout.ClearChildren();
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

	protected override void OnStart()
	{
		RewardItemLayout = new GenericLayout<LevelRewardItem, IRewardData>((UUILayoutBase)(object)GetHorizontalLayout(7), InitReward);
		TmpRewardItem = new List<IRewardData>();
		LguiUtil.Instance.SetLocalText(GetText(12), "CookUpgradeButtonText");
		StarLayout = new GenericLayoutNew<StarItem>((UUILayoutBase)(object)GetHorizontalLayout(11), OnCreateStarProxy);
		CookModel.Instance.CurrentCookViewType = ECookDataType.CookLevel;
		CookModel.Instance.SelectedCookerLevel = CookModel.Instance.GetCookerInfo().CookingLevel;
		Refresh();
		OnShowRedDot();
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.PopItem?.SetTexBgVisible(bVisible: false);
		RefreshConfirmButton();
	}

	private ILayoutItem<StarItem>? OnCreateStarProxy(object? data, UUIItem uiItem, int index)
	{
		if (!(data is bool state))
		{
			return null;
		}
		StarItem starItem = new StarItem();
		starItem.CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		starItem.SetState(state);
		return new LayoutItem<StarItem>
		{
			Key = index,
			Value = starItem
		};
	}

	private void OnShowRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.CookerLevelMain, ConfirmItem.GetRedDot());
	}

	public void DisableRedDot()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.CookerLevelMain);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpgradeCookerLevel, (Action)ShowRewardView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpgradeCookerLevel, (Action)ShowRewardView);
	}

	public void ShowView()
	{
		SetActive(visibility: true);
	}

	private void Update()
	{
		CookModel.Instance.SelectedCookerLevel = CookModel.Instance.GetCookerInfo().CookingLevel;
		Refresh();
	}

	private void ShowRewardView()
	{
		if (TmpRewardItem.Count != 0)
		{
			Update();
		}
	}

	private void Refresh()
	{
		RefreshTypeIconTexture();
		RefreshName();
		RefreshInfo();
		RefreshLevel();
		RefreshSumExp();
		RefreshExpBarSprite();
		RefreshConfirmButton();
		RefreshRewardList();
		RefreshLeftAndRightButtonEnable();
		RefreshRewardItem();
	}

	private void RefreshTypeIconTexture()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_CookingType");
		SetTextureByPath(resourcePath, GetTexture(9));
	}

	private void RefreshName()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CookLevel cookLevelByLevel = CookModel.Instance.GetCookLevelByLevel(CookModel.Instance.SelectedCookerLevel);
		string localText = CookConfig.Instance.GetLocalText(cookLevelByLevel.Name);
		GetText(0).SetText(localText, true);
	}

	private void RefreshInfo()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CookLevel cookLevelByLevel = CookModel.Instance.GetCookLevelByLevel(CookModel.Instance.SelectedCookerLevel);
		string localText = CookConfig.Instance.GetLocalText(cookLevelByLevel.AttributesDescription);
		GetText(1).SetText(localText, true);
	}

	private void RefreshLevel()
	{
		int cookerMaxLevel = CookModel.Instance.GetCookerMaxLevel();
		List<bool> list = new List<bool>(cookerMaxLevel);
		for (int i = 0; i < CookModel.Instance.SelectedCookerLevel; i++)
		{
			list.Add(item: true);
		}
		for (int j = CookModel.Instance.SelectedCookerLevel; j < cookerMaxLevel; j++)
		{
			list.Add(item: false);
		}
		StarLayout.RebuildLayoutByDataNew(list);
	}

	private void RefreshSumExp()
	{
		int totalProficiencys = CookModel.Instance.GetCookerInfo().TotalProficiencys;
		string text = "";
		if (CookModel.Instance.SelectedCookerLevel == CookModel.Instance.GetCookerMaxLevel())
		{
			text = "MAX";
		}
		else
		{
			int sumExpByLevel = CookModel.Instance.GetSumExpByLevel(CookModel.Instance.SelectedCookerLevel);
			text = $"{totalProficiencys}/{sumExpByLevel}";
		}
		GetText(2).SetText(text, true);
	}

	private void RefreshExpBarSprite()
	{
		int totalProficiencys = CookModel.Instance.GetCookerInfo().TotalProficiencys;
		int sumExpByLevel = CookModel.Instance.GetSumExpByLevel(CookModel.Instance.SelectedCookerLevel);
		double floatPointFloor = MathUtils.Instance.GetFloatPointFloor((double)totalProficiencys / (double)sumExpByLevel, 3);
		floatPointFloor = ((floatPointFloor > 1.0) ? 1.0 : floatPointFloor);
		GetSprite(3).SetFillAmount((float)floatPointFloor);
	}

	private void RefreshConfirmButton()
	{
		ConfirmItem.SetEnable();
	}

	private void RefreshRewardList()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		TmpRewardItem.Clear();
		int dropIdByLevel = CookModel.Instance.GetDropIdByLevel(CookModel.Instance.SelectedCookerLevel);
		if (dropIdByLevel == -1)
		{
			GetItem(8).SetUIActive(false);
			return;
		}
		GetItem(8).SetUIActive(true);
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropIdByLevel);
		if (dropPackage.HasValue)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				DropPackage value = dropPackage.Value;
				if (num2 >= value.DropPreviewLength)
				{
					break;
				}
				value = dropPackage.Value;
				Nullable val = value.DropPreview(num);
				if (val.HasValue)
				{
					int selectedCookerLevel = CookModel.Instance.SelectedCookerLevel;
					int cookingLevel = CookModel.Instance.GetCookerInfo().CookingLevel;
					List<IRewardData>? tmpRewardItem = TmpRewardItem;
					RewardData rewardData = new RewardData();
					DicIntInt value2 = val.Value;
					rewardData.RewardId = value2.Key;
					value2 = val.Value;
					rewardData.Count = value2.Value;
					rewardData.IsGet = selectedCookerLevel < cookingLevel;
					tmpRewardItem.Add(rewardData);
				}
				num++;
			}
		}
		RewardItemLayout.RefreshByData(TmpRewardItem);
	}

	private void RefreshLeftAndRightButtonEnable()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)GetButton(5)).GetOwner();
		UActorComponent componentByClass = ((owner is AUIBaseActor) ? owner : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(CookModel.Instance.SelectedCookerLevel != 1);
		AActor owner2 = ((UActorComponent)GetButton(6)).GetOwner();
		UActorComponent componentByClass2 = ((owner2 is AUIBaseActor) ? owner2 : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass2 is UUIItem) ? componentByClass2 : null)).SetUIActive(CookModel.Instance.SelectedCookerLevel != CookModel.Instance.GetCookerMaxLevel());
	}

	private void RefreshRewardItem()
	{
		GetItem(10).SetUIActive(CookModel.Instance.SelectedCookerLevel != CookModel.Instance.GetCookerMaxLevel());
	}

	private void OnClick()
	{
		CookController.Instance.SendCertificateLevelRewardRequest();
	}

	private void OnLeft()
	{
		CookModel.Instance.SelectedCookerLevel--;
		Refresh();
	}

	private void OnRight()
	{
		CookModel.Instance.SelectedCookerLevel++;
		Refresh();
	}
}
