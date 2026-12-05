using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueMapModule : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CTickPendingList_003Eb__54_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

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
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapRogueMapModule.HandleCreatePending();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CTickPendingList_003Eb__54_0_003Ed>(ref val2, ref this);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass71_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshMapGrid_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass71_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass71_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val4;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshMapGridFogVision(obj.data.GridIndex, obj.data.HasVision);
						UniTask val2 = obj._003C_003E4__this.RefreshMapGridEventVision(obj.data, obj.data.HasVision);
						UniTask val3 = UniTask.WhenAll(new UniTask[2] { val, val2 });
						val4 = val3.GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshMapGrid_003Eb__0_003Ed>(ref val4, ref this);
							return;
						}
					}
					else
					{
						val4 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val4.GetResult();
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

		public MapRogueMapModule _003C_003E4__this;

		public MapGridData data;

		[AsyncStateMachine(typeof(_003C_003CRefreshMapGrid_003Eb__0_003Ed))]
		internal UniTask _003CRefreshMapGrid_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshMapGrid_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshMapGrid_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CSetMapGridBgVision_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass72_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_008e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_0097: Unknown result type (might be due to invalid IL or missing references)
				//IL_009c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass72_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val4;
					if (num != 0)
					{
						MapGridData mapGridData = obj._003C_003E4__this.GameInfo.MapGrids[obj.gridIndex];
						MapRogueGrid value = null;
						obj._003C_003E4__this.GridItemMap.TryGetValue(mapGridData.GridIndex, out value);
						value.SetVision(obj.bHasVision);
						UniTask val = obj._003C_003E4__this.RefreshMapGridFogVision(obj.gridIndex, obj.bHasVision);
						UniTask val2 = obj._003C_003E4__this.RefreshMapGridEventVision(mapGridData, obj.bHasVision);
						UniTask val3 = UniTask.WhenAll(new UniTask[2] { val, val2 });
						val4 = val3.GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSetMapGridBgVision_003Eb__0_003Ed>(ref val4, ref this);
							return;
						}
					}
					else
					{
						val4 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val4.GetResult();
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

		public MapRogueMapModule _003C_003E4__this;

		public int gridIndex;

		public bool bHasVision;

		[AsyncStateMachine(typeof(_003C_003CSetMapGridBgVision_003Eb__0_003Ed))]
		internal UniTask _003CSetMapGridBgVision_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CSetMapGridBgVision_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CSetMapGridBgVision_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass96_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CCreateAllMapGridPath_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass96_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass96_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.CreateAllMapGridPathAsync(obj.lastGridIdList, obj.gridIdList);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CCreateAllMapGridPath_003Eb__0_003Ed>(ref val2, ref this);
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

		public MapRogueMapModule _003C_003E4__this;

		public List<int> lastGridIdList;

		public List<int> gridIdList;

		[AsyncStateMachine(typeof(_003C_003CCreateAllMapGridPath_003Eb__0_003Ed))]
		internal UniTask _003CCreateAllMapGridPath_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CCreateAllMapGridPath_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CCreateAllMapGridPath_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllMapGridPathAsync_003Ed__97 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> gridIdList;

		public MapRogueMapModule _003C_003E4__this;

		public List<int> lastGridIdList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int index = gridIdList[gridIdList.Count - 1];
					mapRogueMapModule.ResetPath(index);
					for (int i = 1; i < lastGridIdList.Count - 1; i++)
					{
						int num2 = lastGridIdList[i];
						if (!gridIdList.Contains(num2))
						{
							mapRogueMapModule.ResetPath(num2);
						}
					}
					int count = mapRogueMapModule.CachedPathItemList.Count;
					for (int j = 1; j < gridIdList.Count - 1; j++)
					{
						int num3 = gridIdList[j];
						int preId = gridIdList[j - 1];
						int nextId = gridIdList[j + 1];
						bool isCreate = count < j + 1;
						MapRogueGridPath value = null;
						mapRogueMapModule.GridPathItemMap.TryGetValue(num3, out value);
						if (value != null)
						{
							value.SetShape(mapRogueMapModule.GetShapeType(num3, preId, nextId), j == gridIdList.Count - 2);
						}
						else
						{
							list.Add(mapRogueMapModule.CreateMapGridPath(num3, mapRogueMapModule.GetShapeType(num3, preId, nextId), j == gridIdList.Count - 2, isCreate));
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllMapGridPathAsync_003Ed__97>(ref val2, ref this);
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
	private struct _003CCreateMapGridBg_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapGridData data;

		public MapRogueMapModule _003C_003E4__this;

		private List<UniTask> _003Cpromises_003E5__2;

		private MapRogueGrid _003CgridBg_003E5__3;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter<UiPoolActor> val2;
				Awaiter val;
				UiPoolActor result;
				UniTask val3;
				switch (num)
				{
				default:
					if (data.IsValid())
					{
						_003Cpromises_003E5__2 = new List<UniTask>();
						_003CgridBg_003E5__3 = new MapRogueGrid();
						mapRogueMapModule.GridItemMap.Add(data.GridIndex, _003CgridBg_003E5__3);
						UUIItem value = null;
						mapRogueMapModule.GridPosItemMap.TryGetValue(data.GridIndex, out value);
						val2 = mapRogueMapModule.GetActor("UiItem_MapBlockBg", value).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CCreateMapGridBg_003Ed__68>(ref val2, ref this);
							return;
						}
						goto IL_00e0;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0192;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00e0:
					result = val2.GetResult();
					if (result != null)
					{
						_003Cpromises_003E5__2.Add(_003CgridBg_003E5__3.CreateByActorAsync(result.Actor));
					}
					if (!data.HasVision)
					{
						_003Cpromises_003E5__2.Add(mapRogueMapModule.CreateMapGridFog(data.GridIndex));
					}
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapGridBg_003Ed__68>(ref val, ref this);
						return;
					}
					goto IL_0192;
					IL_0192:
					val.GetResult();
					_003CgridBg_003E5__3.Refresh(data);
					_003CgridBg_003E5__3.OnCanExecuteChangeFunc = mapRogueMapModule.OnGridBgExtendToggleCanExecute;
					_003CgridBg_003E5__3.OnExtendToggleStateChanged = mapRogueMapModule.OnGridBgExtendToggleStateChanged;
					_003CgridBg_003E5__3.OnExtendTogglePointerDown = mapRogueMapModule.OnGridBgPointerDown;
					_003CgridBg_003E5__3.OnHoverFunc = mapRogueMapModule.OnGridBgHover;
					_003CgridBg_003E5__3.OnUnHoverFunc = mapRogueMapModule.OnGridBgUnHover;
					if (data.HasEvent())
					{
						val3 = mapRogueMapModule.CreateMapGridEvent(data);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapGridBg_003Ed__68>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromises_003E5__2 = null;
				_003CgridBg_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromises_003E5__2 = null;
			_003CgridBg_003E5__3 = null;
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
	private struct _003CCreateMapGridEvent_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		public MapGridData data;

		public bool bHasVision;

		private MapRogueGridEvent _003CgridEvent_003E5__2;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<UiPoolActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013b;
					}
					_003CgridEvent_003E5__2 = new MapRogueGridEvent();
					mapRogueMapModule.GridEventItemMap.Add(data.GridIndex, _003CgridEvent_003E5__2);
					MapRogueGrid value = null;
					mapRogueMapModule.GridItemMap.TryGetValue(data.GridIndex, out value);
					UUIItem panelEvent = value.GetPanelEvent();
					val2 = mapRogueMapModule.GetActor("UiItem_MapBlockEvent", panelEvent).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CCreateMapGridEvent_003Ed__93>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiPoolActor result = val2.GetResult();
				if (result != null)
				{
					UniTask val3 = _003CgridEvent_003E5__2.CreateByActorAsync(result.Actor);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapGridEvent_003Ed__93>(ref val, ref this);
						return;
					}
					goto IL_013b;
				}
				goto IL_0142;
				IL_013b:
				val.GetResult();
				goto IL_0142;
				IL_0142:
				_003CgridEvent_003E5__2.Refresh(data);
				_003CgridEvent_003E5__2.SetVision(bHasVision);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridEvent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridEvent_003E5__2 = null;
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
	private struct _003CCreateMapGridFog_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		public int gridIndex;

		private MapRogueGridFog _003CgridFog_003E5__2;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<UiPoolActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0124;
					}
					_003CgridFog_003E5__2 = new MapRogueGridFog();
					mapRogueMapModule.GridFogItemMap.Add(gridIndex, _003CgridFog_003E5__2);
					UUIItem value = null;
					mapRogueMapModule.GridFogPosItemMap.TryGetValue(gridIndex, out value);
					val2 = mapRogueMapModule.GetActor("UiItem_MapBlockFog", value).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CCreateMapGridFog_003Ed__69>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UiPoolActor result = val2.GetResult();
				if (result != null)
				{
					UniTask val3 = _003CgridFog_003E5__2.CreateThenShowByActorAsync(result.Actor);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapGridFog_003Ed__69>(ref val, ref this);
						return;
					}
					goto IL_0124;
				}
				goto end_IL_000e;
				IL_0124:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridFog_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridFog_003E5__2 = null;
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
	private struct _003CCreateMapGridPath_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isCreate;

		public MapRogueMapModule _003C_003E4__this;

		public int gridId;

		public EShapeType shape;

		public bool isLast;

		private MapRogueGridPath _003CgridPath_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CgridPath_003E5__2 = null;
					if (!isCreate)
					{
						_003CgridPath_003E5__2 = mapRogueMapModule.CachedPathItemList[mapRogueMapModule.CachedPathItemList.Count - 1];
						mapRogueMapModule.CachedPathItemList.RemoveAt(mapRogueMapModule.CachedPathItemList.Count - 1);
						mapRogueMapModule.GridPathItemMap.Add(gridId, _003CgridPath_003E5__2);
						goto IL_0107;
					}
					_003CgridPath_003E5__2 = new MapRogueGridPath();
					mapRogueMapModule.GridPathItemMap.Add(gridId, _003CgridPath_003E5__2);
					UniTask val = _003CgridPath_003E5__2.CreateByResourceIdAsync("UiItem_MapBlockSign", mapRogueMapModule.GetItem(3));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMapGridPath_003Ed__98>(ref val2, ref this);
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
				goto IL_0107;
				IL_0107:
				mapRogueMapModule.SetAnchorOffset(gridId, _003CgridPath_003E5__2.GetRootItem());
				_003CgridPath_003E5__2.SetShape(shape, isLast);
				_003CgridPath_003E5__2.SetUiActive(visibility: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridPath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridPath_003E5__2 = null;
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
	private struct _003CGetActor_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UiPoolActor> _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		public string uiPath;

		public UUIItem parent;

		private Awaiter<UiPoolActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			UiPoolActor result;
			try
			{
				Awaiter<UiPoolActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				if (mapRogueMapModule.GameInfo.ActorPool != null)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(uiPath);
					val = mapRogueMapModule.GameInfo.ActorPool.GetAsync(resourcePath, parent).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UiPoolActor>, _003CGetActor_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				result = null;
				goto end_IL_000e;
				IL_009f:
				UiPoolActor result2 = val.GetResult();
				if (result2 != null)
				{
					mapRogueMapModule.UiPoolActorHandle.Add(result2);
				}
				result = result2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandleCreatePending_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				}
				if (mapRogueMapModule.CreatePendingList.Count != 0)
				{
					List<UniTask> list = new List<UniTask>();
					while (mapRogueMapModule.CurrentProcessingCount < 120 && mapRogueMapModule.CreatePendingList.Count != 0)
					{
						IGridCreateInfo gridCreateInfo = mapRogueMapModule.CreatePendingList[mapRogueMapModule.CreatePendingList.Count - 1];
						mapRogueMapModule.CreatePendingList.RemoveAt(mapRogueMapModule.CreatePendingList.Count - 1);
						if (gridCreateInfo == null)
						{
							break;
						}
						list.Add(mapRogueMapModule.HandlePendingItem(gridCreateInfo));
					}
					mapRogueMapModule.CurrentProcessingCount = 0;
					mapRogueMapModule.InCreating = mapRogueMapModule.CreatePendingList.Count > 0;
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleCreatePending_003Ed__55>(ref val, ref this);
						return;
					}
					goto IL_00f9;
				}
				goto end_IL_000e;
				IL_00f9:
				val.GetResult();
				mapRogueMapModule.CheckViewLoadDone();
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
	private struct _003CHandlePendingItem_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		public IGridCreateInfo info;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapRogueMapModule.CurrentProcessingCount++;
					MapGridData data = mapRogueMapModule.GameInfo.MapGrids[info.Index];
					UniTask val = mapRogueMapModule.CreateMapGridBg(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandlePendingItem_003Ed__57>(ref val2, ref this);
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
	private struct _003CInitMap_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = mapRogueMapModule.GetItem(17);
					UUIItem item2 = mapRogueMapModule.GetItem(18);
					UUIItem item3 = mapRogueMapModule.GetItem(1);
					UUIItem item4 = mapRogueMapModule.GetItem(2);
					for (int i = 0; i < mapRogueMapModule.GameInfo.MapHeight; i++)
					{
						for (int num2 = mapRogueMapModule.GameInfo.MapWidth - 1; num2 >= 0; num2--)
						{
							int gridIndex = mapRogueMapModule.GameInfo.GetGridIndex(num2, i);
							MapGridData mapGridData = mapRogueMapModule.GameInfo.MapGrids[gridIndex];
							if (mapGridData.IsValid())
							{
								mapRogueMapModule.GridPosItemMap.Add(gridIndex, mapRogueMapModule.CreateMapGridPosItem(item, item3, mapGridData));
								mapRogueMapModule.GridFogPosItemMap.Add(gridIndex, mapRogueMapModule.CreateMapGridPosItem(item2, item4, mapGridData));
								double gridCreatePriority = mapRogueMapModule.GetGridCreatePriority(gridIndex);
								if (gridCreatePriority > 0.0)
								{
									IGridCreateInfo item5 = new IGridCreateInfo
									{
										Index = gridIndex,
										Priority = (int)gridCreatePriority
									};
									mapRogueMapModule.CreatePendingList.Add(item5);
								}
								else
								{
									list.Add(mapRogueMapModule.CreateMapGridBg(mapGridData));
								}
							}
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMap_003Ed__33>(ref val2, ref this);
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
				mapRogueMapModule.CreatePendingList.Sort((IGridCreateInfo a, IGridCreateInfo b) => b.Priority - a.Priority);
				mapRogueMapModule.GameInfo.SetInteractAvailable(EMapForbiddenTag.GridCreate, bAvailable: false);
				mapRogueMapModule.InCreating = mapRogueMapModule.CreatePendingList.Count > 0;
				mapRogueMapModule.CheckViewLoadDone();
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
	private struct _003CInitRole_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapRogueMapModule.RolePanel = new MapRoguePanelRole(mapRogueMapModule.GameInfo);
					UniTask val = mapRogueMapModule.RolePanel.CreateThenShowByActorAsync(((UActorComponent)mapRogueMapModule.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRole_003Ed__102>(ref val2, ref this);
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
				double num2 = 1.0 / mapRogueMapModule.MoveComponent.MapScale;
				mapRogueMapModule.MapTempScaleVector.Set(num2, num2, num2);
				mapRogueMapModule.RolePanel.SetListRootItem(mapRogueMapModule.MapTempScaleVector);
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
	private struct _003CInitSelectPanel_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					for (int i = 0; i < 5; i++)
					{
						mapRogueMapModule.OccupiedSelectPanelIndex[i] = -1;
					}
					List<UniTask> list = new List<UniTask>();
					for (int j = 0; j < 5; j++)
					{
						MapRogueGridSelectBase mapRogueGridSelectBase = new MapRogueGridSelectBase();
						MapRogueGridSelectBase mapRogueGridSelectBase2 = new MapRogueGridSelectBase();
						list.Add(mapRogueGridSelectBase.CreateByPathAsync("/Game/Aki/UI/UIResources/UiRogue/Prefabs/RogueMap/PnlMapPieceBack.PnlMapPieceBack", mapRogueMapModule.RootItem));
						list.Add(mapRogueGridSelectBase2.CreateByPathAsync("/Game/Aki/UI/UIResources/UiRogue/Prefabs/RogueMap/PnlMapPieceFront.PnlMapPieceFront", mapRogueMapModule.RootItem));
						mapRogueMapModule.CachedSelectPanelList.Add((mapRogueGridSelectBase, mapRogueGridSelectBase2));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSelectPanel_003Ed__115>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val6;
				if (num != 0)
				{
					mapRogueMapModule.InitMoveComponent();
					mapRogueMapModule.InitScaleSlider();
					UniTask val = mapRogueMapModule.InitMap();
					UniTask val2 = mapRogueMapModule.InitSelectPanel();
					UniTask val3 = mapRogueMapModule.CreateMapGridPath(0, EShapeType.UpDown, isLast: false, isCreate: true);
					UniTask val4 = mapRogueMapModule.InitRole();
					((ULGUIBehaviour)mapRogueMapModule.GetButton(5)).RootUIComp.Get().SetUIActive(false);
					UniTask val5 = UniTask.WhenAll(new UniTask[4] { val, val2, val3, val4 });
					val6 = val5.GetAwaiter();
					if (!val6.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val6;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val6, ref this);
						return;
					}
				}
				else
				{
					val6 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val6.GetResult();
				mapRogueMapModule.ResetPath(0);
				UUIButtonComponent? button = mapRogueMapModule.GetButton(10);
				button.OnPointEnterCallBack.Bind((Action)mapRogueMapModule.OnBackPlaneEnter);
				button.OnPointDownCallBack.Bind((Action)mapRogueMapModule.OnBackPlanePointerDown);
				mapRogueMapModule.LevelSequencePlayer = new LevelSequencePlayer(mapRogueMapModule.RootItem);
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
	private struct _003CPlaySequence_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		public string seqName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				}
				if (mapRogueMapModule.LevelSequencePlayer != null)
				{
					UniTask val2 = mapRogueMapModule.LevelSequencePlayer.PlaySequenceAsync(seqName, new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequence_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				goto end_IL_000e;
				IL_008f:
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
	private struct _003CRefreshMapGridEventVision_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		public MapGridData data;

		public bool bHasVision;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d8;
				}
				MapRogueGridEvent value = null;
				mapRogueMapModule.GridEventItemMap.TryGetValue(data.GridIndex, out value);
				if (value != null)
				{
					value.Refresh(data);
					value.SetVision(data.HasEvent(bHasVision));
				}
				else if (data.HasEvent(bHasVision))
				{
					UniTask val2 = mapRogueMapModule.CreateMapGridEvent(data, bHasVision);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMapGridEventVision_003Ed__94>(ref val, ref this);
						return;
					}
					goto IL_00d8;
				}
				goto end_IL_000e;
				IL_00d8:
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
	private struct _003CRefreshMapGridFogVision_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueMapModule _003C_003E4__this;

		public int gridIndex;

		public bool bHasVision;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueMapModule mapRogueMapModule = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				MapRogueGridFog value = null;
				mapRogueMapModule.GridFogItemMap.TryGetValue(gridIndex, out value);
				if (value == null)
				{
					if (!bHasVision)
					{
						UniTask val2 = mapRogueMapModule.CreateMapGridFog(gridIndex);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMapGridFogVision_003Ed__70>(ref val, ref this);
							return;
						}
						goto IL_008d;
					}
				}
				else
				{
					value.SetVision(bHasVision, bAnim: true);
				}
				goto end_IL_000e;
				IL_008d:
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

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected BuildingMapMoveComponent MoveComponent;

	public MapRoguePanelRole RolePanel;

	protected readonly Dictionary<int, MapRogueGrid> GridItemMap = new Dictionary<int, MapRogueGrid>();

	protected readonly Dictionary<int, MapRogueGridEvent> GridEventItemMap = new Dictionary<int, MapRogueGridEvent>();

	protected readonly Dictionary<int, MapRogueGridPath> GridPathItemMap = new Dictionary<int, MapRogueGridPath>();

	protected readonly Dictionary<int, MapRogueGridFog> GridFogItemMap = new Dictionary<int, MapRogueGridFog>();

	protected readonly Dictionary<int, UUIItem> GridPosItemMap = new Dictionary<int, UUIItem>();

	protected readonly Dictionary<int, UUIItem> GridFogPosItemMap = new Dictionary<int, UUIItem>();

	protected readonly List<MapRogueGridPath> CachedPathItemList = new List<MapRogueGridPath>();

	protected Vector2D PosTempVector = Vector2D.Create();

	protected Vector2D MapTempPos = Vector2D.Create();

	protected Vector MapTempScaleVector = Vector.Create();

	private readonly int ClickTolerance = ConfigCommonParamById.GetIntConfig("MapRogueClickOffsetTolerance") ?? 10;

	private readonly double FocusTweenTime;

	private const double X_BIAS = 110.0;

	private const double Y_BIAS = -64.0;

	private const double CENTER_Y_BIAS = 16.0;

	private const double RANGE_X = 110.0;

	private const double RANGE_Y = 62.0;

	private const double BG_MIN_SCALE = 1.0;

	private const double BG_MAX_SCALE = 1.2999999523162842;

	private const double VIEWPORT_PRIORITY_RATIO = 1.2999999523162842;

	private const double THOUSANDTH_RATIO = 1000.0;

	private const int PROCESSING_CREATE_COUNT = 120;

	private const float PROCESSING_INTERVAL = 100f;

	private const int CACHED_SELECT_PANEL_COUNT = 5;

	private const string RESOURCE_FRONT_PATH = "/Game/Aki/UI/UIResources/UiRogue/Prefabs/RogueMap/PnlMapPieceFront.PnlMapPieceFront";

	private const string RESOURCE_BACK_PATH = "/Game/Aki/UI/UIResources/UiRogue/Prefabs/RogueMap/PnlMapPieceBack.PnlMapPieceBack";

	protected MapRogueGameInfo GameInfo;

	protected List<UiPoolActor> UiPoolActorHandle;

	protected List<IGridCreateInfo> CreatePendingList;

	private int CurrentProcessingCount;

	private float CreateDeltaTime;

	private bool InCreating;

	private readonly int DoubleClickIntervalTime;

	private TimerHandle? SingleClickTimerHandle;

	private int InClickGridId;

	private bool IsClickUp;

	private bool CanMove;

	private bool CanCheck;

	protected LongPressButton? ScaleUp;

	protected LongPressButton? ScaleDown;

	protected readonly List<(MapRogueGridSelectBase, MapRogueGridSelectBase)> CachedSelectPanelList;

	private readonly int[] OccupiedSelectPanelIndex;

	private int LatestSelectPanelIndex;

	private bool NeedDoubleClick => Info.Instance.IsInKeyBoard();

	private bool InClick => InClickGridId >= 0;

	public MapRogueMapModule(MapRogueGameInfo gameInfo)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		RogueResGlobalParam value = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
		FocusTweenTime = (double)value.FocusTime / 1000.0;
		UiPoolActorHandle = new List<UiPoolActor>();
		CreatePendingList = new List<IGridCreateInfo>();
		DoubleClickIntervalTime = ConfigCommonParamById.GetIntConfig("MapRogueDoubleClickInterval").Value;
		InClickGridId = -1;
		CachedSelectPanelList = new List<(MapRogueGridSelectBase, MapRogueGridSelectBase)>();
		OccupiedSelectPanelIndex = new int[5];
		base._002Ector();
		GameInfo = gameInfo;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDraggableComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUISliderComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnMaskBtnClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__32))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMap_003Ed__33))]
	private UniTask InitMap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMap_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMap_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitMoveComponent()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		Nullable insGridConfigByInstId = MapRogueConfig.Instance.GetInsGridConfigByInstId(GameInfo.InstanceId);
		if (insGridConfigByInstId.HasValue)
		{
			UUIDraggableComponent? draggable = GetDraggable(0);
			UUIItem val = ((ULGUIBehaviour)draggable).RootUIComp.Get();
			RogueResInstGrid value = insGridConfigByInstId.Value;
			val.SetHeight((float)value.MapHeight);
			UUIItem val2 = ((ULGUIBehaviour)draggable).RootUIComp.Get();
			value = insGridConfigByInstId.Value;
			val2.SetWidth((float)value.MapWidth);
			MoveComponent = new BuildingMapMoveComponent(GetDraggable(0), bindDrag: true, bindScroll: true, bindEndDrag: true);
			RefreshMoveComponent();
			MoveComponent.PointerBeginDragExtraCallBack = OnBeginDrag;
			MoveComponent.PointerUpExtraCallBack = OnEndDrag;
			value = insGridConfigByInstId.Value;
			double num = (double)value.MapScaleMin / 1000.0;
			value = insGridConfigByInstId.Value;
			double num2 = (double)value.MapScaleMax / 1000.0;
			double scale = Math.Max(Math.Min(num2, GameInfo.MapScale), num);
			MoveComponent.SetScaleSafeArea(num, num2);
			value = insGridConfigByInstId.Value;
			SetTextureByPath(value.MapBackground, GetTexture(11));
			MoveComponent.SetChangeScaleCallback(OnChangeScale);
			MoveComponent.SetScale(scale, ESetScaleSource.Other);
			GameInfo.TriggerGuideEventOnFocusStart();
			FocusOnGrid(GameInfo.PlayerGridIndex, needTween: false);
			GameInfo.TriggerGuideEventOnFocusEnd();
		}
	}

	private void RefreshMoveComponent()
	{
		if (Info.Instance.IsInGamepad())
		{
			MoveComponent.MoveSpeed = ConfigCommonParamById.GetFloatConfig("MapRogueMapMoveSpeedGamepad").Value;
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			MoveComponent.MoveSpeed = ConfigCommonParamById.GetFloatConfig("MapRogueMapMoveSpeedKeyboard").Value;
		}
	}

	public void MapShow()
	{
		ResetAllPath();
		MoveComponent.BindTouch();
		MoveComponent.AddGamepadEvent();
		MoveComponent.AddMoveListener(GameInfo.CanInteract);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		InputDistributeController.Instance.BindAction("UI左键点击", OnInputAction);
	}

	public void MapHide()
	{
		MoveComponent.UnbindTouch();
		MoveComponent.RemoveGamepadEvent();
		MoveComponent.RemoveMoveListener();
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		InputDistributeController.Instance.UnBindAction("UI左键点击", OnInputAction);
	}

	protected override void OnBeforeDestroy()
	{
		GridEventItemMap.Clear();
		GridPosItemMap.Clear();
		GridFogPosItemMap.Clear();
		MoveComponent.Destroy();
		ScaleUp?.OnDestroy();
		ScaleDown?.OnDestroy();
		CancelSingleClickTimer();
	}

	[AsyncStateMachine(typeof(_003CPlaySequence_003Ed__39))]
	public UniTask PlaySequence(string seqName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequence_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.seqName = seqName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequence_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnTick(float delta)
	{
		RolePanel?.OnTick(delta);
		MoveComponent.TickMove();
		TickPendingList(delta);
	}

	private bool IsMapMoveOffsetDiff()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create((IVector2D)(object)MoveComponent.GetMapItem().GetAnchorOffset());
		return !MapTempPos.Equals(val, (double)ClickTolerance);
	}

	private void SetAnchorOffset(int id, UUIItem item)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		var (num, num2) = GetGridAnchorOffset(id);
		PosTempVector.Set(num, num2);
		item.SetAnchorOffset(PosTempVector.ToUeVector2D(false));
	}

	private (double X, double Y) GetGridAnchorOffset(int id, IPos? center = null)
	{
		if (center == null)
		{
			center = GameInfo.Center;
		}
		MapRogueMapPoint gridPos = GameInfo.GetGridPos(id);
		int y = gridPos.Y;
		int x = gridPos.X;
		int num = y - center.Y;
		int num2 = x - center.X;
		double item = 110.0 * (double)(num2 + num);
		double item2 = -64.0 * (double)(num - num2);
		return (X: item, Y: item2);
	}

	private double GetGridCreatePriority(int gridIndex)
	{
		MapRogueMapPoint gridPos = GameInfo.GetGridPos(GameInfo.PlayerGridIndex);
		var (offsetX, offsetY) = GetGridAnchorOffset(gridIndex, gridPos);
		var (num, num2) = MoveComponent.GetOffsetDisRelativeToViewportCenterRatio(offsetX, offsetY);
		if (num <= 1.2999999523162842 && num2 <= 1.2999999523162842)
		{
			return 0.0;
		}
		return num + num2;
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshMoveComponent();
	}

	public void FocusOnGrid(int gridId, bool needTween = true, Action? callback = null, float? focusTweenTime = null)
	{
		(double X, double Y) gridAnchorOffset = GetGridAnchorOffset(gridId);
		double item = gridAnchorOffset.X;
		double item2 = gridAnchorOffset.Y;
		double tweenTime = ((!needTween) ? 0.0 : (((double?)focusTweenTime) ?? FocusTweenTime));
		MoveComponent.MoveToTarget(new double[2] { item, item2 }, (LTweenEase)12, tweenTime, callback);
	}

	public void SetInteractAvailable(bool bAvailable)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(!bAvailable);
		MoveComponent.SwitchOnMove(bAvailable);
	}

	public void SetInteractState(bool move, bool check, int? gridIndex = null)
	{
		CanMove = move;
		CanCheck = check;
		if (gridIndex.HasValue)
		{
			SetAnchorOffset(gridIndex.Value, GetItem(12));
		}
		GetItem(13).SetUIActive(move);
		GetItem(14).SetUIActive(check);
		GetItem(12).SetUIActive((move | check) && !MoveComponent.IsInDrag);
	}

	protected void TickPendingList(float delta)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!InCreating)
		{
			return;
		}
		CreateDeltaTime += delta;
		if (!(CreateDeltaTime < 100f))
		{
			CreateDeltaTime = 0f;
			UiAsyncTask task = new UiAsyncTask("MapRogueMapModule.TickPendingList", [AsyncStateMachine(typeof(_003C_003CTickPendingList_003Eb__54_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CTickPendingList_003Eb__54_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003CTickPendingList_003Eb__54_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		}
	}

	[AsyncStateMachine(typeof(_003CHandleCreatePending_003Ed__55))]
	private UniTask HandleCreatePending()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleCreatePending_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleCreatePending_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckViewLoadDone()
	{
		if (InCreating)
		{
			GameInfo.SetTipsItemProxy(bVisible: true, "RogueRes_Map_Loading");
			return;
		}
		GameInfo.SetInteractAvailable(EMapForbiddenTag.GridCreate, bAvailable: true);
		CustomPromise? viewLoadPromise = GameInfo.ViewLoadPromise;
		if (viewLoadPromise != null)
		{
			viewLoadPromise.SetResult();
		}
		GameInfo.SetTipsItemProxy(bVisible: false);
	}

	[AsyncStateMachine(typeof(_003CHandlePendingItem_003Ed__57))]
	private UniTask HandlePendingItem(IGridCreateInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandlePendingItem_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.info = info;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandlePendingItem_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetActor_003Ed__58))]
	protected UniTask<UiPoolActor?> GetActor(string uiPath, UUIItem? parent = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetActor_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UiPoolActor>.Create();
		obj._003C_003E4__this = this;
		obj.uiPath = uiPath;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetActor_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RecycleAllActor()
	{
		foreach (UiPoolActor item in UiPoolActorHandle)
		{
			RecycleActor(item);
		}
		UiPoolActorHandle.Clear();
	}

	protected void RecycleActor(UiPoolActor uiPoolActor)
	{
		if (GameInfo != null && GameInfo.ActorPool != null && !GameInfo.IsEnd)
		{
			GameInfo.ActorPool.RecycleAsync(uiPoolActor, uiPoolActor.Path);
		}
	}

	private UUIItem CreateMapGridPosItem(UUIItem rootItem, UUIItem parentItem, MapGridData data)
	{
		UUIItem val = LguiUtil.Instance.CopyItem(rootItem, (USceneComponent?)(object)parentItem);
		SetAnchorOffset(data.GridIndex, val);
		val.SetUIActive(true);
		return val;
	}

	[AsyncStateMachine(typeof(_003CCreateMapGridBg_003Ed__68))]
	protected UniTask CreateMapGridBg(MapGridData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapGridBg_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapGridBg_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMapGridFog_003Ed__69))]
	protected UniTask CreateMapGridFog(int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapGridFog_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapGridFog_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshMapGridFogVision_003Ed__70))]
	protected UniTask RefreshMapGridFogVision(int gridIndex, bool bHasVision)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMapGridFogVision_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridIndex = gridIndex;
		obj.bHasVision = bHasVision;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMapGridFogVision_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshMapGrid(MapGridData data)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass71_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass71_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.data = data;
		MapRogueGrid value = null;
		GridItemMap.TryGetValue(CS_0024_003C_003E8__locals5.data.GridIndex, out value);
		value.Refresh(CS_0024_003C_003E8__locals5.data);
		UiAsyncTask task = new UiAsyncTask("MapRogueMapModule.RefreshMapGridTask", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass71_0._003C_003CRefreshMapGrid_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass71_0._003C_003CRefreshMapGrid_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass71_0._003C_003CRefreshMapGrid_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	public void SetMapGridBgVision(int gridIndex, bool bHasVision)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass72_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass72_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.gridIndex = gridIndex;
		CS_0024_003C_003E8__locals4.bHasVision = bHasVision;
		UiAsyncTask task = new UiAsyncTask("MapRogueMapModule.SetMapGridBgVision", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass72_0._003C_003CSetMapGridBgVision_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass72_0._003C_003CSetMapGridBgVision_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass72_0._003C_003CSetMapGridBgVision_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	public void SetMapGridBgState(int gridIndex, bool bSelectOn, bool? bFireEvent = null)
	{
		MapRogueGrid value = null;
		GridItemMap.TryGetValue(gridIndex, out value);
		value?.SetGridToggleState(bSelectOn, bFireEvent == true);
	}

	public void SetMapGridMoveEnable(int gridIndex, bool bEnable)
	{
		MapRogueGrid value = null;
		GridItemMap.TryGetValue(gridIndex, out value);
		value?.SetToggleMoveEnable(bEnable);
	}

	public void SetPerspectiveMode(int gridIndex, bool bOn)
	{
		if (!MoveComponent.IsInDrag)
		{
			MapRogueGrid value = null;
			GridItemMap.TryGetValue(gridIndex, out value);
			value?.SetPerspectiveMode(bOn);
		}
	}

	public IGridRangeInfo? GetGridRangeInfo(int gridIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		MapRogueGrid value = null;
		GridItemMap.TryGetValue(gridIndex, out value);
		if (value == null)
		{
			return null;
		}
		FVector lGUISpaceAbsolutePosition = value.GetOriginalItem().GetLGUISpaceAbsolutePosition();
		RogueResGlobalParam value2 = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
		double num = (double)value2.GridValidRangeTolerance / 1000.0 * MoveComponent.MapScale;
		return new GridRangeInfo
		{
			CenterX = lGUISpaceAbsolutePosition.X,
			CenterY = (double)lGUISpaceAbsolutePosition.Y + 16.0 * MoveComponent.MapScale,
			RadiusX = 110.0 * MoveComponent.MapScale + num,
			RadiusY = 62.0 * MoveComponent.MapScale + num
		};
	}

	private void OnMaskBtnClick()
	{
	}

	private void CancelSingleClickTimer()
	{
		if (SingleClickTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(SingleClickTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(SingleClickTimerHandle);
		}
		SingleClickTimerHandle = null;
		InClickGridId = -1;
	}

	private void OnInputAction(string name, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		if (!NeedDoubleClick || !GameInfo.IsStageAvailable)
		{
			return;
		}
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			if (!InClick)
			{
				CancelSingleClickTimer();
				InClickGridId = GameInfo.CurHoverIndex;
				IsClickUp = false;
				SingleClickTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					if (InClick)
					{
						if (IsClickUp)
						{
							SetMapGridBgState(InClickGridId, bSelectOn: true, true);
						}
						SingleClickTimerHandle = null;
						InClickGridId = -1;
					}
				}), (float)DoubleClickIntervalTime, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				if (CanMove)
				{
					GameInfo.OnMove(InClickGridId);
				}
				CancelSingleClickTimer();
			}
		}
		else
		{
			IsClickUp = true;
		}
	}

	private bool OnGridBgExtendToggleCanExecute(EToggleState state, MapGridData data)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (InClick)
		{
			return false;
		}
		if (IsMapMoveOffsetDiff())
		{
			return false;
		}
		if (GameInfo.CurHoverIndex != data.GridIndex)
		{
			GameInfo.HoverOnTarget(data.GridIndex);
		}
		if ((int)state == 0)
		{
			return CanCheck;
		}
		return false;
	}

	private void OnGridBgPointerDown(EToggleState state, MapGridData data)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		MapTempPos.FromUeVector2D((IVector2D)(object)MoveComponent.GetMapItem().GetAnchorOffset());
		MoveComponent.EmitPointerDown();
	}

	private void OnGridBgExtendToggleStateChanged(EToggleState state, MapGridData data)
	{
		GameInfo.OnCheck(data.GridIndex);
	}

	private void OnGridBgHover(MapGridData data)
	{
		SetSelectPanel(data);
		if (InClick)
		{
			CancelSingleClickTimer();
		}
		if (!MoveComponent.IsInDrag)
		{
			GameInfo.HoverOnTarget(data.GridIndex, !Info.Instance.IsInTouch());
		}
	}

	private void OnGridBgUnHover(MapGridData data)
	{
		if (!Info.Instance.IsInTouch())
		{
			GameInfo.UnHoverOnTarget(data.GridIndex);
		}
	}

	private void OnBackPlaneEnter()
	{
		if (InClick)
		{
			CancelSingleClickTimer();
		}
		GameInfo.BlankPlaneEnter();
	}

	private void OnBackPlanePointerDown()
	{
		MoveComponent.EmitPointerDown();
	}

	private void OnBeginDrag(ULGUIPointerEventData _)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(true);
		GetItem(12).SetUIActive(false);
	}

	private void OnEndDrag(ULGUIPointerEventData _)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(false);
		SetInteractState(CanMove, CanCheck, GameInfo.CurHoverIndex);
	}

	[AsyncStateMachine(typeof(_003CCreateMapGridEvent_003Ed__93))]
	protected UniTask CreateMapGridEvent(MapGridData data, bool bHasVision = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapGridEvent_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.bHasVision = bHasVision;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapGridEvent_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshMapGridEventVision_003Ed__94))]
	protected UniTask RefreshMapGridEventVision(MapGridData data, bool bHasVision)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMapGridEventVision_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.bHasVision = bHasVision;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMapGridEventVision_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshAllEventLv()
	{
		foreach (MapRogueGridEvent value in GridEventItemMap.Values)
		{
			value.RefreshLv();
		}
	}

	public void CreateAllMapGridPath(List<int> lastGridIdList, List<int> gridIdList)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass96_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass96_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.lastGridIdList = lastGridIdList;
		CS_0024_003C_003E8__locals4.gridIdList = gridIdList;
		UiAsyncTask task = new UiAsyncTask("MapRogueMapModule.CreateAllMapGridPath", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass96_0._003C_003CCreateAllMapGridPath_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass96_0._003C_003CCreateAllMapGridPath_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass96_0._003C_003CCreateAllMapGridPath_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CCreateAllMapGridPathAsync_003Ed__97))]
	public UniTask CreateAllMapGridPathAsync(List<int> lastGridIdList, List<int> gridIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllMapGridPathAsync_003Ed__97 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.lastGridIdList = lastGridIdList;
		obj.gridIdList = gridIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllMapGridPathAsync_003Ed__97>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMapGridPath_003Ed__98))]
	protected UniTask CreateMapGridPath(int gridId, EShapeType shape, bool isLast, bool isCreate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMapGridPath_003Ed__98 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridId = gridId;
		obj.shape = shape;
		obj.isLast = isLast;
		obj.isCreate = isCreate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMapGridPath_003Ed__98>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected EShapeType GetShapeType(int curId, int preId, int nextId)
	{
		EWayType eWayType = directionFunc(curId, preId);
		int num = (int)directionFunc(curId, nextId);
		return (EShapeType)((int)eWayType * 10 + num);
		static EWayType directionFunc(int g0, int g1)
		{
			if (g0 < g1)
			{
				if (g0 + 1 == g1)
				{
					return EWayType.Right;
				}
				return EWayType.Down;
			}
			if (g0 - 1 == g1)
			{
				return EWayType.Left;
			}
			return EWayType.Up;
		}
	}

	public void ResetPath(int index)
	{
		MapRogueGridPath value = null;
		GridPathItemMap.TryGetValue(index, out value);
		if (value != null)
		{
			value.SetUiActive(visibility: false);
			CachedPathItemList.Add(value);
			GridPathItemMap.Remove(index);
		}
	}

	public void ResetAllPath()
	{
		foreach (MapRogueGridPath value in GridPathItemMap.Values)
		{
			value.SetUiActive(visibility: false);
			CachedPathItemList.Add(value);
		}
		GridPathItemMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CInitRole_003Ed__102))]
	private UniTask InitRole()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRole_003Ed__102 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRole_003Ed__102>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRolePos(int gridId)
	{
		UUIItem item = GetItem(4);
		SetAnchorOffset(gridId, item);
	}

	public void SetRolePosByGrid(float progress, int lastGridId, int curGridId)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(4);
		(double X, double Y) gridAnchorOffset = GetGridAnchorOffset(lastGridId);
		double item2 = gridAnchorOffset.X;
		double item3 = gridAnchorOffset.Y;
		(double X, double Y) gridAnchorOffset2 = GetGridAnchorOffset(curGridId);
		double item4 = gridAnchorOffset2.X;
		double item5 = gridAnchorOffset2.Y;
		double num = MathUtils.Instance.Lerp(item2, item4, (double)progress);
		double num2 = MathUtils.Instance.Lerp(item3, item5, (double)progress);
		PosTempVector.Set(num, num2);
		item.SetAnchorOffset(PosTempVector.ToUeVector2D(false));
	}

	private void InitScaleSlider()
	{
		UUISliderComponent? slider = GetSlider(9);
		slider.SetMinValue((float)MoveComponent.MapScaleSafeArea.Min, false, false);
		slider.SetMaxValue((float)MoveComponent.MapScaleSafeArea.Max, false, false);
		slider.SetValue((float)MoveComponent.MapScale, true);
		slider.OnValueChangeCb.Bind((Action<float>)OnSliderValueChange);
		ScaleUp = new LongPressButton(GetButton(7), OnScaleUp);
		ScaleDown = new LongPressButton(GetButton(8), OnScaleDown);
	}

	private void OnScaleDown(float _)
	{
		MoveComponent.LongPressScroll((float)(0.0 - MoveComponent.ScaleStep));
	}

	private void OnScaleUp(float _)
	{
		MoveComponent.LongPressScroll((float)MoveComponent.ScaleStep);
	}

	private void OnSliderValueChange(float value)
	{
		MoveComponent.SliderScroll(value);
	}

	private void OnChangeScale(ESetScaleSource source)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		GameInfo.MapScale = MoveComponent.MapScale;
		UUISliderComponent slider = GetSlider(9);
		if (source != ESetScaleSource.Slider)
		{
			slider.SetValue((float)MoveComponent.MapScale, false);
		}
		double min = MoveComponent.MapScaleSafeArea.Min;
		double max = MoveComponent.MapScaleSafeArea.Max;
		double num = (MoveComponent.MapScale - min) / (max - min);
		double num2 = MathUtils.Instance.Lerp(1.0, 1.2999999523162842, num);
		MapTempScaleVector.Set(num2, num2, num2);
		((UUIItem)GetTexture(11)).SetUIItemScale(MapTempScaleVector.ToUeVectorOld());
		double num3 = 1.0 / MoveComponent.MapScale;
		MapTempScaleVector.Set(num3, num3, num3);
		GetItem(12).SetUIItemScale(MapTempScaleVector.ToUeVectorOld());
		if (RolePanel != null)
		{
			RolePanel.SetListRootItem(MapTempScaleVector);
		}
	}

	[AsyncStateMachine(typeof(_003CInitSelectPanel_003Ed__115))]
	private UniTask InitSelectPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSelectPanel_003Ed__115 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSelectPanel_003Ed__115>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void SetSelectPanel(MapGridData gridData)
	{
		int gridIndex = gridData.GridIndex;
		if (CachedSelectPanelList.Count <= LatestSelectPanelIndex)
		{
			return;
		}
		MapRogueGrid value = null;
		GridItemMap.TryGetValue(gridIndex, out value);
		if (value != null && value.SelectPanel.Count <= 0 && gridData.Walkable)
		{
			var (mapRogueGridSelectBase, mapRogueGridSelectBase2) = CachedSelectPanelList[LatestSelectPanelIndex];
			mapRogueGridSelectBase.SetUiActive(visibility: false);
			mapRogueGridSelectBase2.SetUiActive(visibility: false);
			int key = OccupiedSelectPanelIndex[LatestSelectPanelIndex];
			MapRogueGrid value2 = null;
			GridItemMap.TryGetValue(key, out value2);
			value2?.ClearSelectPanel();
			value.SetSelectPanel(mapRogueGridSelectBase, mapRogueGridSelectBase2);
			OccupiedSelectPanelIndex[LatestSelectPanelIndex] = gridIndex;
			LatestSelectPanelIndex++;
			if (LatestSelectPanelIndex >= CachedSelectPanelList.Count)
			{
				LatestSelectPanelIndex = 0;
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "MapRougeGrid" && configParams.Length == 2 && int.TryParse(configParams[1], out var result) && result > 0)
		{
			return GetGridGuideUiItem(result);
		}
		return null;
	}

	private UUIItem[]? GetGridGuideUiItem(int id)
	{
		MapRogueGrid value = null;
		GridItemMap.TryGetValue(id, out value);
		if (value != null)
		{
			UUIItem rootItem = value.GetRootItem();
			if (rootItem == null)
			{
				return null;
			}
			return new UUIItem[2] { rootItem, rootItem };
		}
		return null;
	}
}
