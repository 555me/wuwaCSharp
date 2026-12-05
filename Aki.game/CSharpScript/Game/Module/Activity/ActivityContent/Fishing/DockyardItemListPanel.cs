using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardItemListPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int EmptyItem = 0;

		public const int Count = 1;

		public const int ListItem = 2;

		public const int GridItem = 3;

		public const int Title = 4;

		public const int TitleSprite = 5;

		public const int HelpBtn = 6;

		public const int DragTips = 7;

		public const int TimeItem = 8;

		public const int TimeTips = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLoopScroll_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListPanel dockyardItemListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILoopScrollViewComponent? loopScrollViewComponent = dockyardItemListPanel.GetLoopScrollViewComponent(2);
					AActor owner = ((UActorComponent)dockyardItemListPanel.GetItem(3)).GetOwner();
					dockyardItemListPanel.LoopScroll = new LoopScrollView<DockyardItemListItem, DockyardItemBlockOriginalData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), dockyardItemListPanel.InitGridItem, isAsync: true);
					UniTask val = dockyardItemListPanel.RefreshListItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLoopScroll_003Ed__10>(ref val2, ref this);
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListPanel dockyardItemListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardItemListPanel.PanelModel.RefreshShowItemList();
					UniTask val = dockyardItemListPanel.RefreshListItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__17>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListPanel dockyardItemListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardItemListPanel.TipsSequence = new UiSequencePlayer(dockyardItemListPanel.GetItem(7));
					UniTask val = dockyardItemListPanel.InitLoopScroll();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				dockyardItemListPanel.InitTitle();
				dockyardItemListPanel.SetCountText();
				dockyardItemListPanel.InitHelpItem();
				dockyardItemListPanel.InitTimeItem();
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
	private struct _003CPlayHideSequence_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListPanel dockyardItemListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardItemListPanel.TipsSequence.StopSequenceByKey("Show", needEvent: false, toLastFrame: true);
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = dockyardItemListPanel.TipsSequence.PlaySequenceAsync("Hide", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHideSequence_003Ed__23>(ref val2, ref this);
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
				UUIItem? item = dockyardItemListPanel.GetItem(7);
				if (item != null)
				{
					item.SetUIActive(false);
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
	private struct _003CPlayShowSequence_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListPanel dockyardItemListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardItemListPanel.TipsSequence.StopSequenceByKey("Hide", needEvent: false, toLastFrame: true);
					UUIItem? item = dockyardItemListPanel.GetItem(7);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = dockyardItemListPanel.TipsSequence.PlaySequenceAsync("Show", stopPromise);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayShowSequence_003Ed__22>(ref val2, ref this);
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
	private struct _003CRefreshListItem_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardItemListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardItemListPanel dockyardItemListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<DockyardItemBlockOriginalData> showItemList = dockyardItemListPanel.PanelModel.ShowItemList;
					dockyardItemListPanel.LoopScroll.SetTargetRootComponentActive(showItemList.Count > 0);
					UUIItem? item = dockyardItemListPanel.GetItem(0);
					if (item != null)
					{
						item.SetUIActive(showItemList.Count == 0);
					}
					if (showItemList.Count <= 0)
					{
						goto IL_00bc;
					}
					UniTask val = dockyardItemListPanel.LoopScroll.RefreshByDataAsync(showItemList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshListItem_003Ed__20>(ref val2, ref this);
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
				goto IL_00bc;
				IL_00bc:
				dockyardItemListPanel.SetCountText();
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

	private LoopScrollView<DockyardItemListItem, DockyardItemBlockOriginalData> LoopScroll;

	public DockyardItemListPanelModel PanelModel;

	private readonly Transform DragTipsWorldTrans = Transform.Create();

	private readonly Vector TempVector = Vector.Create();

	private IItemRange ViewportItemRange;

	private UUIItem DragTipsItem;

	private bool DragTipsActive;

	private UiSequencePlayer TipsSequence;

	protected override void OnRegisterComponent()
	{
		PanelModel = OpenParam as DockyardItemListPanelModel;
		PanelModel.RegisterPanel(this);
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003CInitLoopScroll_003Ed__10))]
	private UniTask InitLoopScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLoopScroll_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLoopScroll_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void InitTitle()
	{
		UUIText text = GetText(4);
		bool flag = !StringUtils.IsBlank(PanelModel.ComponentData.TitleText);
		((UUIItem)text).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, PanelModel.ComponentData.TitleText);
		}
	}

	protected void SetCountText()
	{
		UUIText text = GetText(1);
		string text2 = PanelModel.ComponentData.GetCountText?.Invoke();
		bool flag = text2 != null && !StringUtils.IsBlank(text2);
		((UUIItem)text).SetUIActive(flag);
		if (flag)
		{
			text.SetText(text2, true);
		}
	}

	protected void InitHelpItem()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(6);
		UUIExtendButtonComponent val = (UUIExtendButtonComponent)(object)((button is UUIExtendButtonComponent) ? button : null);
		bool flag = PanelModel.ComponentData.HelpBtnId != 0;
		((ULGUIBehaviour)val).RootUIComp.Get().SetUIActive(flag);
		if (flag)
		{
			val.HelpGroupId = PanelModel.ComponentData.HelpBtnId;
		}
	}

	protected void InitTimeItem()
	{
		UUIItem? item = GetItem(8);
		bool flag = !StringUtils.IsBlank(PanelModel.ComponentData.TimeText);
		item.SetUIActive(flag);
		if (flag)
		{
			UUIText text = GetText(9);
			LguiUtil.Instance.SetLocalTextNew(text, "Fishing_CageTime", new _003C_003Ez__ReadOnlySingleElementList<object>(PanelModel.ComponentData.TimeText));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		DragTipsItem = GetItem(7);
		DragTipsActive = DragTipsItem.bIsUIActive;
		SetDragTipsActive(isActive: false);
		Transform dragTipsWorldTrans = DragTipsWorldTrans;
		FTransform val = ((USceneComponent)DragTipsItem).K2_GetComponentToWorld();
		dragTipsWorldTrans.FromUeTransform(ref val);
		FVector2D pivot = DragTipsItem.GetPivot();
		ViewportItemRange = new ItemRange
		{
			Left = (0f - pivot.X) * DragTipsItem.Width,
			Right = (1f - pivot.X) * DragTipsItem.Width,
			Top = (1f - pivot.Y) * DragTipsItem.Height,
			Bottom = (0f - pivot.Y) * DragTipsItem.Height
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__17))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		TipsSequence.Clear();
	}

	private DockyardItemListItem InitGridItem()
	{
		return new DockyardItemListItem
		{
			OpenParam = PanelModel
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshListItem_003Ed__20))]
	public UniTask RefreshListItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshListItem_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshListItem_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckInViewport()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0, createIfNotExist: true);
		TempVector.Set((double)pointerEventData.worldPoint.X, 0.0, (double)pointerEventData.worldPoint.Z);
		Transform dragTipsWorldTrans = DragTipsWorldTrans;
		FTransform val = ((USceneComponent)DragTipsItem).K2_GetComponentToWorld();
		dragTipsWorldTrans.FromUeTransform(ref val);
		DragTipsWorldTrans.InverseTransformPosition(TempVector, TempVector);
		if (TempVector.X < (double)ViewportItemRange.Left || TempVector.X > (double)ViewportItemRange.Right)
		{
			return false;
		}
		if (TempVector.Y < (double)ViewportItemRange.Bottom || TempVector.Y > (double)ViewportItemRange.Top)
		{
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CPlayShowSequence_003Ed__22))]
	private UniTask PlayShowSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayShowSequence_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayShowSequence_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHideSequence_003Ed__23))]
	private UniTask PlayHideSequence()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHideSequence_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHideSequence_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetDragTipsActive(bool isActive)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (DragTipsActive != isActive)
		{
			DragTipsActive = isActive;
			if (isActive)
			{
				PlayShowSequence();
			}
			else
			{
				PlayHideSequence();
			}
			List<DockyardItemBlockOriginalData> showItemList = PanelModel.ShowItemList;
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(showItemList.Count == 0 && !isActive);
			}
		}
	}

	public void RefreshListItemStateByIncId(int incId)
	{
		int num = PanelModel.ShowItemList.FindIndex((DockyardItemBlockOriginalData item) => item.IncId == incId);
		if (num >= 0)
		{
			LoopScroll.UnsafeGetGridProxy(num)?.RefreshToggleState();
		}
	}

	public void RefreshListItemRedDot(int itemId)
	{
		for (int i = 0; i < PanelModel.ShowItemList.Count; i++)
		{
			if (PanelModel.ShowItemList[i].ItemId == itemId && i >= LoopScroll.StartGridIndex && i <= LoopScroll.EndGridIndex)
			{
				LoopScroll.UnsafeGetGridProxy(i)?.RefreshRedDot();
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (PanelModel.ShowItemList.Count <= 0)
		{
			return null;
		}
		UUIItem gridByDisplayIndex = LoopScroll.GetGridByDisplayIndex(0);
		if (gridByDisplayIndex == null)
		{
			return null;
		}
		return new UUIItem[2] { gridByDisplayIndex, gridByDisplayIndex };
	}
}
