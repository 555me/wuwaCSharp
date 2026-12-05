using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopPreviewView(UiViewInfo info) : UiViewBase(info)
{
	internal class EMainDefine
	{
		public const int CaptionItem = 0;

		public const int TexIcon = 1;

		public const int TxtTitle = 2;

		public const int PanelLayout = 3;

		public const int ArtTxtLevel = 4;

		public const int LevelLayout = 5;

		public const int LevelPoint = 6;

		public const int BtnUpgrade = 7;

		public const int ScrollView = 8;

		public const int InfoItem = 9;

		public const int BtnLeft = 10;

		public const int BtnRight = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopPreviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopPreviewView trapDefenseBuildingDevelopPreviewView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0153;
				}
				trapDefenseBuildingDevelopPreviewView.LevelSequencePlayer = new LevelSequencePlayer(trapDefenseBuildingDevelopPreviewView.RootItem);
				ITrapDefenseSelectBranchData obj = trapDefenseBuildingDevelopPreviewView.OpenParam as ITrapDefenseSelectBranchData;
				TrapDefenseBuildingDevelopItemData data = obj.Data;
				TrapDefenseBuildingTypeData developTabByData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetDevelopTabByData(data);
				if (developTabByData != null)
				{
					trapDefenseBuildingDevelopPreviewView.ItemList = developTabByData.GetDataList();
				}
				else
				{
					trapDefenseBuildingDevelopPreviewView.ItemList = new List<TrapDefenseBuildingDevelopItemData> { data };
				}
				trapDefenseBuildingDevelopPreviewView.CurData = data;
				if (trapDefenseBuildingDevelopPreviewView.ItemList.Count <= 1)
				{
					UUIButtonComponent? button = trapDefenseBuildingDevelopPreviewView.GetButton(10);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					UUIButtonComponent? button2 = trapDefenseBuildingDevelopPreviewView.GetButton(11);
					if (button2 != null)
					{
						((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
					}
				}
				if (!obj.IsInDungeon)
				{
					trapDefenseBuildingDevelopPreviewView.BtnUpgrade = new TrapDefenseBuildingUpgradeItem();
					UniTask val2 = trapDefenseBuildingDevelopPreviewView.BtnUpgrade.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopPreviewView.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0153;
				}
				trapDefenseBuildingDevelopPreviewView.GetItem(7).SetUIActive(false);
				goto end_IL_000e;
				IL_0153:
				val.GetResult();
				trapDefenseBuildingDevelopPreviewView.BtnUpgrade.OnClickCb = trapDefenseBuildingDevelopPreviewView.OnClickedUpgrade;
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

	protected PopupCaptionItem CaptionItem;

	protected GenericScrollViewNew<TrapDefenseDevelopPreviewLevelInfoItem, ITrapDefenseDevelopPreviewLevelInfo> ScrollView;

	protected GenericLayout<TrapDefenseDevelopPreviewLevelPointItem, bool> LevelLayout;

	protected TrapDefenseBuildingUpgradeItem BtnUpgrade;

	protected List<TrapDefenseBuildingDevelopItemData> ItemList = new List<TrapDefenseBuildingDevelopItemData>();

	protected TrapDefenseBuildingDevelopItemData CurData;

	protected bool CanLevelUp;

	private LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIArtText));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnClickedLeft));
		num++;
		span2[num] = (11, new Action(OnClickedRight));
		BtnBindInfo = list2;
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

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseOnDevelopUpdate, OnLevelUp);
		EventSystem.Instance.Add(EEventName.TrapDefenseOnBranchUpdate, (Action)OnOrganNetUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseOnDevelopUpdate, OnLevelUp);
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnBranchUpdate, (Action)OnOrganNetUpdate);
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedClose);
		LevelLayout = new GenericLayout<TrapDefenseDevelopPreviewLevelPointItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(5), CreateLevelPoint);
		ScrollView = new GenericScrollViewNew<TrapDefenseDevelopPreviewLevelInfoItem, ITrapDefenseDevelopPreviewLevelInfo>(GetScrollViewWithScrollbar(8), CreateScrollItem);
	}

	protected override void OnBeforeShow()
	{
		UpdateDetailPanel();
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		ScrollView = null;
		LevelLayout = null;
		BtnUpgrade = null;
	}

	protected void UpdateDetailPanel()
	{
		if (CurData != null)
		{
			TrapDefenseBuildingTypeData developTabByData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetDevelopTabByData(CurData);
			if (developTabByData != null)
			{
				developTabByData.TempSelectedData = CurData;
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(CurData.GetIsUnlock());
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), CurData.GetName());
			SetTextureByPath(CurData.GetIconPath(), GetTexture(1));
			int level = CurData.GetLevel();
			UUIArtText? artText = GetArtText(4);
			if (artText != null)
			{
				artText.SetText((level >= 10) ? $"{level}" : $"0{level}");
			}
			int maxLevel = CurData.GetMaxLevel();
			List<bool> list = new List<bool>();
			List<ITrapDefenseDevelopPreviewLevelInfo> list2 = new List<ITrapDefenseDevelopPreviewLevelInfo>();
			ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(CurData.Id);
			for (int i = 1; i <= maxLevel; i++)
			{
				list.Add(i <= level);
				ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
				{
					MachineType = trapDefenseMachineIdInfo.MachineType,
					DataType = trapDefenseMachineIdInfo.DataType,
					Level = i,
					Branch = 0
				};
				int num = TrapDefenseModel.Instance.ComposeMachineId(info);
				TrapDefenseDevelopPreviewLevelInfo item2 = new TrapDefenseDevelopPreviewLevelInfo
				{
					Id = ((i == level) ? CurData.Id : num),
					IsCurLevel = (i == level && CurData.GetIsUnlock())
				};
				list2.Add(item2);
			}
			LevelLayout.RefreshByData(list, null, playGridAnim: true);
			ScrollView.RefreshByData(list2, () =>
			{
				UUIItem itemByIndex = ScrollView.GetItemByIndex(level - 1);
				ScrollView.ScrollTo(itemByIndex);
			}, playGridAnim: true);
			CanLevelUp = BtnUpgrade.RefreshButton(CurData);
			EventSystem.Instance.Emit(EEventName.TrapDefenseBuildingPreviewSelectUpdate, CurData);
		}
	}

	private void OnClickedLeft()
	{
		if (CurData != null)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("SwitchL");
			int num = ItemList.IndexOf(CurData);
			num--;
			if (num < 0)
			{
				num = ItemList.Count - 1;
			}
			CurData = ItemList[num];
			UpdateDetailPanel();
		}
	}

	private void OnClickedRight()
	{
		if (CurData != null)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("SwitchR");
			int num = ItemList.IndexOf(CurData);
			num++;
			if (num >= ItemList.Count)
			{
				num = 0;
			}
			CurData = ItemList[num];
			UpdateDetailPanel();
		}
	}

	private void OnClickedClose()
	{
		CloseMe();
	}

	private void OnClickedUpgrade()
	{
		if (CurData != null)
		{
			if (!CanLevelUp)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("TrapDefense_Develop_NoEnoughGold");
			}
			else
			{
				TrapDefenseController.Instance.RequestTrapDefenseDevelopLevelUp(CurData.Id);
			}
		}
	}

	private void OnLevelUp(TrapDefenseBuildingDevelopItemData data)
	{
		if (data == CurData)
		{
			UpdateDetailPanel();
		}
	}

	private void OnOrganNetUpdate()
	{
		CanLevelUp = BtnUpgrade.RefreshButton(CurData);
	}

	private TrapDefenseDevelopPreviewLevelPointItem CreateLevelPoint()
	{
		return new TrapDefenseDevelopPreviewLevelPointItem();
	}

	private TrapDefenseDevelopPreviewLevelInfoItem CreateScrollItem()
	{
		return new TrapDefenseDevelopPreviewLevelInfoItem();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "MachineUpgradePreview")
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			if (!int.TryParse(configParams[1], out var result))
			{
				return null;
			}
			if (result < 0 || result >= (ScrollView?.GetGenericLayout()?.GetDatas().Count).GetValueOrDefault())
			{
				return null;
			}
			UUIItem val = ScrollView?.GetItemByIndex(result);
			if (val != null)
			{
				ScrollView?.ScrollTo(val);
				return new UUIItem[2] { val, val };
			}
		}
		return null;
	}
}
