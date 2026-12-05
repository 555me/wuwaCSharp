using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap;

public class WorldMapPeriodicActivityItem : UiPanelBase, IWorldMapItemVisibleControlInterface
{
	private enum EWorldMapTowerItemComponent
	{
		AreaText = 1,
		BtnFunction = 2,
		Button = 3,
		SpriteIcon = 7,
		ReadPoint = 9
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapPeriodicActivityItem _003C_003E4__this;

		public UUIItem uiItem;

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
			WorldMapPeriodicActivityItem worldMapPeriodicActivityItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = worldMapPeriodicActivityItem.CreateThenShowByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__8>(ref val2, ref this);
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

	private bool CurrentShowState;

	private bool InEightMap;

	private Action? OnClickBtnCb;

	public EWorldMapShowMode ShowMode { get; set; }

	[AsyncStateMachine(typeof(_003CInit_003Ed__8))]
	public UniTask Init(UUIItem uiItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickTexture));
		num++;
		span2[num] = (2, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	private void OnClickBtn()
	{
		OnClickBtnCb?.Invoke();
	}

	private void OnClickTexture()
	{
		WorldMapModel.Instance.ActivityListData[0].OnClickCb();
		WorldMapModel.Instance.UpdateActivityListItemData(needSort: false);
		RefreshRedPoint();
	}

	public void SetShowState(bool state)
	{
		CurrentShowState = state;
	}

	public bool GetCurrentShowState()
	{
		return CurrentShowState;
	}

	public void Refresh(bool inEightMap)
	{
		InEightMap = inEightMap;
		RefreshView();
	}

	public void SetOnClickBtnCb(Action onClickBtnCb)
	{
		OnClickBtnCb = onClickBtnCb;
	}

	public void RefreshView()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (ShowMode != EWorldMapShowMode.Default)
		{
			GetRootItem().SetUIActive(false);
			return;
		}
		List<IActivityListItemData> activityListData = WorldMapModel.Instance.ActivityListData;
		if (activityListData.Count == 0)
		{
			GetRootItem().SetUIActive(false);
			return;
		}
		GetRootItem().SetUIActive(InEightMap);
		IActivityListItemData activityListItemData = activityListData[0];
		GetText(1).SetText($"{activityListItemData.CurrentNum}/{activityListItemData.TotalNum}", true);
		Nullable mapPeriodicActivityConfig = MapConfig.Instance.GetMapPeriodicActivityConfig(activityListItemData.Id);
		MapPeriodicActivity value = mapPeriodicActivityConfig.Value;
		SetSpriteByPath(value.IconPath, GetSprite(7), setSize: false);
		RefreshRedPoint();
	}

	public void RefreshRedPoint()
	{
		GetItem(9).SetUIActive(WorldMapModel.Instance.ActivityListData.Exists((IActivityListItemData item) => item.RedPoint));
	}

	public void RefreshWorldMapSelfShow(EWorldMapShowMode showMode)
	{
		if (showMode == EWorldMapShowMode.Default)
		{
			RefreshView();
		}
		else
		{
			SetUiActive(visibility: false);
		}
	}

	public void SetWorldMapSelfShow(EWorldMapShowMode showMode)
	{
		ShowMode = showMode;
	}
}
