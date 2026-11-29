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

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightTalentTreeView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int ScrollViewLayout = 1;

		public const int ItemTalentNode = 2;

		public const int SpriteIcon = 3;

		public const int TextDesc = 4;

		public const int ItemConfirmBtn = 5;

		public const int TextCostNum = 6;

		public const int TextureCostIcon = 7;

		public const int ItemLockPanel = 8;

		public const int ItemUnlockPanel = 9;

		public const int TextTalentName = 10;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public int selectedId;

		internal bool _003COnBeforeStartAsync_003Eb__0(List<MotorFightTalentData> list)
		{
			foreach (MotorFightTalentData item in list)
			{
				if (item.Id == selectedId)
				{
					return true;
				}
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorFightTalentTreeView _003C_003E4__this;

		private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorFightTalentTreeView motorFightTalentTreeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass11_0();
					motorFightTalentTreeView.ActivityData = (MotorFightActivityData)motorFightTalentTreeView.OpenParam;
					motorFightTalentTreeView.CaptionItem = new PopupCaptionItem(motorFightTalentTreeView.GetItem(0));
					motorFightTalentTreeView.CaptionItem.SetCloseCallBack(motorFightTalentTreeView.OnCloseBtnClick);
					motorFightTalentTreeView.CaptionItem.SetCurrencyItemList(new int[1] { motorFightTalentTreeView.ActivityData.TalentTreeItemId });
					motorFightTalentTreeView.TalentTreeList = motorFightTalentTreeView.ActivityData.GetTalentTreeList();
					motorFightTalentTreeView.ScrollView = new GenericScrollViewNew<MotorFightTalentGridPanel, List<MotorFightTalentData>>(motorFightTalentTreeView.GetScrollViewWithScrollbar(1), motorFightTalentTreeView.CreateTalentGridPanel, null, isRefreshAsync: true);
					List<UniTask> list = new List<UniTask>();
					if (motorFightTalentTreeView.ScrollView != null)
					{
						list.Add(motorFightTalentTreeView.ScrollView.RefreshByDataAsync(motorFightTalentTreeView.TalentTreeList));
					}
					motorFightTalentTreeView.LockPanel = new FunctionalPanelConditionLock();
					list.Add(motorFightTalentTreeView.LockPanel.CreateByActorAsync(((UActorComponent)motorFightTalentTreeView.GetItem(8)).GetOwner()));
					motorFightTalentTreeView.ConfirmBtn = new ButtonItem();
					motorFightTalentTreeView.ConfirmBtn.SetFunction(motorFightTalentTreeView.OnConfirmBtnClick);
					list.Add(motorFightTalentTreeView.ConfirmBtn.CreateByActorAsync(((UActorComponent)motorFightTalentTreeView.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				_003C_003E8__1.selectedId = motorFightTalentTreeView.ActivityData.GetNextCanUnlockTalentId();
				int index = motorFightTalentTreeView.TalentTreeList.FindIndex((List<MotorFightTalentData> list2) =>
				{
					foreach (MotorFightTalentData item in list2)
					{
						if (item.Id == _003C_003E8__1.selectedId)
						{
							return true;
						}
					}
					return false;
				});
				motorFightTalentTreeView.ScrollView.LateScrollTo(motorFightTalentTreeView.ScrollView.GetItemByIndex(index));
				motorFightTalentTreeView.LockPanel.SetButtonVisible(bVisible: false);
				motorFightTalentTreeView.SetItemIcon(motorFightTalentTreeView.GetTexture(7), motorFightTalentTreeView.ActivityData.TalentTreeItemId);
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

	private MotorFightActivityData? ActivityData;

	private MotorFightTalentData? TalentData;

	private List<List<MotorFightTalentData>> TalentTreeList = new List<List<MotorFightTalentData>>();

	private PopupCaptionItem? CaptionItem;

	private ButtonItem? ConfirmBtn;

	private FunctionalPanelConditionLock? LockPanel;

	public MotorFightTalentNodeItem? CurSelectNode;

	public GenericScrollViewNew<MotorFightTalentGridPanel, List<MotorFightTalentData>>? ScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDetailPanel()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		SetSpriteByPath(TalentData.Icon, GetSprite(3), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), TalentData.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), TalentData.Desc, TalentData.DescParams);
		bool flag = ActivityData.GetTalentCoinNum() >= TalentData.Cost;
		UUIText text = GetText(6);
		text.SetText(TalentData.Cost.ToString(), true);
		bool flag2 = !flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		bool flag3 = ActivityData.IsPreNodeAllUnlock(TalentData) && TalentData.IsFinishPreCondition;
		ConfirmBtn?.SetUiActive(flag3 && !TalentData.IsUnLock);
		LockPanel?.SetUiActive(!flag3 && !TalentData.IsUnLock);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(TalentData.IsUnLock);
		}
		string textId = (TalentData.IsFinishPreCondition ? "MotorFightGame_TechTree_01" : LevelGeneralCommons.GetConditionGroupHintText(TalentData.ConditionId));
		LockPanel?.SetTextByTextId(textId);
	}

	private void OnSelectTalentNode(MotorFightTalentNodeItem talentNode)
	{
		if (CurSelectNode != null)
		{
			CurSelectNode.SetToggleState((EToggleState)0);
		}
		CurSelectNode = talentNode;
		CurSelectNode.SetToggleState((EToggleState)1);
		TalentData = talentNode.Data;
		ActivityData.SelectedTalentNodeId = TalentData.Id;
		RefreshDetailPanel();
		PlayOrReplaySequence("Switch");
	}

	private MotorFightTalentGridPanel CreateTalentGridPanel()
	{
		return new MotorFightTalentGridPanel
		{
			OnSelectTalentNode = OnSelectTalentNode
		};
	}

	private void OnConfirmBtnClick(int _)
	{
		if (ActivityData.GetTalentCoinNum() < CurSelectNode.Data.Cost)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(InventoryConfig.Instance.GetItemConfigData(ActivityData.TalentTreeItemId).Name, (string)null);
			ScrollingTipsController.Instance.ShowTipsByTextId("ItemConsumption_Talent", localTextNew);
			return;
		}
		MotorFightController.Instance.RequestUnlockTalentNode(CurSelectNode.Data.Id, () =>
		{
			RefreshDetailPanel();
			ScrollView?.RefreshByData(TalentTreeList);
			LevelUpSuccessEffectData data = new LevelUpSuccessEffectData
			{
				Title = "MotorFightGame_TechTreeUnlock_01",
				TextList = new List<SingleText>
				{
					new SingleText
					{
						TextId = TalentData.Desc,
						Params = NoLinq.ToArray<string>((IEnumerable<string>)TalentData.DescParams)
					}
				}
			};
			RoleLevelUpSuccessController.Instance.OpenSuccessEffectView(data);
		});
	}

	private void OnCloseBtnClick()
	{
		ActivityData.SelectedTalentNodeId = 0;
		CloseMe();
	}
}
