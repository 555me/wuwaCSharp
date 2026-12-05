using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapTile;
using CSharpScript.Game.Module.Map.View.SubView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap;

public class BaseMap : UiPanelBase
{
	public static class EChildComponentType
	{
		public const int Player = 0;

		public const int PlayerArrow = 1;

		public const int PlayerOutOfBoundIndicator = 2;

		public const int MarkRoot = 3;

		public const int TileContainer = 4;

		public const int TileTexture = 5;

		public const int ClickRangePrompt = 6;

		public const int SubMapMaskItem = 7;

		public const int SubMapTileItem = 8;

		public const int TileTextureV2 = 9;

		public const int FogUnlockAnchorItem = 10;

		public const int DebugMark = 11;

		public const int DebugPath = 12;

		public const int RoadWayContainer = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CChangeMapAsync_003Eb__38_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseMap _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseMap baseMap = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				if (!baseMap.WaitToDestroy)
				{
					baseMap.MapRangePanelInner?.Destroy();
					baseMap.MapRangePanelInner = new MapRangePanel(OneOf<BaseMap, MiniMap>.op_Implicit(baseMap));
					baseMap.AutoPilotLine?.Destroy();
					baseMap.AutoPilotLine = new AutoPilotLine(OneOf<BaseMap, MiniMap>.op_Implicit(baseMap));
					UniTask val2 = baseMap.MapTileMgr.OnChangeTilesAsync(baseMap.MapId, baseMap.InstanceDungeonId, baseMap.MapGravityInternal);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CChangeMapAsync_003Eb__38_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				goto end_IL_000e;
				IL_00d3:
				val.GetResult();
				baseMap.MapRangePanelInner.CheckExploreMarkRangeInfo();
				baseMap.AutoPilotLine?.CheckAutoPilotLineInfo();
				baseMap.MapMarkMgr.OnChangeWorldMap(baseMap.MapId, baseMap.InstanceDungeonId, baseMap.MapGravityInternal);
				baseMap.MapRoadWaysMgr?.OnChangeWorldMap(baseMap.MapId);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeMapAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseMap _003C_003E4__this;

		public int mapId;

		public EMapGravityDirection gravity;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseMap CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ac;
				}
				if (CS_0024_003C_003E8__locals10.MapId != mapId || CS_0024_003C_003E8__locals10.MapGravityInternal != gravity)
				{
					int instanceDungeonId = (CS_0024_003C_003E8__locals10.InstanceDungeonId = MapModel.Instance.GetInstanceIdByWorldMapId(mapId));
					CS_0024_003C_003E8__locals10.MapId = MapModel.Instance.GetDungeonWorldMapConfigId(instanceDungeonId);
					CS_0024_003C_003E8__locals10.MapGravityInternal = gravity;
					UiAsyncTask task = new UiAsyncTask("Map.ChangeMapAsync", [AsyncStateMachine(typeof(_003C_003CChangeMapAsync_003Eb__38_0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003CChangeMapAsync_003Eb__38_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals10;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003CChangeMapAsync_003Eb__38_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					UniTask val2 = CS_0024_003C_003E8__locals10.RunAsyncTask(task);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_01ac;
				}
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("InstanceDungeonIdInner", CS_0024_003C_003E8__locals10.InstanceDungeonId);
				buffer[1] = ("instanceId", mapId);
				buffer[2] = ("MapIdInner", CS_0024_003C_003E8__locals10.MapId);
				buffer[3] = ("MapGravity", CS_0024_003C_003E8__locals10.MapGravityInternal);
				buffer[4] = ("gravity", gravity);
				MapLogger.Debug((ELogAuthor)64, "地图系统->切换地图失败， 地图参数没有发生变化", buffer);
				goto end_IL_000e;
				IL_01ac:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseMap _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseMap baseMap = _003C_003E4__this;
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
						goto IL_0156;
					}
					baseMap.SelfPlayerNode = baseMap.GetItem(0);
					if (baseMap.MapType != EMapType.WorldMap)
					{
						goto IL_00a7;
					}
					baseMap.PlayerMapGravityComponent = new MarkGravityReverseIconComponent();
					val2 = baseMap.PlayerMapGravityComponent.CreateByPoolResourceIdAsync("UiItem_MarkReverse", baseMap.SelfPlayerNode);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__42>(ref val, ref this);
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
				goto IL_00a7;
				IL_0156:
				val.GetResult();
				goto end_IL_000e;
				IL_00a7:
				baseMap.SetMapScale(baseMap.MapDefaultScale);
				baseMap.InitAssistants(baseMap.MarkScale);
				baseMap.BindEvents();
				baseMap.RootItem.SetUIActive(false);
				UUIItem? item = baseMap.GetItem(11);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = baseMap.GetItem(12);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				if (baseMap.MapType == EMapType.WorldMap)
				{
					val2 = baseMap.SetUpWorldMapAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_0156;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnDestroyAsyncImplementImplement_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseMap _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseMap baseMap = _003C_003E4__this;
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
						goto IL_00e8;
					}
					if (!baseMap.MapMarkDisposeTask.HasValue)
					{
						goto IL_0094;
					}
					val2 = baseMap.MapMarkDisposeTask.Value;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__40>(ref val, ref this);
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
				baseMap.MapMarkDisposeTask = null;
				goto IL_0094;
				IL_00e8:
				val.GetResult();
				goto end_IL_000e;
				IL_0094:
				val2 = ((UiPanelBase)baseMap).OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_00e8;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequenceAndSetActive_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseMap _003C_003E4__this;

		public bool bActive;

		public Vector2D clickUiPosition;

		private UUIItem _003CrangeItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseMap baseMap = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01aa;
				}
				if (baseMap.LogicUiActive != bActive)
				{
					_003CrangeItem_003E5__2 = baseMap.GetItem(6);
					baseMap.LogicUiActive = bActive;
					UniTask val5;
					if (baseMap.LogicUiActive)
					{
						UUIItem val2 = _003CrangeItem_003E5__2;
						if (val2 != null)
						{
							val2.SetUIActive(baseMap.LogicUiActive);
						}
						UUIItem val3 = _003CrangeItem_003E5__2;
						if (val3 != null)
						{
							((USceneComponent)val3).D_SetWorldScale3D(new FVectorDouble(1.0, 1.0, 1.0));
						}
						UUIItem val4 = _003CrangeItem_003E5__2;
						if (val4 != null)
						{
							val4.SetAnchorOffset(clickUiPosition.ToUeVector2D(false));
						}
						val5 = baseMap.RangeItemLevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
						val = val5.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAndSetActive_003Ed__79>(ref val, ref this);
							return;
						}
						goto IL_012d;
					}
					val5 = baseMap.RangeItemLevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAndSetActive_003Ed__79>(ref val, ref this);
						return;
					}
					goto IL_01aa;
				}
				result = true;
				goto end_IL_000e;
				IL_01c8:
				result = true;
				goto end_IL_000e;
				IL_012d:
				val.GetResult();
				goto IL_01c8;
				IL_01aa:
				val.GetResult();
				UUIItem val6 = _003CrangeItem_003E5__2;
				if (val6 != null)
				{
					val6.SetUIActive(baseMap.LogicUiActive);
				}
				goto IL_01c8;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrangeItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrangeItem_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetUpWorldMapAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseMap _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseMap baseMap = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					baseMap.MapTileMgr?.OnMapSetUp();
					UniTask val = baseMap.MapTileMgr.LoadMapBorder();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetUpWorldMapAsync_003Ed__52>(ref val2, ref this);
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
				baseMap.MapMarkMgr?.OnMapSetup();
				baseMap.MapRoadWaysMgr?.OnMapSetup();
				UUIItem? rootItem = baseMap.RootItem;
				if (rootItem != null)
				{
					rootItem.SetUIActive(true);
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

	public UUIItem SelfPlayerNode;

	public UUIItem PlayerArrow;

	public UUIItem PlayerOutOfBoundIndicator;

	public EMapType MapType = EMapType.WorldMap;

	private readonly float MapDefaultScale = 1f;

	private readonly float MarkScale = 1f;

	private MapMarkMgr? MapMarkMgr;

	public MapTileMgr? MapTileMgr;

	private Dictionary<string, UTexture>? PreloadTiles;

	private readonly float ClickRange = 100f;

	private LevelSequencePlayer RangeItemLevelSequencePlayer;

	private bool LogicUiActive;

	private MapRangePanel? MapRangePanelInner;

	private EMapGravityDirection MapGravityInternal;

	private MarkGravityReverseIconComponent? PlayerMapGravityComponent;

	private MapRoadWaysMgr? MapRoadWaysMgr;

	private Nullable MapMarkDisposeTask;

	public int MapId { get; set; }

	public int InstanceDungeonId { get; set; }

	public MapRangePanel? MapRangePanel => MapRangePanelInner;

	public AutoPilotLine? AutoPilotLine { get; private set; }

	public UUIItem MapRootItem => RootItem;

	public EMapGravityDirection MapGravity => MapGravityInternal;

	public UUIItem MarkContainer => GetItem(3);

	public UUIItem FogUnlockAnchorItem => GetItem(10);

	public Vector4? MapOffset => MapTileMgr?.MapOffset;

	public float FakeOffset => MapTileMgr.FakeOffset;

	public BaseMap(MapConstructorParams mapParams)
	{
		InstanceDungeonId = mapParams.InstanceId;
		MapId = MapModel.Instance.GetDungeonWorldMapConfigId(mapParams.InstanceId);
		MapType = mapParams.MapType;
		MapDefaultScale = mapParams.MapDefaultScale;
		MarkScale = mapParams.MarkScale ?? 1f;
		ClickRange = mapParams.ClickRange ?? 100f;
		PreloadTiles = mapParams.PreloadTiles;
		MapGravityInternal = mapParams.Gravity ?? EMapGravityDirection.Down;
	}

	public void Tick()
	{
		MapMarkMgr?.Tick();
	}

	[AsyncStateMachine(typeof(_003CChangeMapAsync_003Ed__38))]
	public UniTask ChangeMapAsync(int mapId, EMapGravityDirection gravity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.gravity = gravity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UnBindEvents();
		PlayerMapGravityComponent?.RecycleToPool();
		PlayerMapGravityComponent = null;
		MapMarkDisposeTask = MapMarkMgr?.DisposeAsync();
		MapMarkMgr = null;
		MapTileMgr?.Dispose();
		MapTileMgr = null;
		MapRangePanelInner?.Destroy();
		MapRangePanelInner = null;
		AutoPilotLine?.Destroy();
		AutoPilotLine = null;
		MapRoadWaysMgr?.Dispose();
		MapRoadWaysMgr = null;
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__40))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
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
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__42))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		PlayerOutOfBoundIndicator = GetItem(2);
		PlayerArrow = GetItem(1);
		RootItem.SetHierarchyIndex(0);
		UUIItem item = GetItem(6);
		if (item != null)
		{
			item.SetWidth(ClickRange * 2f);
		}
		if (item != null)
		{
			item.SetHeight(ClickRange * 2f);
		}
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RangeItemLevelSequencePlayer = new LevelSequencePlayer(item);
		MapRangePanelInner = new MapRangePanel(OneOf<BaseMap, MiniMap>.op_Implicit(this));
		MapRangePanelInner.CheckExploreMarkRangeInfo();
		AutoPilotLine = new AutoPilotLine(OneOf<BaseMap, MiniMap>.op_Implicit(this));
		AutoPilotLine.CheckAutoPilotLineInfo();
	}

	private void InitAssistants(float markScale)
	{
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
		UUITexture texture = GetTexture(5);
		if (BaseMapStatic.Instance.MapMaterialVersion == 2)
		{
			texture = GetTexture(9);
		}
		UUIItem item3 = GetItem(7);
		UUITexture texture2 = GetTexture(8);
		MapMarkMgrParams param = new MapMarkMgrParams
		{
			MapType = MapType,
			MapId = MapId,
			InstanceDungeonId = InstanceDungeonId,
			MarkContainer = item,
			MarkScale = markScale,
			Gravity = MapGravityInternal
		};
		MapMarkMgr = new MapMarkMgr(param);
		MapMarkMgr.Initialize();
		UUIItem item4 = GetItem(10);
		MapTileMgrParams tileMgrParams = new MapTileMgrParams
		{
			MapRootItem = RootItem,
			TileContainer = item2,
			TileTexture = texture,
			SubMapContainer = item3,
			SubMapTexture = texture2,
			MapType = MapType,
			MapId = MapId,
			InstanceDungeonId = InstanceDungeonId,
			MapVersion = BaseMapStatic.Instance.MapMaterialVersion,
			PreloadTiles = PreloadTiles,
			FogUnlockItem = item4,
			Gravity = MapGravityInternal
		};
		MapTileMgr = new MapTileMgr(tileMgrParams);
		MapTileMgr.Initialize();
		MapRoadWaysMgr = new MapRoadWaysMgr(new MapRoadWaysMgrParams
		{
			MapId = MapId,
			InstanceDungeonId = InstanceDungeonId,
			Container = GetItem(13)
		});
	}

	private void BindEvents()
	{
		if (MapType != EMapType.WorldMap)
		{
			if (GameModeModel.Instance.WorldDone)
			{
				SetUp();
			}
			else
			{
				EventSystem.Instance.Add(EEventName.WorldDone, (Action)SetUp);
			}
		}
	}

	protected void UnBindEvents()
	{
		if (MapType != EMapType.WorldMap && EventSystem.Instance.Has(EEventName.WorldDone, SetUp))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)SetUp);
		}
	}

	private void SetUp()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		MapTileMgr?.OnMapSetUp();
		MapTileMgr? mapTileMgr = MapTileMgr;
		if (mapTileMgr != null)
		{
			UniTaskExtensions.Forget(mapTileMgr.LoadMapBorder());
		}
		MapMarkMgr?.OnMapSetup();
		MapRoadWaysMgr?.OnMapSetup();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
	}

	[AsyncStateMachine(typeof(_003CSetUpWorldMapAsync_003Ed__52))]
	private UniTask SetUpWorldMapAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSetUpWorldMapAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetUpWorldMapAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public Dictionary<EMarkType, Dictionary<int, MarkItem>> GetAllMarkItems()
	{
		return MapMarkMgr.GetAllMarkItems();
	}

	public Dictionary<int, MarkItem>? GetMarkItemsByType(EMarkType markType, bool withCrossMap = true)
	{
		return MapMarkMgr?.GetMarkItemsByType(markType, withCrossMap);
	}

	public List<MarkItem> GetMarkItemsByClickPosition(Vector clickPosition, int cellRadius = 1)
	{
		return MapMarkMgr.GetMarkItemsByClickPosition(clickPosition, cellRadius);
	}

	public MarkItem? GetMarkItem(EMarkType markType, int markId)
	{
		return MapMarkMgr?.GetMarkItem(markType, markId);
	}

	public CustomMarkItem CreateCustomMark(DynamicMarkCreateInfo info)
	{
		return MapMarkMgr.CreateDynamicMark(info) as CustomMarkItem;
	}

	public List<(MarkItem, double)> FindNearbyMarkItems(MarkItem markItem, float searchRadius, TFilterMarkFunction filterFunction = null)
	{
		return MapMarkMgr.FindNearbyMarkItems(markItem, searchRadius, filterFunction);
	}

	public List<MarkItem> GetTrackMenuMarkList()
	{
		return MapMarkMgr.GetTrackMenuMarkList();
	}

	public List<MarkItem> GetNavigateMarkList()
	{
		return MapMarkMgr.GetNavigateMarkList();
	}

	public void ShowSubMapTile(int groupId, int layer, bool fastTween = false)
	{
		MapTileMgr?.ShowSubMapByPosition(groupId, layer, fastTween);
	}

	public void HideSubMapTile()
	{
		MapTileMgr?.HideSubMap();
	}

	public List<MapTileItem>? GetAllMapTileItems()
	{
		return MapTileMgr?.GetMapTileItems();
	}

	public Vector? GetWorldMapCenterPosition()
	{
		return MapTileMgr?.GetWorldMapCenterPosition();
	}

	public int GetMultiMapAreaIdByPosition(Vector position)
	{
		return MapTileMgr?.GetMultiMapAreaIdByPosition(position) ?? 0;
	}

	public int GetSubMapGroupByPosition(Vector position)
	{
		return MapTileMgr?.GetSubMapGroupByPosition(position) ?? 0;
	}

	public int GetWorldMapCenterAreaId()
	{
		Vector val = MapTileMgr?.GetWorldMapCenterPosition();
		if (val == null)
		{
			return 0;
		}
		return MapTileMgr.GetMultiMapAreaIdByPosition(val);
	}

	public void UpdateCurrentAreaMapGroupId(Vector position)
	{
		MapTileMgr?.UpdateCurrentAreaMapGroupId(position);
	}

	public void SetMapScale(float scale)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			FVector val = new FVector(scale, scale, scale);
			rootItem.SetUIRelativeScale3D(ref val);
		}
	}

	public void HandleFogAreaOpen(int fogId)
	{
		MapTileMgr?.HandleFogAreaOpen(fogId);
	}

	public void HandleMapTileDelegate()
	{
		MapTileMgr?.HandleDelegate();
	}

	public void UnBindMapTileDelegate()
	{
		MapTileMgr?.UnBindDelegate();
	}

	public void HandleSceneGamePlayMarkItemOpen(EMarkType markType, int relativeType, int subRelativeType)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, MarkItem> markItemsByType = GetMarkItemsByType(markType);
		if (markItemsByType == null)
		{
			return;
		}
		foreach (KeyValuePair<int, MarkItem> item in markItemsByType)
		{
			MarkItem markItem = item.Value;
			if (!(markItem is ConfigMarkItem { MarkConfig: not null, MarkConfig: var markConfig }))
			{
				continue;
			}
			MapMark value = markConfig.Value;
			if (value.RelativeSubType != subRelativeType)
			{
				continue;
			}
			markItem.IsCanShowView = true;
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(markItem.ViewUpdateAsync(GeneralLogicTreeUtil.Instance.GetPlayerLocation()), (Action)(() =>
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				MarkItemView? view = markItem.View;
				if (view != null)
				{
					UniTaskExtensions.Forget(view.PlayUnlockSequence());
				}
			})));
		}
	}

	public void SetClickRangeVisible(bool visible, Vector2D? clickUiPosition = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (clickUiPosition == null)
		{
			clickUiPosition = Vector2D.Create(0.0, 0.0);
		}
		UniTaskExtensions.Forget<bool>(PlaySequenceAndSetActive(visible, clickUiPosition));
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAndSetActive_003Ed__79))]
	private UniTask<bool> PlaySequenceAndSetActive(bool bActive, Vector2D clickUiPosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAndSetActive_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bActive = bActive;
		obj.clickUiPosition = clickUiPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAndSetActive_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool InValidMapTile(Vector worldPosition)
	{
		return MapTileMgr?.InValidTile(worldPosition) ?? false;
	}

	public void UpdateDraggableParams(ITileNum tileNum)
	{
		MapTileMgr?.UpdateDraggableParams(tileNum);
	}

	public void ResetDraggableParams()
	{
		MapTileMgr?.ResetDraggableParams();
	}

	public void SetPlayerGravityActive(bool active, EMapGravityDirection gravity = EMapGravityDirection.Down)
	{
		if (gravity != EMapGravityDirection.Down)
		{
			PlayerMapGravityComponent.Gravity = gravity;
		}
		PlayerMapGravityComponent?.SetActive(active);
	}

	[Conditional("DEBUG")]
	public void SetDebugMarkPosition(Vector2D position)
	{
	}

	[Conditional("DEBUG")]
	public void SetDebugPath(TArray<FVector2D> debugPath)
	{
	}

	public void SetMarkUnFocal(EMarkType markType, int markId)
	{
		MapMarkMgr?.RefreshMarkRenderOrderBySelect(markType, markId, bSelect: false);
	}

	public void SetMarkFocal(EMarkType markType, int markId)
	{
		MapMarkMgr?.RefreshMarkRenderOrderBySelect(markType, markId, bSelect: true);
	}

	public List<(MarkItem, double)>? FindNearbyMarkItemsByPosition(Vector position, float searchRadius, Func<MarkItem, bool>? filterFunction = null)
	{
		return MapMarkMgr?.MapMarkContainer?.FindNearbyMarkItemsByPosition(position, searchRadius, filterFunction);
	}
}
