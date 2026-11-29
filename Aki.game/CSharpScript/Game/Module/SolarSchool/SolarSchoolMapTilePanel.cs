using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapTilePanel : UiPanelBase
{
	private class EComponents
	{
		public const int MapItem01 = 0;

		public const int MapItem02 = 1;

		public const int MapItem03 = 2;

		public const int MapItem04 = 3;

		public const int MapItem05 = 4;

		public const int MapItem06 = 5;

		public const int MapItem07 = 6;

		public const int MapItem08 = 7;

		public const int MapItem09 = 8;

		public const int MapItem10 = 9;

		public const int MapItem11 = 10;

		public const int MapItem12 = 11;

		public const int MapItem13 = 12;

		public const int MapItem14 = 13;

		public const int PnlMapItems = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMapTilePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapTilePanel solarSchoolMapTilePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int[] mapItemComponents = solarSchoolMapTilePanel.MapItemComponents;
					foreach (int name in mapItemComponents)
					{
						SolarSchoolMapItem solarSchoolMapItem = new SolarSchoolMapItem();
						solarSchoolMapTilePanel.MapItems.Add(solarSchoolMapItem);
						list.Add(solarSchoolMapItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMapTilePanel.GetItem(name)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
	private struct _003CPlayLocationAnimationAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolMapTilePanel _003C_003E4__this;

		public int locationId;

		public string animationName;

		public bool blockClick;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapTilePanel solarSchoolMapTilePanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				int num2 = solarSchoolMapTilePanel.FindSlotIndexByLocationId(locationId);
				if (num2 >= 0)
				{
					val = solarSchoolMapTilePanel.MapItems[num2].PlayAnimationAsync(animationName, blockClick).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayLocationAnimationAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0098;
				}
				result = false;
				goto end_IL_000e;
				IL_0098:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private readonly int[] MapItemComponents;

	private readonly List<SolarSchoolMapItem> MapItems = new List<SolarSchoolMapItem>();

	public Action<int>? MapItemClickCallback;

	public Action? MapItemPointerDownCallback;

	public SolarSchoolMapTilePanel()
	{
		MapItemComponents = new int[14]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		foreach (SolarSchoolMapItem mapItem in MapItems)
		{
			mapItem.ClickCallback = OnMapItemClicked;
			mapItem.PointerDownCallback = OnMapItemPointerDown;
		}
	}

	public void RefreshLocations()
	{
		RefreshMapItems();
	}

	public UUIItem? GetSlotItem(int locationId)
	{
		int num = FindSlotIndexByLocationId(locationId);
		if (num < 0)
		{
			return null;
		}
		return MapItems[num].GetRootItem();
	}

	public UUIItem? GetRedDotItem(int locationId)
	{
		int num = FindSlotIndexByLocationId(locationId);
		if (num < 0)
		{
			return null;
		}
		return MapItems[num].GetRedDotItem();
	}

	public void PlayLocationAnimation(int locationId, string animationName)
	{
		int num = FindSlotIndexByLocationId(locationId);
		if (num >= 0)
		{
			MapItems[num].PlayAnimation(animationName);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayLocationAnimationAsync_003Ed__13))]
	public UniTask<bool> PlayLocationAnimationAsync(int locationId, string animationName, bool blockClick)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLocationAnimationAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.locationId = locationId;
		obj.animationName = animationName;
		obj.blockClick = blockClick;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLocationAnimationAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public SolarSchoolMapItem? GetMapItem(int locationId)
	{
		int num = FindSlotIndexByLocationId(locationId);
		if (num < 0)
		{
			return null;
		}
		return MapItems[num];
	}

	private void RefreshMapItems()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		HashSet<int> hashSet = new HashSet<int>(instance.GetMapVisibleLocations());
		IReadOnlyList<SolarSchoolLocation> locationList = SolarSchoolConfig.Instance.GetLocationList(instance.ActivityId, instance.InstanceId);
		Dictionary<int, SolarSchoolLocation> dictionary = new Dictionary<int, SolarSchoolLocation>();
		foreach (SolarSchoolLocation item in locationList)
		{
			SolarSchoolLocation current = item;
			dictionary[current.UiIndex] = current;
		}
		for (int i = 0; i < MapItems.Count; i++)
		{
			int key = i + 1;
			if (dictionary.TryGetValue(key, out var value))
			{
				MapItems[i].RefreshByLocation(value, hashSet.Contains(value.Id));
				MapItems[i].SetActive(visibility: true);
			}
			else
			{
				MapItems[i].SetActive(visibility: false);
			}
		}
	}

	private int FindSlotIndexByLocationId(int locationId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable location = SolarSchoolConfig.Instance.GetLocation(locationId);
		if (!location.HasValue)
		{
			return -1;
		}
		SolarSchoolLocation value = location.Value;
		int num = value.UiIndex - 1;
		if (num < 0 || num >= MapItems.Count)
		{
			return -1;
		}
		return num;
	}

	private void OnMapItemClicked(int locationId)
	{
		MapItemClickCallback?.Invoke(locationId);
	}

	private void OnMapItemPointerDown()
	{
		MapItemPointerDownCallback?.Invoke();
	}
}
