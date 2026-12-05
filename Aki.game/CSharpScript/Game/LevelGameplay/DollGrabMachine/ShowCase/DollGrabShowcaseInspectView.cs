using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.ShowCase;

public class DollGrabShowcaseInspectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePreviewGrid_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseInspectView _003C_003E4__this;

		public DollItemInfo dollItemInfo;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseInspectView dollGrabShowcaseInspectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)dollGrabShowcaseInspectView.CreateItemActor()).GetOwner();
					ShowcaseInspectGrid showcaseInspectGrid = new ShowcaseInspectGrid();
					showcaseInspectGrid.SetDollItemInfo(dollItemInfo);
					dollGrabShowcaseInspectView.PreviewGridList.Add(showcaseInspectGrid);
					UniTask val = showcaseInspectGrid.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePreviewGrid_003Ed__13>(ref val2, ref this);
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
	private struct _003CInitAllPreviewGrid_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseInspectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseInspectView dollGrabShowcaseInspectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<DollItemInfo> currentDollItemInfoList = DollGrabShowcaseController.Instance.GetCurrentDollItemInfoList();
					dollGrabShowcaseInspectView.PreviewGridList.Clear();
					List<UniTask> list = new List<UniTask>();
					List<DollItemInfo>.Enumerator enumerator = currentDollItemInfoList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DollItemInfo current = enumerator.Current;
							list.Add(dollGrabShowcaseInspectView.CreatePreviewGrid(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAllPreviewGrid_003Ed__14>(ref val2, ref this);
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
				dollGrabShowcaseInspectView.GetItem(2).SetUIActive(false);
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
	private struct _003CInitCaption_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseInspectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseInspectView dollGrabShowcaseInspectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabShowcaseInspectView.CaptionItem = new PopupCaptionItem();
					UniTask val = dollGrabShowcaseInspectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)dollGrabShowcaseInspectView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__10>(ref val2, ref this);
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
				dollGrabShowcaseInspectView.CaptionItem.SetCloseCallBack(dollGrabShowcaseInspectView.CloseClick);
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
	private struct _003CInitDeActiveItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseInspectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseInspectView dollGrabShowcaseInspectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dollGrabShowcaseInspectView.DeActiveItem = new FunctionalPanelConditionLock();
					dollGrabShowcaseInspectView.DeActiveItem.ButtonCallBack = dollGrabShowcaseInspectView.OnJumpBtnClick;
					UniTask val = dollGrabShowcaseInspectView.DeActiveItem.CreateByActorAsync(((UActorComponent)dollGrabShowcaseInspectView.GetItem(11)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDeActiveItem_003Ed__11>(ref val2, ref this);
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseInspectView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseInspectView dollGrabShowcaseInspectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				if (dollGrabShowcaseInspectView.IsFirstShow)
				{
					dollGrabShowcaseInspectView.IsFirstShow = false;
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					DollGrabShowcaseController.Instance.OpenAllViewCamera((ELevelEventState _) =>
					{
						customPromise.SetResult(true);
					});
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplementImplement_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				goto end_IL_000e;
				IL_011b:
				val2.GetResult();
				dollGrabShowcaseInspectView.InitAllPreviewGridTransform();
				goto end_IL_000e;
				IL_00b1:
				val.GetResult();
				UniTask val3 = TimerSystem.GameplayTimeInstance.Wait(20f, (Stat)null);
				val2 = val3.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__8>(ref val2, ref this);
					return;
				}
				goto IL_011b;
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabShowcaseInspectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DollGrabShowcaseInspectView dollGrabShowcaseInspectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						dollGrabShowcaseInspectView.InitCaption(),
						dollGrabShowcaseInspectView.InitDeActiveItem(),
						dollGrabShowcaseInspectView.InitAllPreviewGrid(),
						DollGrabShowcaseController.Instance.InitAllDollShowcaseActors()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private FunctionalPanelConditionLock? DeActiveItem;

	private readonly List<ShowcaseInspectGrid> PreviewGridList = new List<ShowcaseInspectGrid>();

	private bool IsFirstShow = true;

	protected override void OnRegisterComponent()
	{
		int num = 13;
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
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnActiveBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshCollect();
		RefreshReward();
		RefreshBtnState();
		RefreshDeliveryState();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__8))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		DollGrabShowcaseController.Instance.ExitDollGrabGameplay();
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__10))]
	private UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDeActiveItem_003Ed__11))]
	private UniTask InitDeActiveItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDeActiveItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDeActiveItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem CreateItemActor()
	{
		UUIItem item = GetItem(2);
		return LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)GetItem(1));
	}

	[AsyncStateMachine(typeof(_003CCreatePreviewGrid_003Ed__13))]
	private UniTask CreatePreviewGrid(DollItemInfo dollItemInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePreviewGrid_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dollItemInfo = dollItemInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePreviewGrid_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitAllPreviewGrid_003Ed__14))]
	private UniTask InitAllPreviewGrid()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAllPreviewGrid_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAllPreviewGrid_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitAllPreviewGridTransform()
	{
		foreach (ShowcaseInspectGrid previewGrid in PreviewGridList)
		{
			previewGrid.InitTransform();
		}
	}

	private void RefreshCollect()
	{
		IDollCollectData collectData = DollGrabShowcaseController.Instance.GetCollectData();
		if (collectData == null)
		{
			GetItem(3).SetUIActive(false);
			return;
		}
		GetItem(3).SetUIActive(true);
		GetText(4).SetText(collectData.CurrentCollectCount.ToString(), true);
		GetText(5).SetText("/" + collectData.TotalCollectCount, true);
	}

	private void RefreshReward()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (!DollGrabShowcaseController.Instance.IsEndlessMode)
		{
			GetItem(6).SetUIActive(false);
			return;
		}
		IDollGrabInfiniteShowCaseRewardData currentScoreRewardData = DollGrabShowcaseController.Instance.CurrentScoreRewardData;
		if (currentScoreRewardData == null)
		{
			GetItem(6).SetUIActive(false);
			return;
		}
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(currentScoreRewardData.DropId);
		if (!dropPackage.HasValue)
		{
			GetItem(6).SetUIActive(false);
			return;
		}
		GetItem(6).SetUIActive(true);
		GetText(7).SetText(currentScoreRewardData.GetRewardIndex + "/" + currentScoreRewardData.NextRewardIndex, true);
		DropPackage value = dropPackage.Value;
		int? valueOrNull = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)value.DropPreview(), 3);
		UUIText? text = GetText(8);
		int? num = valueOrNull;
		text.SetText("x" + num, true);
		bool uIActive = currentScoreRewardData.GetRewardIndex >= currentScoreRewardData.NextRewardIndex;
		GetItem(9).SetUIActive(uIActive);
	}

	private void RefreshBtnState()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		int conditionId = DollGrabShowcaseController.Instance.ConditionId;
		if (conditionId > 0)
		{
			flag = LevelGeneralController.Instance.CheckCondition(conditionId.ToString(), null, true);
		}
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(flag);
		DeActiveItem.SetActive(!flag);
		if (!flag)
		{
			Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(conditionId);
			if (conditionGroupConfig.HasValue)
			{
				FunctionalPanelConditionLock? deActiveItem = DeActiveItem;
				ConditionGroup value = conditionGroupConfig.Value;
				deActiveItem.SetTextByTextId(value.HintText);
			}
		}
	}

	private void RefreshDeliveryState()
	{
		GetItem(12).SetUIActive(false);
		DollGrabShowcaseController.Instance.SetDeliveryCompleteCallback(() =>
		{
			GetItem(12).SetUIActive(true);
			List<RewardItemData> itemList = DollGrabModel.Instance.DollDeliveryRewardData;
			if (itemList.Count > 0)
			{
				ItemRewardController.Instance.OpenCommonRewardView(1009, itemList, () =>
				{
					DollGrabModel.Instance.DollDeliveryRewardData.RemoveRange(0, itemList.Count);
				});
			}
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DollGrabShowcaseInspectView");
		});
	}

	private void OnActiveBtn()
	{
		CloseMe();
		DollGrabShowcaseController.Instance.EndToEndlessMode = true;
		DollGrabShowcaseController.Instance.ChangeShowcasePerformanceState(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]);
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void OnJumpBtnClick()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		int conditionId = DollGrabShowcaseController.Instance.ConditionId;
		if (conditionId <= 0)
		{
			return;
		}
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(conditionId);
		if (groupConditionIds == null)
		{
			return;
		}
		int[] array = groupConditionIds;
		foreach (int conditionId2 in array)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId2);
			if (!conditionConfig.HasValue)
			{
				continue;
			}
			Nullable val = conditionConfig;
			Condition value = val.Value;
			if (StringUtils.IsEmpty(value.Description))
			{
				continue;
			}
			int accessType = -1;
			value = val.Value;
			if (value.AccessId > 0)
			{
				GetWayConfig instance = GetWayConfig.Instance;
				value = val.Value;
				Nullable configById = instance.GetConfigById(value.AccessId);
				int num;
				if (!configById.HasValue)
				{
					num = -1;
				}
				else
				{
					AccessPath valueOrDefault = configById.GetValueOrDefault();
					num = valueOrDefault.SkipName;
				}
				accessType = num;
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId2
			};
			value = val.Value;
			activityConditionData.ConditionTextId = value.Description;
			activityConditionData.IsFinished = false;
			value = val.Value;
			activityConditionData.AccessId = value.AccessId;
			activityConditionData.AccessType = accessType;
			ActivityConditionData item = activityConditionData;
			list.Add(item);
		}
		ConditionGroupData param = new ConditionGroupData(conditionId, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}
}
