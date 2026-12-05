using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryMobileBagInfoPanel : HonamiStoryBackpackPanelBase
{
	private enum EDefine
	{
		Panel,
		SpriteMask,
		SpriteState,
		SpriteSelect
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateEmptyGridItem_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		public int position;

		private Awaiter<HonamiStoryGridItemBase> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter<HonamiStoryGridItemBase> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016e;
					}
					honamiStoryMobileBagInfoPanel.GridCreateAsyncLock.Add(position);
					val2 = honamiStoryMobileBagInfoPanel.GetHonamiStoryGridItem().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HonamiStoryGridItemBase>, _003CCreateEmptyGridItem_003Ed__33>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				HonamiStoryGridItemBase result = val2.GetResult();
				UUIItem rootItem = result.GetRootItem();
				honamiStoryMobileBagInfoPanel.SetItemOffset(rootItem, position);
				rootItem.SetWidth((float)honamiStoryMobileBagInfoPanel.BackpackData.GetCellWidth());
				rootItem.SetHeight((float)honamiStoryMobileBagInfoPanel.BackpackData.GetCellHeight());
				rootItem.SetDisplayName($"HonamiStoryItem_{position}");
				result.Refresh(null, position);
				honamiStoryMobileBagInfoPanel.BackpackItemMap[position] = result;
				val = result.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateEmptyGridItem_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_016e;
				IL_016e:
				val.GetResult();
				honamiStoryMobileBagInfoPanel.GridCreateAsyncLock.Remove(position);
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
	private struct _003CCreateHonamiStoryGridItem_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		public int position;

		private HonamiStoryItemDataBase _003CitemData_003E5__2;

		private HonamiStoryGridItemBase _003CgridItem_003E5__3;

		private UUIItem _003CgridRootItem_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<HonamiStoryGridItemBase> _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				UniTask val4;
				Awaiter val;
				Awaiter<HonamiStoryGridItemBase> val3;
				Awaiter<bool> val2;
				HonamiStoryGridItemBase result;
				int num2;
				int num3;
				List<int> gridFillPositionList;
				string text;
				List<int>.Enumerator enumerator;
				switch (num)
				{
				default:
					if (!honamiStoryMobileBagInfoPanel.BackpackItemMap.ContainsKey(position))
					{
						_003CitemData_003E5__2 = honamiStoryMobileBagInfoPanel.BackpackData.GetItemDataByPosition(position);
						if (_003CitemData_003E5__2 == null)
						{
							if (!honamiStoryMobileBagInfoPanel.GridCreateAsyncLock.Contains(position))
							{
								val4 = honamiStoryMobileBagInfoPanel.CreateEmptyGridItem(position);
								val = val4.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHonamiStoryGridItem_003Ed__32>(ref val, ref this);
									return;
								}
								goto IL_00d7;
							}
						}
						else if (honamiStoryMobileBagInfoPanel.CheckItemDataInViewport(_003CitemData_003E5__2) && !honamiStoryMobileBagInfoPanel.GridCreateAsyncLock.Contains(position))
						{
							val3 = honamiStoryMobileBagInfoPanel.GetHonamiStoryGridItem(needItem: true, _003CitemData_003E5__2).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HonamiStoryGridItemBase>, _003CCreateHonamiStoryGridItem_003Ed__32>(ref val3, ref this);
								return;
							}
							goto IL_0170;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				case 1:
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				case 2:
					val2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029e;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0170:
					result = val3.GetResult();
					_003CgridItem_003E5__3 = result;
					_003CgridRootItem_003E5__4 = _003CgridItem_003E5__3.GetRootItem();
					num2 = honamiStoryMobileBagInfoPanel.BackpackData.GetCellWidth() * _003CitemData_003E5__2.GetGridWidth() + (_003CitemData_003E5__2.GetGridWidth() - 1) * honamiStoryMobileBagInfoPanel.BackpackData.GetCellHorizontalInterval();
					num3 = honamiStoryMobileBagInfoPanel.BackpackData.GetCellHeight() * _003CitemData_003E5__2.GetGridHeight() + (_003CitemData_003E5__2.GetGridHeight() - 1) * honamiStoryMobileBagInfoPanel.BackpackData.GetCellVerticalInterval();
					honamiStoryMobileBagInfoPanel.SetItemOffset(_003CgridRootItem_003E5__4, _003CitemData_003E5__2.GetPosition());
					_003CgridRootItem_003E5__4.SetWidth((float)num2);
					_003CgridRootItem_003E5__4.SetHeight((float)num3);
					_003CgridItem_003E5__3.Refresh(_003CitemData_003E5__2, position);
					val2 = _003CgridItem_003E5__3.ShowAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateHonamiStoryGridItem_003Ed__32>(ref val2, ref this);
						return;
					}
					goto IL_029e;
					IL_00d7:
					val.GetResult();
					goto end_IL_000e;
					IL_029e:
					val2.GetResult();
					gridFillPositionList = _003CitemData_003E5__2.GetGridFillPositionList();
					text = "HonamiStoryItem_";
					enumerator = gridFillPositionList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							text += $"{current}_";
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					_003CgridRootItem_003E5__4.SetDisplayName(text);
					val4 = honamiStoryMobileBagInfoPanel.FillBackpackItemMap(_003CitemData_003E5__2, _003CgridItem_003E5__3);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHonamiStoryGridItem_003Ed__32>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemData_003E5__2 = null;
				_003CgridItem_003E5__3 = null;
				_003CgridRootItem_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemData_003E5__2 = null;
			_003CgridItem_003E5__3 = null;
			_003CgridRootItem_003E5__4 = null;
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
	private struct _003CFillBackpackItemMap_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryItemDataBase itemData;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		public HonamiStoryGridItemBase item;

		private List<int>.Enumerator _003C_003E7__wrap1;

		private int _003Cposition_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					List<int> gridFillPositionList = itemData.GetGridFillPositionList();
					_003C_003E7__wrap1 = gridFillPositionList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0122;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
					IL_010b:
					honamiStoryMobileBagInfoPanel.BackpackItemMap[_003Cposition_003E5__3] = item;
					goto IL_0122;
					IL_0122:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003Cposition_003E5__3 = _003C_003E7__wrap1.Current;
						if (honamiStoryMobileBagInfoPanel.BackpackItemMap.TryGetValue(_003Cposition_003E5__3, out HonamiStoryGridItemBase value) && value != null)
						{
							if (value.GetData() == null)
							{
								UniTask val2 = honamiStoryMobileBagInfoPanel.RecycleGridItem(_003Cposition_003E5__3);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFillBackpackItemMap_003Ed__35>(ref val, ref this);
									return;
								}
								goto IL_00cf;
							}
							Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "BackpackItemMap 已存在该位置", new ReadOnlySpan<(string, object)>(("position", (object)_003Cposition_003E5__3)));
						}
						goto IL_010b;
					}
					goto end_IL_002a;
					IL_00cf:
					val.GetResult();
					goto IL_010b;
					end_IL_002a:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CFillEmptyGridInViewport_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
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
						goto IL_0148;
					}
					int num2 = 0;
					if (honamiStoryMobileBagInfoPanel.GetBackpackType() == 0)
					{
						int overflowCapacity = honamiStoryMobileBagInfoPanel.BackpackData.GetOverflowCapacity();
						num2 = honamiStoryMobileBagInfoPanel.BackpackData.RefreshOverflowCapacity() - overflowCapacity;
					}
					if (num2 == 0)
					{
						goto IL_00a4;
					}
					val2 = honamiStoryMobileBagInfoPanel.UpdateWhenOverflowChange(num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFillEmptyGridInViewport_003Ed__40>(ref val, ref this);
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
				goto IL_00a4;
				IL_00a4:
				List<UniTask> list = new List<UniTask>();
				for (int i = honamiStoryMobileBagInfoPanel.CurViewportStartPosition; i <= honamiStoryMobileBagInfoPanel.CurViewportEndPosition; i++)
				{
					if (!honamiStoryMobileBagInfoPanel.BackpackItemMap.ContainsKey(i) && !honamiStoryMobileBagInfoPanel.GridCreateAsyncLock.Contains(i))
					{
						list.Add(honamiStoryMobileBagInfoPanel.CreateEmptyGridItem(i));
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFillEmptyGridInViewport_003Ed__40>(ref val, ref this);
					return;
				}
				goto IL_0148;
				IL_0148:
				val.GetResult();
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
	private struct _003CGetHonamiStoryGridItem_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HonamiStoryGridItemBase> _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		public bool needItem;

		public HonamiStoryItemDataBase itemData;

		private HonamiStoryGridItemBase _003CgridItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			HonamiStoryGridItemBase result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				if (honamiStoryMobileBagInfoPanel.BackpackItemPool.Count <= 0)
				{
					_003CgridItem_003E5__2 = new HonamiStoryGridItemBase(needItem, honamiStoryMobileBagInfoPanel, itemData);
					_003CgridItem_003E5__2.OnEnterGridCb = honamiStoryMobileBagInfoPanel.OnEnterItem;
					_003CgridItem_003E5__2.OnExitGridCb = honamiStoryMobileBagInfoPanel.OnExitItem;
					_003CgridItem_003E5__2.OnDownGridCb = honamiStoryMobileBagInfoPanel.OnDownItem;
					_003CgridItem_003E5__2.OnClickedGridCb = honamiStoryMobileBagInfoPanel.OnClickItem;
					UniTask val2 = _003CgridItem_003E5__2.CreateByResourceIdAsync("UiItem_HonamiStoryGrid", honamiStoryMobileBagInfoPanel.GetItem(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetHonamiStoryGridItem_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_0133;
				}
				HashSet<HonamiStoryGridItemBase>.Enumerator enumerator = honamiStoryMobileBagInfoPanel.BackpackItemPool.GetEnumerator();
				enumerator.MoveNext();
				HonamiStoryGridItemBase current = enumerator.Current;
				honamiStoryMobileBagInfoPanel.BackpackItemPool.Remove(current);
				result = current;
				goto end_IL_000e;
				IL_0133:
				val.GetResult();
				result = _003CgridItem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridItem_003E5__2 = null;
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
	private struct _003CInit_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryMobileBagInfoPanel.BackpackData = HonamiStoryModel.Instance.GetBackPackData(2);
					HonamiStoryBackpackData backpackData = honamiStoryMobileBagInfoPanel.BackpackData;
					int num2 = backpackData.GetHeightCount(false) * backpackData.GetCellHeight() + backpackData.GetCellVerticalInterval() * (backpackData.GetHeightCount(false) - 1);
					int num3 = backpackData.GetWidthCount() * backpackData.GetCellWidth() + backpackData.GetCellHorizontalInterval() * (backpackData.GetWidthCount() - 1);
					honamiStoryMobileBagInfoPanel.ContentItem.SetHeight((float)(num2 + honamiStoryMobileBagInfoPanel.EquipCount * 300));
					honamiStoryMobileBagInfoPanel.ContentItem.SetWidth((float)num3);
					UUIItem? item = honamiStoryMobileBagInfoPanel.GetItem(0);
					item.SetHeight((float)num2);
					item.SetWidth((float)num3);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask> { honamiStoryMobileBagInfoPanel.UpdateViewportItems() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__26>(ref val2, ref this);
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
	private struct _003CRecycleChangeGridItem_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		public int position;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0164;
				}
				if (honamiStoryMobileBagInfoPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
				{
					HonamiStoryItemDataBase data = value.GetData();
					if (data == null)
					{
						UniTask val3 = honamiStoryMobileBagInfoPanel.RecycleEmptyGridItem(position);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRecycleChangeGridItem_003Ed__37>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
					bool oldCross = data.GetOldCross();
					List<int>.Enumerator enumerator = data.GetGridFillPositionByPosition(position, oldCross).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							honamiStoryMobileBagInfoPanel.BackpackItemMap.Remove(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					honamiStoryMobileBagInfoPanel.BackpackItemPool.Add(value);
					val2 = value.HideAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRecycleChangeGridItem_003Ed__37>(ref val2, ref this);
						return;
					}
					goto IL_0164;
				}
				goto end_IL_000e;
				IL_0164:
				val2.GetResult();
				goto end_IL_000e;
				IL_00a0:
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
	private struct _003CRecycleEmptyGridItem_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		public int position;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e8;
				}
				if (honamiStoryMobileBagInfoPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
				{
					if (value.GetData() == null)
					{
						honamiStoryMobileBagInfoPanel.BackpackItemPool.Add(value);
						honamiStoryMobileBagInfoPanel.BackpackItemMap.Remove(position);
						val = value.HideAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRecycleEmptyGridItem_003Ed__38>(ref val, ref this);
							return;
						}
						goto IL_00e8;
					}
					Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "BackpackItemMap 回收空格子失败", new ReadOnlySpan<(string, object)>(("position", (object)position)));
				}
				goto end_IL_000e;
				IL_00e8:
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
	private struct _003CRecycleGridItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		public int position;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0162;
				}
				if (honamiStoryMobileBagInfoPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
				{
					HonamiStoryItemDataBase data = value.GetData();
					if (data == null)
					{
						UniTask val3 = honamiStoryMobileBagInfoPanel.RecycleEmptyGridItem(position);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRecycleGridItem_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
					if (!honamiStoryMobileBagInfoPanel.CheckItemInViewport(value))
					{
						List<int>.Enumerator enumerator = data.GetGridFillPositionList().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								honamiStoryMobileBagInfoPanel.BackpackItemMap.Remove(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						honamiStoryMobileBagInfoPanel.BackpackItemPool.Add(value);
						val2 = value.HideAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRecycleGridItem_003Ed__36>(ref val2, ref this);
							return;
						}
						goto IL_0162;
					}
				}
				goto end_IL_000e;
				IL_0162:
				val2.GetResult();
				goto end_IL_000e;
				IL_00a0:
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
	private struct _003CRefreshBackpackContextUpdate_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBagUpdateContext updateContext;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		private List<UniTask> _003CpromiseList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_027b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				IEnumerator<HonamiStoryBagUpdateInfo> enumerator;
				switch (num)
				{
				default:
					if (updateContext.BackPackConfigId == honamiStoryMobileBagInfoPanel.BackpackData.BackpackId)
					{
						_003CpromiseList_003E5__2 = new List<UniTask>();
						enumerator = updateContext.HonamiStoryBagUpdateInfo.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								HonamiStoryBagUpdateInfo current = enumerator.Current;
								if (current.Type != 0)
								{
									int position = current.OriHonamiStoryPosInfo.Position;
									if (honamiStoryMobileBagInfoPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
									{
										_003CpromiseList_003E5__2.Add(honamiStoryMobileBagInfoPanel.RecycleChangeGridItem(position));
									}
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						enumerator = updateContext.HonamiStoryBagUpdateInfo.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								HonamiStoryBagUpdateInfo current2 = enumerator.Current;
								if (current2.Type == 2)
								{
									continue;
								}
								HonamiStoryItemDataBase itemDataByInstanceId = honamiStoryMobileBagInfoPanel.BackpackData.GetItemDataByInstanceId(current2.ItemIncrId);
								if (itemDataByInstanceId != null)
								{
									List<int>.Enumerator enumerator2 = itemDataByInstanceId.GetGridFillPositionList().GetEnumerator();
									try
									{
										while (enumerator2.MoveNext())
										{
											int current3 = enumerator2.Current;
											_003CpromiseList_003E5__2.Add(honamiStoryMobileBagInfoPanel.RecycleChangeGridItem(current3));
										}
									}
									finally
									{
										if (num < 0)
										{
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										}
									}
								}
								else
								{
									Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "BackpackData 不存在该实例", new ReadOnlySpan<(string, object)>(("instanceId", (object)current2.ItemIncrId)));
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003CpromiseList_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackContextUpdate_003Ed__39>(ref val, ref this);
							return;
						}
						goto IL_01f6;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02d5;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01f6:
					val.GetResult();
					_003CpromiseList_003E5__2.Clear();
					enumerator = updateContext.HonamiStoryBagUpdateInfo.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							HonamiStoryBagUpdateInfo current4 = enumerator.Current;
							if (current4.Type != 2)
							{
								int position2 = current4.HonamiStoryPosInfo.Position;
								if (honamiStoryMobileBagInfoPanel.BackpackData.GetItemDataByPosition(position2) != null)
								{
									_003CpromiseList_003E5__2.Add(honamiStoryMobileBagInfoPanel.CreateHonamiStoryGridItem(position2));
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003CpromiseList_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackContextUpdate_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_02d5;
					IL_02d5:
					val.GetResult();
					val2 = honamiStoryMobileBagInfoPanel.FillEmptyGridInViewport();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackContextUpdate_003Ed__39>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpromiseList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpromiseList_003E5__2 = null;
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
	private struct _003CUpdateViewportItems_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		private int _003ClastStart_003E5__2;

		private int _003ClastEnd_003E5__3;

		private int _003CcurStart_003E5__4;

		private int _003CcurEnd_003E5__5;

		private int _003CcurCapacity_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0212;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0353;
				}
				float num2 = honamiStoryMobileBagInfoPanel.ContentItem.GetAnchorOffsetY() - (float)(honamiStoryMobileBagInfoPanel.EquipCount * 300);
				int num3 = honamiStoryMobileBagInfoPanel.BackpackData.GetCellHeight() + honamiStoryMobileBagInfoPanel.BackpackData.GetCellVerticalInterval();
				int widthCount = honamiStoryMobileBagInfoPanel.BackpackData.GetWidthCount();
				int heightCount = honamiStoryMobileBagInfoPanel.BackpackData.GetHeightCount();
				int val2 = (int)Math.Floor(num2 / (float)num3);
				int num4 = (int)Math.Ceiling(honamiStoryMobileBagInfoPanel.ViewportHeight / (float)num3) + 2;
				int num5 = Math.Max(0, val2);
				int num6 = Math.Min(heightCount - 1, num5 + num4 - 1);
				honamiStoryMobileBagInfoPanel.CurViewportStartPosition = num5 * widthCount;
				honamiStoryMobileBagInfoPanel.CurViewportEndPosition = (num6 + 1) * widthCount - 1;
				UniTask val3;
				if (honamiStoryMobileBagInfoPanel.LastViewportStartPosition != honamiStoryMobileBagInfoPanel.CurViewportStartPosition || honamiStoryMobileBagInfoPanel.LastViewportEndPosition != honamiStoryMobileBagInfoPanel.CurViewportEndPosition)
				{
					_003ClastStart_003E5__2 = honamiStoryMobileBagInfoPanel.LastViewportStartPosition;
					_003ClastEnd_003E5__3 = honamiStoryMobileBagInfoPanel.LastViewportEndPosition;
					_003CcurStart_003E5__4 = honamiStoryMobileBagInfoPanel.CurViewportStartPosition;
					_003CcurEnd_003E5__5 = honamiStoryMobileBagInfoPanel.CurViewportEndPosition;
					_003CcurCapacity_003E5__6 = honamiStoryMobileBagInfoPanel.BackpackData.GetCapacity() + honamiStoryMobileBagInfoPanel.BackpackData.GetOverflowCapacity();
					honamiStoryMobileBagInfoPanel.LastViewportStartPosition = honamiStoryMobileBagInfoPanel.CurViewportStartPosition;
					honamiStoryMobileBagInfoPanel.LastViewportEndPosition = honamiStoryMobileBagInfoPanel.CurViewportEndPosition;
					List<UniTask> list = new List<UniTask>();
					if (_003CcurStart_003E5__4 > _003ClastStart_003E5__2)
					{
						for (int i = _003ClastStart_003E5__2; i < _003CcurStart_003E5__4; i++)
						{
							list.Add(honamiStoryMobileBagInfoPanel.RecycleGridItem(i));
						}
					}
					if (_003CcurEnd_003E5__5 < _003ClastEnd_003E5__3)
					{
						for (int j = _003CcurEnd_003E5__5 + 1; j <= _003ClastEnd_003E5__3; j++)
						{
							list.Add(honamiStoryMobileBagInfoPanel.RecycleGridItem(j));
						}
					}
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewportItems_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0212;
				}
				goto end_IL_000e;
				IL_0212:
				val.GetResult();
				List<UniTask> list2 = new List<UniTask>();
				if (_003CcurStart_003E5__4 < _003ClastStart_003E5__2)
				{
					HashSet<int>.Enumerator enumerator = honamiStoryMobileBagInfoPanel.GetAvailableGrid(_003CcurStart_003E5__4, Math.Min(_003ClastStart_003E5__2 - 1, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list2.Add(honamiStoryMobileBagInfoPanel.CreateHonamiStoryGridItem(current));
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
				if (_003CcurEnd_003E5__5 > _003ClastEnd_003E5__3)
				{
					HashSet<int>.Enumerator enumerator = honamiStoryMobileBagInfoPanel.GetAvailableGrid(_003ClastEnd_003E5__3 + 1, Math.Min(_003CcurEnd_003E5__5, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							list2.Add(honamiStoryMobileBagInfoPanel.CreateHonamiStoryGridItem(current2));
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
				val3 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewportItems_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_0353;
				IL_0353:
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
	private struct _003CUpdateWhenOverflowChange_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryMobileBagInfoPanel _003C_003E4__this;

		private int _003ClastStart_003E5__2;

		private int _003ClastEnd_003E5__3;

		private int _003CcurStart_003E5__4;

		private int _003CcurEnd_003E5__5;

		private int _003CcurCapacity_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryMobileBagInfoPanel honamiStoryMobileBagInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_021e;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_035f;
				}
				HonamiStoryBackpackData backpackData = honamiStoryMobileBagInfoPanel.BackpackData;
				int num2 = backpackData.GetHeightCount() * backpackData.GetCellHeight() + backpackData.GetCellVerticalInterval() * (backpackData.GetHeightCount() - 1);
				honamiStoryMobileBagInfoPanel.ContentItem.SetHeight((float)num2);
				float anchorOffsetY = honamiStoryMobileBagInfoPanel.ContentItem.GetAnchorOffsetY();
				int num3 = backpackData.GetCellHeight() + backpackData.GetCellVerticalInterval();
				int widthCount = backpackData.GetWidthCount();
				int heightCount = backpackData.GetHeightCount();
				int val2 = (int)Math.Floor(anchorOffsetY / (float)num3);
				int num4 = (int)Math.Ceiling(honamiStoryMobileBagInfoPanel.ViewportHeight / (float)num3) + 2;
				int num5 = Math.Max(0, val2);
				int num6 = Math.Min(heightCount - 1, num5 + num4 - 1);
				honamiStoryMobileBagInfoPanel.CurViewportStartPosition = num5 * widthCount;
				honamiStoryMobileBagInfoPanel.CurViewportEndPosition = (num6 + 1) * widthCount - 1;
				_003ClastStart_003E5__2 = honamiStoryMobileBagInfoPanel.LastViewportStartPosition;
				_003ClastEnd_003E5__3 = honamiStoryMobileBagInfoPanel.LastViewportEndPosition;
				_003CcurStart_003E5__4 = honamiStoryMobileBagInfoPanel.CurViewportStartPosition;
				_003CcurEnd_003E5__5 = honamiStoryMobileBagInfoPanel.CurViewportEndPosition;
				UniTask val3;
				if (honamiStoryMobileBagInfoPanel.LastViewportStartPosition != honamiStoryMobileBagInfoPanel.CurViewportStartPosition || honamiStoryMobileBagInfoPanel.LastViewportEndPosition != honamiStoryMobileBagInfoPanel.CurViewportEndPosition)
				{
					honamiStoryMobileBagInfoPanel.LastViewportStartPosition = honamiStoryMobileBagInfoPanel.CurViewportStartPosition;
					honamiStoryMobileBagInfoPanel.LastViewportEndPosition = honamiStoryMobileBagInfoPanel.CurViewportEndPosition;
					_003CcurCapacity_003E5__6 = backpackData.GetCapacity() + backpackData.GetOverflowCapacity();
					List<UniTask> list = new List<UniTask>();
					if (_003CcurStart_003E5__4 > _003ClastStart_003E5__2)
					{
						for (int i = _003ClastStart_003E5__2; i < _003CcurStart_003E5__4; i++)
						{
							list.Add(honamiStoryMobileBagInfoPanel.RecycleGridItem(i));
						}
					}
					if (_003CcurEnd_003E5__5 < _003ClastEnd_003E5__3)
					{
						for (int j = _003CcurEnd_003E5__5 + 1; j <= _003ClastEnd_003E5__3; j++)
						{
							list.Add(honamiStoryMobileBagInfoPanel.RecycleGridItem(j));
						}
					}
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateWhenOverflowChange_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_021e;
				}
				goto end_IL_000e;
				IL_021e:
				val.GetResult();
				List<UniTask> list2 = new List<UniTask>();
				if (_003CcurStart_003E5__4 < _003ClastStart_003E5__2)
				{
					HashSet<int>.Enumerator enumerator = honamiStoryMobileBagInfoPanel.GetAvailableGrid(_003CcurStart_003E5__4, Math.Min(_003ClastStart_003E5__2 - 1, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list2.Add(honamiStoryMobileBagInfoPanel.CreateHonamiStoryGridItem(current));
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
				if (_003CcurEnd_003E5__5 > _003ClastEnd_003E5__3)
				{
					HashSet<int>.Enumerator enumerator = honamiStoryMobileBagInfoPanel.GetAvailableGrid(_003ClastEnd_003E5__3 + 1, Math.Min(_003CcurEnd_003E5__5, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							list2.Add(honamiStoryMobileBagInfoPanel.CreateHonamiStoryGridItem(current2));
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
				val3 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateWhenOverflowChange_003Ed__29>(ref val, ref this);
					return;
				}
				goto IL_035f;
				IL_035f:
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

	private const int EQUIP_OFFSET = 300;

	private HonamiStoryBackpackData BackpackData;

	public UUIScrollViewWithScrollbarComponent ScrollView;

	public UUIItem ViewportItem;

	public float ViewportHeight;

	public int EquipCount;

	public UUIItem ContentItem;

	public UUIItem MoveUpItem;

	public UUIItem MoveDownItem;

	public HonamiStoryBackpackValueCountItem CurrentValueItem;

	private readonly Dictionary<int, HonamiStoryGridItemBase?> BackpackItemMap = new Dictionary<int, HonamiStoryGridItemBase>();

	private readonly HashSet<HonamiStoryGridItemBase> BackpackItemPool = new HashSet<HonamiStoryGridItemBase>();

	private IHonamiStoryDragItemHoverInfo? DragItemHoverInfo;

	private int HoverPosition = -1;

	private int LastViewportStartPosition = -1;

	private int LastViewportEndPosition = -1;

	private int CurViewportStartPosition = -1;

	private int CurViewportEndPosition = -1;

	private bool IsScrollUp;

	private int ScrollSpeed = 10;

	private readonly HashSet<int> GridCreateAsyncLock = new HashSet<int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		ScrollSpeed = HonamiStoryConfig.Instance.GetScrollingSpeed();
		((UUIItem)GetSprite(3)).SetUIActive(false);
		((UUIItem)GetSprite(1)).SetUIActive(false);
		((UUIItem)GetSprite(1)).SetHierarchyIndex(99);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		((UUIItem)GetSprite(2)).SetHierarchyIndex(100);
	}

	protected override void OnBeforeShow()
	{
		AddEventListener();
		CurrentValueItem.RefreshInGame();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__26))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateViewportItems_003Ed__27))]
	public UniTask UpdateViewportItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateViewportItems_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateViewportItems_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected HashSet<int> GetAvailableGrid(int start, int end)
	{
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<HonamiStoryItemDataBase> hashSet2 = new HashSet<HonamiStoryItemDataBase>();
		for (int i = start; i <= end; i++)
		{
			HonamiStoryItemDataBase itemDataByPosition = BackpackData.GetItemDataByPosition(i);
			if (itemDataByPosition == null)
			{
				hashSet.Add(i);
			}
			else if (!hashSet2.Contains(itemDataByPosition))
			{
				hashSet2.Add(itemDataByPosition);
				hashSet.Add(i);
			}
		}
		return hashSet;
	}

	[AsyncStateMachine(typeof(_003CUpdateWhenOverflowChange_003Ed__29))]
	private UniTask UpdateWhenOverflowChange(int changeNum)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateWhenOverflowChange_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateWhenOverflowChange_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMask(HonamiStoryItemDataBase? itemData)
	{
		if (itemData == null)
		{
			((UUIItem)GetSprite(1)).SetUIActive(false);
			return;
		}
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		int num = BackpackData.GetCellWidth() + BackpackData.GetCellHorizontalInterval();
		int num2 = BackpackData.GetCellHeight() + BackpackData.GetCellVerticalInterval();
		((UUIItem)sprite).SetWidth((float)(num * itemData.GetGridWidth()));
		((UUIItem)sprite).SetHeight((float)(num2 * itemData.GetGridHeight()));
		SetItemOffset((UUIItem)(object)sprite, itemData.GetPosition());
	}

	private void RefreshHoverTip(IHonamiStoryDragItemHoverInfo? hoverInfo)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (hoverInfo == null)
		{
			((UUIItem)GetSprite(2)).SetUIActive(false);
			return;
		}
		UUISprite sprite = GetSprite(2);
		((UUIItem)sprite).SetUIActive(true);
		int num = BackpackData.GetCellWidth() + BackpackData.GetCellHorizontalInterval();
		int num2 = BackpackData.GetCellHeight() + BackpackData.GetCellVerticalInterval();
		((UUIItem)sprite).SetWidth((float)(num * hoverInfo.Width));
		((UUIItem)sprite).SetHeight((float)(num2 * hoverInfo.Height));
		bool isValid = hoverInfo.IsValid;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(isValid, ref val);
		SetItemOffset((UUIItem)(object)sprite, hoverInfo.StartPosition);
	}

	[AsyncStateMachine(typeof(_003CCreateHonamiStoryGridItem_003Ed__32))]
	private UniTask CreateHonamiStoryGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHonamiStoryGridItem_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHonamiStoryGridItem_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEmptyGridItem_003Ed__33))]
	private UniTask CreateEmptyGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEmptyGridItem_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEmptyGridItem_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetItemOffset(UUIItem item, int position)
	{
		int num = position / BackpackData.GetWidthCount();
		int num2 = position % BackpackData.GetWidthCount();
		int num3 = num2 * BackpackData.GetCellWidth() + num2 * BackpackData.GetCellHorizontalInterval();
		int num4 = -num * BackpackData.GetCellHeight() - num * BackpackData.GetCellVerticalInterval();
		item.SetAnchorOffsetX((float)num3);
		item.SetAnchorOffsetY((float)num4);
	}

	[AsyncStateMachine(typeof(_003CFillBackpackItemMap_003Ed__35))]
	private UniTask FillBackpackItemMap(HonamiStoryItemDataBase itemData, HonamiStoryGridItemBase item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFillBackpackItemMap_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFillBackpackItemMap_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRecycleGridItem_003Ed__36))]
	private UniTask RecycleGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRecycleGridItem_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecycleGridItem_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRecycleChangeGridItem_003Ed__37))]
	private UniTask RecycleChangeGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRecycleChangeGridItem_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecycleChangeGridItem_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRecycleEmptyGridItem_003Ed__38))]
	private UniTask RecycleEmptyGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRecycleEmptyGridItem_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecycleEmptyGridItem_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshBackpackContextUpdate_003Ed__39))]
	private UniTask RefreshBackpackContextUpdate(HonamiStoryBagUpdateContext updateContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBackpackContextUpdate_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.updateContext = updateContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBackpackContextUpdate_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFillEmptyGridInViewport_003Ed__40))]
	private UniTask FillEmptyGridInViewport()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFillEmptyGridInViewport_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFillEmptyGridInViewport_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckItemInViewport(HonamiStoryGridItemBase item)
	{
		HonamiStoryItemDataBase data = item.GetData();
		if (data == null)
		{
			return false;
		}
		return CheckItemDataInViewport(data);
	}

	private bool CheckItemDataInViewport(HonamiStoryItemDataBase itemData)
	{
		List<int> gridFillPositionList = itemData.GetGridFillPositionList();
		bool result = false;
		foreach (int item in gridFillPositionList)
		{
			if (CheckPositionInViewport(item))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool CheckPositionInViewport(int position)
	{
		if (position < CurViewportStartPosition || position > CurViewportEndPosition)
		{
			return false;
		}
		return true;
	}

	protected override void OnBeforeHide()
	{
		RemoveEventListener();
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
	}

	[AsyncStateMachine(typeof(_003CGetHonamiStoryGridItem_003Ed__46))]
	private UniTask<HonamiStoryGridItemBase> GetHonamiStoryGridItem(bool needItem = false, HonamiStoryItemDataBase? itemData = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetHonamiStoryGridItem_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HonamiStoryGridItemBase>.Create();
		obj._003C_003E4__this = this;
		obj.needItem = needItem;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetHonamiStoryGridItem_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override int GetBackpackType()
	{
		return (int)BackpackData.BackpackType;
	}

	public override void OnHover(ULGUIPointerEventData eventData, HonamiStoryInteractOperateAgent operateAgent)
	{
		int dragItemPositionInContent = GetDragItemPositionInContent(eventData);
		RefreshScrollMoveState(eventData);
		if (dragItemPositionInContent != -1 && HoverPosition != dragItemPositionInContent && operateAgent.OperateData != null)
		{
			DragItemHoverInfo = GetDragItemHoverInfo(operateAgent, dragItemPositionInContent);
			HoverPosition = dragItemPositionInContent;
			RefreshHoverTip(DragItemHoverInfo);
		}
	}

	public override void OnHoverEnd()
	{
		HoverPosition = -1;
		DragItemHoverInfo = null;
		RefreshScrollMoveState(null);
		RefreshHoverTip(null);
	}

	public override bool OnDragBegin(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(item.GetData());
		RefreshScrollMoveState(null);
		return base.OnDragBegin(eventData, item);
	}

	public override bool OnDrag(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(item.GetData());
		return base.OnDrag(eventData, item);
	}

	public override void OnDragEnd(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		RefreshMask(null);
		RefreshScrollMoveState(null);
		base.OnDragEnd(eventData, item);
	}

	public int GetDragItemPositionInContent(ULGUIPointerEventData eventData)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(0);
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = item.GetUIWorldPosition();
		float num = uIWorldPosition.X - item.GetWidth() / 2f;
		float num2 = num + item.GetWidth();
		float num3 = uIWorldPosition.Z - item.GetHeight() / 2f;
		float num4 = num3 + item.GetHeight();
		if (offsetVector.X < num || offsetVector.X > num2 || offsetVector.Z < num3 || offsetVector.Z > num4)
		{
			return -1;
		}
		float num5 = offsetVector.X - num;
		float num6 = num4 - offsetVector.Z;
		int num7 = BackpackData.GetCellWidth() + BackpackData.GetCellHorizontalInterval();
		int num8 = BackpackData.GetCellHeight() + BackpackData.GetCellVerticalInterval();
		int num9 = (int)Math.Floor(num5 / (float)num7);
		return (int)Math.Floor(num6 / (float)num8) * BackpackData.GetWidthCount() + num9;
	}

	public override bool CheckDragItemInViewport(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		UUIItem item = GetItem(0);
		FVector uIWorldPosition = item.GetUIWorldPosition();
		float num = uIWorldPosition.X - item.GetWidth() / 2f;
		float num2 = num + item.GetWidth();
		float num3 = uIWorldPosition.Z - item.GetHeight() / 2f;
		float num4 = num3 + item.GetHeight();
		if (offsetVector.X < num || offsetVector.X > num2 || offsetVector.Z < num3 || offsetVector.Z > num4)
		{
			return false;
		}
		return true;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase itemData)
	{
		if (DragItemHoverInfo == null || !DragItemHoverInfo.IsValid)
		{
			return null;
		}
		if (DragItemHoverInfo.StartPosition == itemData.GetPosition() && itemData.GetIsCross() == itemData.GetIsDragCross())
		{
			return null;
		}
		HashSet<int> hashSet = new HashSet<int>();
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(itemData, DragItemHoverInfo.StartPosition);
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo);
		hashSet.Add(itemData.GetIncId());
		List<int> fillPosList = DragItemHoverInfo.FillPosList;
		foreach (int item in fillPosList)
		{
			HonamiStoryItemDataBase itemDataByPosition = BackpackData.GetItemDataByPosition(item);
			if (itemDataByPosition == null || hashSet.Contains(itemDataByPosition.GetIncId()))
			{
				continue;
			}
			int exchangeItemPosition = GetExchangeItemPosition(DragItemHoverInfo, itemData.GetPosition(), itemDataByPosition.GetPosition(), itemData, itemDataByPosition);
			List<int> gridFillPositionByPosition = itemDataByPosition.GetGridFillPositionByPosition(exchangeItemPosition, itemDataByPosition.GetIsDragCross());
			bool flag = true;
			foreach (int item2 in gridFillPositionByPosition)
			{
				if (item2 >= BackpackData.GetCapacity())
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoSpaceForQuickAll");
					return null;
				}
				if (fillPosList.Contains(item2))
				{
					Log.Instance.Error((ELogModule)284, (ELogAuthor)78, "SwapInfo Error", default(ReadOnlySpan<(string, object)>));
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				return null;
			}
			hashSet.Add(itemDataByPosition.GetIncId());
			HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo2 = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(itemDataByPosition, exchangeItemPosition);
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo2);
		}
		return val;
	}

	private int GetExchangeItemPosition(IHonamiStoryDragItemHoverInfo hoverInfo, int itemPosition, int position, HonamiStoryItemDataBase oriItemData, HonamiStoryItemDataBase otherData)
	{
		if (oriItemData.GetIsCross() == oriItemData.GetIsDragCross())
		{
			return GetExchangeItemPositionNoCrossChange(hoverInfo, itemPosition, position, otherData);
		}
		return GetExchangeItemPositionCrossChange(hoverInfo, itemPosition, position, oriItemData, otherData);
	}

	private int GetExchangeItemPositionNoCrossChange(IHonamiStoryDragItemHoverInfo hoverInfo, int itemPosition, int position, HonamiStoryItemDataBase otherData)
	{
		int startPosition = hoverInfo.StartPosition;
		int widthCount = BackpackData.GetWidthCount();
		int num = startPosition / widthCount;
		int num2 = startPosition % widthCount;
		int num3 = itemPosition / widthCount;
		int num4 = itemPosition % widthCount;
		int num5 = num2 - num4;
		int num6 = num - num3;
		if (Math.Abs(num5) >= hoverInfo.Width || Math.Abs(num6) >= hoverInfo.Height)
		{
			return itemPosition - startPosition + position;
		}
		if (num5 == 0 && num6 == 0)
		{
			return 0;
		}
		if (num5 == 0 || num6 == 0)
		{
			int num7 = ((num5 != 0) ? ((num5 > 0) ? 1 : (-1)) : 0);
			int num8 = ((num6 != 0) ? ((num6 > 0) ? 1 : (-1)) : 0);
			int num9 = -num7;
			int num10 = -num8;
			int num11 = Math.Abs(num7) * hoverInfo.Width;
			int num12 = Math.Abs(num8) * hoverInfo.Height;
			int num13 = num10 * num12;
			int num14 = num9 * num11;
			return num13 * widthCount + num14 + position;
		}
		return itemPosition + hoverInfo.EndPosition - position + 1 - otherData.GetGridWidth() - (otherData.GetGridHeight() - 1) * BackpackData.GetWidthCount();
	}

	private int GetExchangeItemPositionCrossChange(IHonamiStoryDragItemHoverInfo hoverInfo, int itemPosition, int position, HonamiStoryItemDataBase oriItemData, HonamiStoryItemDataBase otherData)
	{
		if (otherData.GetGridWidth() != otherData.GetGridHeight())
		{
			otherData.SetIsDragCross(!otherData.GetIsCross());
		}
		List<int> gridFillPositionByPosition = oriItemData.GetGridFillPositionByPosition(itemPosition, oriItemData.GetIsCross());
		List<int> gridFillPositionByPosition2 = oriItemData.GetGridFillPositionByPosition(hoverInfo.StartPosition, oriItemData.GetIsDragCross());
		int i;
		for (i = 0; i < gridFillPositionByPosition2.Count && gridFillPositionByPosition2[i] != position; i++)
		{
		}
		int transPosIndex = oriItemData.GetTransPosIndex(i);
		return gridFillPositionByPosition[transPosIndex];
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int gridFillPosition in operateData.GetGridFillPositionList())
		{
			hashSet.Add(gridFillPosition);
		}
		foreach (int item in BackpackData.GetEmptyGridSet())
		{
			hashSet.Add(item);
		}
		List<int> list = new List<int>();
		List<HonamiStoryItemDataBase> list2 = new List<HonamiStoryItemDataBase>(exchangeItemSet);
		foreach (HonamiStoryItemDataBase item2 in list2)
		{
			if (item2 != null)
			{
				IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindAvailablePosition(hashSet, item2, BackpackData.GetWidthCount(), needSort: false);
				if (honamiStoryAvailablePosInfo.Position == -1)
				{
					return null;
				}
				List<int> gridFillPositionByPosition = item2.GetGridFillPositionByPosition(honamiStoryAvailablePosInfo.Position, honamiStoryAvailablePosInfo.IsCross);
				item2.SetIsDragCross(honamiStoryAvailablePosInfo.IsCross);
				HonamiStoryUtil.RemoveEmptyGridPosition(hashSet, gridFillPositionByPosition.ToArray());
				list.Add(honamiStoryAvailablePosInfo.Position);
			}
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(operateData);
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
		for (int i = 0; i < list2.Count; i++)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(list2[i], list[i]);
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpack(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		if (DragItemHoverInfo == null || !DragItemHoverInfo.IsValid)
		{
			return null;
		}
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = BackpackData.BackpackId;
		HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(operateData, DragItemHoverInfo.StartPosition);
		val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		foreach (HonamiStoryItemDataBase item in exchangeItemSet)
		{
			HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(item);
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
		}
		return val;
	}

	public override HashSet<HonamiStoryItemDataBase>? GetExchangeItemSet(ULGUIPointerEventData eventData, HonamiStoryItemDataBase operateItem)
	{
		if (DragItemHoverInfo == null || !DragItemHoverInfo.IsValid)
		{
			return null;
		}
		HashSet<HonamiStoryItemDataBase> hashSet = new HashSet<HonamiStoryItemDataBase>();
		foreach (int fillPos in DragItemHoverInfo.FillPosList)
		{
			if (BackpackItemMap.TryGetValue(fillPos, out HonamiStoryGridItemBase value) && value != null)
			{
				HonamiStoryItemDataBase data = value.GetData();
				if (data != null && !hashSet.Contains(data))
				{
					hashSet.Add(data);
				}
			}
		}
		return hashSet;
	}

	private IHonamiStoryDragItemHoverInfo GetDragItemHoverInfo(HonamiStoryInteractOperateAgent operateAgent, int centerPosition)
	{
		HonamiStoryItemDataBase operateData = operateAgent.OperateData;
		int widthCount = BackpackData.GetWidthCount();
		bool needOverflow = BackpackData.BackpackType == EHonamiStoryBackpackType.Inventory;
		int heightCount = BackpackData.GetHeightCount(needOverflow);
		int num = centerPosition % widthCount;
		int num2 = centerPosition / widthCount;
		bool flag = operateData.GetBaseGridWidth(isCross: false) == operateData.GetBaseGridHeight(isCross: false);
		int num3 = operateData.GetBaseGridWidth(isCross: false) / 2;
		int num4 = operateData.GetBaseGridHeight(isCross: false) / 2;
		int num5 = num - num3;
		int startRow = num2 - num4;
		(List<int>, IHonamiStoryDragItemHoverInfo) tuple = CreateDragItemHoverInfo(operateData, num5, startRow, widthCount, heightCount, isCross: false);
		List<int> item = tuple.Item1;
		IHonamiStoryDragItemHoverInfo item2 = tuple.Item2;
		int num6 = item[0];
		bool flag2 = item.Count < operateData.GetGridFillPositionList().Count;
		bool flag3 = operateAgent.StartOperateBackpack == operateAgent.TargetOperateBackpack && operateData.GetPosition() == num6 && !operateData.GetIsCross();
		bool flag4 = CheckSwapValid(operateData, item, canSwap: false, null, operateData, isDragCross: false);
		if (flag3 || ((!flag2 & flag4) && !flag3))
		{
			item2.IsValid = !flag3;
			InteractController.RefreshDragItem(operateAgent, isDragCross: false);
			return item2;
		}
		int num7 = operateData.GetBaseGridWidth(isCross: true) / 2;
		int num8 = num5 - 1 + operateData.GetBaseGridWidth(isCross: false) - num;
		int startColumn = num - num7;
		int startRow2 = num2 - num8;
		(List<int>, IHonamiStoryDragItemHoverInfo) tuple2 = CreateDragItemHoverInfo(operateData, startColumn, startRow2, widthCount, heightCount, isCross: true);
		List<int> item3 = tuple2.Item1;
		IHonamiStoryDragItemHoverInfo item4 = tuple2.Item2;
		bool flag5 = CheckSwapValid(operateData, item3, canSwap: false, null, operateData, isDragCross: true);
		bool flag6 = item3.Count < operateData.GetGridFillPositionList().Count;
		int num9 = item3[0];
		bool flag7 = operateAgent.StartOperateBackpack == operateAgent.TargetOperateBackpack && operateData.GetPosition() == num9 && operateData.GetIsCross();
		if (flag7 || (flag5 && !flag6 && !flag7 && !flag))
		{
			item4.IsValid = !flag7;
			InteractController.RefreshDragItem(operateAgent, isDragCross: true);
			return item4;
		}
		if (!flag2 && CheckSwapValid(operateData, item, canSwap: true, item2, operateData, isDragCross: false))
		{
			item2.IsValid = true;
			InteractController.RefreshDragItem(operateAgent, isDragCross: false);
			return item2;
		}
		if (!flag6 && !flag && CheckSwapValid(operateData, item3, canSwap: true, item4, operateData, isDragCross: true))
		{
			item4.IsValid = true;
			InteractController.RefreshDragItem(operateAgent, isDragCross: true);
			return item4;
		}
		InteractController.RefreshDragItem(operateAgent, isDragCross: false);
		return item2;
	}

	private (List<int>, IHonamiStoryDragItemHoverInfo) CreateDragItemHoverInfo(HonamiStoryItemDataBase data, int startColumn, int startRow, int backpackWidth, int backpackHeight, bool isCross)
	{
		int num = 10000;
		int num2 = -1;
		int num3 = 10000;
		int num4 = -1;
		List<int> list = new List<int>();
		for (int i = 0; i < data.GetBaseGridWidth(isCross); i++)
		{
			for (int j = 0; j < data.GetBaseGridHeight(isCross); j++)
			{
				int num5 = i + startColumn;
				int num6 = j + startRow;
				if (num5 >= 0 && num5 < backpackWidth && num6 >= 0 && num6 < backpackHeight)
				{
					int item = num6 * backpackWidth + num5;
					list.Add(item);
					num = Math.Min(num, num6);
					num2 = Math.Max(num2, num6);
					num3 = Math.Min(num3, num5);
					num4 = Math.Max(num4, num5);
				}
			}
		}
		int startPosition = list[0];
		int endPosition = list[list.Count - 1];
		HonamiStoryDragItemHoverInfo item2 = new HonamiStoryDragItemHoverInfo
		{
			IsValid = false,
			StartPosition = startPosition,
			EndPosition = endPosition,
			Width = ((num4 >= num3) ? (num4 - num3 + 1) : 0),
			Height = ((num2 >= num) ? (num2 - num + 1) : 0),
			FillPosList = list
		};
		return (list, item2);
	}

	public override void OnBackpackLogicStateChange(EHonamiStoryBackpackLogicState state)
	{
		switch (state)
		{
		case EHonamiStoryBackpackLogicState.Normal:
			RefreshAllDataItem();
			break;
		case EHonamiStoryBackpackLogicState.Sell:
			RefreshAllDataItem();
			break;
		default:
			_ = 3;
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
		case EHonamiStoryBackpackLogicState.DraggingPlugins:
			break;
		}
	}

	private bool CheckSwapValid(HonamiStoryItemDataBase data, List<int> fillPosList, bool canSwap, IHonamiStoryDragItemHoverInfo? hoverInfo, HonamiStoryItemDataBase oriItemData, bool isDragCross)
	{
		HashSet<int> hashSet = new HashSet<int>();
		int capacity = BackpackData.GetCapacity();
		foreach (int fillPos in fillPosList)
		{
			if (fillPos >= capacity)
			{
				return false;
			}
			hashSet.Add(fillPos);
		}
		HashSet<HonamiStoryItemDataBase> hashSet2 = new HashSet<HonamiStoryItemDataBase>();
		foreach (int item in hashSet)
		{
			if (!BackpackItemMap.TryGetValue(item, out HonamiStoryGridItemBase value) || value == null || value.GetData() == data)
			{
				continue;
			}
			HonamiStoryItemDataBase data2 = value.GetData();
			if (data2 == null || hashSet2.Contains(data2))
			{
				continue;
			}
			if (!canSwap)
			{
				return false;
			}
			foreach (int gridFillPosition in data2.GetGridFillPositionList())
			{
				if (!hashSet.Contains(gridFillPosition))
				{
					return false;
				}
			}
			if (!CheckSwapWithItemValid(fillPosList, hoverInfo, oriItemData, data2, isDragCross))
			{
				return false;
			}
			hashSet2.Add(data2);
		}
		return true;
	}

	private bool CheckSwapWithItemValid(List<int> fillPosList, IHonamiStoryDragItemHoverInfo? hoverInfo, HonamiStoryItemDataBase oriItemData, HonamiStoryItemDataBase gridItemData, bool isDragCross)
	{
		HonamiStoryItemDataBase? itemDataByInstanceId = BackpackData.GetItemDataByInstanceId(oriItemData.GetIncId(), needLog: false);
		HonamiStoryItemDataBase itemDataByInstanceId2 = BackpackData.GetItemDataByInstanceId(gridItemData.GetIncId(), needLog: false);
		if (itemDataByInstanceId == null || itemDataByInstanceId2 == null)
		{
			return true;
		}
		bool isDragCross2 = oriItemData.GetIsDragCross();
		oriItemData.SetIsDragCross(isDragCross);
		bool isDragCross3 = gridItemData.GetIsDragCross();
		int exchangeItemPosition = GetExchangeItemPosition(hoverInfo, oriItemData.GetPosition(), gridItemData.GetPosition(), oriItemData, gridItemData);
		foreach (int item in gridItemData.GetGridFillPositionByPosition(exchangeItemPosition, gridItemData.GetIsDragCross()))
		{
			if (fillPosList.Contains(item))
			{
				oriItemData.SetIsDragCross(isDragCross2);
				gridItemData.SetIsDragCross(isDragCross3);
				return false;
			}
		}
		oriItemData.SetIsDragCross(isDragCross2);
		gridItemData.SetIsDragCross(isDragCross3);
		return true;
	}

	protected void RefreshScrollMoveState(ULGUIPointerEventData? eventData)
	{
		if (eventData == null)
		{
			MoveUpItem.SetUIActive(false);
			MoveDownItem.SetUIActive(false);
			return;
		}
		float stretchTop = ContentItem.GetStretchTop();
		bool flag = HonamiStoryUtil.CheckEventDataInItemViewport(eventData, MoveUpItem, needOffset: true) && stretchTop < 0f;
		float stretchBottom = ContentItem.GetStretchBottom();
		bool flag2 = HonamiStoryUtil.CheckEventDataInItemViewport(eventData, MoveDownItem, needOffset: true) && stretchBottom < 0f;
		MoveUpItem.SetUIActive(flag);
		MoveDownItem.SetUIActive(flag2);
		if (flag | flag2)
		{
			float scrollSpeedMulti = GetScrollSpeedMulti(flag, eventData);
			IsScrollUp = flag;
			OnHoveringUpDownPanel(scrollSpeedMulti);
		}
	}

	private void OnHoveringUpDownPanel(float multi)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		FTransform relativeTransform = ((USceneComponent)ContentItem).GetRelativeTransform();
		FVector location = relativeTransform.GetLocation();
		float num = (float)(IsScrollUp ? (-ScrollSpeed) : ScrollSpeed) * multi;
		((UUIScrollViewComponent)ScrollView).SetScrollValue(new FVector2D(0f, Math.Max(0f, location.Y + num)));
		float stretchTop = ContentItem.GetStretchTop();
		float stretchBottom = ContentItem.GetStretchBottom();
		if (IsScrollUp && stretchTop >= 0f)
		{
			MoveUpItem.SetUIActive(false);
		}
		else if (!IsScrollUp && stretchBottom >= 0f)
		{
			MoveDownItem.SetUIActive(false);
		}
	}

	private float GetScrollSpeedMulti(bool isUp, ULGUIPointerEventData eventData)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (isUp ? MoveUpItem : MoveDownItem);
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = val.GetUIWorldPosition();
		if (isUp)
		{
			return (!(offsetVector.Z > uIWorldPosition.Z)) ? 1 : 2;
		}
		return (offsetVector.Z > uIWorldPosition.Z) ? 1 : 2;
	}

	private void OnHonamiStoryBackpackUpdate(HonamiStoryBagUpdateContext updateContext)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (updateContext.BackPackConfigId != BackpackData.BackpackId)
		{
			return;
		}
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.HonamiStoryPickUpMobileView, show: true);
		UniTaskExtensions.ContinueWith(RefreshBackpackContextUpdate(updateContext), (Action)(() =>
		{
			if (GetBackpackType() == 1)
			{
				CurrentValueItem.RefreshInGame();
			}
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.HonamiStoryPickUpMobileView, show: false);
			foreach (HonamiStoryGridItemBase updateContextEffectGridItem in GetUpdateContextEffectGridItems(updateContext))
			{
				updateContextEffectGridItem.PlayPosChangeSweepAnimation();
			}
		}));
	}

	public override List<HonamiStoryGridItemBase> GetUpdateContextEffectGridItems(HonamiStoryBagUpdateContext updateContext)
	{
		List<HonamiStoryGridItemBase> list = new List<HonamiStoryGridItemBase>();
		foreach (HonamiStoryBagUpdateInfo item in updateContext.HonamiStoryBagUpdateInfo)
		{
			bool needLog = item.Type != 2;
			if (BackpackData.GetItemDataByInstanceId(item.ItemIncrId, needLog) != null && (item.Type == 0 || item.Type == 1))
			{
				int position = item.HonamiStoryPosInfo.Position;
				if (BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	public override void RefreshSingleItem(HonamiStoryItemDataBase itemData)
	{
		int position = itemData.GetPosition();
		if (BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
		{
			if (value.GetData() != itemData)
			{
				Log.Instance.Error((ELogModule)284, (ELogAuthor)78, "Get Error Grid With Data", new ReadOnlySpan<(string, object)>(("pos", (object)position)));
			}
			else
			{
				value.Refresh(itemData, itemData.GetPosition());
			}
		}
	}

	protected void RefreshAllDataItem()
	{
		HashSet<HonamiStoryGridItemBase> hashSet = new HashSet<HonamiStoryGridItemBase>();
		foreach (KeyValuePair<int, HonamiStoryGridItemBase> item in BackpackItemMap)
		{
			HonamiStoryGridItemBase value = item.Value;
			if (!hashSet.Contains(value) && value != null)
			{
				hashSet.Add(value);
				HonamiStoryItemDataBase data = value.GetData();
				if (data != null)
				{
					value.Refresh(data, data.GetPosition());
				}
			}
		}
	}
}
