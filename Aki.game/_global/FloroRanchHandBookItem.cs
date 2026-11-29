using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchHandBookItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int TextureTitleIcon = 0;

		public const int ItemTitlePanel = 1;

		public const int TextTitle = 2;

		public const int LayoutSmallSlot = 3;

		public const int ItemSmallSlot = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchHandBookItem _003C_003E4__this;

		public int data;

		public int gridIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchHandBookItem floroRanchHandBookItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						floroRanchHandBookItem.GetItem(1).SetUIActive(data != 0);
						FloroRanchActivityData activityData = FloroRanchModel.Instance.GetActivityData(floroRanchHandBookItem.ActivityDataType);
						UniTask val;
						if (data == 0)
						{
							List<FloroRanchToyData> floroRanchToyDataList = activityData.GetFloroRanchToyDataList();
							List<FloroRanchUnlockDataBase> list = new List<FloroRanchUnlockDataBase>();
							List<FloroRanchToyData>.Enumerator enumerator = floroRanchToyDataList.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									FloroRanchToyData current = enumerator.Current;
									list.Add(activityData.GetToyUnlockData(current.Id));
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							val = floroRanchHandBookItem.SmallSlotLayout.RefreshByDataAsync(list, playGridAnim: true);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val2, ref this);
								return;
							}
							goto IL_0107;
						}
						int num2 = data;
						FloroRanchRaceData floroRanchRaceData = FloroRanchModel.Instance.GetFloroRanchRaceData(num2);
						LguiUtil.Instance.SetLocalTextNew(floroRanchHandBookItem.GetText(2), floroRanchRaceData.GetRaceName());
						floroRanchHandBookItem.SetTextureByPath(floroRanchRaceData.SmallIcon, floroRanchHandBookItem.GetTexture(0));
						List<FloroRanchCardData>? floroRanchCardDataListByRace = activityData.GetFloroRanchCardDataListByRace(num2);
						List<FloroRanchUnlockDataBase> list2 = new List<FloroRanchUnlockDataBase>();
						List<FloroRanchCardData>.Enumerator enumerator2 = floroRanchCardDataListByRace.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								FloroRanchCardData current2 = enumerator2.Current;
								list2.Add(activityData.GetCardUnlockData(current2.Id));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val = floroRanchHandBookItem.SmallSlotLayout.RefreshByDataAsync(list2, playGridAnim: true);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val2, ref this);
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
					goto IL_0228;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0107;
				IL_0228:
				if (gridIndex == 0)
				{
					floroRanchHandBookItem.TrySelectFirstItem();
				}
				goto end_IL_000e;
				IL_0107:
				val2.GetResult();
				goto IL_0228;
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

	private GenericLayout<FloroRanchHandBookSmallSlotItem, FloroRanchUnlockDataBase> SmallSlotLayout;

	public EFloroRanchActivityDataType ActivityDataType;

	public Action<FloroRanchHandBookSmallSlotItem> OnClickCallback = (FloroRanchHandBookSmallSlotItem item) =>
	{
	};

	public Func<bool>? IsSelectedItem;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIGridLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SmallSlotLayout = new GenericLayout<FloroRanchHandBookSmallSlotItem, FloroRanchUnlockDataBase>((UUILayoutBase)(object)GetGridLayout(3), CreateSmallSlotItem, null, isRefreshAsync: true, isGridShowWhenCreate: false);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__7))]
	public override UniTask RefreshAsync(int data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TrySelectFirstItem()
	{
		FloroRanchHandBookSmallSlotItem floroRanchHandBookSmallSlotItem = SmallSlotLayout.GetLayoutItemList()[0];
		if ((IsSelectedItem == null || !IsSelectedItem()) && floroRanchHandBookSmallSlotItem != null)
		{
			OnClickCallback(floroRanchHandBookSmallSlotItem);
			SmallSlotLayout.SelectGridProxy(0);
		}
	}

	private FloroRanchHandBookSmallSlotItem CreateSmallSlotItem()
	{
		FloroRanchHandBookSmallSlotItem floroRanchHandBookSmallSlotItem = new FloroRanchHandBookSmallSlotItem();
		floroRanchHandBookSmallSlotItem.SetActivityDataType(ActivityDataType);
		floroRanchHandBookSmallSlotItem.BindClickCallback(OnClickCallback);
		return floroRanchHandBookSmallSlotItem;
	}
}
