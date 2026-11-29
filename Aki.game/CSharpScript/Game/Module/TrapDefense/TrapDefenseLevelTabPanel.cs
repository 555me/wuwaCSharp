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

namespace CSharpScript.Game.Module.TrapDefense;

public abstract class TrapDefenseLevelTabPanel<TLevelModeData> : UiPanelBase where TLevelModeData : ITrapDefenseLevelModeData<TrapDefenseLevelModeDataBase>
{
	private class EChildType
	{
		public const int ItemDifficultyChange = 0;

		public const int ScrollLevel = 1;

		public const int ItemLevel = 2;

		public const int BtnBdSum = 3;

		public const int TextBdSumTitle = 4;

		public const int ArtTextBdProgress = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseLevelTabPanel<TLevelModeData> _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseLevelTabPanel<TLevelModeData> trapDefenseLevelTabPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = trapDefenseLevelTabPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseLevelTabPanel<TLevelModeData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseLevelTabPanel<TLevelModeData> trapDefenseLevelTabPanel = _003C_003E4__this;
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
						goto IL_00ee;
					}
					val2 = ((UiPanelBase)trapDefenseLevelTabPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				UUIItem item = trapDefenseLevelTabPanel.GetItem(0);
				trapDefenseLevelTabPanel.PanelDifficultyChange = new TrapDefenseDifficultyChangePanel();
				val2 = trapDefenseLevelTabPanel.PanelDifficultyChange.Init(item);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_00ee;
				IL_00ee:
				val.GetResult();
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = trapDefenseLevelTabPanel.GetScrollViewWithScrollbar(1);
				AActor owner = ((UActorComponent)trapDefenseLevelTabPanel.GetItem(2)).GetOwner();
				AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
				trapDefenseLevelTabPanel.ScrollLevel = new GenericScrollViewNew<TrapDefenseLevelItem, TrapDefenseLevelData>(scrollViewWithScrollbar, trapDefenseLevelTabPanel.CreateItemLevel, gridActor, isRefreshAsync: true);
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

	public TLevelModeData ModeData;

	public TrapDefenseDifficultyChangePanel PanelDifficultyChange;

	public GenericScrollViewNew<TrapDefenseLevelItem, TrapDefenseLevelData> ScrollLevel;

	public Action<TrapDefenseLevelData>? OnSelectLevelCallback;

	public TrapDefenseLevelData? CurSelectLevel;

	public bool IsInstance;

	[AsyncStateMachine(typeof(TrapDefenseLevelTabPanel<>._003CInit_003Ed__7))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIArtText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickBtnBdSum));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(TrapDefenseLevelTabPanel<>._003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnClickBtnBdSum()
	{
		TrapDefenseModel.Instance.OpenViewBdSum(IsInstance, ETrapDefenseBdTabType.BdProgress);
	}

	public TrapDefenseLevelItem CreateItemLevel()
	{
		return new TrapDefenseLevelItem
		{
			OnSelectLevelCallBack = SelectLevelItem
		};
	}

	public void SelectLevelItem(TrapDefenseLevelItem item)
	{
		TrapDefenseLevelData obj = (CurSelectLevel = item.ItemData);
		OnSelectLevelCallback?.Invoke(obj);
	}

	public void InitSelectLevel(TrapDefenseLevelData data)
	{
		CurSelectLevel = data;
	}

	public void UpdateLevelDataList(TrapDefenseLevelData[] list)
	{
		int selectIndex = UpdateSelectIndex(list);
		CurSelectLevel = ((selectIndex >= 0 && selectIndex < list.Length) ? list[selectIndex] : null);
		ScrollLevel.SelectGridProxy();
		ScrollLevel.RefreshByData(list, () =>
		{
			ScrollLevel.SelectGridProxy(selectIndex);
			UUIItem itemByIndex = ScrollLevel.GetItemByIndex(selectIndex);
			if (itemByIndex != null)
			{
				ScrollLevel.ScrollTo(itemByIndex);
			}
		}, playGridAnim: true);
	}

	private int UpdateSelectIndex(TrapDefenseLevelData[] list)
	{
		int num = Array.FindIndex(list, (TrapDefenseLevelData data) => data.Id == CurSelectLevel?.Id);
		if (num >= 0)
		{
			return num;
		}
		int num2 = Array.FindIndex(list, (TrapDefenseLevelData data) => !data.IsUnlock);
		if (num2 < 0)
		{
			return list.Length - 1;
		}
		if (num2 != 0)
		{
			return num2 - 1;
		}
		return 0;
	}

	public void UpdateBdSumProgress()
	{
		TrapDefenseRougeModeData rougeModeData = TrapDefenseModel.Instance.RougeModeData;
		UUIArtText artText = GetArtText(5);
		int unlockBdBuffSum = rougeModeData.GetUnlockBdBuffSum();
		int count = rougeModeData.BdBuffDataList.Count;
		artText.SetText($"{unlockBdBuffSum}/{count}");
	}

	public abstract void UpdateModeData();
}
