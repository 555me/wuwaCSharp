using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack;

public class DangoBrawlPnlBench : UiPanelBase, IDangoBrawlBenchDropZoneExtra, IDangoBrawlItemZone
{
	private enum EComponents
	{
		PnlContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddItemPanel_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBenchItemData itemData;

		public DangoBrawlPnlBench _003C_003E4__this;

		public bool playEnterSeq;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBench dangoBrawlPnlBench = _003C_003E4__this;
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
				if (num != 1)
				{
					EDangoBrawlTemplateType myTemplateType = itemData.MyTemplateType;
					UniTask val2;
					if (myTemplateType == EDangoBrawlTemplateType.Bag || myTemplateType != EDangoBrawlTemplateType.Item)
					{
						val2 = dangoBrawlPnlBench.CreateBagPanel(itemData, playEnterSeq);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddItemPanel_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_008f;
					}
					val2 = dangoBrawlPnlBench.CreateBagItemPanel(itemData, playEnterSeq);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddItemPanel_003Ed__32>(ref val, ref this);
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
	private struct _003CCreateBagItemPanel_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBench _003C_003E4__this;

		public DangoBrawlBenchItemData itemData;

		public bool playEnterSeq;

		private UUIItem _003CitemUi_003E5__2;

		private DangoBrawlPnlBagItemView _003Cpanel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBench dangoBrawlPnlBench = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				UUIItem bagItemTemplate = dangoBrawlPnlBench.BagItemTemplate;
				UUIItem item = dangoBrawlPnlBench.GetItem(0);
				if (bagItemTemplate != null && item != null)
				{
					_003CitemUi_003E5__2 = LguiUtil.Instance.CopyItem(bagItemTemplate, (USceneComponent?)(object)item);
					_003CitemUi_003E5__2.SetUIActive(true);
					_003Cpanel_003E5__3 = new DangoBrawlPnlBagItemView();
					_003Cpanel_003E5__3.SetSourceKind(EDragSourceKind.Bench);
					_003Cpanel_003E5__3.BindData(dangoBrawlPnlBench.ActData, itemData, dangoBrawlPnlBench.GridSize);
					dangoBrawlPnlBench.BagItemPanels[itemData.MyUid] = _003Cpanel_003E5__3;
					UniTask val2 = _003Cpanel_003E5__3.CreateThenShowByActorAsync(((UActorComponent)_003CitemUi_003E5__2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBagItemPanel_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
				val.GetResult();
				dangoBrawlPnlBench.ViewRegistry?.Register(itemData.MyUid, _003Cpanel_003E5__3);
				dangoBrawlPnlBench.ViewRegistry?.ConsumePendingProxy(itemData.MyUid)?.Destroy();
				if (itemData.MyDropLguiPos.HasValue)
				{
					dangoBrawlPnlBench.ApplyDropLguiPos(_003CitemUi_003E5__2, itemData);
				}
				else
				{
					dangoBrawlPnlBench.LayoutBenchItem(itemData.MyUid);
				}
				if (playEnterSeq)
				{
					_003Cpanel_003E5__3.PlayEnterSequence("BgReturn");
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemUi_003E5__2 = null;
				_003Cpanel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemUi_003E5__2 = null;
			_003Cpanel_003E5__3 = null;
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
	private struct _003CCreateBagPanel_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBench _003C_003E4__this;

		public DangoBrawlBenchItemData itemData;

		public bool playEnterSeq;

		private UUIItem _003CitemUi_003E5__2;

		private DangoBrawlPnlBagView _003Cpanel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBench dangoBrawlPnlBench = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				UUIItem bagTemplate = dangoBrawlPnlBench.BagTemplate;
				UUIItem item = dangoBrawlPnlBench.GetItem(0);
				if (bagTemplate != null && item != null)
				{
					_003CitemUi_003E5__2 = LguiUtil.Instance.CopyItem(bagTemplate, (USceneComponent?)(object)item);
					_003CitemUi_003E5__2.SetUIActive(true);
					_003Cpanel_003E5__3 = new DangoBrawlPnlBagView();
					_003Cpanel_003E5__3.SetSourceKind(EDragSourceKind.Bench);
					_003Cpanel_003E5__3.BindData(dangoBrawlPnlBench.ActData, itemData, dangoBrawlPnlBench.GridSize);
					dangoBrawlPnlBench.BagPanels[itemData.MyUid] = _003Cpanel_003E5__3;
					UniTask val2 = _003Cpanel_003E5__3.CreateThenShowByActorAsync(((UActorComponent)_003CitemUi_003E5__2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBagPanel_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
				val.GetResult();
				dangoBrawlPnlBench.ViewRegistry?.Register(itemData.MyUid, _003Cpanel_003E5__3);
				dangoBrawlPnlBench.ViewRegistry?.ConsumePendingProxy(itemData.MyUid)?.Destroy();
				if (itemData.MyDropLguiPos.HasValue)
				{
					dangoBrawlPnlBench.ApplyDropLguiPos(_003CitemUi_003E5__2, itemData);
				}
				else
				{
					dangoBrawlPnlBench.LayoutBenchItem(itemData.MyUid);
				}
				if (playEnterSeq)
				{
					_003Cpanel_003E5__3.PlayEnterSequence("BgReturn");
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemUi_003E5__2 = null;
				_003Cpanel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemUi_003E5__2 = null;
			_003Cpanel_003E5__3 = null;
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
	private struct _003CCreateBenchItemPanels_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBench _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBench dangoBrawlPnlBench = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				}
				DangoBrawlBenchData benchData = dangoBrawlPnlBench.ActData.BenchData;
				if (benchData != null)
				{
					UUIItem? bagTemplate = dangoBrawlPnlBench.BagTemplate;
					if (bagTemplate != null)
					{
						bagTemplate.SetUIActive(false);
					}
					UUIItem? bagItemTemplate = dangoBrawlPnlBench.BagItemTemplate;
					if (bagItemTemplate != null)
					{
						bagItemTemplate.SetUIActive(false);
					}
					List<UniTask> list = new List<UniTask>();
					List<DangoBrawlBenchItemData>.Enumerator enumerator = benchData.GetItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DangoBrawlBenchItemData current = enumerator.Current;
							list.Add(dangoBrawlPnlBench.AddItemPanel(current, playEnterSeq: false));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll(list.ToArray());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBenchItemPanels_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_00f3;
				}
				goto end_IL_000e;
				IL_00f3:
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPnlBench _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBench dangoBrawlPnlBench = _003C_003E4__this;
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
				if (dangoBrawlPnlBench.OpenParam is ActivityDangoBrawlData actData)
				{
					dangoBrawlPnlBench.ActData = actData;
					UniTask val2 = dangoBrawlPnlBench.CreateBenchItemPanels();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0084;
				}
				goto end_IL_000e;
				IL_0084:
				val.GetResult();
				EventSystem.Instance.Add(EEventName.OnDangoBrawlSelectionChanged, (Action)dangoBrawlPnlBench.OnSelectionChanged);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(dangoBrawlPnlBench.OnShopComposed));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(dangoBrawlPnlBench.OnShopSold));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(dangoBrawlPnlBench.OnBagOperated));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBagUpdated, (Action)dangoBrawlPnlBench.OnBagUpdated);
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(dangoBrawlPnlBench.OnBackpackOrBenchModified));
				EventSystem.Instance.Add(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(dangoBrawlPnlBench.OnBackpackOrBenchModified));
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
	private struct _003CRebuildBenchAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Dictionary<int, DangoBrawlBenchItemData> newDataMap;

		public HashSet<int> oldUids;

		public DangoBrawlPnlBench _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPnlBench dangoBrawlPnlBench = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				}
				List<UniTask> list = new List<UniTask>();
				Dictionary<int, DangoBrawlBenchItemData>.Enumerator enumerator = newDataMap.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, DangoBrawlBenchItemData> current = enumerator.Current;
						if (!oldUids.Contains(current.Key))
						{
							DangoBrawlBenchItemData value = current.Value;
							list.Add(dangoBrawlPnlBench.AddItemPanel(value));
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (list.Count > 0)
				{
					UniTask val2 = UniTask.WhenAll(list.ToArray());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildBenchAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00e0;
				}
				goto end_IL_000e;
				IL_00e0:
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

	public ActivityDangoBrawlData ActData;

	private readonly Dictionary<int, DangoBrawlPnlBagView> BagPanels = new Dictionary<int, DangoBrawlPnlBagView>();

	private readonly Dictionary<int, DangoBrawlPnlBagItemView> BagItemPanels = new Dictionary<int, DangoBrawlPnlBagItemView>();

	private int GridSize;

	private float ItemTipsOffsetY;

	private DangoBrawlItemTipsBase? ItemTips;

	private UUIItem? BagTemplate;

	private UUIItem? BagItemTemplate;

	private DangoBrawlTouchController? Touch => DangoBrawlModel.Instance.GetTouchController();

	private DangoBrawlItemViewRegistry? ViewRegistry => DangoBrawlModel.Instance.GetViewRegistry();

	public UUIItem? HitItem => GetItem(0);

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlSelectionChanged, (Action)OnSelectionChanged);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopComposed, (Delegate)new Action<int, int, int, bool, int[], EDragSourceKind[]>(OnShopComposed));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(OnShopSold));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagOperated, (Delegate)new Action<EBagOpKind, int>(OnBagOperated));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagUpdated, (Action)OnBagUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBackpackModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnBackpackOrBenchModified));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBenchModified, (Delegate)new Action<EDangoBrawlModifyType, int>(OnBackpackOrBenchModified));
	}

	public void SetBagTemplate(UUIItem? template)
	{
		BagTemplate = template;
	}

	public void SetBagItemTemplate(UUIItem? template)
	{
		BagItemTemplate = template;
	}

	public void SetGridSize(int size)
	{
		GridSize = size;
	}

	public void SetItemTips(DangoBrawlItemTipsBase? tips)
	{
		ItemTips = tips;
	}

	public void SetOffsetY(float offsetY)
	{
		ItemTipsOffsetY = offsetY;
	}

	public void SetDragOtherVisualState(bool enable, IReadOnlySet<int>? excludeUids = null)
	{
		foreach (DangoBrawlPnlBagView value in BagPanels.Values)
		{
			if (excludeUids == null || !excludeUids.Contains(value.MyUid))
			{
				value.SetDragOtherVisualState(enable);
			}
		}
		foreach (DangoBrawlPnlBagItemView value2 in BagItemPanels.Values)
		{
			if (excludeUids == null || !excludeUids.Contains(value2.MyUid))
			{
				value2.SetDragOtherVisualState(enable);
			}
		}
	}

	public void RemoveItemPanel(int uid)
	{
		DangoBrawlPnlBagItemView value2;
		if (BagPanels.TryGetValue(uid, out DangoBrawlPnlBagView value))
		{
			ViewRegistry?.Unregister(uid);
			value.Destroy();
			BagPanels.Remove(uid);
			DangoBrawlModel.Instance?.GetTouchController()?.GetContext().ClearSelectionIfMatch(EDragSourceKind.Bench, uid);
		}
		else if (BagItemPanels.TryGetValue(uid, out value2))
		{
			ViewRegistry?.Unregister(uid);
			value2.Destroy();
			BagItemPanels.Remove(uid);
			DangoBrawlModel.Instance?.GetTouchController()?.GetContext().ClearSelectionIfMatch(EDragSourceKind.Bench, uid);
		}
	}

	private void MoveBenchItem(int uid)
	{
		UUIItem item = GetItem(0);
		DangoBrawlBenchItemData dangoBrawlBenchItemData = ActData.BenchData?.GetItem(uid);
		if (item == null || dangoBrawlBenchItemData == null)
		{
			return;
		}
		DangoBrawlViewItemBase dangoBrawlViewItemBase = (DangoBrawlViewItemBase)(((object)BagPanels.GetValueOrDefault(uid)) ?? ((object)BagItemPanels.GetValueOrDefault(uid)));
		UUIItem val = dangoBrawlViewItemBase?.GetRootItem();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			if (val.GetParentAsUIItem() != item)
			{
				DangoBrawlUtil.ReparentMoveKeepWorld(val, item);
			}
			dangoBrawlViewItemBase?.SetDraggableRotation(dangoBrawlBenchItemData.MyRotation);
			if (!dangoBrawlBenchItemData.MyDropLguiPos.HasValue)
			{
				LayoutBenchItem(uid);
			}
			else
			{
				ApplyDropLguiPos(val, dangoBrawlBenchItemData);
			}
		}
	}

	private void ApplyDropLguiPos(UUIItem itemUi, DangoBrawlBenchItemData itemData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(0);
		if (item != null && ((UnrealObject)item).IsValid())
		{
			Nullable myDropLguiPos = itemData.MyDropLguiPos;
			if (myDropLguiPos.HasValue)
			{
				FVector lGUISpaceAbsolutePosition = item.GetLGUISpaceAbsolutePosition();
				(float, float, float, float) uiBounds = DangoBrawlUtil.GetUiBounds(item);
				float width = itemUi.GetWidth();
				float height = itemUi.GetHeight();
				float x = myDropLguiPos.Value.X;
				float y = myDropLguiPos.Value.Y;
				x = Math.Min(x, uiBounds.Item2 - width);
				x = Math.Max(x, uiBounds.Item1);
				y = Math.Min(y, uiBounds.Item3);
				y = Math.Max(y, uiBounds.Item4 + height);
				FVector2D pivot = itemUi.GetPivot();
				float num = x + pivot.X * width;
				float num2 = y - (1f - pivot.Y) * height;
				float num3 = num - lGUISpaceAbsolutePosition.X;
				float num4 = num2 - lGUISpaceAbsolutePosition.Y;
				itemUi.SetUIRelativeLocation(new FVector(num3, num4, 0f));
				itemData.MyDropLguiPos = new FVector2D(x, y);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRebuildBenchAsync_003Ed__27))]
	private UniTask RebuildBenchAsync(Dictionary<int, DangoBrawlBenchItemData> newDataMap, HashSet<int> oldUids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildBenchAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.newDataMap = newDataMap;
		obj.oldUids = oldUids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildBenchAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DangoBrawlViewItemBase? FindBenchPanel(int uid)
	{
		if (BagPanels.TryGetValue(uid, out DangoBrawlPnlBagView value))
		{
			return value;
		}
		if (BagItemPanels.TryGetValue(uid, out DangoBrawlPnlBagItemView value2))
		{
			return value2;
		}
		return null;
	}

	private static bool PanelStateChanged(DangoBrawlViewItemBase panel, DangoBrawlBenchItemData newData)
	{
		if (!(panel.MyItemData is DangoBrawlBenchItemData dangoBrawlBenchItemData))
		{
			return true;
		}
		return dangoBrawlBenchItemData.MyConfigId != newData.MyConfigId;
	}

	public void RefreshItemTips(int selectedUid, EDangoBrawlTipsOperationMode operationMode)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (selectedUid != -1 && ItemTips != null)
		{
			DangoBrawlViewItemBase dangoBrawlViewItemBase = (DangoBrawlViewItemBase)(((object)BagPanels.GetValueOrDefault(selectedUid)) ?? ((object)BagItemPanels.GetValueOrDefault(selectedUid)));
			if (dangoBrawlViewItemBase != null)
			{
				DangoBrawlItemTipsData data = new DangoBrawlItemTipsData
				{
					ItemId = dangoBrawlViewItemBase.MyConfigId,
					ItemUid = selectedUid,
					From = EDangoBrawlItemTipsFrom.Bench,
					GridItem = dangoBrawlViewItemBase.GetRootItem(),
					GridSize = GridSize,
					ChangeY = ItemTipsOffsetY,
					ShowCombine = true,
					OperationMode = operationMode
				};
				UniTaskExtensions.Forget(ItemTips.RefreshAndShow(data));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateBenchItemPanels_003Ed__31))]
	private UniTask CreateBenchItemPanels()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBenchItemPanels_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBenchItemPanels_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddItemPanel_003Ed__32))]
	private UniTask AddItemPanel(DangoBrawlBenchItemData itemData, bool playEnterSeq = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CAddItemPanel_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.playEnterSeq = playEnterSeq;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddItemPanel_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBagPanel_003Ed__33))]
	private UniTask CreateBagPanel(DangoBrawlBenchItemData itemData, bool playEnterSeq)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBagPanel_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.playEnterSeq = playEnterSeq;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBagPanel_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBagItemPanel_003Ed__34))]
	private UniTask CreateBagItemPanel(DangoBrawlBenchItemData itemData, bool playEnterSeq)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBagItemPanel_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.playEnterSeq = playEnterSeq;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBagItemPanel_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int CalcGridIndex(FVector2D lguiPos)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(0);
		int num = ActData?.BenchData?.GetAreaCount() ?? 1;
		if (item == null || !((UnrealObject)item).IsValid() || num <= 1)
		{
			return 0;
		}
		(float, float, float, float) uiBounds = DangoBrawlUtil.GetUiBounds(item);
		float num2 = uiBounds.Item2 - uiBounds.Item1;
		if (num2 <= 0f)
		{
			return 0;
		}
		float num3 = (lguiPos.X - uiBounds.Item1) / num2;
		return Math.Max(0, Math.Min(num - 1, (int)Math.Floor(num3 * (float)num)));
	}

	private int PickLeastLoadedArea(int selfUid, int n)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (n <= 1)
		{
			return 0;
		}
		int[] array = new int[n];
		List<DangoBrawlBenchItemData> list = ActData.BenchData?.GetItemList();
		if (list != null)
		{
			foreach (DangoBrawlBenchItemData item in list)
			{
				if (item.MyUid != selfUid && item.MyDropLguiPos.HasValue)
				{
					FVector2D value = item.MyDropLguiPos.Value;
					UUIItem val = FindBenchPanel(item.MyUid)?.GetRootItem();
					float num = value.X;
					if (val != null && ((UnrealObject)val).IsValid())
					{
						num = value.X + val.GetWidth() * 0.5f;
					}
					int num2 = CalcGridIndex(new FVector2D(num, value.Y));
					if (num2 >= 0 && num2 < n)
					{
						array[num2]++;
					}
				}
			}
		}
		int num3 = int.MaxValue;
		List<int> list2 = new List<int>();
		for (int i = 0; i < n; i++)
		{
			if (array[i] < num3)
			{
				num3 = array[i];
				list2.Clear();
				list2.Add(i);
			}
			else if (array[i] == num3)
			{
				list2.Add(i);
			}
		}
		return list2[Random.Shared.Next(list2.Count)];
	}

	private void LayoutBenchItem(int uid)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBenchItemData dangoBrawlBenchItemData = ActData.BenchData?.GetItem(uid);
		UUIItem item = GetItem(0);
		if (dangoBrawlBenchItemData == null || item == null || !((UnrealObject)item).IsValid())
		{
			return;
		}
		UUIItem val = ((UiPanelBase)(((object)BagPanels.GetValueOrDefault(uid)) ?? ((object)BagItemPanels.GetValueOrDefault(uid))))?.GetRootItem();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			int num = ActData.BenchData?.GetAreaCount() ?? 1;
			(float, float, float, float) uiBounds = DangoBrawlUtil.GetUiBounds(item);
			float num2 = (uiBounds.Item2 - uiBounds.Item1) / (float)num;
			float width = val.GetWidth();
			float height = val.GetHeight();
			int num3 = PickLeastLoadedArea(uid, num);
			float num4 = uiBounds.Item1 + (float)num3 * num2;
			float num5;
			if (width > num2)
			{
				num5 = num4 + num2 * 0.5f - width * 0.5f;
			}
			else
			{
				float num6 = Math.Max(0f, num2 - width);
				num5 = num4 + (float)Random.Shared.NextDouble() * num6;
			}
			float num7 = Math.Max(0f, uiBounds.Item3 - uiBounds.Item4 - height);
			float num8 = uiBounds.Item4 + height + (float)Random.Shared.NextDouble() * num7;
			dangoBrawlBenchItemData.MyDropLguiPos = new FVector2D(num5, num8);
			ApplyDropLguiPos(val, dangoBrawlBenchItemData);
		}
	}

	private void OnShopComposed(int mainUid, int uid, int configId, bool toBench, int[] sourceUids, EDragSourceKind[] sourceKinds)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < sourceUids.Length; i++)
		{
			if (((i >= sourceKinds.Length) ? EDragSourceKind.Bag : sourceKinds[i]) == EDragSourceKind.Bench)
			{
				RemoveItemPanel(sourceUids[i]);
			}
		}
		if (toBench)
		{
			DangoBrawlBenchItemData dangoBrawlBenchItemData = ActData.BenchData?.GetItem(uid);
			if (dangoBrawlBenchItemData != null)
			{
				UniTaskExtensions.Forget(AddItemPanel(dangoBrawlBenchItemData));
			}
		}
	}

	private void OnShopSold(int uid)
	{
		RemoveItemPanel(uid);
	}

	private void OnBackpackOrBenchModified(EDangoBrawlModifyType type, int _)
	{
		if (type != EDangoBrawlModifyType.Modify)
		{
			RefreshBagItemGuideLines();
		}
	}

	private void RefreshBagItemGuideLines()
	{
		foreach (DangoBrawlPnlBagItemView value in BagItemPanels.Values)
		{
			value.RebuildCombineGuideLinesIfShowing();
		}
	}

	private void OnBagOperated(EBagOpKind kind, int uid)
	{
		if ((uint)kind > 2u && kind == EBagOpKind.BenchToBench)
		{
			MoveBenchItem(uid);
			FindBenchPanel(uid)?.PlayEnterSequence("BgReturn");
		}
	}

	private void OnBagUpdated()
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, DangoBrawlBenchItemData> dictionary = new Dictionary<int, DangoBrawlBenchItemData>();
		if (ActData.BenchData != null)
		{
			foreach (DangoBrawlBenchItemData item in ActData.BenchData.GetItemList())
			{
				dictionary.Add(item.MyUid, item);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.UnionWith(BagPanels.Keys);
		hashSet.UnionWith(BagItemPanels.Keys);
		foreach (int item2 in hashSet)
		{
			if (!dictionary.ContainsKey(item2))
			{
				RemoveItemPanel(item2);
			}
		}
		foreach (KeyValuePair<int, DangoBrawlBenchItemData> item3 in dictionary)
		{
			if (!hashSet.Contains(item3.Key))
			{
				continue;
			}
			DangoBrawlViewItemBase dangoBrawlViewItemBase = FindBenchPanel(item3.Key);
			if (dangoBrawlViewItemBase != null)
			{
				bool flag = PanelStateChanged(dangoBrawlViewItemBase, item3.Value);
				dangoBrawlViewItemBase.BindData(ActData, item3.Value, GridSize);
				if (flag)
				{
					dangoBrawlViewItemBase.RefreshView();
					item3.Value.MyDropLguiPos = null;
					LayoutBenchItem(item3.Key);
				}
			}
		}
		UniTaskExtensions.Forget(RebuildBenchAsync(dictionary, hashSet));
	}

	private void OnSelectionChanged()
	{
		DangoBrawlSelection dangoBrawlSelection = DangoBrawlModel.Instance?.GetTouchController()?.GetContext().GetSelection();
		int num = ((dangoBrawlSelection != null && dangoBrawlSelection.Source == EDragSourceKind.Bench) ? dangoBrawlSelection.Id : (-1));
		foreach (DangoBrawlPnlBagView value in BagPanels.Values)
		{
			value.SetSelectedVisualState(value.MyUid == num);
		}
		foreach (DangoBrawlPnlBagItemView value2 in BagItemPanels.Values)
		{
			value2.SetSelectedVisualState(value2.MyUid == num);
		}
	}

	public void CollectPanelUids(List<int> result)
	{
		result.AddRange(BagPanels.Keys);
		result.AddRange(BagItemPanels.Keys);
	}

	public DangoBrawlViewItemBase? DetachPanel(int uid)
	{
		DangoBrawlViewItemBase dangoBrawlViewItemBase = null;
		DangoBrawlPnlBagItemView value2;
		if (BagPanels.TryGetValue(uid, out DangoBrawlPnlBagView value))
		{
			dangoBrawlViewItemBase = value;
			BagPanels.Remove(uid);
		}
		else if (BagItemPanels.TryGetValue(uid, out value2))
		{
			dangoBrawlViewItemBase = value2;
			BagItemPanels.Remove(uid);
		}
		if (dangoBrawlViewItemBase == null)
		{
			return null;
		}
		ViewRegistry?.Unregister(uid);
		Touch?.GetContext().ClearSelectionIfMatch(EDragSourceKind.Bench, uid);
		return dangoBrawlViewItemBase;
	}

	public void AcceptPanel(DangoBrawlViewItemBase panel, DangoBrawlItemBase itemData, bool playEnterSeq = true)
	{
		if (!(itemData is DangoBrawlBenchItemData dangoBrawlBenchItemData))
		{
			return;
		}
		UUIItem item = GetItem(0);
		if (item == null)
		{
			return;
		}
		panel.Migrate(item, EDragSourceKind.Bench, dangoBrawlBenchItemData, GridSize);
		if (!(panel is DangoBrawlPnlBagView value))
		{
			if (panel is DangoBrawlPnlBagItemView value2)
			{
				BagItemPanels[dangoBrawlBenchItemData.MyUid] = value2;
			}
		}
		else
		{
			BagPanels[dangoBrawlBenchItemData.MyUid] = value;
		}
		UUIItem rootItem = panel.GetRootItem();
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			if (dangoBrawlBenchItemData.MyDropLguiPos.HasValue)
			{
				ApplyDropLguiPos(rootItem, dangoBrawlBenchItemData);
			}
			else
			{
				LayoutBenchItem(dangoBrawlBenchItemData.MyUid);
			}
		}
		DangoBrawlModel.Instance.GetViewRegistry()?.Register(dangoBrawlBenchItemData.MyUid, panel);
		if (panel is ICombineLineOwner owner)
		{
			DangoBrawlModel.Instance.GetViewRegistry()?.RegisterLineOwner(dangoBrawlBenchItemData.MyUid, owner);
		}
		if (playEnterSeq)
		{
			panel.PlayEnterSequence("BgReturn");
		}
	}

	public bool TryRefreshPanel(int uid)
	{
		DangoBrawlViewItemBase dangoBrawlViewItemBase = (DangoBrawlViewItemBase)(((object)BagPanels.GetValueOrDefault(uid)) ?? ((object)BagItemPanels.GetValueOrDefault(uid)));
		if (dangoBrawlViewItemBase == null)
		{
			return false;
		}
		MoveBenchItem(uid);
		dangoBrawlViewItemBase.RefreshView();
		return true;
	}

	public void FallbackAddItemPanel(int uid, bool playEnterSeq = true)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBenchItemData dangoBrawlBenchItemData = ActData.BenchData?.GetItem(uid);
		if (dangoBrawlBenchItemData != null)
		{
			UniTaskExtensions.Forget(AddItemPanel(dangoBrawlBenchItemData, playEnterSeq));
		}
	}
}
