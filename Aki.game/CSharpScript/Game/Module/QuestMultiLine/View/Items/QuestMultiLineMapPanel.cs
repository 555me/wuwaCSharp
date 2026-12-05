using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineMapPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClearComponents_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		private List<QuestMultiLineComponentItem>.Enumerator _003C_003E7__wrap1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0036;
				}
				questMultiLineMapPanel.StopComponentMoveAlongPath();
				if (questMultiLineMapPanel.ComponentItems != null)
				{
					_003C_003E7__wrap1 = questMultiLineMapPanel.ComponentItems.GetEnumerator();
					goto IL_0036;
				}
				goto end_IL_000e;
				IL_0036:
				try
				{
					if (num != 0)
					{
						goto IL_00a4;
					}
					Awaiter<bool> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
					IL_009c:
					val.GetResult();
					goto IL_00a4;
					IL_00a4:
					if (_003C_003E7__wrap1.MoveNext())
					{
						val = _003C_003E7__wrap1.Current.CloseMeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClearComponents_003Ed__34>(ref val, ref this);
							return;
						}
						goto IL_009c;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				questMultiLineMapPanel.ComponentItems = new List<QuestMultiLineComponentItem>();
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
	private struct _003CClearPathItems_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		private List<QuestMultiLinePathItem>.Enumerator _003C_003E7__wrap1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E7__wrap1 = questMultiLineMapPanel.PathItems.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0091;
					}
					Awaiter<bool> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
					IL_0089:
					val.GetResult();
					goto IL_0091;
					IL_0091:
					if (_003C_003E7__wrap1.MoveNext())
					{
						val = _003C_003E7__wrap1.Current.CloseMeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CClearPathItems_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
				questMultiLineMapPanel.PathItems = new List<QuestMultiLinePathItem>();
				questMultiLineMapPanel.PathItemMap.Clear();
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
	private struct _003CDrawComponentMovePath_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		public List<QuestMultiLineComponentData> components;

		private List<(QuestMultiLineComponentData Component, QuestMultiLinePathItem Item)> _003CcreatedMap_003E5__2;

		private Awaiter _003C_003Eu__1;

		private List<QuestMultiLineComponentData>.Enumerator _003C_003E7__wrap2;

		private QuestMultiLineComponentData _003Ccomponent_003E5__4;

		private QuestMultiLinePathItem _003CquestMultiLinePathItem_003E5__5;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				UniTask val;
				Awaiter val2;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_0090;
					}
					val = questMultiLineMapPanel.ClearPathItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDrawComponentMovePath_003Ed__37>(ref val2, ref this);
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
				_003CcreatedMap_003E5__2 = new List<(QuestMultiLineComponentData, QuestMultiLinePathItem)>();
				_003C_003E7__wrap2 = components.GetEnumerator();
				goto IL_0090;
				IL_0090:
				try
				{
					if (num != 1)
					{
						goto IL_0188;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0146;
					IL_0146:
					val2.GetResult();
					_003CquestMultiLinePathItem_003E5__5.DrawPath(_003Ccomponent_003E5__4);
					_003CcreatedMap_003E5__2.Add((_003Ccomponent_003E5__4, _003CquestMultiLinePathItem_003E5__5));
					_003CquestMultiLinePathItem_003E5__5 = null;
					_003Ccomponent_003E5__4 = null;
					goto IL_0188;
					IL_0188:
					while (_003C_003E7__wrap2.MoveNext())
					{
						_003Ccomponent_003E5__4 = _003C_003E7__wrap2.Current;
						if (_003Ccomponent_003E5__4.AnimMovePoint.Length == 0)
						{
							continue;
						}
						UUIItem val3 = LguiUtil.Instance.CopyItem(questMultiLineMapPanel.PathItem, (USceneComponent?)(object)questMultiLineMapPanel.PathItemParent);
						_003CquestMultiLinePathItem_003E5__5 = new QuestMultiLinePathItem();
						val = _003CquestMultiLinePathItem_003E5__5.CreateByActorAsync(((UActorComponent)val3).GetOwner());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDrawComponentMovePath_003Ed__37>(ref val2, ref this);
							return;
						}
						goto IL_0146;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap2 = default;
				questMultiLineMapPanel.PathItems = new List<QuestMultiLinePathItem>();
				questMultiLineMapPanel.PathItemMap.Clear();
				List<(QuestMultiLineComponentData, QuestMultiLinePathItem)>.Enumerator enumerator = _003CcreatedMap_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						(QuestMultiLineComponentData, QuestMultiLinePathItem) current = enumerator.Current;
						questMultiLineMapPanel.PathItems.Add(current.Item2);
						questMultiLineMapPanel.PathItemMap[current.Item1.Id] = current.Item2;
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
				_003CcreatedMap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcreatedMap_003E5__2 = null;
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
	private struct _003CDrawDebugPath_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		public IReadOnlyList<Vector> points;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				QuestMultiLinePathItem questMultiLinePathItem = default;
				switch (num)
				{
				default:
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					val.GetResult();
					if (points != null && points.Count >= 2)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(questMultiLineMapPanel.PathItem, (USceneComponent?)(object)questMultiLineMapPanel.PathItemParent);
						questMultiLinePathItem = new QuestMultiLinePathItem();
						UniTask val3 = questMultiLinePathItem.CreateByActorAsync(((UActorComponent)val2).GetOwner());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDrawDebugPath_003Ed__40>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					break;
				}
				val.GetResult();
				questMultiLinePathItem.DrawPathByPoints(points);
				questMultiLineMapPanel.PathItems = new List<QuestMultiLinePathItem> { questMultiLinePathItem };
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
	private struct _003CPanMapToCenterOnComponentAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		public QuestMultiLineComponentData componentData;

		public bool clampToSafeArea;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Expected Obj, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					questMultiLineMapPanel.PanMapToCenterOnComponent(componentData, clampToSafeArea);
					UniTaskCompletionSource stopPromise = new UniTaskCompletionSource();
					TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						stopPromise.TrySetResult();
					}), (float)(int)Math.Round(350.0), (Stat)null, "QuestMultiLineMapPanel.PanMapToCenterOnComponentAsync", true, 1f);
					UniTask task = stopPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPanMapToCenterOnComponentAsync_003Ed__52>(ref val, ref this);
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
	private struct _003CPlayComponentAppearAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		public QuestMultiLineComponentData componentData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				QuestMultiLineComponentItem questMultiLineComponentItem = questMultiLineMapPanel.FindComponentItem(componentData.Id);
				if (questMultiLineComponentItem != null)
				{
					IntVector2D[] animMovePoint = componentData.AnimMovePoint;
					if (animMovePoint != null && animMovePoint.Length >= 2)
					{
						Vector point = new CatmullRomCurve(animMovePoint).GetPoint(0.0);
						questMultiLineComponentItem.GetRootItem().SetAnchorOffset(new FVector2D((float)point.X, (float)point.Y));
					}
					UniTask val2 = questMultiLineComponentItem.PlayAppearAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayComponentAppearAsync_003Ed__45>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				goto end_IL_000e;
				IL_00d1:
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
	private struct _003CPlayComponentMoveAlongPathAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		public QuestMultiLineComponentData componentData;

		public float? speedUiPxPerSec;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					QuestMultiLineMapPanel questMultiLineMapPanel2 = _003C_003E4__this;
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					int componentId = componentData.Id;
					if (questMultiLineMapPanel.ComponentMoveAbortCallbackMap.TryGetValue(componentId, out Action value))
					{
						value();
					}
					bool settled = false;
					Action action = () =>
					{
						if (!settled)
						{
							settled = true;
							questMultiLineMapPanel2.ComponentMoveAbortCallbackMap.Remove(componentId);
							stopPromise.SetResult(true);
						}
					};
					questMultiLineMapPanel.ComponentMoveAbortCallbackMap[componentId] = action;
					questMultiLineMapPanel.PlayComponentMoveAlongPath(componentData, speedUiPxPerSec, action);
					val = stopPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayComponentMoveAlongPathAsync_003Ed__48>(ref val, ref this);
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
	private struct _003CPlayPathAppearAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		public QuestMultiLineComponentData componentData;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				}
				QuestMultiLineMapPanel questMultiLineMapPanel2 = _003C_003E4__this;
				if (questMultiLineMapPanel.PathItemMap.TryGetValue(componentData.Id, out QuestMultiLinePathItem value))
				{
					value.SetVisibleForAnim(visible: true);
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					int componentId = componentData.Id;
					if (questMultiLineMapPanel.PathDrawAbortCallbackMap.TryGetValue(componentId, out Action value2))
					{
						value2();
					}
					bool settled = false;
					Action action = () =>
					{
						if (!settled)
						{
							settled = true;
							questMultiLineMapPanel2.PathDrawAbortCallbackMap.Remove(componentId);
							stopPromise.SetResult(true);
						}
					};
					questMultiLineMapPanel.PathDrawAbortCallbackMap[componentId] = action;
					value.PlayDrawProgressively(componentData, null, action);
					val = stopPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayPathAppearAsync_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_0121;
				}
				goto end_IL_000e;
				IL_0121:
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
	private struct _003CRefreshComponents_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineMapPanel _003C_003E4__this;

		public List<QuestMultiLineComponentData> components;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineMapPanel questMultiLineMapPanel = _003C_003E4__this;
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
						goto IL_017e;
					}
					val2 = questMultiLineMapPanel.ClearComponents();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshComponents_003Ed__36>(ref val, ref this);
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
				questMultiLineMapPanel.Components = new List<QuestMultiLineComponentData>(components);
				questMultiLineMapPanel.Components.Sort((QuestMultiLineComponentData a, QuestMultiLineComponentData b) =>
				{
					bool flag = QuestMultiLineUtils.IsComponentClickable(a);
					int num3 = (QuestMultiLineUtils.IsComponentClickable(b) ? 1 : 0);
					return (flag ? 1 : 0) - num3;
				});
				questMultiLineMapPanel.ComponentItems = new List<QuestMultiLineComponentItem>();
				List<UniTask> list = new List<UniTask>();
				List<QuestMultiLineComponentData>.Enumerator enumerator = questMultiLineMapPanel.Components.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						_ = enumerator.Current;
						QuestMultiLineComponentItem questMultiLineComponentItem = new QuestMultiLineComponentItem();
						list.Add(questMultiLineComponentItem.CreateByResourceIdAsync(QuestMultiLineDefine.GetUiPrefab(EUiPrefab.ComponentId), questMultiLineMapPanel.GetItem(2), usePool: true));
						questMultiLineMapPanel.ComponentItems.Add(questMultiLineComponentItem);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshComponents_003Ed__36>(ref val, ref this);
					return;
				}
				goto IL_017e;
				IL_017e:
				val.GetResult();
				for (int num2 = 0; num2 < questMultiLineMapPanel.Components.Count; num2++)
				{
					questMultiLineMapPanel.ComponentItems[num2].RefreshComponent(questMultiLineMapPanel.Components[num2]);
					questMultiLineMapPanel.ComponentItems[num2].SetComponentFunction(questMultiLineMapPanel.OnClickComponent);
					questMultiLineMapPanel.ComponentItems[num2].GetRootItem().SetHierarchyIndex(num2);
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

	private List<QuestMultiLineComponentData>? Components;

	private List<QuestMultiLineComponentItem>? ComponentItems;

	private List<QuestMultiLinePathItem> PathItems = new List<QuestMultiLinePathItem>();

	private readonly Dictionary<int, QuestMultiLinePathItem> PathItemMap = new Dictionary<int, QuestMultiLinePathItem>();

	private UUIItem? PathItem;

	private UUIItem? PathItemParent;

	private Action<QuestMultiLineComponentData>? ComponentFunction;

	private readonly Dictionary<int, TimerHandle> ComponentMoveTimerHandles = new Dictionary<int, TimerHandle>();

	private readonly Dictionary<int, Action> ComponentMoveAbortCallbackMap = new Dictionary<int, Action>();

	private readonly Dictionary<int, Action> PathDrawAbortCallbackMap = new Dictionary<int, Action>();

	private QuestMultiLineMapMoveComponent? MoveComponent;

	private UUIItem? MapDraggableItem;

	private bool IsMapInputBound;

	private float LastAnchorOffsetX;

	private float LastAnchorOffsetY;

	private ULTweener? CenterTweener;

	private FLTweenVector2SetterDynamic? CenterDelegate;

	private IDragArea CenterSafeArea;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUINiagara)),
			(10, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		PathItem = GetItem(10);
		PathItem.SetUIActive(false);
		PathItemParent = GetItem(0);
		InitMapMove();
	}

	protected override void OnBeforeDestroy()
	{
		StopComponentMoveAlongPath();
		StopAllPathDraw();
		DestroyMapMove();
	}

	public void RefreshFightArea(Dictionary<int, bool> fightAreaMap)
	{
		int num = 3;
		for (int i = 0; i < 6; i++)
		{
			int name = num + i;
			UUIItem? item = GetItem(name);
			if (item != null)
			{
				item.SetUIActive(fightAreaMap.GetValueOrDefault(i + 1, defaultValue: false));
			}
		}
	}

	private void InitMapMove()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		MapDraggableItem = GetItem(0);
		if (MapDraggableItem == null)
		{
			return;
		}
		AActor owner = ((UActorComponent)MapDraggableItem).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass())) : null);
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((obj is UUIDraggableComponent) ? obj : null);
		if (val != null)
		{
			UUITexture texture = GetTexture(1);
			if (texture != null)
			{
				FVector val2 = new FVector(1f, 1f, 1f);
				((UUIItem)texture).SetUIRelativeScale3D(ref val2);
			}
			ComputeCenterBounds();
			MoveComponent = new QuestMultiLineMapMoveComponent(val);
			MoveComponent.PointerUpExtraCallBack = OnMapMoveEnd;
			RefreshMoveSpeed();
			CenterDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnCenterTweenUpdate));
			FVector2D anchorOffset = MapDraggableItem.GetAnchorOffset();
			LastAnchorOffsetX = anchorOffset.X;
			LastAnchorOffsetY = anchorOffset.Y;
		}
	}

	private void ComputeCenterBounds()
	{
		int num = Math.Max(0, ConfigCommonParamById.GetIntConfig("QuestMultiLineDragOffsetX") ?? 100);
		int num2 = Math.Max(0, ConfigCommonParamById.GetIntConfig("QuestMultiLineDragOffsetY") ?? 100);
		CenterSafeArea.MinX = -num;
		CenterSafeArea.MaxX = num;
		CenterSafeArea.MinY = -num2;
		CenterSafeArea.MaxY = num2;
	}

	public void MapShow()
	{
		if (MoveComponent != null && !IsMapInputBound)
		{
			MoveComponent.AddGamepadEvent();
			MoveComponent.AddMoveListener();
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			IsMapInputBound = true;
		}
	}

	public void OnTick(float delta)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComponent != null && MapDraggableItem != null)
		{
			MoveComponent.TickMove();
			FVector2D anchorOffset = MapDraggableItem.GetAnchorOffset();
			if (anchorOffset.X != LastAnchorOffsetX || anchorOffset.Y != LastAnchorOffsetY)
			{
				LastAnchorOffsetX = anchorOffset.X;
				LastAnchorOffsetY = anchorOffset.Y;
				RefreshAllDialogueSides();
			}
		}
	}

	public void MapHide()
	{
		if (MoveComponent != null && IsMapInputBound)
		{
			MoveComponent.RemoveGamepadEvent();
			MoveComponent.RemoveMoveListener();
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
			IsMapInputBound = false;
		}
	}

	private void RefreshMoveSpeed()
	{
		if (MoveComponent != null)
		{
			if (Info.Instance.IsInGamepad())
			{
				MoveComponent.MoveSpeed = ConfigCommonParamById.GetFloatConfig("QuestMultiLineMapMoveSpeedGamepad") ?? 1f;
			}
			else if (Info.Instance.IsInKeyBoard())
			{
				MoveComponent.MoveSpeed = ConfigCommonParamById.GetFloatConfig("QuestMultiLineMapMoveSpeedKeyboard") ?? 1f;
			}
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshMoveSpeed();
	}

	private void OnMapMoveEnd(ULGUIPointerEventData eventData)
	{
		RefreshAllDialogueSides();
	}

	private void OnCenterTweenUpdate(FVector2D value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? mapDraggableItem = MapDraggableItem;
		if (mapDraggableItem != null)
		{
			mapDraggableItem.SetAnchorOffset(value);
		}
		RefreshAllDialogueSides();
	}

	private void KillCenterTweener()
	{
		if (CenterTweener != null)
		{
			CenterTweener.Kill(false);
			CenterTweener = null;
		}
	}

	private void RefreshAllDialogueSides()
	{
		if (ComponentItems == null)
		{
			return;
		}
		foreach (QuestMultiLineComponentItem componentItem in ComponentItems)
		{
			componentItem.RefreshDialogueSide();
		}
	}

	private void DestroyMapMove()
	{
		KillCenterTweener();
		MapHide();
		MoveComponent?.Destroy();
		MoveComponent = null;
		if (CenterDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnCenterTweenUpdate));
			CenterDelegate = null;
		}
	}

	[AsyncStateMachine(typeof(_003CClearComponents_003Ed__34))]
	private UniTask ClearComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClearComponents_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearComponents_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClearPathItems_003Ed__35))]
	private UniTask ClearPathItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CClearPathItems_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClearPathItems_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshComponents_003Ed__36))]
	public UniTask RefreshComponents(List<QuestMultiLineComponentData> components)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshComponents_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.components = components;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshComponents_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDrawComponentMovePath_003Ed__37))]
	public UniTask DrawComponentMovePath(List<QuestMultiLineComponentData> components)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDrawComponentMovePath_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.components = components;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDrawComponentMovePath_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopComponentMoveAlongPath()
	{
		foreach (TimerHandle value in ComponentMoveTimerHandles.Values)
		{
			value.Remove();
		}
		ComponentMoveTimerHandles.Clear();
		foreach (Action value2 in ComponentMoveAbortCallbackMap.Values)
		{
			value2();
		}
		ComponentMoveAbortCallbackMap.Clear();
	}

	public void PlayComponentMoveAlongPath(QuestMultiLineComponentData componentData, float? speedUiPxPerSec = null, Action? onComplete = null)
	{
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		int componentId = componentData.Id;
		if (ComponentMoveTimerHandles.TryGetValue(componentId, out TimerHandle value))
		{
			value.Remove();
			ComponentMoveTimerHandles.Remove(componentId);
		}
		float num = speedUiPxPerSec ?? ((float)componentData.MoveSpeed);
		int num2 = Components?.FindIndex((QuestMultiLineComponentData c) => c.Id == componentId) ?? (-1);
		if (num2 < 0 || ComponentItems == null || num2 >= ComponentItems.Count)
		{
			return;
		}
		IntVector2D[] animMovePoint = componentData.AnimMovePoint;
		if (animMovePoint == null || animMovePoint.Length < 2)
		{
			return;
		}
		CatmullRomCurve curve = new CatmullRomCurve(animMovePoint);
		ICatmullRomArcLengthLookup arcLengthLookup = CatmullRomCurve.CreateArcLengthLookup(curve, 100);
		UUIItem rootItem = ComponentItems[num2].GetRootItem();
		if (num <= 0f)
		{
			ApplyPoint(1f);
			onComplete?.Invoke();
			return;
		}
		ApplyPoint(0f);
		double totalArcLength = arcLengthLookup.TotalLength;
		if (totalArcLength <= 0.0)
		{
			ApplyPoint(1f);
			onComplete?.Invoke();
			return;
		}
		float speedAlongCurvePxPerMs = num / 1000f;
		double traveledArcLength = 0.0;
		TimerHandle val = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			traveledArcLength = Math.Min(totalArcLength, traveledArcLength + (double)(speedAlongCurvePxPerMs * delta));
			double parameterByArcLength = CatmullRomCurve.GetParameterByArcLength(arcLengthLookup, traveledArcLength);
			ApplyPoint((float)parameterByArcLength);
			if (traveledArcLength >= totalArcLength)
			{
				if (ComponentMoveTimerHandles.TryGetValue(componentId, out TimerHandle value2))
				{
					value2.Remove();
				}
				ComponentMoveTimerHandles.Remove(componentId);
				onComplete?.Invoke();
			}
		}), 20f, 1f, (Stat)null, "QuestMultiLineMapPanel.ComponentMoveCatmullRom", true);
		if (val != null)
		{
			ComponentMoveTimerHandles[componentId] = val;
		}
		void ApplyPoint(float t)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			Vector point = curve.GetPoint(t);
			rootItem.SetAnchorOffset(new FVector2D((float)point.X, (float)point.Y));
			if (PathItemMap.TryGetValue(componentId, out QuestMultiLinePathItem value2))
			{
				value2.SetVisibleProgress(t);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CDrawDebugPath_003Ed__40))]
	public UniTask DrawDebugPath(IReadOnlyList<Vector> points)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDrawDebugPath_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.points = points;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDrawDebugPath_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HideComponentsPath()
	{
		foreach (QuestMultiLinePathItem pathItem in PathItems)
		{
			pathItem.SetUiActive(visibility: false);
		}
	}

	public void ClearAllComponentSelection()
	{
		if (ComponentItems == null)
		{
			return;
		}
		foreach (QuestMultiLineComponentItem componentItem in ComponentItems)
		{
			componentItem.RefreshSelected(isSelected: false);
		}
	}

	public void RefreshFullScreenNiagara(bool isActive, string path)
	{
		UUINiagara uiNiagara = GetUiNiagara(9);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(isActive);
		}
		if (isActive)
		{
			SetNiagaraSystemByPath(path, uiNiagara);
		}
	}

	public void HideAllForSequencer()
	{
		if (ComponentItems != null)
		{
			foreach (QuestMultiLineComponentItem componentItem in ComponentItems)
			{
				componentItem.SetVisibleForAnim(visible: false);
			}
		}
		foreach (QuestMultiLinePathItem pathItem in PathItems)
		{
			pathItem.SetVisibleForAnim(visible: false);
		}
		int num = 3;
		for (int i = 0; i < 6; i++)
		{
			UUIItem? item = GetItem(num + i);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		UUINiagara? uiNiagara = GetUiNiagara(9);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayComponentAppearAsync_003Ed__45))]
	public UniTask PlayComponentAppearAsync(QuestMultiLineComponentData componentData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayComponentAppearAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentData = componentData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayComponentAppearAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPathAppearAsync_003Ed__46))]
	public UniTask PlayPathAppearAsync(QuestMultiLineComponentData componentData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPathAppearAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentData = componentData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPathAppearAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopAllPathDraw()
	{
		foreach (QuestMultiLinePathItem value in PathItemMap.Values)
		{
			value.StopDraw();
		}
		foreach (Action value2 in PathDrawAbortCallbackMap.Values)
		{
			value2();
		}
		PathDrawAbortCallbackMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CPlayComponentMoveAlongPathAsync_003Ed__48))]
	public UniTask PlayComponentMoveAlongPathAsync(QuestMultiLineComponentData componentData, float? speedUiPxPerSec = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayComponentMoveAlongPathAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentData = componentData;
		obj.speedUiPxPerSec = speedUiPxPerSec;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayComponentMoveAlongPathAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowFightArea(int areaId)
	{
		if (areaId >= 1 && areaId <= 6)
		{
			int num = 3;
			UUIItem? item = GetItem(num + (areaId - 1));
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
	}

	public void ShowScreenEffectInstant(string screenEffectPath)
	{
		RefreshFullScreenNiagara(!string.IsNullOrEmpty(screenEffectPath), screenEffectPath);
	}

	public Action ApplyZoomPivotOnComponent(QuestMultiLineComponentData componentData)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		Action result = () =>
		{
		};
		if (MapDraggableItem == null)
		{
			return result;
		}
		int num = Components?.FindIndex((QuestMultiLineComponentData c) => c.Id == componentData.Id) ?? (-1);
		if (num < 0 || ComponentItems == null || num >= ComponentItems.Count)
		{
			return result;
		}
		UUIItem draggable = MapDraggableItem;
		FVector2D oldPivot = draggable.GetPivot();
		UUIItem val = draggable;
		FVector2D val2 = new FVector2D(0f, 0f);
		FVector lGUISpaceAbsolutePositionByPivot = val.GetLGUISpaceAbsolutePositionByPivot(ref val2);
		UUIItem val3 = draggable;
		val2 = new FVector2D(1f, 1f);
		FVector lGUISpaceAbsolutePositionByPivot2 = val3.GetLGUISpaceAbsolutePositionByPivot(ref val2);
		FVector lGUISpaceCenterAbsolutePosition = ComponentItems[num].GetRootItem().GetLGUISpaceCenterAbsolutePosition();
		float num2 = lGUISpaceAbsolutePositionByPivot2.X - lGUISpaceAbsolutePositionByPivot.X;
		float num3 = lGUISpaceAbsolutePositionByPivot2.Y - lGUISpaceAbsolutePositionByPivot.Y;
		if ((double)Math.Abs(num2) < 0.001 || (double)Math.Abs(num3) < 0.001)
		{
			return result;
		}
		FVector2D pivot = new FVector2D(QuestMultiLineUtils.ClampValue((lGUISpaceCenterAbsolutePosition.X - lGUISpaceAbsolutePositionByPivot.X) / num2, 0f, 1f), QuestMultiLineUtils.ClampValue((lGUISpaceCenterAbsolutePosition.Y - lGUISpaceAbsolutePositionByPivot.Y) / num3, 0f, 1f));
		draggable.SetPivot(pivot);
		return () =>
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (MapDraggableItem == draggable)
			{
				draggable.SetPivot(oldPivot);
			}
		};
	}

	[AsyncStateMachine(typeof(_003CPanMapToCenterOnComponentAsync_003Ed__52))]
	public UniTask PanMapToCenterOnComponentAsync(QuestMultiLineComponentData componentData, bool clampToSafeArea = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPanMapToCenterOnComponentAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.componentData = componentData;
		obj.clampToSafeArea = clampToSafeArea;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPanMapToCenterOnComponentAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayAllComponentsAppearStart()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentItems == null)
		{
			return;
		}
		foreach (QuestMultiLineComponentItem componentItem in ComponentItems)
		{
			componentItem.PlayAppearAsync();
		}
	}

	private QuestMultiLineComponentItem? FindComponentItem(int componentId)
	{
		if (Components == null || ComponentItems == null)
		{
			return null;
		}
		int num = Components.FindIndex((QuestMultiLineComponentData c) => c.Id == componentId);
		if (num < 0)
		{
			return null;
		}
		return ComponentItems[num];
	}

	public void SetComponentFunction(Action<QuestMultiLineComponentData> componentFunction)
	{
		ComponentFunction = componentFunction;
	}

	public void SetComponentsClickable(bool clickable)
	{
		if (ComponentItems == null)
		{
			return;
		}
		foreach (QuestMultiLineComponentItem componentItem in ComponentItems)
		{
			componentItem.SetClickable(clickable);
		}
	}

	public void RefreshComponentsClickable()
	{
		if (ComponentItems == null || Components == null)
		{
			return;
		}
		for (int i = 0; i < ComponentItems.Count && i < Components.Count; i++)
		{
			QuestMultiLineComponentData questMultiLineComponentData = Components[i];
			if (questMultiLineComponentData != null)
			{
				ComponentItems[i].SetClickable(QuestMultiLineUtils.IsComponentClickable(questMultiLineComponentData));
			}
		}
	}

	public void PanMapToCenterOnComponent(QuestMultiLineComponentData componentData, bool clampToSafeArea = true)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (MapDraggableItem == null || UiLayer.Instance.UiRootItem == null)
		{
			return;
		}
		int num = Components?.FindIndex((QuestMultiLineComponentData c) => c.Id == componentData.Id) ?? (-1);
		if (num < 0 || ComponentItems == null || num >= ComponentItems.Count)
		{
			return;
		}
		FVector lGUISpaceCenterAbsolutePosition = ComponentItems[num].GetRootItem().GetLGUISpaceCenterAbsolutePosition();
		FVector lGUISpaceCenterAbsolutePosition2 = UiLayer.Instance.UiRootItem.GetLGUISpaceCenterAbsolutePosition();
		float num2 = lGUISpaceCenterAbsolutePosition2.X - lGUISpaceCenterAbsolutePosition.X;
		float num3 = lGUISpaceCenterAbsolutePosition2.Y - lGUISpaceCenterAbsolutePosition.Y;
		if (num2 == 0f && num3 == 0f)
		{
			return;
		}
		KillCenterTweener();
		FVector2D anchorOffset = MapDraggableItem.GetAnchorOffset();
		float num4 = anchorOffset.X + num2;
		float num5 = anchorOffset.Y + num3;
		if (clampToSafeArea)
		{
			num4 = QuestMultiLineUtils.ClampValue(num4, CenterSafeArea.MinX, CenterSafeArea.MaxX);
			num5 = QuestMultiLineUtils.ClampValue(num5, CenterSafeArea.MinY, CenterSafeArea.MaxY);
		}
		if (anchorOffset.X == num4 && anchorOffset.Y == num5)
		{
			return;
		}
		if (CenterDelegate != null)
		{
			ULTweener val = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, CenterDelegate, anchorOffset, new FVector2D(num4, num5), 0.35f, 0f, (LTweenEase)5);
			if (val != null)
			{
				CenterTweener = val;
			}
		}
		else
		{
			MapDraggableItem.SetAnchorOffset(new FVector2D(num4, num5));
		}
	}

	public UUIItem? GetGuideComponentUiItem(int componentId)
	{
		if (Components == null || ComponentItems == null)
		{
			return null;
		}
		int num = Components.FindIndex((QuestMultiLineComponentData c) => c.Id == componentId);
		if (num < 0 || num >= ComponentItems.Count)
		{
			return null;
		}
		PanMapToCenterOnComponent(Components[num]);
		return ComponentItems[num].GetRootItem();
	}

	private void OnClickComponent(QuestMultiLineComponentData timePoint)
	{
		for (int i = 0; i < Components.Count; i++)
		{
			ComponentItems[i].RefreshSelected(Components[i] == timePoint);
		}
		PanMapToCenterOnComponent(timePoint);
		ComponentFunction?.Invoke(timePoint);
	}

	public bool TryClickComponentAtMousePosition()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentItems == null || Components == null)
		{
			return false;
		}
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return false;
		}
		FKey val = new FKey
		{
			KeyName = new FName((string)EKey.LeftMouseButton)
		};
		if (!Info.Instance.IsInTouch() && !((APlayerController)characterController).IsInputKeyDown(val) && !((APlayerController)characterController).WasInputKeyJustReleased(val))
		{
			return false;
		}
		float num = 0f;
		float num2 = 0f;
		if (!((APlayerController)characterController).GetMousePosition(ref num, ref num2))
		{
			return false;
		}
		for (int num3 = ComponentItems.Count - 1; num3 >= 0; num3--)
		{
			UUIItem rootItem = ComponentItems[num3].GetRootItem();
			if (rootItem != null && rootItem.IsUIActiveInHierarchy())
			{
				ULGUIBPLibrary.GetUIWorldPosForceUpdate(rootItem);
				FVector2D val2 = new FVector2D(0f, 0f);
				FVector2D positionInViewportWithPivot = rootItem.GetPositionInViewportWithPivot(true, ref val2);
				val2 = new FVector2D(1f, 1f);
				FVector2D positionInViewportWithPivot2 = rootItem.GetPositionInViewportWithPivot(true, ref val2);
				float num4 = Math.Min(positionInViewportWithPivot.X, positionInViewportWithPivot2.X);
				float num5 = Math.Max(positionInViewportWithPivot.X, positionInViewportWithPivot2.X);
				float num6 = Math.Min(positionInViewportWithPivot.Y, positionInViewportWithPivot2.Y);
				float num7 = Math.Max(positionInViewportWithPivot.Y, positionInViewportWithPivot2.Y);
				if (!(num < num4) && !(num > num5) && !(num2 < num6) && !(num2 > num7))
				{
					QuestMultiLineComponentData questMultiLineComponentData = Components[num3];
					if (questMultiLineComponentData != null && QuestMultiLineUtils.IsComponentClickable(questMultiLineComponentData))
					{
						OnClickComponent(questMultiLineComponentData);
						return true;
					}
				}
			}
		}
		return false;
	}
}
