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

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveLeftItem : UiPanelBase
{
	private class EComponents
	{
		public const int TempRecordItem = 0;

		public const int SprStateIcon = 1;

		public const int RecordItemScroll = 2;

		public const int RoleRecordItem = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeAchieveLeftItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeAchieveLeftItem roguelikeAchieveLeftItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikeAchieveLeftItem.TogTempRecordPanel = new RoguelikeAchieveTogTempRecordItem();
					roguelikeAchieveLeftItem.TogTempRecordPanel.BindOnToggleStateChanged(roguelikeAchieveLeftItem.OnTempRecordToggleStateChanged);
					UniTask val = roguelikeAchieveLeftItem.TogTempRecordPanel.CreateThenShowByActorAsync(((UActorComponent)roguelikeAchieveLeftItem.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = roguelikeAchieveLeftItem.GetScrollViewWithScrollbar(2);
				Func<RoguelikeAchieveTogRoleRecordItem> gridProxyCreateFunction = roguelikeAchieveLeftItem.CreateRoleRecordItem;
				AActor owner = ((UActorComponent)roguelikeAchieveLeftItem.GetItem(3)).GetOwner();
				roguelikeAchieveLeftItem.RecordItemScroll = new GenericScrollViewNew<RoguelikeAchieveTogRoleRecordItem, RoguelikeAchieveSlotData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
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

	private RoguelikeAchieveTogTempRecordItem? TogTempRecordPanel;

	private GenericScrollViewNew<RoguelikeAchieveTogRoleRecordItem, RoguelikeAchieveSlotData>? RecordItemScroll;

	private RoguelikeAchieveViewModel? Vm;

	private Action? OnSelectedRoguelikeInfoChanged;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshByViewModel();
	}

	protected override void OnBeforeDestroy()
	{
		TogTempRecordPanel = null;
		RecordItemScroll = null;
		Vm = null;
		OnSelectedRoguelikeInfoChanged = null;
	}

	public void SetViewModel(RoguelikeAchieveViewModel vm)
	{
		Vm = vm;
	}

	public void BindOnSelectedRoguelikeInfoChanged(Action callback)
	{
		OnSelectedRoguelikeInfoChanged = callback;
	}

	public void RefreshByViewModel()
	{
		RefreshStateIcon();
		RefreshRoleRecordList();
		RoguelikeAchieveViewModel? vm = Vm;
		if (vm == null || !vm.ShouldShowTempRecord)
		{
			Vm.IsTempRecordSelected = false;
			TogTempRecordPanel?.Refresh(null, isSaved: false);
		}
		else
		{
			TogTempRecordPanel?.Refresh(Vm.TempRecordInfo, Vm.IsTempRecordSaved);
		}
	}

	private RoguelikeAchieveTogRoleRecordItem CreateRoleRecordItem()
	{
		RoguelikeAchieveTogRoleRecordItem roguelikeAchieveTogRoleRecordItem = new RoguelikeAchieveTogRoleRecordItem();
		roguelikeAchieveTogRoleRecordItem.BindOnToggleStateChanged(OnRoleRecordToggleStateChanged);
		return roguelikeAchieveTogRoleRecordItem;
	}

	private void RefreshRoleRecordList()
	{
		List<RoguelikeAchieveSlotData> roleRecordDataList = GetRoleRecordDataList();
		if (Vm.SelectedRecordGridIndex >= roleRecordDataList.Count)
		{
			Vm.SelectedRecordGridIndex = -1;
		}
		if (!Vm.IsTempRecordSelected && Vm.SelectedRecordGridIndex < 0)
		{
			Vm.SelectedRecordGridIndex = GetDefaultSelectedRecordGridIndex(roleRecordDataList);
		}
		RecordItemScroll?.RefreshByData(roleRecordDataList, RefreshSelectedRecord, playGridAnim: true);
	}

	private void RefreshSelectedRecord()
	{
		if (Vm.IsTempRecordSelected || Vm.SelectedRecordGridIndex < 0)
		{
			RecordItemScroll?.GetGenericLayout()?.DeselectCurrentGridProxy();
			if (Vm.SelectedRecordGridIndex < 0)
			{
				OnSelectedRoguelikeInfoChanged?.Invoke();
			}
		}
		else
		{
			RecordItemScroll?.SelectGridProxy(Vm.SelectedRecordGridIndex, fireEvent: true);
		}
	}

	private void OnTempRecordToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			if (Vm.SelectedRecordGridIndex < 0)
			{
				TogTempRecordPanel?.SetToggleState(isSelected: true, fireEvent: false);
			}
		}
		else
		{
			Vm.IsTempRecordSelected = true;
			Vm.SelectedRecordGridIndex = -1;
			RecordItemScroll?.GetGenericLayout()?.DeselectCurrentGridProxy();
			OnSelectedRoguelikeInfoChanged?.Invoke();
		}
	}

	private void OnRoleRecordToggleStateChanged(RoguelikeAchieveSlotData slotData, int gridIndex, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			if (!Vm.IsTempRecordSelected)
			{
				RecordItemScroll?.SelectGridProxy(gridIndex);
			}
		}
		else if (slotData.SlotIndex >= 0)
		{
			Vm.IsTempRecordSelected = false;
			TogTempRecordPanel?.SetToggleState(isSelected: false, fireEvent: false);
			Vm.SelectedRecordGridIndex = gridIndex;
			RecordItemScroll?.SelectGridProxy(gridIndex);
			OnSelectedRoguelikeInfoChanged?.Invoke();
		}
	}

	private void RefreshStateIcon()
	{
		RoguelikeAchieveViewModel vm = Vm;
		if (vm == null)
		{
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else
		{
			string path = ((vm.IsUseArchiveMode || vm.IsTempRecordSaved) ? RoguelikeAchieveDefine.RoguelikeAchieveSavedStateIconPath : RoguelikeAchieveDefine.RoguelikeAchieveUnSavedStateIconPath);
			UUISprite sprite2 = GetSprite(1);
			((UUIItem)sprite2).SetUIActive(true);
			SetSpriteByPath(path, sprite2, setSize: false);
		}
	}

	private List<RoguelikeAchieveSlotData> GetRoleRecordDataList()
	{
		RoguelikeAchieveViewModel vm = Vm;
		if (vm == null)
		{
			return new List<RoguelikeAchieveSlotData>();
		}
		if (vm.IsUseArchiveMode)
		{
			return vm.ArchiveSlotList.FindAll((RoguelikeAchieveSlotData slotData) => slotData.ArchiveInfoData != null);
		}
		return new List<RoguelikeAchieveSlotData>(vm.ArchiveSlotList);
	}

	private int GetDefaultSelectedRecordGridIndex(List<RoguelikeAchieveSlotData> dataList)
	{
		if (dataList.Count <= 0)
		{
			return -1;
		}
		RoguelikeAchieveViewModel? vm = Vm;
		if (vm != null && vm.IsUseArchiveMode)
		{
			return 0;
		}
		int num = dataList.FindIndex((RoguelikeAchieveSlotData slotData) => !slotData.ArchiveInfoData.HasData);
		if (num < 0)
		{
			return 0;
		}
		return num;
	}
}
