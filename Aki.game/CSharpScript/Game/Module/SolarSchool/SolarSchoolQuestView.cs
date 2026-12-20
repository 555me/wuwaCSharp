using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestView : SolarSchoolChildViewBase
{
	private class EComponents
	{
		public const int Root = 0;

		public const int ScrollTask = 1;

		public const int QuestList = 2;

		public const int MapControl = 3;

		public const int DraggableComponent = 4;

		public const int WidthFix = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCompleteNewPresentationAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolQuestPresentationPlan plan;

		public SolarSchoolQuestView _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestView solarSchoolQuestView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					IEnumerator<int> enumerator = plan.AppearingQuestIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(current).MarkQuestFirstShow())
							{
								continue;
							}
							result = false;
							goto end_IL_000e;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					enumerator = plan.UnlockingQuestIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current2 = enumerator.Current;
							list.Add(solarSchoolQuestView.PlayAndMarkUnlockAsync(current2));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CCompleteNewPresentationAsync_003Ed__52>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool[] result2 = val.GetResult();
				int num2 = 0;
				while (true)
				{
					if (num2 < result2.Length)
					{
						if (!result2[num2])
						{
							result = false;
							break;
						}
						num2++;
						continue;
					}
					result = true;
					break;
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestView solarSchoolQuestView = _003C_003E4__this;
			try
			{
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = default;
				if (num != 0)
				{
					scrollViewWithScrollbar = solarSchoolQuestView.GetScrollViewWithScrollbar(1);
					AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
					solarSchoolQuestView.ContentItem = ((content != null) ? content.GetUIItem() : null);
					UUIItem? item = solarSchoolQuestView.GetItem(3);
					if (item != null)
					{
						item.SetUIActive(false);
					}
				}
				else
				{
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					val.GetResult();
				}
				solarSchoolQuestView.LocatingHelper = new SolarSchoolQuestLocatingHelper(scrollViewWithScrollbar);
				UUIScrollViewWithScrollbarComponent scrollView = scrollViewWithScrollbar;
				Func<SolarSchoolQuestColumnItem> gridProxyCreateFunction = solarSchoolQuestView.CreateQuestColumnItem;
				AActor owner = ((UActorComponent)solarSchoolQuestView.GetItem(2)).GetOwner();
				solarSchoolQuestView.QuestScroll = new GenericScrollViewNew<SolarSchoolQuestColumnItem, SolarSchoolQuestColumnData>(scrollView, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: true);
				solarSchoolQuestView.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)solarSchoolQuestView.OnQuestSequenceEvent);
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
	private struct _003COnShowAsyncImplementImplement_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestView solarSchoolQuestView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				}
				if (num != 1)
				{
					UniTask val2;
					if (solarSchoolQuestView.HasOpened)
					{
						val2 = ((CommonChildViewBase)solarSchoolQuestView).OnShowAsyncImplementImplement();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_0077;
					}
					solarSchoolQuestView.HasOpened = true;
					solarSchoolQuestView.ContentItem.SetAlpha(0f);
					val2 = solarSchoolQuestView.PreparePresentationAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__36>(ref val, ref this);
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
				goto end_IL_000e;
				IL_0077:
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
	private struct _003CPlayAndMarkUnlockAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolQuestView _003C_003E4__this;

		public int questId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestView solarSchoolQuestView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = solarSchoolQuestView.Arrows[questId].PlayNodeUnlockAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAndMarkUnlockAsync_003Ed__53>(ref val2, ref this);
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
				result = SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(questId).MarkQuestFirstUnlock();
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
	private struct _003CPlayNewNodesAndLinesAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SolarSchoolQuestPresentationPlan plan;

		public SolarSchoolQuestView _003C_003E4__this;

		private List<UniTask> _003Clines_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private IEnumerator<SolarSchoolQuestLinePlan> _003C_003E7__wrap2;

		private SolarSchoolQuestLinePlan _003Cline_003E5__4;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_036e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestView solarSchoolQuestView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				bool flag;
				UniTask val3;
				switch (num)
				{
				default:
					flag = plan.LocateQuestId != 0;
					if (flag)
					{
						val2 = solarSchoolQuestView.LocatingHelper.MoveToQuestAsync(solarSchoolQuestView.Arrows[plan.LocateQuestId].GetLocateItem()).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayNewNodesAndLinesAsync_003Ed__51>(ref val2, ref this);
							return;
						}
						goto IL_00ba;
					}
					goto IL_00c6;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0182;
				case 2:
				case 3:
					try
					{
						if (num != 2)
						{
							if (num != 3)
							{
								goto IL_02f7;
							}
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02c3;
						}
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0253;
						IL_02c3:
						val.GetResult();
						result = false;
						goto end_IL_000e;
						IL_01df:
						flag = _003Clines_003E5__2.Count > 0;
						if (flag)
						{
							val2 = solarSchoolQuestView.WaitForPresentationDelayAsync(100f).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayNewNodesAndLinesAsync_003Ed__51>(ref val2, ref this);
								return;
							}
							goto IL_0253;
						}
						goto IL_025f;
						IL_0253:
						flag = !val2.GetResult();
						goto IL_025f;
						IL_02f7:
						while (_003C_003E7__wrap2.MoveNext())
						{
							_003Cline_003E5__4 = _003C_003E7__wrap2.Current;
							if (_003Cline_003E5__4.Appearing == ESolarSchoolQuestLineMask.None)
							{
								continue;
							}
							goto IL_01df;
						}
						goto end_IL_01ab;
						IL_025f:
						if (flag)
						{
							val3 = UniTask.WhenAll((IEnumerable<UniTask>)_003Clines_003E5__2);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewNodesAndLinesAsync_003Ed__51>(ref val, ref this);
								return;
							}
							goto IL_02c3;
						}
						_003Clines_003E5__2.Add(solarSchoolQuestView.Arrows[_003Cline_003E5__4.QuestId].PlayAppearingLinesAsync());
						goto IL_02f7;
						end_IL_01ab:;
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap2 != null)
						{
							_003C_003E7__wrap2.Dispose();
						}
					}
					_003C_003E7__wrap2 = null;
					val3 = UniTask.WhenAll((IEnumerable<UniTask>)_003Clines_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewNodesAndLinesAsync_003Ed__51>(ref val, ref this);
						return;
					}
					break;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0182:
					val.GetResult();
					_003Clines_003E5__2 = new List<UniTask>();
					_003C_003E7__wrap2 = plan.Lines.GetEnumerator();
					goto case 2;
					IL_00ba:
					flag = !val2.GetResult();
					goto IL_00c6;
					IL_00c6:
					if (!flag)
					{
						List<UniTask> list = new List<UniTask>();
						IEnumerator<int> enumerator = plan.AppearingQuestIds.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								list.Add(solarSchoolQuestView.Arrows[current].PlayNodeAppearAsync());
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewNodesAndLinesAsync_003Ed__51>(ref val, ref this);
							return;
						}
						goto IL_0182;
					}
					result = false;
					goto end_IL_000e;
				}
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Clines_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Clines_003E5__2 = null;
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
	private struct _003CPreparePresentationAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestView _003C_003E4__this;

		private UUIScrollViewWithScrollbarComponent _003Cscroll_003E5__2;

		private bool _003CsavedHorizontal_003E5__3;

		private bool _003CsavedVertical_003E5__4;

		private SolarSchoolQuestPresentationPlan _003Cplan_003E5__5;

		private UniTask<bool> _003CnewNodes_003E5__6;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0457: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0506: Unknown result type (might be due to invalid IL or missing references)
			//IL_050b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0513: Unknown result type (might be due to invalid IL or missing references)
			//IL_057f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0584: Unknown result type (might be due to invalid IL or missing references)
			//IL_058c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_064c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0651: Unknown result type (might be due to invalid IL or missing references)
			//IL_0659: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0419: Unknown result type (might be due to invalid IL or missing references)
			//IL_041e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_060e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0613: Unknown result type (might be due to invalid IL or missing references)
			//IL_0617: Unknown result type (might be due to invalid IL or missing references)
			//IL_061c: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_043e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_053b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0541: Unknown result type (might be due to invalid IL or missing references)
			//IL_0546: Unknown result type (might be due to invalid IL or missing references)
			//IL_054a: Unknown result type (might be due to invalid IL or missing references)
			//IL_054f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0631: Unknown result type (might be due to invalid IL or missing references)
			//IL_0633: Unknown result type (might be due to invalid IL or missing references)
			//IL_0564: Unknown result type (might be due to invalid IL or missing references)
			//IL_0566: Unknown result type (might be due to invalid IL or missing references)
			//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestView solarSchoolQuestView = _003C_003E4__this;
			try
			{
				if ((uint)num > 6u)
				{
					_003Cscroll_003E5__2 = solarSchoolQuestView.GetScrollViewWithScrollbar(1);
					_003CsavedHorizontal_003E5__3 = ((UUIScrollViewComponent)_003Cscroll_003E5__2).GetHorizontal();
					_003CsavedVertical_003E5__4 = ((UUIScrollViewComponent)_003Cscroll_003E5__2).GetVertical();
					((UUIScrollViewComponent)_003Cscroll_003E5__2).StopMovement();
					((UUIScrollViewComponent)_003Cscroll_003E5__2).SetHorizontal(false);
					((UUIScrollViewComponent)_003Cscroll_003E5__2).SetVertical(false);
					UiLayer.Instance.SetShowMaskLayer("SolarSchoolQuestPresentation", show: true);
				}
				try
				{
					UniTask val3;
					Awaiter val2;
					Awaiter<bool> val;
					Dictionary<int, SolarSchoolQuestPresentationState> dictionary;
					List<SolarSchoolQuestColumnItem> scrollItemList;
					int num2;
					int key;
					SolarSchoolQuestArrowItem value;
					switch (num)
					{
					default:
						solarSchoolQuestView.PresentationPlan = null;
						solarSchoolQuestView.ColumnList = SolarSchoolQuestTreeBuilder.Build(SolarSchoolGamePlayModel.Instance.ActivityId);
						val3 = solarSchoolQuestView.QuestScroll.RefreshByDataAsync(solarSchoolQuestView.ColumnList);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreparePresentationAsync_003Ed__45>(ref val2, ref this);
							return;
						}
						goto IL_011a;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011a;
					case 1:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03d0;
					case 2:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0473;
					case 3:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0522;
					case 4:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_059b;
					case 5:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05f9;
					case 6:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_05f9:
						if (val.GetResult())
						{
							val = solarSchoolQuestView.CompleteNewPresentationAsync(_003Cplan_003E5__5).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreparePresentationAsync_003Ed__45>(ref val, ref this);
								return;
							}
							break;
						}
						goto end_IL_0075;
						IL_011a:
						val2.GetResult();
						solarSchoolQuestView.Arrows.Clear();
						dictionary = new Dictionary<int, SolarSchoolQuestPresentationState>();
						scrollItemList = solarSchoolQuestView.QuestScroll.GetScrollItemList();
						num2 = 0;
						while (true)
						{
							if (num2 < solarSchoolQuestView.ColumnList.Count)
							{
								List<SolarSchoolQuestArrowItemData>.Enumerator enumerator = solarSchoolQuestView.ColumnList[num2].ArrowList.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										SolarSchoolQuestArrowItemData current = enumerator.Current;
										SolarSchoolSingleQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(current.QuestId);
										SolarSchoolQuestArrowItem solarSchoolQuestArrowItem = scrollItemList[num2].FindArrow(current.QuestId);
										if (questData == null || solarSchoolQuestArrowItem == null || solarSchoolQuestArrowItem.GetLocateItem() == null)
										{
											Log instance = Log.Instance;
											_003C_003Ey__InlineArray2<(string, object)> buffer = default;
											buffer[0] = ("questId", current.QuestId);
											buffer[1] = ("columnIndex", num2);
											instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 任务树表现缺少数据或节点实例", (ReadOnlySpan<(string, object)>)buffer);
											goto end_IL_0299;
										}
										dictionary.Add(current.QuestId, new SolarSchoolQuestPresentationState(questData.QuestId, questData.IsShowing, questData.IsExpired, questData.InShowTime, questData.IsUnlocked, questData.QuestFirstShow, questData.QuestFirstUnlock));
										solarSchoolQuestView.Arrows.Add(current.QuestId, solarSchoolQuestArrowItem);
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
								num2++;
								continue;
							}
							_003Cplan_003E5__5 = SolarSchoolQuestPresentationPlan.Build(solarSchoolQuestView.ColumnList, dictionary);
							IEnumerator<SolarSchoolQuestLinePlan> enumerator2 = _003Cplan_003E5__5.Lines.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									SolarSchoolQuestLinePlan current2 = enumerator2.Current;
									if (!solarSchoolQuestView.Arrows[current2.QuestId].PreparePresentation(dictionary[current2.QuestId], current2))
									{
										Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 任务树节点表现准备失败", new ReadOnlySpan<(string, object)>(("questId", (object)current2.QuestId)));
										goto end_IL_0299;
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator2?.Dispose();
								}
							}
							solarSchoolQuestView.GetItem(5).SetAsLastHierarchy();
							solarSchoolQuestView.PresentationPlan = _003Cplan_003E5__5;
							val3 = solarSchoolQuestView.QuestScroll.WaitLateUpdate();
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreparePresentationAsync_003Ed__45>(ref val2, ref this);
								return;
							}
							goto IL_03d0;
							continue;
							end_IL_0299:
							break;
						}
						goto end_IL_0075;
						IL_0473:
						val2.GetResult();
						if (solarSchoolQuestView.OpeningLinesTask.HasValue)
						{
							if (!_003Cplan_003E5__5.HasChanges)
							{
								val3 = solarSchoolQuestView.WaitForOpeningLinesAsync();
								val2 = val3.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreparePresentationAsync_003Ed__45>(ref val2, ref this);
									return;
								}
								goto IL_0522;
							}
							_003CnewNodes_003E5__6 = solarSchoolQuestView.PlayNewNodesAndLinesAsync(_003Cplan_003E5__5);
							val3 = solarSchoolQuestView.WaitForOpeningLinesAsync();
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreparePresentationAsync_003Ed__45>(ref val2, ref this);
								return;
							}
							goto IL_059b;
						}
						Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 任务界面 Start 未触发连线事件", new ReadOnlySpan<(string, object)>(("eventName", (object)"Sequence_Iine_In")));
						goto end_IL_0075;
						IL_03d0:
						val2.GetResult();
						solarSchoolQuestView.RefreshQuestWidthFix();
						key = solarSchoolQuestView.FindInitialLocateQuestId();
						if (solarSchoolQuestView.Arrows.TryGetValue(key, out value))
						{
							solarSchoolQuestView.LocatingHelper.SnapToQuest(value.GetLocateItem());
						}
						solarSchoolQuestView.ContentItem.SetAlpha(1f);
						val3 = ((CommonChildViewBase)solarSchoolQuestView).OnShowAsyncImplementImplement();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreparePresentationAsync_003Ed__45>(ref val2, ref this);
							return;
						}
						goto IL_0473;
						IL_0522:
						val2.GetResult();
						goto end_IL_0075;
						IL_059b:
						val2.GetResult();
						val = _003CnewNodes_003E5__6.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreparePresentationAsync_003Ed__45>(ref val, ref this);
							return;
						}
						goto IL_05f9;
					}
					if (!val.GetResult())
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("appearingQuestIds", _003Cplan_003E5__5.AppearingQuestIds);
						buffer2[1] = ("unlockingQuestIds", _003Cplan_003E5__5.UnlockingQuestIds);
						instance2.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 任务首次表现记录写入失败", (ReadOnlySpan<(string, object)>)buffer2);
					}
					_003Cplan_003E5__5 = null;
					_003CnewNodes_003E5__6 = default;
					end_IL_0075:;
				}
				finally
				{
					if (num < 0)
					{
						((UUIScrollViewComponent)_003Cscroll_003E5__2).SetHorizontal(_003CsavedHorizontal_003E5__3);
						((UUIScrollViewComponent)_003Cscroll_003E5__2).SetVertical(_003CsavedVertical_003E5__4);
						UiLayer.Instance.SetShowMaskLayer("SolarSchoolQuestPresentation", show: false);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscroll_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscroll_003E5__2 = null;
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
	private struct _003CWaitForOpeningLinesAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestView solarSchoolQuestView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTask value = solarSchoolQuestView.OpeningLinesTask.Value;
					val = value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForOpeningLinesAsync_003Ed__48>(ref val, ref this);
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
				solarSchoolQuestView.OpeningLinesTask = null;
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
	private struct _003CWaitForPresentationDelayAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public float milliseconds;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				}
				CustomPromise<bool> completion = new CustomPromise<bool>();
				if (TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					completion.SetResult(true);
				}), milliseconds, (Stat)null, (string)null, true, 1f) != null)
				{
					val = completion.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForPresentationDelayAsync_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				result = false;
				goto end_IL_0007;
				IL_009f:
				val.GetResult();
				result = true;
				end_IL_0007:;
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

	private const float TickInterval = 100f;

	private SolarSchoolMapControlItem? MapControl;

	private GenericScrollViewNew<SolarSchoolQuestColumnItem, SolarSchoolQuestColumnData>? QuestScroll;

	private List<SolarSchoolQuestColumnData> ColumnList = new List<SolarSchoolQuestColumnData>();

	private readonly Dictionary<int, SolarSchoolQuestArrowItem> Arrows = new Dictionary<int, SolarSchoolQuestArrowItem>();

	private SolarSchoolQuestPresentationPlan? PresentationPlan;

	private SolarSchoolQuestLocatingHelper? LocatingHelper;

	private Nullable OpeningLinesTask;

	private bool HasOpened;

	private const string LineEventName = "Sequence_Iine_In";

	private const string PresentationMask = "SolarSchoolQuestPresentation";

	private const bool EnableScale = false;

	private UUIItem? ContentItem;

	private FVector ScaleVector = new FVector(1f, 1f, 1f);

	private float CurScale = 1f;

	private readonly Vector2D ZoomCenter = Vector2D.Create();

	private bool HasZoomCenter;

	private readonly Vector2D TempViewportPos = Vector2D.Create();

	private bool ScaleDirty;

	private float Elasticity;

	private bool IsScaling;

	private bool HasScaled;

	private readonly Dictionary<int, InputDistributeDefine.ITouchData> TouchMap = new Dictionary<int, InputDistributeDefine.ITouchData>();

	private readonly Vector TouchCenter = Vector.Create();

	private readonly Vector TempTouchVector = Vector.Create();

	public override bool BackgroundVisible => false;

	public override bool SeasonFxVisible => false;

	private bool IsInMultiTouch => TouchMap.Count > 1;

	protected override SolarSchoolRootUiParams CreateRootUiParams()
	{
		return new SolarSchoolRootUiParams
		{
			Caption = new SolarSchoolCaptionParams
			{
				BackVisible = true,
				SetVisible = true,
				TipCostVisible = true,
				HelpGroupId = 701
			}
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Elasticity = ((UUIScrollViewComponent)scrollViewWithScrollbar).Elasticity;
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__36))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestUnlocked, RefreshQuest);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestProgressChanged, RefreshQuest);
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolQuestRewardClaimed, RefreshQuest);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestUnlocked, RefreshQuest);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestProgressChanged, RefreshQuest);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolQuestRewardClaimed, RefreshQuest);
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		ContentItem = null;
		TouchMap.Clear();
	}

	public override void OnTick(float delta)
	{
		TickRebuildLayout();
		TickScaling();
	}

	private SolarSchoolQuestColumnItem CreateQuestColumnItem()
	{
		return new SolarSchoolQuestColumnItem
		{
			ClickCallback = OnQuestClick
		};
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 3 || configParams[0] != "QuestNode" || !int.TryParse(configParams[1], out var result) || result < 0 || !int.TryParse(configParams[2], out var result2) || result2 < 0 || result >= ColumnList.Count)
		{
			return null;
		}
		SolarSchoolQuestColumnData solarSchoolQuestColumnData = ColumnList[result];
		if (result2 >= solarSchoolQuestColumnData.ArrowList.Count)
		{
			return null;
		}
		int questId = solarSchoolQuestColumnData.ArrowList[result2].QuestId;
		UUIItem val = Arrows.GetValueOrDefault(questId)?.GetLocateItem();
		if (val == null)
		{
			return null;
		}
		LocatingHelper?.SnapToQuest(val);
		return new UUIItem[2] { val, val };
	}

	private void OnQuestClick(int questId)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolQuestDetailView, new SolarSchoolQuestDetailViewParam
		{
			QuestId = questId
		});
	}

	private void RefreshQuest(int questId)
	{
		if (questId == 0 || QuestScroll == null)
		{
			return;
		}
		using List<SolarSchoolQuestColumnItem>.Enumerator enumerator = QuestScroll.GetScrollItemList().GetEnumerator();
		while (enumerator.MoveNext() && !enumerator.Current.TryRefreshQuest(questId))
		{
		}
	}

	[AsyncStateMachine(typeof(_003CPreparePresentationAsync_003Ed__45))]
	private UniTask PreparePresentationAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreparePresentationAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreparePresentationAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshQuestWidthFix()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uIItem = GetScrollViewWithScrollbar(1).GetViewport().GetUIItem();
		UUIItem item = GetItem(5);
		float width = uIItem.GetWidth() / ((USceneComponent)ContentItem).RelativeScale3D.X * 0.5f;
		item.SetWidth(width);
	}

	[AsyncStateMachine(typeof(_003CWaitForPresentationDelayAsync_003Ed__47))]
	private UniTask<bool> WaitForPresentationDelayAsync(float milliseconds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForPresentationDelayAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.milliseconds = milliseconds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForPresentationDelayAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForOpeningLinesAsync_003Ed__48))]
	private UniTask WaitForOpeningLinesAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForOpeningLinesAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForOpeningLinesAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int FindInitialLocateQuestId()
	{
		SolarSchoolQuestPresentationPlan? presentationPlan = PresentationPlan;
		if (presentationPlan == null || !presentationPlan.HasChanges)
		{
			return FindDefaultLocateQuestId();
		}
		foreach (SolarSchoolQuestColumnData column in ColumnList)
		{
			foreach (SolarSchoolQuestArrowItemData arrow in column.ArrowList)
			{
				if (SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(arrow.QuestId).QuestFirstShow)
				{
					return arrow.QuestId;
				}
			}
		}
		if (ColumnList.Count <= 0 || ColumnList[0].ArrowList.Count <= 0)
		{
			return 0;
		}
		return ColumnList[0].ArrowList[0].QuestId;
	}

	private void OnQuestSequenceEvent(string sequenceName, string eventName)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (eventName != "Sequence_Iine_In")
		{
			return;
		}
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
		List<UniTask> list = new List<UniTask>();
		foreach (SolarSchoolQuestLinePlan line in PresentationPlan.Lines)
		{
			if (line.Existing != ESolarSchoolQuestLineMask.None)
			{
				list.Add(Arrows[line.QuestId].PlayExistingLinesAsync());
			}
		}
		OpeningLinesTask = UniTask.WhenAll((IEnumerable<UniTask>)list);
	}

	[AsyncStateMachine(typeof(_003CPlayNewNodesAndLinesAsync_003Ed__51))]
	private UniTask<bool> PlayNewNodesAndLinesAsync(SolarSchoolQuestPresentationPlan plan)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayNewNodesAndLinesAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.plan = plan;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayNewNodesAndLinesAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCompleteNewPresentationAsync_003Ed__52))]
	private UniTask<bool> CompleteNewPresentationAsync(SolarSchoolQuestPresentationPlan plan)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteNewPresentationAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.plan = plan;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteNewPresentationAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAndMarkUnlockAsync_003Ed__53))]
	private UniTask<bool> PlayAndMarkUnlockAsync(int questId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAndMarkUnlockAsync_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.questId = questId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAndMarkUnlockAsync_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int FindDefaultLocateQuestId()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		foreach (SolarSchoolQuestColumnData column in ColumnList)
		{
			foreach (SolarSchoolQuestArrowItemData arrow in column.ArrowList)
			{
				if (num == 0)
				{
					num = arrow.QuestId;
				}
				SolarSchoolSingleQuestData questData2 = questData.GetQuestData(arrow.QuestId);
				if (questData2 != null && questData2.InShowTime)
				{
					if (questData2.CanClaimProgressReward())
					{
						return arrow.QuestId;
					}
					if (num2 == 0)
					{
						num2 = arrow.QuestId;
					}
					if (num3 == 0 && questData2.IsUnlocked)
					{
						num3 = arrow.QuestId;
					}
				}
			}
		}
		if (num3 != 0)
		{
			return num3;
		}
		if (num2 == 0)
		{
			return num;
		}
		return num2;
	}

	private void TickRebuildLayout()
	{
		if (ScaleDirty)
		{
			UUIItem? contentItem = ContentItem;
			if (contentItem != null)
			{
				contentItem.SetUIActive(false);
			}
			UUIItem? contentItem2 = ContentItem;
			if (contentItem2 != null)
			{
				contentItem2.SetUIActive(true);
			}
			ScaleDirty = false;
		}
	}

	private void TickScaling()
	{
		if (IsScaling)
		{
			IsScaling = false;
		}
		else if (HasScaled)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetHorizontal(true);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetVertical(true);
		}
	}

	private void OnScaleChanged(float value)
	{
		BeginScaling();
		ApplyZoomAnchor(value);
		ApplyScaleToContent(value);
		CurScale = value;
	}

	private void InitScale(float value)
	{
		ApplyScaleToContent(value);
		CurScale = value;
	}

	private void ApplyScaleToContent(float value)
	{
		ScaleVector.X = value;
		ScaleVector.Y = value;
		ScaleVector.Z = value;
		UUIItem? contentItem = ContentItem;
		if (contentItem != null)
		{
			contentItem.SetUIRelativeScale3D(ref ScaleVector);
		}
		ScaleDirty = true;
	}

	private void ApplyZoomAnchor(float newScale)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (ContentItem != null && !(CurScale <= 0f) && !MathUtils.Instance.IsNearlyEqual((double)newScale, (double)CurScale, (double?)null) && (HasZoomCenter || TryUseViewportCenterAsZoomCenter()))
		{
			FVector lGUISpaceAbsolutePosition = ContentItem.GetLGUISpaceAbsolutePosition();
			double num = ZoomCenter.X - (double)lGUISpaceAbsolutePosition.X;
			double num2 = ZoomCenter.Y - (double)lGUISpaceAbsolutePosition.Y;
			double num3 = (double)newScale / (double)CurScale;
			FVector2D anchorOffset = ContentItem.GetAnchorOffset();
			ContentItem.SetAnchorOffsetX((float)((double)anchorOffset.X + num * (1.0 - num3)));
			ContentItem.SetAnchorOffsetY((float)((double)anchorOffset.Y + num2 * (1.0 - num3)));
		}
	}

	private bool TryUseViewportCenterAsZoomCenter()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor viewport = scrollViewWithScrollbar.GetViewport();
			obj = ((viewport != null) ? viewport.GetUIItem() : null);
		}
		UUIItem val = (UUIItem)obj;
		if (val == null)
		{
			return false;
		}
		FVector lGUISpaceAbsolutePosition = val.GetLGUISpaceAbsolutePosition();
		FVector2D pivot = val.GetPivot();
		ZoomCenter.Set((double)(lGUISpaceAbsolutePosition.X + (0.5f - pivot.X) * val.GetWidth()), (double)(lGUISpaceAbsolutePosition.Y + (0.5f - pivot.Y) * val.GetHeight()));
		return true;
	}

	private void SetScaleByAnchor(float newScale, double centerX, double centerY)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		TempViewportPos.Set(centerX, centerY);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val = TempViewportPos.ToUeVector2D(false);
		FVector2D val2 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val);
		ZoomCenter.Set((double)val2.X, (double)val2.Y);
		HasZoomCenter = true;
		MapControl?.SetValue(newScale);
		HasZoomCenter = false;
	}

	private bool OnPointerBeginDrag(ULGUIPointerEventData? _)
	{
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).Elasticity = Elasticity;
		return true;
	}

	private void OnPointerScroll(ULGUIPointerEventData? eventData)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && MapControl != null)
		{
			BeginScaling();
			SetScaleByAnchor(MapControl.GetValue() + eventData.scrollAxisValue * 0.1f, eventData.pointerPosition.X, eventData.pointerPosition.Y);
		}
	}

	private void BeginScaling()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		((UUIScrollViewComponent)scrollViewWithScrollbar).SetHorizontal(false);
		((UUIScrollViewComponent)scrollViewWithScrollbar).SetVertical(false);
		((UUIScrollViewComponent)scrollViewWithScrollbar).Elasticity = 0f;
		IsScaling = true;
		HasScaled = true;
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchBegin)
		{
			OnTouchBegin(touchData);
		}
		else if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchEnd)
		{
			OnTouchEnd(touchData);
		}
		else if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			OnTouchMove(touchData);
		}
	}

	private void OnTouchBegin(InputDistributeDefine.ITouchData touchData)
	{
		if (LguiEventSystemManager.Instance.IsPressComponentIsValid(touchData.TouchId))
		{
			TouchMap[touchData.TouchId] = touchData;
		}
		RefreshTouchCenter();
	}

	private void OnTouchEnd(InputDistributeDefine.ITouchData touchData)
	{
		TouchMap.Remove(touchData.TouchId);
		RefreshTouchCenter();
	}

	private void OnTouchMove(InputDistributeDefine.ITouchData touchData)
	{
		if (TouchMap.ContainsKey(touchData.TouchId))
		{
			TouchMap[touchData.TouchId] = touchData;
			RefreshTouchCenter();
		}
		if (IsInMultiTouch && MapControl != null)
		{
			var (eFingerExpandCloseType, num) = TouchFingerManager.Instance.GetFingerExpandCloseType(EFingerIndex.One, EFingerIndex.Two);
			if (eFingerExpandCloseType != EFingerExpandCloseType.None)
			{
				BeginScaling();
				SetScaleByAnchor(MapControl.GetValue() + num, TouchCenter.X, TouchCenter.Y);
			}
		}
	}

	private void RefreshTouchCenter()
	{
		TouchCenter.Reset();
		foreach (InputDistributeDefine.ITouchData value in TouchMap.Values)
		{
			TempTouchVector.Set(value.TouchPosition.X, value.TouchPosition.Y, 0.0);
			TouchCenter.AdditionEqual(TempTouchVector);
		}
		if (TouchMap.Count > 0)
		{
			TouchCenter.DivisionEqual((double)TouchMap.Count);
		}
	}

	public SolarSchoolQuestView()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
	}
}
