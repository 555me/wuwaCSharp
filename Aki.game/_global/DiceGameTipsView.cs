using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameTipsView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponents
	{
		public const int DetailItem = 0;

		public const int NavigationLayout = 1;

		public const int NavigationTemplate = 2;

		public const int PreviousButton = 3;

		public const int NextButton = 4;

		public const int CloseButton = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTipsView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.AnimationPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals10.RootItem);
					CS_0024_003C_003E8__locals10.DiceTips = new DiceGameDiceTipsPanel
					{
						CloseRequested = () =>
						{
							CS_0024_003C_003E8__locals10.CloseMe();
						}
					};
					UniTask val = CS_0024_003C_003E8__locals10.DiceTips.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(0)).GetOwner());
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
				if (!CS_0024_003C_003E8__locals10.IsDestroyOrDestroying)
				{
					UUIHorizontalLayout? horizontalLayout = CS_0024_003C_003E8__locals10.GetHorizontalLayout(1);
					Func<DiceGameTipNavigationItem> gridProxyCreateFunction = () => new DiceGameTipNavigationItem();
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals10.Navigation = new GenericLayout<DiceGameTipNavigationItem, DiceGameTipNavigationData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				}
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

	private DiceGameDiceTipsPanel? DiceTips;

	private LevelSequencePlayer? AnimationPlayer;

	private GenericLayout<DiceGameTipNavigationItem, DiceGameTipNavigationData>? Navigation;

	private IReadOnlyList<DiceGameTipItem> Items = Array.Empty<DiceGameTipItem>();

	private int SelectedIndex;

	internal static void OpenItems(IReadOnlyList<int> itemIds, EDiceGameTipsSource source, int selectedIndex = 0, DiceGameLoadoutSnapshot? loadout = null)
	{
		if (selectedIndex < 0 || selectedIndex >= itemIds.Count || itemIds[selectedIndex] <= 0)
		{
			return;
		}
		List<DiceGameTipItem> list = new List<DiceGameTipItem>();
		int selectedIndex2 = 0;
		for (int i = 0; i < itemIds.Count; i++)
		{
			int num = itemIds[i];
			if (num > 0)
			{
				if (i == selectedIndex)
				{
					selectedIndex2 = list.Count;
				}
				list.Add(ResolveItem(num, source) with
				{
					Loadout = loadout
				});
			}
		}
		OpenOrRefresh(new DiceGameTipsOpenData(list, selectedIndex2));
	}

	internal static void ShowItem(DiceGameMatchUnitType type, int id, EDiceGameTipsSource source, bool isCore = false, int level = 0, DiceGameLoadoutSnapshot? loadout = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (id > 0)
		{
			if ((int)type == 3)
			{
				DiceGameBattlePopups.ShowWeather(id);
			}
			else
			{
				OpenOrRefresh(new DiceGameTipsOpenData(new _003C_003Ez__ReadOnlySingleElementList<DiceGameTipItem>(new DiceGameTipItem(id, type, source, isCore, level, null, loadout)), 0));
			}
		}
	}

	internal static DiceGameTipItem ResolveItem(int id, EDiceGameTipsSource source)
	{
		if (DiceGameConfig.Instance.GetDice(id).HasValue)
		{
			return new DiceGameTipItem(id, (DiceGameMatchUnitType)1, source);
		}
		if (DiceGameConfig.Instance.GetCoreBadge(id).HasValue)
		{
			return new DiceGameTipItem(id, (DiceGameMatchUnitType)2, source, IsCore: true);
		}
		if (DiceGameConfig.Instance.GetBadge(id).HasValue)
		{
			return new DiceGameTipItem(id, (DiceGameMatchUnitType)2, source);
		}
		return new DiceGameTipItem(id, (DiceGameMatchUnitType)0, source);
	}

	private static void OpenOrRefresh(DiceGameTipsOpenData data)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.DiceGameTipsView) is DiceGameTipsView diceGameTipsView)
		{
			diceGameTipsView.Refresh(data);
		}
		else if (!UiManager.Instance.IsViewOpen(EUiViewName.DiceGameTipsView))
		{
			UiManager.Instance.OpenView(EUiViewName.DiceGameTipsView, data);
		}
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
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, (Action)(() =>
		{
			Switch(SelectedIndex - 1);
		}));
		num++;
		span2[num] = (4, (Action)(() =>
		{
			Switch(SelectedIndex + 1);
		}));
		num++;
		span2[num] = (5, (Action)(() =>
		{
			CloseMe();
		}));
		BtnBindInfo = list2;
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
		base.OnBeforeShow();
		if (OpenParam is DiceGameTipsOpenData data)
		{
			Refresh(data);
		}
	}

	protected override void OnAfterShow()
	{
		ApplyNavigationVisibility();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		AnimationPlayer?.Clear();
		AnimationPlayer = null;
	}

	private void Refresh(DiceGameTipsOpenData data)
	{
		Items = data.Items;
		SelectedIndex = data.SelectedIndex;
		RefreshNavigation();
		Select(SelectedIndex);
	}

	private void RefreshNavigation()
	{
		List<DiceGameTipNavigationData> list = new List<DiceGameTipNavigationData>();
		if (Items.Count > 1)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				int itemIndex = i;
				list.Add(new DiceGameTipNavigationData(Items[i], () =>
				{
					Switch(itemIndex);
				}));
			}
		}
		Navigation?.RefreshByData(list, () =>
		{
			if (Items.Count > 1)
			{
				Navigation?.SelectGridProxy(SelectedIndex);
			}
		});
	}

	private void Switch(int index)
	{
		if (Items.Count != 0 && (index % Items.Count + Items.Count) % Items.Count != SelectedIndex)
		{
			Select(index);
			AnimationPlayer?.PlayOrReplaySequenceByName("Switch");
		}
	}

	private void Select(int index)
	{
		if (Items.Count != 0)
		{
			SelectedIndex = (index % Items.Count + Items.Count) % Items.Count;
			DiceTips?.Refresh(Items[SelectedIndex]);
			if (Items.Count > 1)
			{
				Navigation?.SelectGridProxy(SelectedIndex);
			}
			ApplyNavigationVisibility();
		}
	}

	private void ApplyNavigationVisibility()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = Items.Count > 1;
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(uIActive);
			}
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(uIActive);
			}
		}
	}
}
