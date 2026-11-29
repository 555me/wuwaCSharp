using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchRaceSelectView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int LayoutRaceCard = 0;

		public const int ItemRaceCard = 1;

		public const int TextSelectedNum = 2;

		public const int ButtonConfirm = 3;

		public const int ButtonHelp = 4;

		public const int ButtonClose = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchRaceSelectView _003C_003E4__this;

		private List<int> _003CrecordRaceIds_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchRaceSelectView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FloroRanchRaceSelectViewParam floroRanchRaceSelectViewParam = (FloroRanchRaceSelectViewParam)CS_0024_003C_003E8__locals13.OpenParam;
					FloroRanchSubDungeonData subDungeonData = floroRanchRaceSelectViewParam.SubDungeonData;
					CS_0024_003C_003E8__locals13.ActivityDataType = floroRanchRaceSelectViewParam.ActivityDataType;
					CS_0024_003C_003E8__locals13.SubDungeonId = subDungeonData.Id;
					List<int> list = new List<int>(subDungeonData.RaceList);
					CS_0024_003C_003E8__locals13.TotalNum = list.Count;
					CS_0024_003C_003E8__locals13.FixedRaceIds = list.FindAll((int a) => a != 0);
					_003CrecordRaceIds_003E5__2 = subDungeonData.SelectedRaceIds.FindAll((int id) => id != 0);
					CS_0024_003C_003E8__locals13.SelectedRaceIds = _003CrecordRaceIds_003E5__2?.FindAll((int id) => !CS_0024_003C_003E8__locals13.FixedRaceIds.Contains(id)) ?? new List<int>();
					CS_0024_003C_003E8__locals13.RefreshSelectedNum();
					CS_0024_003C_003E8__locals13.RaceLayout = new GenericLayout<FloroRanchRaceCardItem, FloroRanchRaceData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals13.GetHorizontalLayout(0), CS_0024_003C_003E8__locals13.CreateRaceCard);
					List<FloroRanchRaceData> floroRanchRaceDataList = FloroRanchModel.Instance.GetFloroRanchRaceDataList();
					UniTask val = CS_0024_003C_003E8__locals13.RaceLayout.RefreshByDataAsync(floroRanchRaceDataList, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				List<int>.Enumerator enumerator = _003CrecordRaceIds_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						FloroRanchRaceCardItem? layoutItemByKey = CS_0024_003C_003E8__locals13.RaceLayout.GetLayoutItemByKey(current);
						layoutItemByKey?.SetToggleState(state: true);
						layoutItemByKey?.SetEquippedPanelVisible(isShow: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrecordRaceIds_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrecordRaceIds_003E5__2 = null;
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

	private List<int> FixedRaceIds = new List<int>();

	private List<int> SelectedRaceIds = new List<int>();

	private int SubDungeonId;

	private int TotalNum;

	private EFloroRanchActivityDataType ActivityDataType;

	private GenericLayout<FloroRanchRaceCardItem, FloroRanchRaceData>? RaceLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnConfirmBtnClick));
		num++;
		span2[num] = (5, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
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

	public void RefreshSelectedNum()
	{
		int num = FixedRaceIds.Count + SelectedRaceIds.Count;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "FloroRanchRaceSelectedNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, TotalNum }));
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(num == TotalNum);
	}

	private bool IsRaceFixed(int raceId)
	{
		foreach (int fixedRaceId in FixedRaceIds)
		{
			if (fixedRaceId == raceId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnToggleCallback(int raceId)
	{
		if (FixedRaceIds.Count == TotalNum)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_RaceLock");
			RaceLayout.GetLayoutItemByKey(raceId)?.SetToggleState(state: false);
			return;
		}
		int num = SelectedRaceIds.IndexOf(raceId);
		if (num != -1)
		{
			SelectedRaceIds.RemoveAt(num);
		}
		else
		{
			if (FixedRaceIds.Count + SelectedRaceIds.Count == TotalNum)
			{
				int num2 = SelectedRaceIds[0];
				SelectedRaceIds.RemoveAt(0);
				RaceLayout.GetLayoutItemByKey(num2)?.SetToggleState(state: false);
			}
			SelectedRaceIds.Add(raceId);
		}
		RefreshSelectedNum();
	}

	private FloroRanchRaceCardItem CreateRaceCard()
	{
		return new FloroRanchRaceCardItem
		{
			ActivityDataType = ActivityDataType,
			IsFixedRace = IsRaceFixed,
			OnToggleCallBack = OnToggleCallback
		};
	}

	private void OnConfirmBtnClick()
	{
		List<int> list = new List<int>();
		list.AddRange(FixedRaceIds);
		list.AddRange(SelectedRaceIds);
		if (ActivityDataType == EFloroRanchActivityDataType.Normal)
		{
			EventSystem.Instance.Emit(EEventName.FloroRanchRaceRedDot, (IReadOnlyList<int>)list);
		}
		Dictionary<int, List<int>> dictionary = LocalStorage.GetPlayer<Dictionary<int, List<int>>>(ELocalStoragePlayerKey.FloroRanchSelectedRaceIds) ?? new Dictionary<int, List<int>>();
		dictionary[SubDungeonId] = list;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.FloroRanchSelectedRaceIds, dictionary);
		CloseMe();
	}

	private void OnCloseBtnClick()
	{
		if (ActivityDataType == EFloroRanchActivityDataType.Normal)
		{
			FloroRanchRaceSelectViewParam floroRanchRaceSelectViewParam = (FloroRanchRaceSelectViewParam)OpenParam;
			EventSystem.Instance.Emit(EEventName.FloroRanchRaceRedDot, (IReadOnlyList<int>)floroRanchRaceSelectViewParam.SubDungeonData.SelectedRaceIds);
		}
		CloseMe();
	}
}
