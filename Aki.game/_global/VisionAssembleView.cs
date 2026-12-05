using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionAssembleView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EOperation
	{
		Empty,
		Save,
		Use,
		HasUsing
	}

	private enum EComponent
	{
		CaptionItem,
		CurrentSuitItem,
		SuitScroller,
		SuitItem,
		LeftDownItem,
		FilterItem,
		SuitFilterItem,
		CurrentSaveText,
		CurrentInfoItem,
		CompareInfoItem,
		AttributeScroller,
		ToTopBtn,
		DeleteBtn,
		CompareToggle,
		EmptyItem,
		ConfirmButtonItem,
		TextureMaskItem,
		CompareMask,
		MiddleEmptyItem,
		TurnAnimationItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnClickReNameBtn_003Eb__49_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public VisionAssembleView _003C_003E4__this;

		public string input;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleView visionAssembleView = _003C_003E4__this;
			ErrorCode result;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					val = VisionEquipGroupController.Instance.RequestChangeVisionGroupName(visionAssembleView.CurrentSelectedIndex, input).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COnClickReNameBtn_003Eb__49_0_003Ed>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003C_003CSaveCurrentIndexGroup_003Eb__47_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

		public VisionAssembleView _003C_003E4__this;

		public string input;

		private Awaiter<ErrorCode> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleView visionAssembleView = _003C_003E4__this;
			ErrorCode result;
			try
			{
				Awaiter<ErrorCode> val;
				if (num != 0)
				{
					val = VisionEquipGroupController.Instance.RequestAddVisionEquipGroup(visionAssembleView.CurrentRoleId, input).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003CSaveCurrentIndexGroup_003Eb__47_0_003Ed>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CInitDropDown_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionAssembleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleView visionAssembleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionAssembleView.CommonDropDown = new CommonDropDown<int, int>(visionAssembleView.GetItem(6), visionAssembleView.CreateDropDownItem, visionAssembleView.CreateTitleItem);
					UniTask val = visionAssembleView.CommonDropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDropDown_003Ed__29>(ref val2, ref this);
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
				IReadOnlyList<PhantomFetterGroup> fetterGroupArray = PhantomBattleConfig.Instance.GetFetterGroupArray();
				visionAssembleView.FetterSuitFilterArray.Add(0);
				if (fetterGroupArray != null)
				{
					IEnumerator<PhantomFetterGroup> enumerator = fetterGroupArray.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomFetterGroup current = enumerator.Current;
							visionAssembleView.FetterSuitFilterArray.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
				}
				visionAssembleView.CommonDropDown.SetOnSelectCall(visionAssembleView.OnDropDownSelectCall);
				visionAssembleView.CommonDropDown.SetShowType(ECommonDropDownShowType.Up);
				visionAssembleView.CommonDropDown.InitScroll(visionAssembleView.FetterSuitFilterArray, visionAssembleView.GetDropDownTextId, visionAssembleView.CurrentSelectSuitIndex);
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
	private struct _003COnBeforeStartAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionAssembleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleView visionAssembleView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				switch (num)
				{
				default:
					visionAssembleView.CurrentRoleId = (int)(visionAssembleView.OpenParam ?? ((object)0));
					visionAssembleView.CaptionItem = new PopupCaptionItem(visionAssembleView.GetItem(0));
					visionAssembleView.CaptionItem.SetCloseCallBack(visionAssembleView.OnCloseBtnClick);
					visionAssembleView.StaticItem = new VisionAssembleStaticItem();
					val2 = visionAssembleView.StaticItem.CreateByActorAsync(((UActorComponent)visionAssembleView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00de;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00de;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0213;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0213:
					val.GetResult();
					visionAssembleView.CurrentTopItem.SetReBtnActive(state: false);
					visionAssembleView.AttributeLayout = new GenericScrollViewNew<VisionAssembleAttrScrollItem, VisionAssembleAttrData>(visionAssembleView.GetScrollViewWithScrollbar(10), visionAssembleView.InitItem);
					visionAssembleView.ConfirmButtonItem = new ButtonItem(visionAssembleView.GetItem(15));
					visionAssembleView.ConfirmButtonItem.SetFunction(visionAssembleView.OnClickConfirmButton);
					loopScrollViewComponent = visionAssembleView.GetLoopScrollViewComponent(2);
					owner = ((UActorComponent)visionAssembleView.GetItem(3)).GetOwner();
					visionAssembleView.AssembleListLayout = new LoopScrollView<VisionAssembleScrollItem, VisionAssembleScrollItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), visionAssembleView.InitAssembleItem);
					visionAssembleView.FilterEntrance = new FilterEntrance<int>(visionAssembleView.GetItem(5), visionAssembleView.OnFilterRefresh);
					val2 = visionAssembleView.InitDropDown();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					break;
					IL_00de:
					val.GetResult();
					visionAssembleView.StaticItem.BindClickCallBack(visionAssembleView.OnClickStaticItem);
					visionAssembleView.StaticItem.SetActive(visibility: true);
					visionAssembleView.CompareTopItem = new VisionAssembleTopItem();
					val2 = visionAssembleView.CompareTopItem.CreateByActorAsync(((UActorComponent)visionAssembleView.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_017f;
					IL_017f:
					val.GetResult();
					visionAssembleView.CompareTopItem.BindClickReNameCallBack(visionAssembleView.OnClickReNameBtn);
					visionAssembleView.CurrentTopItem = new VisionAssembleTopItem();
					val2 = visionAssembleView.CurrentTopItem.CreateByActorAsync(((UActorComponent)visionAssembleView.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_0213;
				}
				val.GetResult();
				UUIItem? item = visionAssembleView.GetItem(19);
				object obj;
				if (item == null)
				{
					obj = null;
				}
				else
				{
					AActor owner2 = ((UActorComponent)item).GetOwner();
					obj = ((owner2 != null) ? owner2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
				}
				TArray<UActorComponent> val3 = (TArray<UActorComponent>)obj;
				if (val3 != null)
				{
					int num2 = val3.Num();
					for (int i = 0; i < num2; i++)
					{
						UActorComponent val4 = val3.Get(i);
						UUIInturnAnimController val5 = (UUIInturnAnimController)(object)((val4 is UUIInturnAnimController) ? val4 : null);
						if (val5 != null && val5.AnimName == "Start_R")
						{
							visionAssembleView.AttributeTurnAniComponentR = val5;
							visionAssembleView.AttributeTurnAniComponentR.PlayFromIndex = 1;
						}
						if (val5 != null && val5.AnimName == "Start_L")
						{
							visionAssembleView.AttributeTurnAniComponentL = val5;
							visionAssembleView.AttributeTurnAniComponentL.PlayFromIndex = 1;
						}
					}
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
	private struct _003COnCreateAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = VisionEquipGroupController.Instance.RequestVisionEquipGroupInfo();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__25>(ref val2, ref this);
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

	private const int EMPTYSELECTINDEX = 999;

	private const int STATICINDEX = -1;

	private readonly EFilterSortGroupId UseWayId = EFilterSortGroupId.VisionAssemble;

	private List<int> CurrentShowingGroupList = new List<int>();

	private int CurrentRoleId;

	private PopupCaptionItem? CaptionItem;

	private VisionAssembleStaticItem? StaticItem;

	private VisionAssembleTopItem? CompareTopItem;

	private VisionAssembleTopItem? CurrentTopItem;

	private FilterEntrance<int>? FilterEntrance;

	private readonly List<int> FetterSuitFilterArray = new List<int>();

	private int CurrentSelectSuitIndex;

	private CommonDropDown<int, int>? CommonDropDown;

	private GenericScrollViewNew<VisionAssembleAttrScrollItem, VisionAssembleAttrData>? AttributeLayout;

	private LoopScrollView<VisionAssembleScrollItem, VisionAssembleScrollItemData>? AssembleListLayout;

	private ButtonItem? ConfirmButtonItem;

	private int CurrentSelectedIndex = 999;

	private bool CompareMode;

	private UUIInturnAnimController? AttributeTurnAniComponentR;

	private UUIInturnAnimController? AttributeTurnAniComponentL;

	private List<VisionAssembleScrollItemData>? ShowList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIExtendToggle)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem))
		};
		int num = 3;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (13, new Action<EToggleState>(OnCompareToggle));
		num2++;
		span[num2] = (11, new Action(OnClickToTopBtn));
		num2++;
		span[num2] = (12, new Action(OnClickDeleteBtn));
		BtnBindInfo = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__25))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnVisionGroupDataUpdate, (Action)OnVisionGroupDataUpdate);
		EventSystem.Instance.Add(EEventName.OnVisionGroupDataAdd, (Action)OnVisionGroupDataAdd);
		EventSystem.Instance.Add(EEventName.OnVisionGroupDataDelete, (Action)OnVisionGroupDataDelete);
		EventSystem.Instance.Add(EEventName.OnVisionGroupDataToTop, (Action)OnVisionGroupDataToTop);
		EventSystem.Instance.Add(EEventName.OnVisionGroupDataChangeName, (Action)OnVisionGroupDataChangeName);
		EventSystem.Instance.Add(EEventName.PhantomEquip, (Action)OnPhantomEquip);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnVisionGroupDataUpdate, (Action)OnVisionGroupDataUpdate);
		EventSystem.Instance.Remove(EEventName.OnVisionGroupDataAdd, (Action)OnVisionGroupDataAdd);
		EventSystem.Instance.Remove(EEventName.OnVisionGroupDataDelete, (Action)OnVisionGroupDataDelete);
		EventSystem.Instance.Remove(EEventName.OnVisionGroupDataToTop, (Action)OnVisionGroupDataToTop);
		EventSystem.Instance.Remove(EEventName.OnVisionGroupDataChangeName, (Action)OnVisionGroupDataChangeName);
		EventSystem.Instance.Remove(EEventName.PhantomEquip, (Action)OnPhantomEquip);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__28))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDropDown_003Ed__29))]
	private UniTask InitDropDown()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDropDown_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDropDown_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPhantomEquip()
	{
		RefreshCurrentSelectDataInfo();
		RefreshStaticItemSelectState();
		RefreshOperationFunctionState();
		RefreshFunctionButtonState();
		RefreshCompareTopData();
		RefreshCurrentSuitInfo();
		RefreshScroller(keepPosition: true);
		RefreshAttributeScroller();
	}

	private void OnVisionGroupDataUpdate()
	{
		int count = VisionEquipGroupModel.Instance.GetVisionEquipGroupList().Count;
		if (CurrentSelectedIndex != 999 && CurrentSelectedIndex != -1 && CurrentSelectedIndex >= count)
		{
			CurrentSelectedIndex = ((count <= 0) ? (-1) : 0);
		}
		RefreshViewAfterChangeGroupData();
	}

	private void OnVisionGroupDataAdd()
	{
		UpdateFilterComponent();
		ClearFilter();
		CancelCompareMode();
		int count = VisionEquipGroupModel.Instance.GetVisionEquipGroupList().Count;
		CurrentSelectedIndex = count - 1;
		RefreshScroller();
		RefreshAttributeScroller();
		RefreshSaveText();
		RefreshOperationFunctionState();
		RefreshFunctionButtonState();
		RefreshCompareTopData();
		RefreshCompareToggleState();
	}

	private void OnVisionGroupDataDelete()
	{
		if (VisionEquipGroupModel.Instance.GetVisionEquipGroupList().Count > 0)
		{
			CurrentSelectedIndex = 0;
		}
		else
		{
			CurrentSelectedIndex = -1;
		}
		RefreshViewAfterChangeGroupData();
	}

	private void OnVisionGroupDataToTop()
	{
		if (VisionEquipGroupModel.Instance.GetVisionEquipGroupList().Count > 0)
		{
			CurrentSelectedIndex = 0;
		}
		else
		{
			CurrentSelectedIndex = -1;
		}
		RefreshViewAfterChangeGroupData();
		EventSystem.Instance.Emit(EEventName.OnVisionAssembleNavigationRefresh, p1: false);
	}

	private void OnVisionGroupDataChangeName()
	{
		RefreshCompareTopData();
		RefreshCurrentSelectDataInfo();
		RefreshScroller(keepPosition: true);
	}

	private void RefreshViewAfterChangeGroupData()
	{
		RefreshScroller();
		RefreshAttributeScroller();
		RefreshSaveText();
		RefreshOperationFunctionState();
		RefreshFunctionButtonState();
		RefreshCompareTopData();
		UpdateFilterComponent();
	}

	private int GetDropDownTextId(int data)
	{
		return data;
	}

	private void OnDropDownSelectCall(int index, int data)
	{
		CurrentSelectSuitIndex = index;
		UpdateFilterComponent();
	}

	private VisionAssembleDropDownItem CreateDropDownItem(UUIItem uiItem, int data)
	{
		return new VisionAssembleDropDownItem(uiItem);
	}

	private VisionEquipmentDropDownTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new VisionEquipmentDropDownTitleItem(uiItem);
	}

	private void OnCompareToggle(EToggleState toggleState)
	{
		CompareMode = !CompareMode;
		bool compareMode = CompareMode;
		RefreshAttributeScroller(compareMode);
		RefreshFunctionButtonState();
		RefreshStaticItemSelectState();
		UiNavigationModel.Instance.TrySetCursorActive(value: false);
		if (CompareMode)
		{
			RefreshCurrentSelectDataInfo();
			PlaySequence("Start_B", () =>
			{
				EventSystem.Instance.Emit(EEventName.OnVisionAssembleNavigationRefresh, p1: true);
			}, blockClick: true);
		}
		else
		{
			RefreshCurrentSelectDataInfo();
			PlaySequence("Close_B", () =>
			{
				EventSystem.Instance.Emit(EEventName.OnVisionAssembleNavigationRefresh, p1: true);
			}, blockClick: true);
		}
		AssembleScrollToSelectIndex();
	}

	private void AssembleScrollToSelectIndex(bool playGridAnim = false)
	{
		if (CurrentSelectedIndex == -1 || ShowList == null || ShowList.Count == 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < ShowList.Count; i++)
		{
			if (ShowList[i].CurrentSelectState)
			{
				num = i;
				break;
			}
		}
		int gridIndex = ((num >= 0) ? num : 0);
		AssembleListLayout?.ScrollToGridIndex(gridIndex, playGridAnim);
	}

	private bool CancelCompareMode()
	{
		if (!CompareMode)
		{
			return false;
		}
		OnCompareToggle((EToggleState)1);
		return true;
	}

	private bool ClearFilter()
	{
		bool result = false;
		if (CurrentSelectSuitIndex != 0)
		{
			CommonDropDown.SetSelectedIndex(0);
			result = true;
		}
		if (FilterEntrance.TryClearData())
		{
			result = true;
		}
		return result;
	}

	private void OnClickStaticItem()
	{
		if (CurrentSelectedIndex == -1)
		{
			CurrentSelectedIndex = 999;
		}
		else
		{
			CurrentSelectedIndex = -1;
		}
		OnChangeSelectIndex();
		RefreshFunctionButtonState();
		RefreshOperationFunctionState();
		RefreshAttributeScroller();
		RefreshCompareToggleState();
	}

	private void OnClickConfirmButton(int _)
	{
		switch (GetCurrentOperationState())
		{
		case EOperation.Use:
			ApplyCurrentIndexGroup();
			CancelCompareMode();
			break;
		case EOperation.Save:
			SaveCurrentIndexGroup();
			break;
		case EOperation.HasUsing:
			ScrollingTipsController.Instance.ShowTipsByTextId("VisionAssembleHasUseTips");
			break;
		}
	}

	private void SaveCurrentIndexGroup()
	{
		List<int> incrIdList = RoleModel.Instance.GetRoleInstanceById(CurrentRoleId).GetPhantomData().GetIncrIdList();
		bool flag = true;
		foreach (int item in incrIdList)
		{
			if (item != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("VisionAssembleSaveNone");
			return;
		}
		int phantomEquipGroupCountMax = PhantomBattleConfig.Instance.GetPhantomEquipGroupCountMax();
		int count = VisionEquipGroupModel.Instance.GetVisionEquipGroupList().Count;
		if (count >= phantomEquipGroupCountMax)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionGroupMax);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		Func<string, UniTask<ErrorCode>> callBack = [AsyncStateMachine(typeof(_003C_003CSaveCurrentIndexGroup_003Eb__47_0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CSaveCurrentIndexGroup_003Eb__47_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CSaveCurrentIndexGroup_003Eb__47_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		string bottomText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("VisionAssembleCurrentIndex", (string)null), new string[1] { (count + 1).ToString() });
		CommonInputViewController.Instance.OpenSetVisionEquipGroupName(bottomText, callBack);
	}

	private void ApplyCurrentIndexGroup()
	{
		int[] visionUniqueIdList = VisionEquipGroupModel.Instance.GetVisionEquipGroupDataByIndex(CurrentSelectedIndex).GetVisionUniqueIdList();
		bool flag = false;
		int[] array = visionUniqueIdList;
		foreach (int uniqueId in array)
		{
			int? phantomEquipOnRoleId = PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(uniqueId);
			if (phantomEquipOnRoleId.HasValue && phantomEquipOnRoleId.Value != CurrentRoleId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionGroupOtherRoleUse);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				VisionEquipGroupController.Instance.RequestApplyVisionGroup(CurrentSelectedIndex, CurrentRoleId);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			VisionEquipGroupController.Instance.RequestApplyVisionGroup(CurrentSelectedIndex, CurrentRoleId);
		}
	}

	private void OnClickReNameBtn()
	{
		Func<string, UniTask<ErrorCode>> callBack = [AsyncStateMachine(typeof(_003C_003COnClickReNameBtn_003Eb__49_0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickReNameBtn_003Eb__49_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickReNameBtn_003Eb__49_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		string bottomText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("VisionAssembleCurrentIndex", (string)null), new string[1] { (CurrentSelectedIndex + 1).ToString() });
		string text = VisionEquipGroupModel.Instance.GetVisionEquipGroupDataByIndex(CurrentSelectedIndex)?.GetName();
		CommonInputViewController.Instance.OpenSetVisionEquipGroupName(bottomText, callBack, text ?? "");
	}

	private void OnClickToTopBtn()
	{
		if (!VisionEquipGroupModel.Instance.GetLocalTipsState())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionGroupToTop);
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleText = ConfigMultiTextLang.GetLocalTextNew("VisionAssembleTopNeverTips", (string)null);
			confirmBoxDataNew.SetToggleFunction(OnClickedNotShowConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				VisionEquipGroupController.Instance.RequestPutVisionGroupToTop(CurrentSelectedIndex);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			VisionEquipGroupController.Instance.RequestPutVisionGroupToTop(CurrentSelectedIndex);
		}
	}

	private void OnClickedNotShowConfirm(bool toggleState)
	{
		VisionEquipGroupModel.Instance.SaveLocalTopTipState(toggleState);
	}

	private void OnClickDeleteBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionGroupDelete);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			VisionEquipGroupController.Instance.RequestDeleteVisionEquipGroup(CurrentSelectedIndex);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void UpdateFilterComponent()
	{
		List<VisionEquipGroupData> visionEquipGroupList = VisionEquipGroupModel.Instance.GetVisionEquipGroupList();
		List<int> list = new List<int>();
		foreach (VisionEquipGroupData item in visionEquipGroupList)
		{
			list.Add(item.GetIndex());
		}
		FilterEntrance.UpdateData(UseWayId, list, CurrentRoleId);
	}

	private VisionAssembleScrollItem InitAssembleItem()
	{
		return new VisionAssembleScrollItem();
	}

	private VisionAssembleAttrScrollItem InitItem()
	{
		return new VisionAssembleAttrScrollItem();
	}

	private void OnFilterRefresh(List<int> list, bool ifOutSideChange, EFilterSortType type)
	{
		CurrentShowingGroupList = list;
		List<VisionEquipGroupData> filterDataList = GetFilterDataList();
		if (filterDataList.Count == 0)
		{
			CurrentSelectedIndex = -1;
		}
		else
		{
			CurrentSelectedIndex = filterDataList[0].GetIndex();
		}
		OnChangeSelectIndex(keepPosition: false);
		RefreshMiddleEmptyItem();
		CancelCompareMode();
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		UpdateFilterComponent();
		CurrentSelectedIndex = -1;
		RefreshScroller(keepPosition: false, needAnimation: true);
		InitCurrentShowingGroupList();
		RefreshCurrentSuitInfo();
		RefreshCurrentSelectDataInfo();
		RefreshAttributeScroller(needAnimation: false, () =>
		{
			List<VisionAssembleAttrScrollItem> list = AttributeLayout?.GetScrollItemList();
			if (list != null)
			{
				foreach (VisionAssembleAttrScrollItem item in list)
				{
					item.SetRightItemAlpha(0f);
				}
			}
			UUIInturnAnimController? attributeTurnAniComponentR = AttributeTurnAniComponentR;
			if (attributeTurnAniComponentR != null)
			{
				attributeTurnAniComponentR.Play("", -1, false);
			}
		});
		RefreshSaveText();
		RefreshStaticItemSelectState();
		RefreshOperationFunctionState();
		RefreshFunctionButtonState();
		RefreshCompareTopData();
		RefreshCompareToggleState();
		RefreshMiddleEmptyItem();
		TryPlayInfoSequence();
	}

	private void InitCurrentShowingGroupList()
	{
		List<VisionEquipGroupData> visionEquipGroupList = VisionEquipGroupModel.Instance.GetVisionEquipGroupList();
		int count = visionEquipGroupList.Count;
		CurrentShowingGroupList = new List<int>();
		for (int i = 0; i < count; i++)
		{
			VisionEquipGroupData visionEquipGroupData = visionEquipGroupList[i];
			CurrentShowingGroupList.Add(visionEquipGroupData.GetIndex());
		}
	}

	private void RefreshCurrentSuitInfo()
	{
		StaticItem?.Refresh(CurrentRoleId);
	}

	private List<VisionEquipGroupData> GetFilterDataList()
	{
		List<VisionEquipGroupData> visionEquipGroupList = VisionEquipGroupModel.Instance.GetVisionEquipGroupList();
		List<VisionEquipGroupData> list = new List<VisionEquipGroupData>();
		int num = ((CurrentSelectSuitIndex > 0) ? FetterSuitFilterArray[CurrentSelectSuitIndex] : 0);
		int count = visionEquipGroupList.Count;
		bool filterIfHaveSelect = GetFilterIfHaveSelect();
		for (int i = 0; i < count; i++)
		{
			VisionEquipGroupData visionEquipGroupData = visionEquipGroupList[i];
			bool flag = false;
			if (num > 0)
			{
				List<VisionFetterData> visionFetterDataByIncIdList = VisionEquipGroupModel.Instance.GetVisionFetterDataByIncIdList(new List<int>(visionEquipGroupData.GetVisionUniqueIdList()));
				bool flag2 = false;
				foreach (VisionFetterData item in visionFetterDataByIncIdList)
				{
					if (item.FetterGroupId == num)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			bool flag3 = !filterIfHaveSelect;
			if (CurrentShowingGroupList.Count > 0)
			{
				flag3 = CurrentShowingGroupList.Contains(visionEquipGroupData.GetIndex());
			}
			else if (!filterIfHaveSelect)
			{
				flag3 = true;
			}
			if (flag & flag3)
			{
				list.Add(visionEquipGroupData);
			}
		}
		return list;
	}

	private void RefreshScroller(bool keepPosition = false, bool needAnimation = false)
	{
		bool num = GetFilterIfHaveSelect() || CurrentSelectSuitIndex > 0;
		List<VisionEquipGroupData> filterDataList = GetFilterDataList();
		int count = filterDataList.Count;
		VisionEquipGroupModel.Instance.FilterDataLength = count;
		int phantomEquipGroupCountMax = PhantomBattleConfig.Instance.GetPhantomEquipGroupCountMax();
		List<VisionAssembleScrollItemData> list = new List<VisionAssembleScrollItemData>();
		phantomEquipGroupCountMax = (num ? filterDataList.Count : phantomEquipGroupCountMax);
		for (int i = 0; i < phantomEquipGroupCountMax; i++)
		{
			VisionAssembleScrollItemData visionAssembleScrollItemData = new VisionAssembleScrollItemData();
			VisionEquipGroupData visionEquipGroupData = ((i < count) ? filterDataList[i] : null);
			visionAssembleScrollItemData.GroupIndex = i;
			visionAssembleScrollItemData.ClickCallback = OnClickScrollItem;
			visionAssembleScrollItemData.CurrentSelectState = visionEquipGroupData?.GetIndex() == CurrentSelectedIndex;
			visionAssembleScrollItemData.VisionEquipGroupData = visionEquipGroupData;
			visionAssembleScrollItemData.CheckIfCanSelect = CheckIfCanSelect;
			list.Add(visionAssembleScrollItemData);
		}
		ShowList = list;
		AssembleListLayout?.RefreshByData(list, keepPosition, () =>
		{
			if (!keepPosition)
			{
				AssembleScrollToSelectIndex(needAnimation);
			}
			else if (needAnimation)
			{
				LoopScrollView<VisionAssembleScrollItem, VisionAssembleScrollItemData>? assembleListLayout = AssembleListLayout;
				if (assembleListLayout != null)
				{
					UUIInturnAnimController uiAnimController = assembleListLayout.GetUiAnimController();
					if (uiAnimController != null)
					{
						uiAnimController.Play("", -1, false);
					}
				}
			}
		});
	}

	private bool CheckIfCanSelect()
	{
		return true;
	}

	private void RefreshStaticItemSelectState()
	{
		StaticItem?.RefreshSelectState(CurrentSelectedIndex == -1, CompareMode);
	}

	private void OnClickScrollItem(VisionEquipGroupData data)
	{
		int index = data.GetIndex();
		if (index == CurrentSelectedIndex)
		{
			CurrentSelectedIndex = 999;
			CompareMode = false;
		}
		else
		{
			CurrentSelectedIndex = index;
		}
		OnChangeSelectIndex();
		RefreshCompareToggleState();
		RefreshCurrentSelectDataInfo();
	}

	private void OnChangeSelectIndex(bool keepPosition = true)
	{
		RefreshScroller(keepPosition);
		RefreshStaticItemSelectState();
		RefreshCompareTopData();
		RefreshOperationFunctionState();
		RefreshFunctionButtonState();
		RefreshCompareToggleState();
		RefreshAttributeScroller(needAnimation: false, () =>
		{
			List<VisionAssembleAttrScrollItem> list = AttributeLayout?.GetScrollItemList();
			if (list != null)
			{
				foreach (VisionAssembleAttrScrollItem item in list)
				{
					item.SetRightItemAlpha(0f);
				}
			}
			UUIInturnAnimController? attributeTurnAniComponentR = AttributeTurnAniComponentR;
			if (attributeTurnAniComponentR != null)
			{
				attributeTurnAniComponentR.Play("", -1, false);
			}
		});
	}

	private void RefreshOperationFunctionState()
	{
		EOperation currentOperationState = GetCurrentOperationState();
		RefreshUseButtonByOperationState(currentOperationState);
	}

	private void RefreshUseButtonByOperationState(EOperation state)
	{
		bool flag = state == EOperation.Use || state == EOperation.Save || state == EOperation.HasUsing;
		ConfirmButtonItem.SetActive(flag);
		if (flag)
		{
			string text = "";
			ConfirmButtonItem?.SetShowText(state switch
			{
				EOperation.Use => "VisionAssembleUse", 
				EOperation.HasUsing => "VisionAssembleUse", 
				_ => "VisionAssembleSave", 
			});
		}
	}

	private EOperation GetCurrentOperationState()
	{
		if (CurrentSelectedIndex == 999)
		{
			return EOperation.Empty;
		}
		if (CurrentSelectedIndex == -1)
		{
			return EOperation.Save;
		}
		int[] visionUniqueIdList = VisionEquipGroupModel.Instance.GetVisionEquipGroupDataByIndex(CurrentSelectedIndex).GetVisionUniqueIdList();
		List<int> incrIdList = RoleModel.Instance.GetRoleInstanceById(CurrentRoleId).GetPhantomData().GetIncrIdList();
		bool flag = true;
		int[] array = visionUniqueIdList;
		List<int> list = incrIdList;
		int num = ((array.Length < list.Count) ? array.Length : list.Count);
		for (int i = 0; i < num; i++)
		{
			if (array[i] != list[i])
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return EOperation.HasUsing;
		}
		return EOperation.Use;
	}

	private void RefreshFunctionButtonState()
	{
		bool state = !CompareMode && CurrentSelectedIndex != -1 && CurrentSelectedIndex != 999;
		RefreshDeleteButtonState(state);
		RefreshTopButtonState(state);
	}

	private void RefreshDeleteButtonState(bool state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(state);
	}

	private void RefreshTopButtonState(bool state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(state);
	}

	private void RefreshCurrentSelectDataInfo()
	{
		bool compareMode = CompareMode;
		CurrentTopItem?.SetActive(compareMode);
		if (compareMode)
		{
			CurrentTopItem?.Refresh(GetCurrentTopData());
		}
	}

	private FilterResultData? GetFilterData()
	{
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(UseWayId);
		return FilterModel.Instance.GetFilterResultData(uniqueIdByGroupId);
	}

	private bool GetFilterIfHaveSelect()
	{
		FilterResultData filterData = GetFilterData();
		if (filterData != null)
		{
			foreach (Dictionary<int, string> value in filterData.GetSelectRuleData().Values)
			{
				if (value.Count > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RefreshMiddleEmptyItem()
	{
		bool uIActive = (GetFilterIfHaveSelect() && GetFilterDataList().Count == 0) || (CurrentSelectSuitIndex > 0 && GetFilterDataList().Count == 0);
		GetItem(18).SetUIActive(uIActive);
	}

	private void RefreshAttributeScroller(bool needAnimation = false, Action? finishCall = null)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectedIndex == 999)
		{
			((ULGUIBehaviour)GetScrollViewWithScrollbar(10)).RootUIComp.Get().SetUIActive(false);
			GetItem(14).SetUIActive(true);
			return;
		}
		bool compareIncIdListIfEmpty = GetCompareIncIdListIfEmpty();
		((ULGUIBehaviour)GetScrollViewWithScrollbar(10)).RootUIComp.Get().SetUIActive(!compareIncIdListIfEmpty);
		GetItem(14).SetUIActive(compareIncIdListIfEmpty);
		List<VisionAssembleAttrData> dataList = VisionEquipGroupModel.Instance.GetVisionAssembleViewAttrData(CurrentSelectedIndex, CompareMode, CurrentRoleId);
		AttributeLayout?.RefreshByData(dataList, () =>
		{
			if (dataList.Count > 0)
			{
				AttributeLayout?.ScrollToTop(0);
			}
			finishCall?.Invoke();
			if (needAnimation)
			{
				List<VisionAssembleAttrScrollItem> list = AttributeLayout?.GetScrollItemList();
				if (list != null)
				{
					foreach (VisionAssembleAttrScrollItem item in list)
					{
						item.SetLeftItemAlpha(0f);
					}
				}
				UUIInturnAnimController? attributeTurnAniComponentL = AttributeTurnAniComponentL;
				if (attributeTurnAniComponentL != null)
				{
					attributeTurnAniComponentL.Play("", -1, false);
				}
			}
		});
	}

	private void RefreshSaveText()
	{
		int count = VisionEquipGroupModel.Instance.GetVisionEquipGroupList().Count;
		int phantomEquipGroupCountMax = PhantomBattleConfig.Instance.GetPhantomEquipGroupCountMax();
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "VisionAssembleHasSave", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { count, phantomEquipGroupCountMax }));
	}

	private void TryPlayInfoSequence()
	{
		if (1 == 0)
		{
			return;
		}
		PlaySequence("Start_InfR", null, blockClick: true);
		UUIInturnAnimController? attributeTurnAniComponentR = AttributeTurnAniComponentR;
		if (attributeTurnAniComponentR != null)
		{
			attributeTurnAniComponentR.OnFinish.Bind((Action)(() =>
			{
				UUIInturnAnimController? attributeTurnAniComponentR3 = AttributeTurnAniComponentR;
				if (attributeTurnAniComponentR3 != null)
				{
					attributeTurnAniComponentR3.SetItemDefaultAlphaZero(false);
				}
			}));
		}
		UUIInturnAnimController? attributeTurnAniComponentR2 = AttributeTurnAniComponentR;
		if (attributeTurnAniComponentR2 != null)
		{
			attributeTurnAniComponentR2.Play("Start_R", -1, false);
		}
	}

	private void RefreshCompareTopData()
	{
		bool? flag = CompareTopItem?.GetActive();
		bool showState = true;
		CompareTopItem?.Refresh(GetCompareTopData());
		if (flag == showState)
		{
			return;
		}
		if (showState)
		{
			CompareTopItem?.SetActive(showState);
			RefreshAttributeScroller();
			PlaySequence("Start_InfR", null, blockClick: true);
		}
		else
		{
			PlaySequence("Close_InfR", () =>
			{
				CompareTopItem?.SetActive(showState);
				RefreshAttributeScroller();
			}, blockClick: true);
		}
	}

	private void RefreshCompareToggleState()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = CurrentSelectedIndex != 999 && CurrentSelectedIndex != -1;
		UUIExtendToggle? extendToggle = GetExtendToggle(13);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private bool GetCompareIncIdListIfEmpty()
	{
		if (CurrentSelectedIndex == 999)
		{
			return true;
		}
		if (CurrentSelectedIndex == -1)
		{
			foreach (int incrId in RoleModel.Instance.GetRoleDataById(CurrentRoleId).GetPhantomData().GetIncrIdList())
			{
				if (incrId != 0)
				{
					return false;
				}
			}
		}
		else
		{
			int[] visionUniqueIdList = VisionEquipGroupModel.Instance.GetVisionEquipGroupDataByIndex(CurrentSelectedIndex).GetVisionUniqueIdList();
			for (int i = 0; i < visionUniqueIdList.Length; i++)
			{
				if (visionUniqueIdList[i] != 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	private VisionAssembleTopData? GetCompareTopData()
	{
		if (CurrentSelectedIndex == 999)
		{
			return null;
		}
		List<int> list = new List<int>();
		VisionAssembleTopData visionAssembleTopData = new VisionAssembleTopData();
		if (CurrentSelectedIndex == -1)
		{
			visionAssembleTopData.Name = ConfigMultiTextLang.GetLocalTextNew("VisionAssembleCurrentEquip", (string)null);
			list = new List<int>(RoleModel.Instance.GetRoleDataById(CurrentRoleId).GetPhantomData().GetIncrIdList());
		}
		else
		{
			VisionEquipGroupData visionEquipGroupDataByIndex = VisionEquipGroupModel.Instance.GetVisionEquipGroupDataByIndex(CurrentSelectedIndex);
			visionAssembleTopData.Name = visionEquipGroupDataByIndex.GetName();
			list = new List<int>(visionEquipGroupDataByIndex.GetVisionUniqueIdList());
		}
		visionAssembleTopData.Index = ((CurrentSelectedIndex == -1) ? (-1) : CurrentSelectedIndex);
		int num = 0;
		List<VisionFetterData> list2 = FilterSameFetterData(VisionEquipGroupModel.Instance.GetVisionFetterDataByIncIdList(list));
		foreach (int item in list)
		{
			PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(item);
			if (phantomDataBase != null)
			{
				num += phantomDataBase.GetCost();
			}
		}
		visionAssembleTopData.Cost = num;
		List<VisionAssembleSuitItemData> list3 = new List<VisionAssembleSuitItemData>();
		foreach (VisionFetterData item2 in list2)
		{
			VisionAssembleSuitItemData visionAssembleSuitItemData = new VisionAssembleSuitItemData();
			visionAssembleSuitItemData.Phrase(item2);
			list3.Add(visionAssembleSuitItemData);
		}
		visionAssembleTopData.SuitList = list3;
		return visionAssembleTopData;
	}

	private VisionAssembleTopData GetCurrentTopData()
	{
		VisionAssembleTopData visionAssembleTopData = new VisionAssembleTopData();
		visionAssembleTopData.Name = ConfigMultiTextLang.GetLocalTextNew("VisionAssembleCurrentEquip", (string)null);
		visionAssembleTopData.Index = -1;
		int num = 0;
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(CurrentRoleId);
		foreach (KeyValuePair<int, PhantomDataBase> item in roleDataById.GetPhantomData().GetDataMap())
		{
			PhantomDataBase value = item.Value;
			if (value != null)
			{
				num += value.GetCost();
			}
		}
		visionAssembleTopData.Cost = num;
		List<int> incrIdList = roleDataById.GetPhantomData().GetIncrIdList();
		List<VisionFetterData> list = FilterSameFetterData(VisionEquipGroupModel.Instance.GetVisionFetterDataByIncIdList(new List<int>(incrIdList)));
		List<VisionAssembleSuitItemData> list2 = new List<VisionAssembleSuitItemData>();
		foreach (VisionFetterData item2 in list)
		{
			VisionAssembleSuitItemData visionAssembleSuitItemData = new VisionAssembleSuitItemData();
			visionAssembleSuitItemData.Phrase(item2);
			list2.Add(visionAssembleSuitItemData);
		}
		visionAssembleTopData.SuitList = list2;
		return visionAssembleTopData;
	}

	private List<VisionFetterData> FilterSameFetterData(List<VisionFetterData> dataList)
	{
		List<VisionFetterData> list = new List<VisionFetterData>();
		Dictionary<int, VisionFetterData> dictionary = new Dictionary<int, VisionFetterData>();
		foreach (VisionFetterData data in dataList)
		{
			dictionary[data.FetterGroupId] = data;
		}
		foreach (VisionFetterData value in dictionary.Values)
		{
			list.Add(value);
		}
		return list;
	}
}
