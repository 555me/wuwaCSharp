using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryBackpackPanel : HonamiStoryBackpackPanelBase
{
	private enum EComponent
	{
		TitleItem,
		GridBG,
		ScrollView,
		ViewportItem,
		ContentItem,
		SpriteHoverMask,
		SpriteHoverGridState,
		SpriteSelect,
		BtnLeft,
		BtnRight,
		ValueItem,
		PanelButton,
		PanelGoTop,
		PanelGoDown,
		PanelSelf,
		PanelGrid
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateEmptyGridItem_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
					honamiStoryBackpackPanel.GridCreateAsyncLock.Add(position);
					val2 = honamiStoryBackpackPanel.GetHonamiStoryGridItem().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HonamiStoryGridItemBase>, _003CCreateEmptyGridItem_003Ed__37>(ref val2, ref this);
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
				honamiStoryBackpackPanel.SetItemOffset(rootItem, position);
				rootItem.SetWidth((float)honamiStoryBackpackPanel.BackpackData.GetCellWidth());
				rootItem.SetHeight((float)honamiStoryBackpackPanel.BackpackData.GetCellHeight());
				rootItem.SetDisplayName($"HonamiStoryItem_{position}");
				result.Refresh(null, position);
				honamiStoryBackpackPanel.BackpackItemMap[position] = result;
				val = result.ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateEmptyGridItem_003Ed__37>(ref val, ref this);
					return;
				}
				goto IL_016e;
				IL_016e:
				val.GetResult();
				honamiStoryBackpackPanel.GridCreateAsyncLock.Remove(position);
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
	private struct _003CCreateHonamiStoryGridItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
					if (!honamiStoryBackpackPanel.BackpackItemMap.ContainsKey(position))
					{
						_003CitemData_003E5__2 = honamiStoryBackpackPanel.BackpackData.GetItemDataByPosition(position);
						if (_003CitemData_003E5__2 == null)
						{
							if (!honamiStoryBackpackPanel.GridCreateAsyncLock.Contains(position))
							{
								val4 = honamiStoryBackpackPanel.CreateEmptyGridItem(position);
								val = val4.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHonamiStoryGridItem_003Ed__36>(ref val, ref this);
									return;
								}
								goto IL_00d7;
							}
						}
						else if (honamiStoryBackpackPanel.CheckItemDataInViewport(_003CitemData_003E5__2) && !honamiStoryBackpackPanel.GridCreateAsyncLock.Contains(position))
						{
							val3 = honamiStoryBackpackPanel.GetHonamiStoryGridItem(needItem: true, _003CitemData_003E5__2).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<HonamiStoryGridItemBase>, _003CCreateHonamiStoryGridItem_003Ed__36>(ref val3, ref this);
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
					num2 = honamiStoryBackpackPanel.BackpackData.GetCellWidth() * _003CitemData_003E5__2.GetGridWidth() + (_003CitemData_003E5__2.GetGridWidth() - 1) * honamiStoryBackpackPanel.BackpackData.GetCellHorizontalInterval();
					num3 = honamiStoryBackpackPanel.BackpackData.GetCellHeight() * _003CitemData_003E5__2.GetGridHeight() + (_003CitemData_003E5__2.GetGridHeight() - 1) * honamiStoryBackpackPanel.BackpackData.GetCellVerticalInterval();
					honamiStoryBackpackPanel.SetItemOffset(_003CgridRootItem_003E5__4, _003CitemData_003E5__2.GetPosition());
					_003CgridRootItem_003E5__4.SetWidth((float)num2);
					_003CgridRootItem_003E5__4.SetHeight((float)num3);
					_003CgridItem_003E5__3.Refresh(_003CitemData_003E5__2, position);
					val2 = _003CgridItem_003E5__3.ShowAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateHonamiStoryGridItem_003Ed__36>(ref val2, ref this);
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
					val4 = honamiStoryBackpackPanel.FillBackpackItemMap(_003CitemData_003E5__2, _003CgridItem_003E5__3);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHonamiStoryGridItem_003Ed__36>(ref val, ref this);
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
	private struct _003CFillBackpackItemMap_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryItemDataBase itemData;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
					honamiStoryBackpackPanel.BackpackItemMap[_003Cposition_003E5__3] = item;
					goto IL_0122;
					IL_0122:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003Cposition_003E5__3 = _003C_003E7__wrap1.Current;
						if (honamiStoryBackpackPanel.BackpackItemMap.TryGetValue(_003Cposition_003E5__3, out HonamiStoryGridItemBase value) && value != null)
						{
							if (value.GetData() == null)
							{
								UniTask val2 = honamiStoryBackpackPanel.RecycleGridItem(_003Cposition_003E5__3);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFillBackpackItemMap_003Ed__39>(ref val, ref this);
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
	private struct _003CFillEmptyGridInViewport_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
					if (honamiStoryBackpackPanel.GetBackpackType() == 0)
					{
						int overflowCapacity = honamiStoryBackpackPanel.BackpackData.GetOverflowCapacity();
						num2 = honamiStoryBackpackPanel.BackpackData.RefreshOverflowCapacity() - overflowCapacity;
					}
					if (num2 == 0)
					{
						goto IL_00a4;
					}
					val2 = honamiStoryBackpackPanel.UpdateWhenOverflowChange(num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFillEmptyGridInViewport_003Ed__44>(ref val, ref this);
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
				for (int i = honamiStoryBackpackPanel.CurViewportStartPosition; i <= honamiStoryBackpackPanel.CurViewportEndPosition; i++)
				{
					if (!honamiStoryBackpackPanel.BackpackItemMap.ContainsKey(i) && !honamiStoryBackpackPanel.GridCreateAsyncLock.Contains(i))
					{
						list.Add(honamiStoryBackpackPanel.CreateEmptyGridItem(i));
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFillEmptyGridInViewport_003Ed__44>(ref val, ref this);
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
	private struct _003CGetHonamiStoryGridItem_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HonamiStoryGridItemBase> _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
				if (honamiStoryBackpackPanel.BackpackItemPool.Count <= 0)
				{
					_003CgridItem_003E5__2 = new HonamiStoryGridItemBase(needItem, honamiStoryBackpackPanel, itemData);
					_003CgridItem_003E5__2.OnEnterGridCb = honamiStoryBackpackPanel.OnEnterItem;
					_003CgridItem_003E5__2.OnExitGridCb = honamiStoryBackpackPanel.OnExitItem;
					_003CgridItem_003E5__2.OnDownGridCb = honamiStoryBackpackPanel.OnDownItem;
					_003CgridItem_003E5__2.OnClickedGridCb = honamiStoryBackpackPanel.OnClickItem;
					UniTask val2 = _003CgridItem_003E5__2.CreateByResourceIdAsync("UiItem_HonamiStoryGrid", honamiStoryBackpackPanel.GetItem(4));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetHonamiStoryGridItem_003Ed__50>(ref val, ref this);
						return;
					}
					goto IL_0133;
				}
				HashSet<HonamiStoryGridItemBase>.Enumerator enumerator = honamiStoryBackpackPanel.BackpackItemPool.GetEnumerator();
				enumerator.MoveNext();
				HonamiStoryGridItemBase current = enumerator.Current;
				honamiStoryBackpackPanel.BackpackItemPool.Remove(current);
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
	private struct _003CInit_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

		public HonamiStoryBackpackData backpackData;

		private bool _003CisInventory_003E5__2;

		private int _003CcontentHeight_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
						goto IL_037b;
					}
					honamiStoryBackpackPanel.BackpackData = backpackData;
					_003CisInventory_003E5__2 = backpackData.BackpackType == EHonamiStoryBackpackType.Inventory;
					if (backpackData.GetOverflowCapacity() <= 0)
					{
						goto IL_011e;
					}
					honamiStoryBackpackPanel.OverflowBottomItem = new UiPanelBase();
					val2 = honamiStoryBackpackPanel.OverflowBottomItem.CreateThenShowByResourceIdAsync("UiItem_GridStateOverflow", honamiStoryBackpackPanel.ContentItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__29>(ref val, ref this);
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
				int position = honamiStoryBackpackPanel.BackpackData.GetCapacity() + honamiStoryBackpackPanel.BackpackData.GetOverflowCapacity();
				honamiStoryBackpackPanel.SetItemOffset(honamiStoryBackpackPanel.OverflowBottomItem.GetRootItem(), position);
				UiPanelBase? overflowBottomItem = honamiStoryBackpackPanel.OverflowBottomItem;
				if (overflowBottomItem != null)
				{
					overflowBottomItem.GetRootItem().SetAsLastHierarchy();
				}
				honamiStoryBackpackPanel.OverflowBottomItem?.SetUiActive(visibility: false);
				goto IL_011e;
				IL_011e:
				float num2 = ((honamiStoryBackpackPanel.OverflowBottomItem != null) ? honamiStoryBackpackPanel.OverflowBottomItem.GetRootItem().GetHeight() : 0f);
				_003CcontentHeight_003E5__3 = backpackData.GetHeightCount(_003CisInventory_003E5__2) * backpackData.GetCellHeight() + backpackData.GetCellVerticalInterval() * backpackData.GetHeightCount(_003CisInventory_003E5__2);
				int num3 = backpackData.GetWidthCount() * backpackData.GetCellWidth() + backpackData.GetCellHorizontalInterval() * backpackData.GetWidthCount();
				honamiStoryBackpackPanel.ContentItem.SetHeight((float)_003CcontentHeight_003E5__3 + num2 + 6f);
				honamiStoryBackpackPanel.ContentItem.SetStretchTop(6f);
				UUIItem? item = honamiStoryBackpackPanel.GetItem(15);
				if (item != null)
				{
					item.SetStretchBottom(num2 + 6f);
				}
				honamiStoryBackpackPanel.ContentItem.SetWidth((float)num3);
				if (backpackData.BackpackType == EHonamiStoryBackpackType.PickUpBox)
				{
					float stretchBottom = honamiStoryBackpackPanel.RootItem.GetStretchBottom();
					float height = honamiStoryBackpackPanel.GetItem(11).GetHeight();
					honamiStoryBackpackPanel.RootItem.SetStretchBottom(stretchBottom - height);
				}
				UUIItem? item2 = honamiStoryBackpackPanel.GetItem(14);
				float num4 = ((item2 != null) ? item2.GetHeight() : 0f);
				float num5 = (float)_003CcontentHeight_003E5__3 + num2 + 112f;
				if (num5 < num4)
				{
					UUIItem? item3 = honamiStoryBackpackPanel.GetItem(14);
					if (item3 != null)
					{
						item3.SetStretchBottom(num4 - num5);
					}
				}
				((ULGUIBehaviour)honamiStoryBackpackPanel.ScrollView).RootUIComp.Get().SetWidth((float)num3);
				if (honamiStoryBackpackPanel.IsShowOrShowing && backpackData.GetOverflowCapacity() > 0)
				{
					FVector2D val3 = new FVector2D();
					honamiStoryBackpackPanel.ScrollView.ScrollToBottom(ref val3, honamiStoryBackpackPanel.ContentItem, false);
				}
				List<UniTask> list = new List<UniTask>
				{
					honamiStoryBackpackPanel.InitBottomButton(),
					honamiStoryBackpackPanel.UpdateViewportItems()
				};
				honamiStoryBackpackPanel.TitlePanel = new HonamiStoryBackpackTitleItem(backpackData.BackpackType);
				list.Add(honamiStoryBackpackPanel.TitlePanel.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackPanel.GetItem(0)).GetOwner()));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__29>(ref val, ref this);
					return;
				}
				goto IL_037b;
				IL_037b:
				val.GetResult();
				float height2 = ((ULGUIBehaviour)honamiStoryBackpackPanel.ScrollView).RootUIComp.Get().GetHeight();
				((UUIScrollViewComponent)honamiStoryBackpackPanel.ScrollView).SetCanScroll(height2 <= (float)_003CcontentHeight_003E5__3);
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
	private struct _003CInitBottomButton_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

		private bool _003CactivityOpen_003E5__2;

		private bool _003CinDungeon_003E5__3;

		private bool _003CneedSellBtn_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
				bool flag = honamiStoryBackpackPanel.GetBackpackType() == 2;
				UUIItem? item = honamiStoryBackpackPanel.GetItem(11);
				if (item != null)
				{
					item.SetUIActive(!flag);
				}
				List<UniTask> list = new List<UniTask>();
				if (!flag)
				{
					_003CactivityOpen_003E5__2 = HonamiStoryModel.Instance.GetActivityData(needErrorLog: false)?.GetPreGuideQuestFinishState() ?? false;
					_003CinDungeon_003E5__3 = HonamiStoryUtil.CheckInHonamiStoryDungeon();
					_003CneedSellBtn_003E5__4 = !_003CinDungeon_003E5__3 & _003CactivityOpen_003E5__2;
					UUIItem? item2 = honamiStoryBackpackPanel.GetItem(8);
					if (item2 != null)
					{
						item2.SetUIActive(_003CneedSellBtn_003E5__4);
					}
					honamiStoryBackpackPanel.ButtonRight = new ButtonItem();
					honamiStoryBackpackPanel.ButtonRight.SetFunction(honamiStoryBackpackPanel.OnClickRight);
					list.Add(honamiStoryBackpackPanel.ButtonRight.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackPanel.GetItem(9)).GetOwner()));
					honamiStoryBackpackPanel.CurrentValueItem = new HonamiStoryBackpackValueCountItem();
					list.Add(honamiStoryBackpackPanel.CurrentValueItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackPanel.GetItem(10)).GetOwner()));
					if (_003CneedSellBtn_003E5__4)
					{
						honamiStoryBackpackPanel.ButtonSell = new ButtonItem();
						honamiStoryBackpackPanel.ButtonSell.SetFunction(honamiStoryBackpackPanel.OnClickQuickSell);
						list.Add(honamiStoryBackpackPanel.ButtonSell.CreateThenShowByActorAsync(((UActorComponent)honamiStoryBackpackPanel.GetItem(8)).GetOwner()));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBottomButton_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_01ac;
				}
				goto end_IL_000e;
				IL_01ac:
				val.GetResult();
				honamiStoryBackpackPanel.ButtonRight.SetLocalTextNew("HonamiStory_BackpackSort");
				if (_003CneedSellBtn_003E5__4)
				{
					honamiStoryBackpackPanel.ButtonSell.SetLocalTextNew("HonamiStory_QuickSell");
				}
				honamiStoryBackpackPanel.CurrentValueItem.SetVisible(_003CinDungeon_003E5__3 & _003CactivityOpen_003E5__2);
				HonamiStoryModel.Instance.GetBackpackLogic().RegisterValuePanel(honamiStoryBackpackPanel.CurrentValueItem);
				if (_003CinDungeon_003E5__3 && honamiStoryBackpackPanel.GetBackpackType() == 1)
				{
					honamiStoryBackpackPanel.CurrentValueItem?.RefreshInGame();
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
	private struct _003CRecycleChangeGridItem_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
				if (honamiStoryBackpackPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
				{
					HonamiStoryItemDataBase data = value.GetData();
					if (data == null)
					{
						UniTask val3 = honamiStoryBackpackPanel.RecycleEmptyGridItem(position);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRecycleChangeGridItem_003Ed__41>(ref val, ref this);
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
							honamiStoryBackpackPanel.BackpackItemMap.Remove(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					honamiStoryBackpackPanel.BackpackItemPool.Add(value);
					val2 = value.HideAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRecycleChangeGridItem_003Ed__41>(ref val2, ref this);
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
	private struct _003CRecycleEmptyGridItem_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
				if (honamiStoryBackpackPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
				{
					if (value.GetData() == null)
					{
						honamiStoryBackpackPanel.BackpackItemPool.Add(value);
						honamiStoryBackpackPanel.BackpackItemMap.Remove(position);
						val = value.HideAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRecycleEmptyGridItem_003Ed__42>(ref val, ref this);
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
	private struct _003CRecycleGridItem_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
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
				if (honamiStoryBackpackPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
				{
					HonamiStoryItemDataBase data = value.GetData();
					if (data == null)
					{
						UniTask val3 = honamiStoryBackpackPanel.RecycleEmptyGridItem(position);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRecycleGridItem_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
					if (!honamiStoryBackpackPanel.CheckItemInViewport(value))
					{
						List<int>.Enumerator enumerator = data.GetGridFillPositionList().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								honamiStoryBackpackPanel.BackpackItemMap.Remove(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						honamiStoryBackpackPanel.BackpackItemPool.Add(value);
						val2 = value.HideAsync().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRecycleGridItem_003Ed__40>(ref val2, ref this);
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
	private struct _003CRefreshBackpackContextUpdate_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBagUpdateContext updateContext;

		public HonamiStoryBackpackPanel _003C_003E4__this;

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
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				IEnumerator<HonamiStoryBagUpdateInfo> enumerator;
				switch (num)
				{
				default:
					if (updateContext.BackPackConfigId == honamiStoryBackpackPanel.BackpackData.BackpackId)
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
									if (honamiStoryBackpackPanel.BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) && value != null)
									{
										_003CpromiseList_003E5__2.Add(honamiStoryBackpackPanel.RecycleChangeGridItem(position));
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
								HonamiStoryItemDataBase itemDataByInstanceId = honamiStoryBackpackPanel.BackpackData.GetItemDataByInstanceId(current2.ItemIncrId);
								if (itemDataByInstanceId != null)
								{
									List<int>.Enumerator enumerator2 = itemDataByInstanceId.GetGridFillPositionList().GetEnumerator();
									try
									{
										while (enumerator2.MoveNext())
										{
											int current3 = enumerator2.Current;
											_003CpromiseList_003E5__2.Add(honamiStoryBackpackPanel.RecycleChangeGridItem(current3));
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackContextUpdate_003Ed__43>(ref val, ref this);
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
								if (honamiStoryBackpackPanel.BackpackData.GetItemDataByPosition(position2) != null)
								{
									_003CpromiseList_003E5__2.Add(honamiStoryBackpackPanel.CreateHonamiStoryGridItem(position2));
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackContextUpdate_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_02d5;
					IL_02d5:
					val.GetResult();
					val2 = honamiStoryBackpackPanel.FillEmptyGridInViewport();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackContextUpdate_003Ed__43>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				if (Info.Instance.IsInGamepad())
				{
					HonamiStoryModel.Instance.GetGamepadLogic().Reset();
				}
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
	private struct _003CUpdateViewportItems_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

		private int _003ClastStart_003E5__2;

		private int _003ClastEnd_003E5__3;

		private int _003CcurStart_003E5__4;

		private int _003CcurEnd_003E5__5;

		private int _003CcurCapacity_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_041c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0429: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0356: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0372: Unknown result type (might be due to invalid IL or missing references)
			//IL_047c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				List<UniTask> list2;
				List<UniTask> list3;
				HashSet<int>.Enumerator enumerator;
				switch (num)
				{
				default:
				{
					float anchorOffsetY = honamiStoryBackpackPanel.ContentItem.GetAnchorOffsetY();
					int num2 = honamiStoryBackpackPanel.BackpackData.GetCellHeight() + honamiStoryBackpackPanel.BackpackData.GetCellVerticalInterval();
					int widthCount = honamiStoryBackpackPanel.BackpackData.GetWidthCount();
					bool needOverflow = honamiStoryBackpackPanel.BackpackData.BackpackType == EHonamiStoryBackpackType.Inventory;
					int heightCount = honamiStoryBackpackPanel.BackpackData.GetHeightCount(needOverflow);
					int val2 = (int)Math.Floor(anchorOffsetY / (float)num2);
					int num3 = (int)Math.Ceiling(honamiStoryBackpackPanel.ViewportHeight / (float)num2) + 2;
					int num4 = Math.Max(0, val2);
					int num5 = Math.Min(heightCount - 1, num4 + num3 - 1);
					honamiStoryBackpackPanel.CurViewportStartPosition = num4 * widthCount;
					honamiStoryBackpackPanel.CurViewportEndPosition = (num5 + 1) * widthCount - 1;
					int overflowCapacity = honamiStoryBackpackPanel.BackpackData.GetOverflowCapacity();
					bool bottomItemEnable = heightCount - 1 <= num4 + num3 - 1 && overflowCapacity > 0;
					honamiStoryBackpackPanel.SetBottomItemEnable(bottomItemEnable);
					if (honamiStoryBackpackPanel.LastViewportStartPosition != honamiStoryBackpackPanel.CurViewportStartPosition || honamiStoryBackpackPanel.LastViewportEndPosition != honamiStoryBackpackPanel.CurViewportEndPosition)
					{
						_003ClastStart_003E5__2 = honamiStoryBackpackPanel.LastViewportStartPosition;
						_003ClastEnd_003E5__3 = honamiStoryBackpackPanel.LastViewportEndPosition;
						_003CcurStart_003E5__4 = honamiStoryBackpackPanel.CurViewportStartPosition;
						_003CcurEnd_003E5__5 = honamiStoryBackpackPanel.CurViewportEndPosition;
						_003CcurCapacity_003E5__6 = honamiStoryBackpackPanel.BackpackData.GetCapacity() + honamiStoryBackpackPanel.BackpackData.GetOverflowCapacity();
						honamiStoryBackpackPanel.LastViewportStartPosition = honamiStoryBackpackPanel.CurViewportStartPosition;
						honamiStoryBackpackPanel.LastViewportEndPosition = honamiStoryBackpackPanel.CurViewportEndPosition;
						List<UniTask> list = new List<UniTask>();
						if (_003ClastStart_003E5__2 != -1 && _003ClastEnd_003E5__3 != -1)
						{
							if (_003CcurStart_003E5__4 > _003ClastStart_003E5__2)
							{
								for (int i = _003ClastStart_003E5__2; i < _003CcurStart_003E5__4; i++)
								{
									list.Add(honamiStoryBackpackPanel.RecycleGridItem(i));
								}
							}
							if (_003CcurEnd_003E5__5 < _003ClastEnd_003E5__3)
							{
								for (int j = _003CcurEnd_003E5__5 + 1; j <= _003ClastEnd_003E5__3; j++)
								{
									list.Add(honamiStoryBackpackPanel.RecycleGridItem(j));
								}
							}
							val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewportItems_003Ed__31>(ref val, ref this);
								return;
							}
							goto IL_0263;
						}
						for (int k = _003CcurStart_003E5__4; k < _003CcurEnd_003E5__5; k++)
						{
							list.Add(honamiStoryBackpackPanel.RecycleGridItem(k));
						}
						val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewportItems_003Ed__31>(ref val, ref this);
							return;
						}
						goto IL_0438;
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0263;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a7;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0438;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0438:
					val.GetResult();
					list2 = new List<UniTask>();
					enumerator = honamiStoryBackpackPanel.GetAvailableGrid(_003CcurStart_003E5__4, Math.Min(_003CcurEnd_003E5__5, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list2.Add(honamiStoryBackpackPanel.CreateHonamiStoryGridItem(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewportItems_003Ed__31>(ref val, ref this);
						return;
					}
					break;
					IL_03a7:
					val.GetResult();
					goto end_IL_000e;
					IL_0263:
					val.GetResult();
					list3 = new List<UniTask>();
					if (_003CcurStart_003E5__4 < _003ClastStart_003E5__2)
					{
						enumerator = honamiStoryBackpackPanel.GetAvailableGrid(_003CcurStart_003E5__4, Math.Min(_003ClastStart_003E5__2 - 1, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current2 = enumerator.Current;
								list3.Add(honamiStoryBackpackPanel.CreateHonamiStoryGridItem(current2));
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
						enumerator = honamiStoryBackpackPanel.GetAvailableGrid(_003ClastEnd_003E5__3 + 1, Math.Min(_003CcurEnd_003E5__5, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current3 = enumerator.Current;
								list3.Add(honamiStoryBackpackPanel.CreateHonamiStoryGridItem(current3));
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
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)list3);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewportItems_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_03a7;
				}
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
	private struct _003CUpdateWhenOverflowChange_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryBackpackPanel _003C_003E4__this;

		private int _003ClastStart_003E5__2;

		private int _003ClastEnd_003E5__3;

		private int _003CcurStart_003E5__4;

		private int _003CcurEnd_003E5__5;

		private int _003CcurCapacity_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0386: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackPanel honamiStoryBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029c;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03dd;
				}
				HonamiStoryBackpackData backpackData = honamiStoryBackpackPanel.BackpackData;
				bool needOverflow = honamiStoryBackpackPanel.BackpackData.BackpackType == EHonamiStoryBackpackType.Inventory;
				int num2 = backpackData.GetHeightCount(needOverflow) * backpackData.GetCellHeight() + backpackData.GetCellVerticalInterval() * (backpackData.GetHeightCount(needOverflow) - 1);
				float height = ((ULGUIBehaviour)honamiStoryBackpackPanel.ScrollView).RootUIComp.Get().GetHeight();
				((UUIScrollViewComponent)honamiStoryBackpackPanel.ScrollView).SetCanScroll(height <= (float)num2);
				float num3 = ((backpackData.GetOverflowCapacity() > 0) ? honamiStoryBackpackPanel.OverflowBottomItem.GetRootItem().GetHeight() : 0f);
				honamiStoryBackpackPanel.ContentItem.SetHeight((float)num2 + num3);
				UUIItem? item = honamiStoryBackpackPanel.GetItem(15);
				if (item != null)
				{
					item.SetStretchBottom(num3);
				}
				float anchorOffsetY = honamiStoryBackpackPanel.ContentItem.GetAnchorOffsetY();
				int num4 = backpackData.GetCellHeight() + backpackData.GetCellVerticalInterval();
				int widthCount = backpackData.GetWidthCount();
				int heightCount = backpackData.GetHeightCount(needOverflow);
				int val2 = (int)Math.Floor(anchorOffsetY / (float)num4);
				int num5 = (int)Math.Ceiling(honamiStoryBackpackPanel.ViewportHeight / (float)num4) + 2;
				int num6 = Math.Max(0, val2);
				int num7 = Math.Min(heightCount - 1, num6 + num5 - 1);
				honamiStoryBackpackPanel.CurViewportStartPosition = num6 * widthCount;
				honamiStoryBackpackPanel.CurViewportEndPosition = (num7 + 1) * widthCount - 1;
				_003ClastStart_003E5__2 = honamiStoryBackpackPanel.LastViewportStartPosition;
				_003ClastEnd_003E5__3 = honamiStoryBackpackPanel.LastViewportEndPosition;
				_003CcurStart_003E5__4 = honamiStoryBackpackPanel.CurViewportStartPosition;
				_003CcurEnd_003E5__5 = honamiStoryBackpackPanel.CurViewportEndPosition;
				UniTask val3;
				if (honamiStoryBackpackPanel.LastViewportStartPosition != honamiStoryBackpackPanel.CurViewportStartPosition || honamiStoryBackpackPanel.LastViewportEndPosition != honamiStoryBackpackPanel.CurViewportEndPosition)
				{
					honamiStoryBackpackPanel.LastViewportStartPosition = honamiStoryBackpackPanel.CurViewportStartPosition;
					honamiStoryBackpackPanel.LastViewportEndPosition = honamiStoryBackpackPanel.CurViewportEndPosition;
					_003CcurCapacity_003E5__6 = backpackData.GetCapacity() + backpackData.GetOverflowCapacity();
					List<UniTask> list = new List<UniTask>();
					if (_003CcurStart_003E5__4 > _003ClastStart_003E5__2)
					{
						for (int i = _003ClastStart_003E5__2; i < _003CcurStart_003E5__4; i++)
						{
							list.Add(honamiStoryBackpackPanel.RecycleGridItem(i));
						}
					}
					if (_003CcurEnd_003E5__5 < _003ClastEnd_003E5__3)
					{
						for (int j = _003CcurEnd_003E5__5 + 1; j <= _003ClastEnd_003E5__3; j++)
						{
							list.Add(honamiStoryBackpackPanel.RecycleGridItem(j));
						}
					}
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateWhenOverflowChange_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_029c;
				}
				goto end_IL_000e;
				IL_029c:
				val.GetResult();
				List<UniTask> list2 = new List<UniTask>();
				if (_003CcurStart_003E5__4 < _003ClastStart_003E5__2)
				{
					HashSet<int>.Enumerator enumerator = honamiStoryBackpackPanel.GetAvailableGrid(_003CcurStart_003E5__4, Math.Min(_003ClastStart_003E5__2 - 1, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list2.Add(honamiStoryBackpackPanel.CreateHonamiStoryGridItem(current));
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
					HashSet<int>.Enumerator enumerator = honamiStoryBackpackPanel.GetAvailableGrid(_003ClastEnd_003E5__3 + 1, Math.Min(_003CcurEnd_003E5__5, _003CcurCapacity_003E5__6 - 1)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							list2.Add(honamiStoryBackpackPanel.CreateHonamiStoryGridItem(current2));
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
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateWhenOverflowChange_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_03dd;
				IL_03dd:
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

	private const int CONTENT_SMALL_OFFSET = 112;

	private const int CONTENT_FOR_SAFE = 6;

	private HonamiStoryBackpackData BackpackData;

	private UUIScrollViewWithScrollbarComponent ScrollView;

	private UUIItem ViewportItem;

	private UUIItem ContentItem;

	private readonly Dictionary<int, HonamiStoryGridItemBase?> BackpackItemMap = new Dictionary<int, HonamiStoryGridItemBase>();

	private readonly HashSet<HonamiStoryGridItemBase> BackpackItemPool = new HashSet<HonamiStoryGridItemBase>();

	private IHonamiStoryDragItemHoverInfo? DragItemHoverInfo;

	private int HoverPosition = -1;

	private float ViewportHeight;

	private int LastViewportStartPosition = -1;

	private int LastViewportEndPosition = -1;

	private int CurViewportStartPosition = -1;

	private int CurViewportEndPosition = -1;

	private ButtonItem? ButtonSell;

	private ButtonItem? ButtonRight;

	private HonamiStoryBackpackValueCountItem? CurrentValueItem;

	private HonamiStoryBackpackTitleItem? TitlePanel;

	private bool IsScrollUp;

	private int ScrollSpeed = 10;

	private int CurMaskingItemIncId = -1;

	private readonly HashSet<int> GridCreateAsyncLock = new HashSet<int>();

	private UiPanelBase? OverflowBottomItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ScrollSpeed = HonamiStoryConfig.Instance.GetScrollingSpeed();
		ScrollView = GetScrollViewWithScrollbar(2);
		ViewportItem = GetItem(3);
		ViewportHeight = ViewportItem.GetHeight();
		ContentItem = GetItem(4);
		((UUIItem)GetSprite(5)).SetUIActive(false);
		((UUIItem)GetSprite(5)).SetHierarchyIndex(99);
		((UUIItem)GetSprite(6)).SetUIActive(false);
		((UUIItem)GetSprite(6)).SetHierarchyIndex(100);
		RefreshScrollMoveState(null);
	}

	protected override void OnBeforeShow()
	{
		AddEventListener();
	}

	private void AddEventListener()
	{
		((UUIScrollViewComponent)ScrollView).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
		EventSystem.Instance.Add<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
		EventSystem.Instance.Add(EEventName.OnHonamiStorySortSuccess, (Action)OnSortSuccess);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__29))]
	public UniTask Init(HonamiStoryBackpackData backpackData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.backpackData = backpackData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBottomButton_003Ed__30))]
	private UniTask InitBottomButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBottomButton_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBottomButton_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateViewportItems_003Ed__31))]
	private UniTask UpdateViewportItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateViewportItems_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateViewportItems_003Ed__31>(ref obj);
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

	[AsyncStateMachine(typeof(_003CUpdateWhenOverflowChange_003Ed__33))]
	private UniTask UpdateWhenOverflowChange(int changeNum)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateWhenOverflowChange_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateWhenOverflowChange_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMask(HonamiStoryItemDataBase? itemData)
	{
		if (itemData == null)
		{
			((UUIItem)GetSprite(5)).SetUIActive(false);
			return;
		}
		UUISprite sprite = GetSprite(5);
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
			((UUIItem)GetSprite(6)).SetUIActive(false);
			return;
		}
		UUISprite sprite = GetSprite(6);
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

	[AsyncStateMachine(typeof(_003CCreateHonamiStoryGridItem_003Ed__36))]
	private UniTask CreateHonamiStoryGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHonamiStoryGridItem_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHonamiStoryGridItem_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateEmptyGridItem_003Ed__37))]
	private UniTask CreateEmptyGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateEmptyGridItem_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateEmptyGridItem_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetItemOffset(UUIItem item, int position)
	{
		int num = position / BackpackData.GetWidthCount();
		int num2 = position % BackpackData.GetWidthCount();
		int num3 = num2 * BackpackData.GetCellWidth() + (num2 + 1) * BackpackData.GetCellHorizontalInterval();
		int num4 = -num * BackpackData.GetCellHeight() - (num + 1) * BackpackData.GetCellVerticalInterval();
		item.SetAnchorOffsetX((float)num3);
		item.SetAnchorOffsetY((float)num4);
	}

	[AsyncStateMachine(typeof(_003CFillBackpackItemMap_003Ed__39))]
	private UniTask FillBackpackItemMap(HonamiStoryItemDataBase itemData, HonamiStoryGridItemBase item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CFillBackpackItemMap_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFillBackpackItemMap_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRecycleGridItem_003Ed__40))]
	private UniTask RecycleGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRecycleGridItem_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecycleGridItem_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRecycleChangeGridItem_003Ed__41))]
	private UniTask RecycleChangeGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRecycleChangeGridItem_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecycleChangeGridItem_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRecycleEmptyGridItem_003Ed__42))]
	private UniTask RecycleEmptyGridItem(int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRecycleEmptyGridItem_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRecycleEmptyGridItem_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshBackpackContextUpdate_003Ed__43))]
	private UniTask RefreshBackpackContextUpdate(HonamiStoryBagUpdateContext updateContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBackpackContextUpdate_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.updateContext = updateContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBackpackContextUpdate_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFillEmptyGridInViewport_003Ed__44))]
	private UniTask FillEmptyGridInViewport()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFillEmptyGridInViewport_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFillEmptyGridInViewport_003Ed__44>(ref obj);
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
		((FScriptDelegate)((UUIScrollViewComponent)ScrollView).OnScrollValueChange).Unbind();
		EventSystem.Instance.Remove<HonamiStoryBagUpdateContext>(EEventName.OnHonamiStoryBackpackUpdate, OnHonamiStoryBackpackUpdate);
		EventSystem.Instance.Remove(EEventName.OnHonamiStorySortSuccess, (Action)OnSortSuccess);
	}

	[AsyncStateMachine(typeof(_003CGetHonamiStoryGridItem_003Ed__50))]
	private UniTask<HonamiStoryGridItemBase> GetHonamiStoryGridItem(bool needItem = false, HonamiStoryItemDataBase? itemData = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGetHonamiStoryGridItem_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HonamiStoryGridItemBase>.Create();
		obj._003C_003E4__this = this;
		obj.needItem = needItem;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetHonamiStoryGridItem_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnScrollValueChange(FVector2D inVector)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryModel.Instance.GetInteractController().RefreshSelectedUiItem();
		UpdateViewportItems();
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
		CurMaskingItemIncId = item.GetData()?.GetIncId() ?? (-1);
		RefreshMask(item.GetData());
		RefreshScrollMoveState(null);
		return base.OnDragBegin(eventData, item);
	}

	public override bool OnDrag(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		if (CurMaskingItemIncId == (item.GetData()?.GetIncId() ?? (-1)))
		{
			RefreshMask(item.GetData());
		}
		else
		{
			RefreshMask(null);
		}
		return base.OnDrag(eventData, item);
	}

	public override void OnDragEnd(ULGUIPointerEventData? eventData, HonamiStoryGridItemBase item)
	{
		CurMaskingItemIncId = -1;
		RefreshMask(null);
		base.OnDragEnd(eventData, item);
		RefreshScrollMoveState(null);
	}

	public int GetDragItemPositionInContent(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = ContentItem.GetUIWorldPosition();
		float num = uIWorldPosition.X - ContentItem.GetWidth() / 2f;
		float num2 = num + ContentItem.GetWidth();
		float num3 = uIWorldPosition.Z - ContentItem.GetHeight() / 2f;
		float num4 = num3 + ContentItem.GetHeight();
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = ViewportItem.GetUIWorldPosition();
		float num = uIWorldPosition.X - ViewportItem.GetWidth() / 2f;
		float num2 = num + ViewportItem.GetWidth();
		float num3 = uIWorldPosition.Z - ViewportItem.GetHeight() / 2f;
		float num4 = num3 + ViewportItem.GetHeight();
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
			RefreshBottomButton(state);
			RefreshAllDataItem();
			break;
		case EHonamiStoryBackpackLogicState.Sell:
			RefreshBottomButton(state);
			RefreshAllDataItem();
			break;
		case EHonamiStoryBackpackLogicState.Dragging:
		case EHonamiStoryBackpackLogicState.DraggingPlugins:
			RefreshBottomButton(state);
			break;
		default:
			_ = 3;
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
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

	private void OnHonamiStoryBackpackUpdate(HonamiStoryBagUpdateContext updateContext)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (updateContext.BackPackConfigId != BackpackData.BackpackId)
		{
			return;
		}
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.HonamiStoryBackpackView, show: true);
		UniTaskExtensions.ContinueWith(RefreshBackpackContextUpdate(updateContext), (Action)(() =>
		{
			TitlePanel?.Refresh();
			if (HonamiStoryUtil.CheckInHonamiStoryDungeon() && GetBackpackType() == 1)
			{
				CurrentValueItem?.RefreshInGame();
			}
			UiLayer.Instance.SetShowMaskLayer(EUiViewName.HonamiStoryBackpackView, show: false);
			foreach (HonamiStoryGridItemBase updateContextEffectGridItem in GetUpdateContextEffectGridItems(updateContext))
			{
				updateContextEffectGridItem.PlayPosChangeSweepAnimation();
			}
		}));
	}

	private void OnSortSuccess()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((UUIScrollViewComponent)ScrollView).StopMovement();
		FVector2D val = new FVector2D();
		ScrollView.ScrollToTop(ref val, ContentItem, true);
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

	protected void RefreshBottomButton(EHonamiStoryBackpackLogicState state)
	{
		if (GetBackpackType() != 2)
		{
			switch (state)
			{
			case EHonamiStoryBackpackLogicState.Normal:
			case EHonamiStoryBackpackLogicState.Sell:
			{
				bool flag = state == EHonamiStoryBackpackLogicState.Normal;
				string textId = (flag ? "HonamiStory_BackpackSort" : "HonamiStory_ClickSell");
				ButtonRight?.SetLocalTextNew(textId);
				ButtonSell?.SetUiActive(flag);
				bool flag2 = HonamiStoryUtil.CheckInHonamiStoryDungeon();
				CurrentValueItem.SetVisible(!flag | flag2);
				SetButtonAlpha(isEnable: true);
				break;
			}
			case EHonamiStoryBackpackLogicState.Dragging:
			case EHonamiStoryBackpackLogicState.DraggingPlugins:
				SetButtonAlpha(isEnable: false);
				break;
			}
		}
	}

	protected void SetButtonAlpha(bool isEnable)
	{
		ButtonRight?.SetEnableClick(isEnable);
		ButtonSell?.SetEnableClick(isEnable);
		float alpha = (isEnable ? 1f : 0.4f);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetAlpha(alpha);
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

	protected void RefreshScrollMoveState(ULGUIPointerEventData? eventData)
	{
		if (eventData == null)
		{
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		float stretchTop = ContentItem.GetStretchTop();
		bool flag = HonamiStoryUtil.CheckEventDataInItemViewport(eventData, GetItem(12), needOffset: true) && stretchTop < 0f;
		float stretchBottom = ContentItem.GetStretchBottom();
		bool flag2 = HonamiStoryUtil.CheckEventDataInItemViewport(eventData, GetItem(13), needOffset: true) && stretchBottom < 0f;
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		UUIItem? item4 = GetItem(13);
		if (item4 != null)
		{
			item4.SetUIActive(flag2);
		}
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
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else if (!IsScrollUp && stretchBottom >= 0f)
		{
			UUIItem? item2 = GetItem(13);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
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
		EComponent name = (isUp ? EComponent.PanelGoTop : EComponent.PanelGoDown);
		UUIItem? item = GetItem((int)name);
		FVector offsetVector = HonamiStoryUtil.GetOffsetVector(eventData.GetWorldPointInPlane());
		FVector uIWorldPosition = item.GetUIWorldPosition();
		if (isUp)
		{
			return (!(offsetVector.Z > uIWorldPosition.Z)) ? 1 : 2;
		}
		return (offsetVector.Z > uIWorldPosition.Z) ? 1 : 2;
	}

	protected void SetBottomItemEnable(bool value)
	{
		OverflowBottomItem?.SetUiActive(value);
		if (value && OverflowBottomItem != null)
		{
			int position = BackpackData.GetCapacity() + BackpackData.GetOverflowCapacity();
			SetItemOffset(OverflowBottomItem.GetRootItem(), position);
			UiPanelBase? overflowBottomItem = OverflowBottomItem;
			if (overflowBottomItem != null)
			{
				overflowBottomItem.GetRootItem().SetAsLastHierarchy();
			}
		}
	}

	private void OnClickQuickSell(int _)
	{
		HonamiStoryBackpackLogicController backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
		switch (HonamiStoryModel.Instance.GetBackpackLogicState())
		{
		case EHonamiStoryBackpackLogicState.Normal:
			backpackLogic?.SetLogicState(EHonamiStoryBackpackLogicState.Sell);
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
			backpackLogic?.CloseTips();
			break;
		}
	}

	private void OnClickRight(int _)
	{
		HonamiStoryBackpackLogicController backpackLogic = HonamiStoryModel.Instance.GetBackpackLogic();
		switch (backpackLogic.GetLogicState())
		{
		case EHonamiStoryBackpackLogicState.Normal:
			HonamiStoryModel.Instance.SortBackpack();
			break;
		case EHonamiStoryBackpackLogicState.Sell:
			backpackLogic.DoSell();
			break;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
			backpackLogic?.CloseTips();
			break;
		}
	}

	public override List<HonamiStoryGridItemBase> GetCurrentGridListGamepad()
	{
		List<HonamiStoryGridItemBase> list = new List<HonamiStoryGridItemBase>();
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, HonamiStoryGridItemBase> item in BackpackItemMap)
		{
			list2.Add(item.Key);
		}
		list2.Sort((int a, int b) => a - b);
		foreach (int item2 in list2)
		{
			if (BackpackItemMap.TryGetValue(item2, out HonamiStoryGridItemBase value) && value != null)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public override bool CheckPositionValidGamepad(int position)
	{
		return CheckPositionInViewport(position);
	}

	public override void OnScrollToTopOrBottomGamepad(bool toTop)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (toTop)
		{
			FVector2D val = new FVector2D();
			ScrollView.ScrollToTop(ref val, ContentItem, false);
		}
		else
		{
			FVector2D val2 = new FVector2D();
			ScrollView.ScrollToBottom(ref val2, ContentItem, false);
		}
	}

	public override void OnScrollValueChangedGamepad(bool isUp)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		FTransform relativeTransform = ((USceneComponent)ContentItem).GetRelativeTransform();
		FVector location = relativeTransform.GetLocation();
		int num = (isUp ? (-ScrollSpeed) : ScrollSpeed) * 15;
		float num2 = Math.Max(0f, location.Y + (float)num);
		((UUIScrollViewComponent)ScrollView).SetScrollValue(new FVector2D(0f, num2));
	}

	public override void OnHoverGamepad(HonamiStoryGridItemBase targetItem, int position, HonamiStoryInteractOperateAgent operateAgent)
	{
		if (position != -1 && HoverPosition != position && operateAgent.OperateData != null)
		{
			DragItemHoverInfo = GetDragItemHoverInfo(operateAgent, position);
			HoverPosition = position;
			RefreshHoverTip(DragItemHoverInfo);
			if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) is HonamiStoryBackpackView honamiStoryBackpackView)
			{
				honamiStoryBackpackView.ShowTipsHotKeyOnly(targetItem);
			}
			if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpBackpackView) is HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView)
			{
				honamiStoryPickUpBackpackView.ShowTipsHotKeyOnly(targetItem);
			}
		}
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSameBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase itemData)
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
			hashSet.Add(itemDataByPosition.GetIncId());
			int exchangeItemPosition = GetExchangeItemPosition(DragItemHoverInfo, itemData.GetPosition(), itemDataByPosition.GetPosition(), itemData, itemDataByPosition);
			List<int> gridFillPositionByPosition = itemDataByPosition.GetGridFillPositionByPosition(exchangeItemPosition, itemDataByPosition.GetIsDragCross());
			bool flag = true;
			foreach (int item2 in gridFillPositionByPosition)
			{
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
			HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo2 = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(itemDataByPosition, exchangeItemPosition);
			val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo2);
		}
		return val;
	}

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInSendBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
	{
		HashSet<int> hashSet = new HashSet<int>(BackpackData.GetEmptyGridSet());
		foreach (int gridFillPosition in operateData.GetGridFillPositionList())
		{
			hashSet.Add(gridFillPosition);
		}
		List<int> list = new List<int>();
		List<HonamiStoryItemDataBase> list2 = new List<HonamiStoryItemDataBase>(exchangeItemSet);
		foreach (HonamiStoryItemDataBase item in list2)
		{
			if (item != null)
			{
				IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(hashSet, item, BackpackData.GetWidthCount());
				if (honamiStoryAvailablePosInfo.Position == -1)
				{
					return null;
				}
				List<int> gridFillPositionByPosition = item.GetGridFillPositionByPosition(honamiStoryAvailablePosInfo.Position, honamiStoryAvailablePosInfo.IsCross);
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

	public override HonamiStoryBagUpdateContext? GetUpdateInfoInReceiveBackpackGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateData, HashSet<HonamiStoryItemDataBase> exchangeItemSet)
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

	public override HashSet<HonamiStoryItemDataBase>? GetExchangeItemSetGamepad(HonamiStoryGridItemBase gridItem, HonamiStoryItemDataBase operateItem)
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

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "BtnSell":
		{
			UUIItem guideUiItem = GetGuideUiItem("0");
			if (guideUiItem == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		case "ToggleSelect":
		{
			UUIItem guideUiItem3 = GetGuideUiItem("1");
			if (guideUiItem3 == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem3, guideUiItem3 };
		}
		case "BtnReset":
		{
			UUIItem guideUiItem2 = GetGuideUiItem("2");
			if (guideUiItem2 == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem2, guideUiItem2 };
		}
		case "Item":
		{
			int num2 = int.Parse(configParams[1]);
			HonamiStoryItemDataBase honamiStoryItemDataBase = BackpackData.GetItemDataList()[num2];
			if (honamiStoryItemDataBase == null)
			{
				Log.Instance.Error((ELogModule)50, (ELogAuthor)96, "引导获取背包物品失败", new ReadOnlySpan<(string, object)>(("index", (object)num2)));
				return null;
			}
			int position2 = honamiStoryItemDataBase.GetPosition();
			UUIItem val2 = ((!BackpackItemMap.TryGetValue(position2, out HonamiStoryGridItemBase value2) || value2 == null) ? null : value2.GetItemGridItem()?.GetRootItem());
			if (honamiStoryItemDataBase == null)
			{
				Log.Instance.Error((ELogModule)50, (ELogAuthor)96, "引导获取背包物品GridItem失败", new ReadOnlySpan<(string, object)>(("position", (object)position2)));
				return null;
			}
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		case "Plugin":
		{
			int num = int.Parse(configParams[1]);
			foreach (HonamiStoryItemDataBase itemData in BackpackData.GetItemDataList())
			{
				if (itemData.GetItemId() == num)
				{
					int position = itemData.GetPosition();
					UUIItem val = ((!BackpackItemMap.TryGetValue(position, out HonamiStoryGridItemBase value) || value == null) ? null : value.GetItemGridItem()?.GetRootItem());
					return (val == null) ? null : new UUIItem[2] { val, val };
				}
			}
			break;
		}
		}
		return null;
	}
}
