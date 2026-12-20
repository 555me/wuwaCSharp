using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Item;

internal class ItemRewardSelectContent : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectContent itemRewardSelectContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					itemRewardSelectContent.RoleDescribeComp = new RoleDescribeComponent();
					RoleDescribeComponent? roleDescribeComp = itemRewardSelectContent.RoleDescribeComp;
					AActor owner = ((UActorComponent)itemRewardSelectContent.GetItem(8)).GetOwner();
					UniTask val = roleDescribeComp.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
	private struct _003CPlayCloseSequenceAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectContent itemRewardSelectContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = itemRewardSelectContent.UiSequencePlayerInstance.PlaySequenceAsync("Close", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequenceAsync_003Ed__34>(ref val2, ref this);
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
	private struct _003CPlayStartSequenceAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectContent itemRewardSelectContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = itemRewardSelectContent.UiSequencePlayerInstance.PlaySequenceAsync("Start", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequenceAsync_003Ed__33>(ref val2, ref this);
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

	private UiSequencePlayer? UiSequencePlayerInstance;

	private RoleDescribeComponent? RoleDescribeComp;

	private Action OnClickBackButtonCallBack = () =>
	{
	};

	private Action<int, int> OnSelectItemCallBack = (int _, int __) =>
	{
	};

	private Action<int, int> OnConfirmButtonCallBack = (int _, int __) =>
	{
	};

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ButtonItem;

	private GenericLayout<ItemSelectRewardItem, ItemSelectRewardItemData>? Layout;

	private int CurrentSelectIndex;

	private int GiftPackageId;

	private bool IsPreview;

	private readonly List<int> CurrentRewardList = new List<int>();

	private ResonantChainOptionLimitInfo? LimitInfo;

	public void SetOnClickBackButtonCallBack(Action callback)
	{
		OnClickBackButtonCallBack = callback;
	}

	public void SetOnSelectItemCallBack(Action<int, int> callback)
	{
		OnSelectItemCallBack = callback;
	}

	public void SetOnConfirmButtonCallBack(Action<int, int> callback)
	{
		OnConfirmButtonCallBack = callback;
	}

	public void SetPreviewMode(bool isPreview)
	{
		IsPreview = isPreview;
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UiSequencePlayerInstance = new UiSequencePlayer(RootItem);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		ButtonItem = new ButtonItem(GetItem(6));
		Layout = new GenericLayout<ItemSelectRewardItem, ItemSelectRewardItemData>((UUILayoutBase)(object)GetHorizontalLayout(1), OnCreateRewardItem);
		CaptionItem.SetCloseCallBack(() =>
		{
			OnClickBackButtonCallBack();
		});
		CaptionItem.SetHelpCallBack(() =>
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			Nullable selectRolePerformanceConfig = GachaAccumulateConfig.Instance.GetSelectRolePerformanceConfig(GiftPackageId);
			if (selectRolePerformanceConfig.HasValue)
			{
				HelpController instance = HelpController.Instance;
				SelectRolePerformance value = selectRolePerformanceConfig.Value;
				instance.OpenHelpById(value.HelpId);
			}
		});
		ButtonItem.SetFunction(OnClickConfirmButton);
	}

	private void OnClickConfirmButton(int _)
	{
		OnConfirmButtonCallBack(CurrentSelectIndex, CurrentRewardList[CurrentSelectIndex]);
	}

	private ItemSelectRewardItem OnCreateRewardItem()
	{
		return new ItemSelectRewardItem();
	}

	private void OnClickToggle(int index)
	{
		CurrentSelectIndex = index;
		Refresh(GiftPackageId);
	}

	private bool IfHaveRoleCallBackItemNeedRole(int itemId)
	{
		int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(itemId);
		if (resonantItemRoleId == null)
		{
			return false;
		}
		int id = resonantItemRoleId[0];
		if (RoleModel.Instance.GetRoleInstanceById(id) == null)
		{
			return false;
		}
		return true;
	}

	private bool IfCanResonant(int itemId)
	{
		ResonantChainOptionLimitInfo limitInfo = LimitInfo;
		if (limitInfo == null)
		{
			return true;
		}
		foreach (ResonantChainOptionLimitItemInfo itemInfo in limitInfo.ItemInfos)
		{
			if (itemInfo.ItemId == itemId)
			{
				return itemInfo.Count < limitInfo.LimitNum;
			}
		}
		return true;
	}

	private void RefreshResonantItem()
	{
		int num = CurrentRewardList[CurrentSelectIndex];
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
		if (itemConfigData == null || itemConfigData.ShowTypes == null || Array.IndexOf(itemConfigData.ShowTypes, 30) < 0)
		{
			return;
		}
		if (IfHaveRoleCallBackItemNeedRole(num) && (IsPreview || IfCanResonant(num)))
		{
			int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(num);
			if (resonantItemRoleId != null && resonantItemRoleId.Length != 0)
			{
				string textStringId = ((RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(resonantItemRoleId[0]) <= 0) ? "CurrentResonantCountMax" : "CurrentResonantCount");
				GetItem(3).SetUIActive(true);
				int num2 = (RoleResonanceConfig.Instance?.GetResonanceMaxLevel() ?? 0) - RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(resonantItemRoleId[0]);
				LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
			}
		}
		else
		{
			GetItem(3).SetUIActive(false);
		}
	}

	private void RefreshInActiveItem()
	{
		if (IsPreview)
		{
			GetItem(5).SetUIActive(false);
			return;
		}
		int itemId = CurrentRewardList[CurrentSelectIndex];
		if (IfHaveRoleCallBackItemNeedRole(itemId) && IfCanResonant(itemId))
		{
			GetItem(5).SetUIActive(false);
			ButtonItem?.SetActive(visibility: true);
		}
		else
		{
			GetItem(5).SetUIActive(true);
			ButtonItem?.SetActive(visibility: false);
		}
	}

	public void SetLimitInfo(ResonantChainOptionLimitInfo? limitInfo)
	{
		LimitInfo = limitInfo;
	}

	public void Refresh(int giftPackageId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(giftPackageId);
		if (giftPackageConfig.HasValue)
		{
			GiftPackage val = giftPackageConfig.GetValueOrDefault();
			if ((int)val.Type == 6)
			{
				CurrentRewardList.Clear();
				val = giftPackageConfig.Value;
				foreach (KeyValuePair<int, int> item2 in val.Content())
				{
					CurrentRewardList.Add(item2.Key);
				}
				GiftPackageId = giftPackageId;
				List<ItemSelectRewardItemData> list = new List<ItemSelectRewardItemData>();
				for (int i = 0; i < CurrentRewardList.Count; i++)
				{
					ItemSelectRewardItemData item = new ItemSelectRewardItemData
					{
						Index = i,
						ItemId = CurrentRewardList[i],
						SelectState = (i == CurrentSelectIndex),
						LimitInfo = LimitInfo,
						OnClickToggleCallBack = OnClickToggle
					};
					list.Add(item);
				}
				Layout.RefreshByData(list);
				RefreshResonantItem();
				RefreshInActiveItem();
				int arg = CurrentRewardList[CurrentSelectIndex];
				OnSelectItemCallBack(arg, CurrentSelectIndex);
				RefreshRoleSpine();
				RefreshRoleDescribe();
				PlaySelectSequence();
				RefreshPreviewConfirmButton();
				return;
			}
		}
		Log.Instance.Error((ELogModule)53, (ELogAuthor)28, "找不到礼包配置", new ReadOnlySpan<(string, object)>(("GiftPackageId", (object)giftPackageId)));
	}

	private void RefreshPreviewConfirmButton()
	{
		if (IsPreview)
		{
			ButtonItem?.SetActive(visibility: true);
			ButtonItem?.SetEnableClick(state: false);
			ButtonItem?.SetLocalTextNew("SummonPreviewIng");
		}
	}

	private void RefreshRoleSpine()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int itemId = CurrentRewardList[CurrentSelectIndex];
		USpineSkeletonAnimationComponent spine = GetSpine(7);
		Nullable selectRoleItemPerformance = GachaAccumulateConfig.Instance.GetSelectRoleItemPerformance(itemId);
		SelectRoleItemPerformance value = selectRoleItemPerformance.Value;
		string spineAtlasPath = value.SpineAtlasPath;
		value = selectRoleItemPerformance.Value;
		string spineDataPath = value.SpineDataPath;
		UniTaskExtensions.Forget(SetSpineAssetByPath(spineAtlasPath, spineDataPath, spine));
	}

	private void RefreshRoleDescribe()
	{
		int itemId = CurrentRewardList[CurrentSelectIndex];
		int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(itemId);
		if (resonantItemRoleId != null)
		{
			int roleId = resonantItemRoleId[0];
			RoleDescribeComp.Update(roleId);
		}
	}

	private void PlaySelectSequence()
	{
		UiSequencePlayerInstance.PlaySequencePurely("SwitchIn");
		UiSequencePlayerInstance.PlaySequencePurely("SwitchOut");
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequenceAsync_003Ed__33))]
	public UniTask PlayStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequenceAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequenceAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequenceAsync_003Ed__34))]
	public UniTask PlayCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequenceAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequenceAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
