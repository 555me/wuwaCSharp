using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.SubView;

public class MapRangePanel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRangeComponentAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRangePanel _003C_003E4__this;

		private UniTaskCompletionSource _003CrangeComponentPromise_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected Obj, but got Unknown
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRangePanel mapRangePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				}
				if (num == 1)
				{
					goto IL_00b3;
				}
				if (mapRangePanel.RangeComponent == null)
				{
					mapRangePanel.RangeComponent = new MarkRangeImageComponent();
					_003CrangeComponentPromise_003E5__2 = new UniTaskCompletionSource();
					mapRangePanel.RangeComponentPromise = _003CrangeComponentPromise_003E5__2;
					goto IL_00b3;
				}
				UniTask val2;
				if (mapRangePanel.RangeComponentPromise != null)
				{
					val2 = mapRangePanel.RangeComponentPromise.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRangeComponentAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
				val.GetResult();
				goto end_IL_000e;
				IL_00b3:
				try
				{
					if (num != 1)
					{
						val2 = mapRangePanel.RangeComponent.CreateThenShowByResourceIdAsync("UiItem_MarkArea_Prefab", mapRangePanel.GetRootItem(), usePool: true);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRangeComponentAsync_003Ed__14>(ref val, ref this);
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
					_003CrangeComponentPromise_003E5__2.TrySetResult();
				}
				catch (Exception ex)
				{
					_003CrangeComponentPromise_003E5__2.TrySetException(ex);
					throw;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrangeComponentPromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrangeComponentPromise_003E5__2 = null;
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
	private struct _003CSetRangeComponentHide_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRangePanel _003C_003E4__this;

		public bool isClearInfo;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRangePanel mapRangePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapRangePanel.WaitRangeComponent();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetRangeComponentHide_003Ed__16>(ref val2, ref this);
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
				mapRangePanel.RangeComponent?.SetUiActive(visibility: false);
				if (isClearInfo)
				{
					WorldMapModel.Instance.MapRangeInfo = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetRangeComponentShow_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRangePanel _003C_003E4__this;

		public float? width;

		public float? height;

		public Vector2D pos;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRangePanel mapRangePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapRangePanel.InitRangeComponentAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetRangeComponentShow_003Ed__15>(ref val2, ref this);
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
				float num2 = ((width.HasValue && height.HasValue) ? 0f : CommonConfig.Instance.GetPlayPointTrackRange());
				mapRangePanel.RangeComponent?.SetUiActive(visibility: true);
				MarkRangeImageComponent? rangeComponent = mapRangePanel.RangeComponent;
				if (rangeComponent != null)
				{
					rangeComponent.GetRootItem().SetAnchorOffset(pos.ToUeVector2D(false));
				}
				MarkRangeImageComponent? rangeComponent2 = mapRangePanel.RangeComponent;
				if (rangeComponent2 != null)
				{
					UUIItem? rangeArea = rangeComponent2.RangeArea;
					if (rangeArea != null)
					{
						rangeArea.SetWidth(width ?? num2);
					}
				}
				MarkRangeImageComponent? rangeComponent3 = mapRangePanel.RangeComponent;
				if (rangeComponent3 != null)
				{
					UUIItem? rangeArea2 = rangeComponent3.RangeArea;
					if (rangeArea2 != null)
					{
						rangeArea2.SetHeight(height ?? num2);
					}
				}
				WorldMapModel.Instance.MapRangeInfo = new MapMarkRangeInfo
				{
					Position = pos,
					Width = width,
					Height = height,
					MapId = mapRangePanel.MapId,
					Gravity = mapRangePanel.MapGravity
				};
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
	private struct _003CWaitRangeComponent_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRangePanel _003C_003E4__this;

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
			MapRangePanel mapRangePanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (mapRangePanel.RangeComponentPromise != null)
				{
					UniTask task = mapRangePanel.RangeComponentPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitRangeComponent_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
				val.GetResult();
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

	private MarkRangeImageComponent? RangeComponent;

	private UniTaskCompletionSource? RangeComponentPromise;

	private Vector2D? CacheRangePosition;

	private int? CacheMapId;

	private EMapGravityDirection? CacheGravity;

	public OneOf<CSharpScript.Game.Module.Map.View.BaseMap.BaseMap, MiniMap> Map
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	private int? MapId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (Map.IsT1)
			{
				return Map.AsT1.MapId;
			}
			if (Map.IsT2)
			{
				return Map.AsT2.MapId;
			}
			return null;
		}
	}

	private EMapGravityDirection? MapGravity
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			if (Map.IsT1)
			{
				return Map.AsT1.MapGravity;
			}
			if (Map.IsT2)
			{
				return Map.AsT2.MapGravity;
			}
			return null;
		}
	}

	public MapRangePanel(OneOf<CSharpScript.Game.Module.Map.View.BaseMap.BaseMap, MiniMap> map)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Map = map;
		EventSystem.Instance.Add(EEventName.HideNavigateMarkRange, (Action)EventHideNavigateMarkRange);
	}

	private UUIItem? GetRootItem()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (Map.IsT1)
		{
			return Map.AsT1.GetRootItem();
		}
		if (Map.IsT2)
		{
			return Map.AsT2.GetRootItem();
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CInitRangeComponentAsync_003Ed__14))]
	private UniTask InitRangeComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRangeComponentAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRangeComponentAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetRangeComponentShow_003Ed__15))]
	public UniTask SetRangeComponentShow(Vector2D pos, float? width = null, float? height = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetRangeComponentShow_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.width = width;
		obj.height = height;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetRangeComponentShow_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSetRangeComponentHide_003Ed__16))]
	public UniTask SetRangeComponentHide(bool isClearInfo = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetRangeComponentHide_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isClearInfo = isClearInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetRangeComponentHide_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitRangeComponent_003Ed__17))]
	private UniTask WaitRangeComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitRangeComponent_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitRangeComponent_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CheckExploreMarkRangeInfo()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		IMapMarkRangeInfo mapRangeInfo = WorldMapModel.Instance.MapRangeInfo;
		if (mapRangeInfo != null && mapRangeInfo.MapId == MapId && mapRangeInfo.Gravity == MapGravity)
		{
			if (CheckShowRangeMarkIsDiscover())
			{
				UniTaskExtensions.Forget(SetRangeComponentHide());
			}
			else if (!WorldMapModel.Instance.IsMapRangeVisible)
			{
				UniTaskExtensions.Forget(SetRangeComponentHide(isClearInfo: false));
			}
			else
			{
				UniTaskExtensions.Forget(SetRangeComponentShow(mapRangeInfo.Position, mapRangeInfo.Width, mapRangeInfo.Height));
			}
		}
	}

	public void MiniMapUpdate()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		IMapMarkRangeInfo mapRangeInfo = WorldMapModel.Instance.MapRangeInfo;
		if (mapRangeInfo == null || mapRangeInfo.MapId != MapId || mapRangeInfo.Gravity != MapGravity)
		{
			UniTaskExtensions.Forget(SetRangeComponentHide());
		}
		else if (CacheRangePosition == null || Math.Abs(CacheRangePosition.X - mapRangeInfo.Position.X) > 9.99999993922529E-09 || Math.Abs(CacheRangePosition.Y - mapRangeInfo.Position.Y) > 9.99999993922529E-09 || CacheGravity != mapRangeInfo.Gravity || CacheMapId != mapRangeInfo.MapId || CheckShowRangeMarkIsDiscover())
		{
			CheckExploreMarkRangeInfo();
			CacheRangePosition = Vector2D.Create(mapRangeInfo.Position.X, mapRangeInfo.Position.Y);
			CacheGravity = mapRangeInfo.Gravity;
			CacheMapId = mapRangeInfo.MapId;
		}
	}

	private bool CheckShowRangeMarkIsDiscover()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		NavigateMarkShowRange navigateMarkShowRangeInfo = WorldMapModel.Instance.NavigateMarkShowRangeInfo;
		if (navigateMarkShowRangeInfo == null)
		{
			return false;
		}
		if (navigateMarkShowRangeInfo.IsDiscover == true)
		{
			return true;
		}
		Nullable configMark = MapConfig.Instance.GetConfigMark(navigateMarkShowRangeInfo.MarkId);
		if (!configMark.HasValue)
		{
			return false;
		}
		MapMark value = configMark.Value;
		int relativeDungeonId = value.RelativeDungeonId;
		value = configMark.Value;
		int relativeId = value.RelativeId;
		return LevelPlayReportModel.Instance.IsCommonLevelPlayDiscover(relativeDungeonId, relativeId);
	}

	public void Destroy()
	{
		if (RangeComponent != null)
		{
			RangeComponent.Destroy();
			RangeComponent = null;
		}
		EventSystem.Instance.Remove(EEventName.HideNavigateMarkRange, (Action)EventHideNavigateMarkRange);
	}

	private void EventHideNavigateMarkRange()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(SetRangeComponentHide());
	}
}
