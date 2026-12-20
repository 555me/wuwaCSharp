using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.RoleSelect;

public class PhantomArenaRoleSelectTabView : PhantomArenaChildViewBase
{
	private static class EComponents
	{
		public const int RoleScrollView = 0;

		public const int RoleItem = 1;

		public const int RoleNameText = 2;

		public const int ElementItem = 3;

		public const int SkillItem1 = 4;

		public const int SkillItem2 = 5;

		public const int SkillNameText = 6;

		public const int SkillDescText = 7;

		public const int ConfirmBtn = 8;

		public const int RewardItem = 9;

		public const int RewardGridItem = 10;

		public const int LockItem = 11;

		public const int LockText = 12;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public int selectedCardRoleId;

		internal bool _003COnBeforeStartAsync_003Eb__0(IPhantomArenaRoleSelectionItemData value)
		{
			return value.CardRoleId == selectedCardRoleId;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaRoleSelectTabView _003C_003E4__this;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaRoleSelectTabView phantomArenaRoleSelectTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
					List<int>.Enumerator enumerator = PhantomArenaModel.Instance.GetCardRoleList(phantomArenaRoleSelectTabView.ActivityId).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							phantomArenaRoleSelectTabView.CardRoleDataList.Add(phantomArenaRoleSelectTabView.CreateCardRoleItemData(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					phantomArenaRoleSelectTabView.ElementItem = new MiniElementItem(0, null, ((UActorComponent)phantomArenaRoleSelectTabView.GetItem(3)).GetOwner());
					UUILoopScrollViewComponent? loopScrollViewComponent = phantomArenaRoleSelectTabView.GetLoopScrollViewComponent(0);
					AActor owner = ((UActorComponent)phantomArenaRoleSelectTabView.GetItem(1)).GetOwner();
					phantomArenaRoleSelectTabView.RoleLoopScrollView = new LoopScrollView<PhantomArenaRoleSelectionItem, IPhantomArenaRoleSelectionItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), phantomArenaRoleSelectTabView.CreateRoleItem);
					List<UniTask> list = new List<UniTask>();
					for (int i = 4; i <= 5; i++)
					{
						PhantomArenaRoleSkillItem phantomArenaRoleSkillItem = new PhantomArenaRoleSkillItem
						{
							OnToggleSelect = phantomArenaRoleSelectTabView.OnSkillItemSelect
						};
						phantomArenaRoleSelectTabView.SkillItemList.Add(phantomArenaRoleSkillItem);
						list.Add(phantomArenaRoleSkillItem.CreateByActorAsync(((UActorComponent)phantomArenaRoleSelectTabView.GetItem(i)).GetOwner()));
					}
					phantomArenaRoleSelectTabView.RewardItem = new CommonItemSmallItemGrid();
					list.Add(phantomArenaRoleSelectTabView.RewardItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaRoleSelectTabView.GetItem(10)).GetOwner()));
					list.Add(phantomArenaRoleSelectTabView.RoleLoopScrollView.RefreshByDataAsync(phantomArenaRoleSelectTabView.CardRoleDataList));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				phantomArenaRoleSelectTabView.RewardItem.SetAllowClickBack(isAllow: false);
				phantomArenaRoleSelectTabView.RewardItem.BindOnExtendToggleClicked(phantomArenaRoleSelectTabView.OnRewardItemClicked);
				_003C_003E8__1.selectedCardRoleId = phantomArenaRoleSelectTabView.ViewModel.SelectedCardRoleId;
				int num2 = 0;
				if (_003C_003E8__1.selectedCardRoleId > 0)
				{
					int num3 = phantomArenaRoleSelectTabView.CardRoleDataList.FindIndex((IPhantomArenaRoleSelectionItemData value) => value.CardRoleId == _003C_003E8__1.selectedCardRoleId);
					if (num3 != -1)
					{
						num2 = num3;
					}
				}
				phantomArenaRoleSelectTabView.SelectedRoleIndex = num2;
				phantomArenaRoleSelectTabView.RoleLoopScrollView?.SelectGridProxy(num2);
				phantomArenaRoleSelectTabView.RefreshDetailView();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private readonly List<IPhantomArenaRoleSelectionItemData> CardRoleDataList = new List<IPhantomArenaRoleSelectionItemData>();

	private int SelectedRoleIndex = -1;

	private int SelectedSkillIndex = -1;

	private MiniElementItem ElementItem;

	private LoopScrollView<PhantomArenaRoleSelectionItem, IPhantomArenaRoleSelectionItemData> RoleLoopScrollView;

	private readonly List<PhantomArenaRoleSkillItem> SkillItemList = new List<PhantomArenaRoleSkillItem>();

	private readonly List<PhantomArenaRoleSkillItemData> SkillItemDataList = new List<PhantomArenaRoleSkillItemData>();

	private CommonItemSmallItemGrid RewardItem;

	public new IPhantomArenaRoleSelectTabViewModel ViewModel
	{
		get
		{
			return base.ViewModel as IPhantomArenaRoleSelectTabViewModel;
		}
		set
		{
			base.ViewModel = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnConfirmBtnClick)) };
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

	protected override void OnBeforeShow()
	{
		ViewModel.SetViewTitle("PhantomArenaRoleSelectTabView_Name");
		ViewModel.SetViewHelpId(337);
		ViewModel.SetViewHelpBtnActive(obj: true);
		ViewModel.SetViewIcon("SP_IconSoundRemnantArena4");
		ViewModel.TextureCardRoleId = GetSelectedCardRoleId();
		ViewModel.RefreshRoleTexture();
		ViewModel.ShowRoleTexture(obj: true);
	}

	protected IPhantomArenaRoleSelectionItemData CreateCardRoleItemData(int cardRoleId)
	{
		bool flag = PhantomArenaModel.Instance.IsRoleUnlock(cardRoleId);
		bool canShowSelectBtnInRoleSelectTabView = ViewModel.CanShowSelectBtnInRoleSelectTabView;
		bool canShowRewardInRoleSelectTabView = ViewModel.CanShowRewardInRoleSelectTabView;
		bool flag2 = PhantomArenaModel.Instance.IsRoleReward(cardRoleId);
		return new PhantomArenaRoleSelectionItemData
		{
			CardRoleId = cardRoleId,
			CanReceived = ((canShowRewardInRoleSelectTabView & flag) && !flag2),
			IsLocked = !flag,
			CanSelect = (flag & canShowSelectBtnInRoleSelectTabView)
		};
	}

	protected int GetSelectedCardRoleId()
	{
		return CardRoleDataList[SelectedRoleIndex].CardRoleId;
	}

	protected IPhantomArenaRoleSelectionItemData GetSelectedCardRoleData()
	{
		return CardRoleDataList[SelectedRoleIndex];
	}

	public void SelectCardRoleByCardRoleId(int cardRoleId, bool bPlayRoleChangeAnim)
	{
		int num = CardRoleDataList.FindIndex((IPhantomArenaRoleSelectionItemData value) => value.CardRoleId == cardRoleId);
		if (num != -1)
		{
			SelectCardRoleByIndex(num, bPlayRoleChangeAnim);
		}
	}

	public void SelectCardRoleByIndex(int index, bool bPlayRoleChangeAnim)
	{
		if (index != -1)
		{
			SelectedRoleIndex = index;
			RoleLoopScrollView?.SelectGridProxy(index);
			int cardRoleId = CardRoleDataList[index].CardRoleId;
			ViewModel.ChangeRoleTexture(cardRoleId, bPlayRoleChangeAnim);
			RefreshDetailView();
		}
	}

	protected void RefreshDetailView()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedRoleIndex == -1 || SelectedRoleIndex >= CardRoleDataList.Count)
		{
			return;
		}
		int selectedCardRoleId = GetSelectedCardRoleId();
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(selectedCardRoleId);
		int roleConfigId = phantomBattleCardRole.RoleConfigId;
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleConfigId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Name);
		ElementItem?.RefreshMiniElement(value.ElementId);
		RefreshStates();
		List<string> list = new List<string>();
		list.AddRange(phantomBattleCardRole.PassiveSkillIconList());
		list.AddRange(phantomBattleCardRole.SkillIconList());
		SelectedSkillIndex = 0;
		int count = list.Count;
		SkillItemDataList.Clear();
		foreach (string item2 in list)
		{
			PhantomArenaRoleSkillItemData item = new PhantomArenaRoleSkillItemData
			{
				IconPath = item2
			};
			SkillItemDataList.Add(item);
		}
		for (int i = 0; i < count; i++)
		{
			PhantomArenaRoleSkillItem phantomArenaRoleSkillItem = SkillItemList[i];
			PhantomArenaRoleSkillItemData data = SkillItemDataList[i];
			phantomArenaRoleSkillItem.SetActive(visibility: true);
			phantomArenaRoleSkillItem.Refresh(data, SelectedSkillIndex == i, i);
		}
		if (SkillItemList.Count > count)
		{
			for (int j = count; j < SkillItemList.Count; j++)
			{
				SkillItemList[j].SetActive(visibility: false);
			}
		}
		RefreshSkillDetailView();
	}

	public void RefreshStates()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		IPhantomArenaRoleSelectionItemData selectedCardRoleData = GetSelectedCardRoleData();
		int cardRoleId = selectedCardRoleData.CardRoleId;
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(cardRoleId);
		GetItem(11).SetUIActive(selectedCardRoleData.IsLocked);
		GetItem(9).SetUIActive(selectedCardRoleData.CanReceived);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(selectedCardRoleData.CanSelect);
		if (selectedCardRoleData.IsLocked)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(12), phantomBattleCardRole.UnlockConditionTip);
		}
		if (!selectedCardRoleData.CanReceived)
		{
			return;
		}
		int dropId = phantomBattleCardRole.DropId;
		if (dropId <= 0)
		{
			return;
		}
		DropPackage value = ConfigDropPackageById.GetConfig(dropId, true).Value;
		Dictionary<int, int> dictionary = value.DropPreview();
		if (dictionary.Count > 1)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "奖励物品数量大于1，请检查配置", new ReadOnlySpan<(string, object)>(("cardRoleConfig", (object)cardRoleId)));
		}
		using Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, int> current = enumerator.Current;
			int key = current.Key;
			int value2 = current.Value;
			TItem data = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value2
			};
			RewardItem?.Refresh(data);
			RewardItem?.SetReceivableVisible(bVisible: true);
		}
	}

	public void RefreshSkillDetailView()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedSkillIndex != -1)
		{
			int selectedCardRoleId = GetSelectedCardRoleId();
			PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(selectedCardRoleId);
			List<string> list = new List<string>();
			list.AddRange(phantomBattleCardRole.PassiveSkillNameList());
			list.AddRange(phantomBattleCardRole.SkillNameList());
			List<Tuple<string, string[]>> list2 = new List<Tuple<string, string[]>>();
			for (int i = 0; i < phantomBattleCardRole.PassiveSkillDescList().Length; i++)
			{
				string item = phantomBattleCardRole.PassiveSkillDescList()[i];
				string[] item2 = ((phantomBattleCardRole.PassiveSkillDescParamsList() != null && phantomBattleCardRole.PassiveSkillDescParamsList().Length > i) ? phantomBattleCardRole.PassiveSkillDescParamsList()[i].ArrayString() : new string[0]);
				list2.Add(new Tuple<string, string[]>(item, item2));
			}
			for (int j = 0; j < phantomBattleCardRole.SkillDescList().Length; j++)
			{
				string item3 = phantomBattleCardRole.SkillDescList()[j];
				string[] item4 = ((phantomBattleCardRole.SkillDescParamsList().Length > j) ? phantomBattleCardRole.SkillDescParamsList()[j].ArrayString() : new string[0]);
				list2.Add(new Tuple<string, string[]>(item3, item4));
			}
			if (list.Count != SkillItemDataList.Count || list2.Count != SkillItemDataList.Count)
			{
				Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "技能名称、技能描述数量不一致，请检查配置", new ReadOnlySpan<(string, object)>(("cardRoleConfig", (object)selectedCardRoleId)));
				return;
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(6), list[SelectedSkillIndex]);
			Tuple<string, string[]> tuple = list2[SelectedSkillIndex];
			LguiUtil.Instance.SetLocalTextNew(GetText(7), tuple.Item1, tuple.Item2);
		}
	}

	private PhantomArenaRoleSelectionItem CreateRoleItem()
	{
		PhantomArenaRoleSelectionItem phantomArenaRoleSelectionItem = new PhantomArenaRoleSelectionItem();
		phantomArenaRoleSelectionItem.BindOnExtendToggleStateChanged(ToggleFunction);
		phantomArenaRoleSelectionItem.BindOnCanExecuteChange(CanExecuteChange);
		return phantomArenaRoleSelectionItem;
	}

	private void ToggleFunction(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callbackParameter.State == 1)
		{
			IPhantomArenaRoleSelectionItemData phantomArenaRoleSelectionItemData = callbackParameter.Data as IPhantomArenaRoleSelectionItemData;
			SelectCardRoleByCardRoleId(phantomArenaRoleSelectionItemData.CardRoleId, bPlayRoleChangeAnim: true);
		}
	}

	protected bool CanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			return (data as IPhantomArenaRoleSelectionItemData).CardRoleId != GetSelectedCardRoleId();
		}
		return true;
	}

	private void OnSkillItemSelect(int gridIndex)
	{
		if (gridIndex != SelectedSkillIndex)
		{
			if (SelectedSkillIndex >= 0)
			{
				SkillItemList[SelectedSkillIndex].SetSelected(isSelected: false);
			}
			SelectedSkillIndex = gridIndex;
			SkillItemList[SelectedSkillIndex].SetSelected(isSelected: true);
			RefreshSkillDetailView();
		}
	}

	private void OnConfirmBtnClick()
	{
		ViewModel.SelectedCardRoleId = GetSelectedCardRoleId();
		ViewModel.RoleSelectedConfirmFlag = true;
		CloseMe();
	}

	private void OnRewardItemClicked(MediumItemGridExtendCallback _)
	{
		int selectedCardRoleId = GetSelectedCardRoleId();
		PhantomArenaController.Instance.RoleRewardRequest(selectedCardRoleId, OnRoleReward);
	}

	private void OnRoleReward(int cardRoleId)
	{
		for (int i = 0; i < CardRoleDataList.Count; i++)
		{
			IPhantomArenaRoleSelectionItemData phantomArenaRoleSelectionItemData = CardRoleDataList[i];
			if (phantomArenaRoleSelectionItemData.CardRoleId == cardRoleId)
			{
				if (phantomArenaRoleSelectionItemData is PhantomArenaRoleSelectionItemData phantomArenaRoleSelectionItemData2)
				{
					phantomArenaRoleSelectionItemData2.CanReceived = false;
				}
				RoleLoopScrollView?.RefreshGridProxy(i);
				break;
			}
		}
		RefreshDetailView();
	}
}
