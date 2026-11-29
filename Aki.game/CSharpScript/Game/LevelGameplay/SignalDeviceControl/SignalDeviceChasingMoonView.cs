using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SiganalDeviceUIItem;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl;

public class SignalDeviceChasingMoonView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SignalDeviceChasingMoonView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SignalDeviceChasingMoonView signalDeviceChasingMoonView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					signalDeviceChasingMoonView.LinkingDotItem = new LinkingDotItem();
					signalDeviceChasingMoonView.LinkingLineWithDotStraight = LinkingLineItem.Create(ELineType.LinkingLineWithDotStraight);
					signalDeviceChasingMoonView.LinkingLineStraight = LinkingLineItem.Create(ELineType.LinkingLineStraight);
					signalDeviceChasingMoonView.LinkingLineCorner = LinkingLineItem.Create(ELineType.LinkingLineCorner);
					signalDeviceChasingMoonView.LinkingLineWithDotCornerRight = LinkingLineItem.Create(ELineType.LinkingLineWithDotCornerRight);
					signalDeviceChasingMoonView.LinkingLineWithDotCornerLeft = LinkingLineItem.Create(ELineType.LinkingLineWithDotCornerLeft);
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						signalDeviceChasingMoonView.LinkingDotItem.CreateThenShowByResourceIdAsync("UiItem_LinkingDotCM"),
						signalDeviceChasingMoonView.LinkingLineWithDotStraight.CreateThenShowByResourceIdAsync("UiItem_LinkLineACM"),
						signalDeviceChasingMoonView.LinkingLineStraight.CreateThenShowByResourceIdAsync("UiItem_LinkLineBCM"),
						signalDeviceChasingMoonView.LinkingLineCorner.CreateThenShowByResourceIdAsync("UiItem_LinkLineCCM"),
						signalDeviceChasingMoonView.LinkingLineWithDotCornerRight.CreateThenShowByResourceIdAsync("UiItem_LinkLineECM"),
						signalDeviceChasingMoonView.LinkingLineWithDotCornerLeft.CreateThenShowByResourceIdAsync("UiItem_LinkLineDCM")
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003CSetBgFx_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isOpen;

		public SignalDeviceChasingMoonView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SignalDeviceChasingMoonView signalDeviceChasingMoonView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				if (isOpen)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = signalDeviceChasingMoonView.LevelSequencePlayer.PlaySequenceAsync("Complete", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetBgFx_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				goto end_IL_000e;
				IL_008c:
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

	private LinkingDotItem? LinkingDotItem;

	private LinkingLineItem? LinkingLineCorner;

	private LinkingLineItem? LinkingLineStraight;

	private LinkingLineItem? LinkingLineWithDotCornerLeft;

	private LinkingLineItem? LinkingLineWithDotCornerRight;

	private LinkingLineItem? LinkingLineWithDotStraight;

	private LevelSequencePlayer? LevelSequencePlayer;

	private List<IColorPiece>? Config;

	private readonly List<UUIItem> GridUiItemList = new List<UUIItem>();

	private readonly List<LinkingEmptyToggle> GridToggleList = new List<LinkingEmptyToggle>();

	private bool NeedTipExit;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnBtnResetClicked)),
			(1, new Action(OnBtnBackClicked)),
			(2, new Action(OnBtnHelpClicked))
		};
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__13))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		LinkingEmptyToggle linkingEmptyToggle = new LinkingEmptyToggle();
		linkingEmptyToggle.CreateThenShowByActor(((UActorComponent)GetExtendToggle(5)).GetOwner());
		GridToggleList.Add(linkingEmptyToggle);
		UUIItem item = GetItem(6);
		TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetExtendToggle(5)).RootUIComp;
		GridUiItemList.Add(TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp));
		for (int i = 1; i < SignalDeviceChasingMoonViewConstants.GRIDNUM; i++)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp), (USceneComponent?)(object)item);
			GridUiItemList.Add(val);
			LinkingEmptyToggle linkingEmptyToggle2 = new LinkingEmptyToggle();
			linkingEmptyToggle2.CreateThenShowByActor(((UActorComponent)val).GetOwner());
			linkingEmptyToggle2.InitData(i);
			GridToggleList.Add(linkingEmptyToggle2);
		}
		linkingEmptyToggle.InitData(0);
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
		InitTemp();
		AudioSystem.Instance.PostEvent("play_amb_interact_signal_ui_open");
	}

	private void InitTemp()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add(EEventName.OnSignalDeviceLinking, (Delegate)new Action<bool, int, bool, int, bool>(OnSignalDeviceLinking));
		EventSystem.Instance.Add<bool, IReadOnlyList<int>>(EEventName.OnSignalDeviceLinkingCheck, OnSignalDeviceLinkingCheck);
		EventSystem.Instance.Add(EEventName.OnSignalDeviceReset, (Action)OnSignalDeviceReset);
		EventSystem.Instance.Add(EEventName.OnSignalDeviceFinish, (Action)OnSignalDeviceFinish);
		Config = OpenParam as List<IColorPiece>;
		if (Config == null || Config.Count != SignalDeviceChasingMoonViewConstants.GRIDNUM)
		{
			return;
		}
		for (int i = 0; i < SignalDeviceChasingMoonViewConstants.GRIDNUM; i++)
		{
			if ((int)Config[i].Color != 0)
			{
				LoadDotNode(i, Config[i].Color);
			}
		}
		GetText(3).SetText(TextConfig.Instance.GetTextById("SignalDeviceTitleText") ?? "???", true);
		GetText(4).SetText(TextConfig.Instance.GetTextById("SignalDeviceDescriptionText") ?? "???", true);
		GetText(7).SetText(TextConfig.Instance.GetTextById("SignalDeviceResetText") ?? "???", true);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnSignalDeviceLinking, (Delegate)new Action<bool, int, bool, int, bool>(OnSignalDeviceLinking));
		EventSystem.Instance.Remove(EEventName.OnSignalDeviceLinkingCheck, (Delegate)new Action<bool, IReadOnlyList<int>>(OnSignalDeviceLinkingCheck));
		EventSystem.Instance.Remove(EEventName.OnSignalDeviceReset, (Action)OnSignalDeviceReset);
		EventSystem.Instance.Remove(EEventName.OnSignalDeviceFinish, (Action)OnSignalDeviceFinish);
	}

	private void OnBtnBackClicked()
	{
		if (!NeedTipExit)
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ButtonReset);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnBtnResetClicked()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ButtonReset);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Signal, ELoadingPerform.CameraFade, null, () =>
			{
				SignalDeviceController.Instance.ResetAll();
				((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
				NeedTipExit = false;
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Signal);
			});
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnBtnHelpClicked()
	{
	}

	private void LoadDotNode(int index, EPieceColorType color)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = LguiUtil.Instance.CopyItem(LinkingDotItem.GetRootItem(), (USceneComponent?)(object)GridUiItemList[index]);
		val.SetHierarchyIndex(0);
		GridToggleList[index].SetDotData(val, color);
	}

	private void OnSignalDeviceLinking(bool isAdd, int from, bool isFromDot, int to, bool isToDot)
	{
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		SetDotUpper(isAdd, from, isFromDot, to, isToDot);
		if (isAdd)
		{
			if ((int)Config[to].Color == 0)
			{
				UUIItem item = (isFromDot ? LinkingLineWithDotStraight.GetRootItem() : LinkingLineStraight.GetRootItem());
				UUIItem item2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)GridUiItemList[to]);
				LinkingLineItem itemClass = (isFromDot ? LinkingLineItem.Create(ELineType.LinkingLineWithDotStraight) : LinkingLineItem.Create(ELineType.LinkingLineStraight));
				ENeighborType neighborType = SignalDeviceModel.Instance.NeighboringType(from, to);
				GridToggleList[to].SetLineData(item2, itemClass, neighborType, from, isFromDot);
			}
			if ((int)Config[from].Color == 0)
			{
				int fromIndex = GridToggleList[from].FromIndex;
				bool isFromDot2 = GridToggleList[from].IsFromDot;
				if (Math.Abs(fromIndex - to) == SignalDeviceModel.ROWNUM * 2 || Math.Abs(fromIndex - to) == 2)
				{
					bool num = isFromDot2 | isToDot;
					UUIItem item3 = (num ? LinkingLineWithDotStraight.GetRootItem() : LinkingLineStraight.GetRootItem());
					UUIItem item4 = LguiUtil.Instance.CopyItem(item3, (USceneComponent?)(object)GridUiItemList[from]);
					LinkingLineItem itemClass2 = (num ? LinkingLineItem.Create(ELineType.LinkingLineWithDotStraight) : LinkingLineItem.Create(ELineType.LinkingLineWithDotStraight));
					GridToggleList[from].ResetStraightLineData(item4, itemClass2, to);
				}
				else if (Math.Abs(fromIndex - to) == SignalDeviceModel.ROWNUM - 1 || Math.Abs(fromIndex - to) == SignalDeviceModel.ROWNUM + 1)
				{
					bool num2 = isFromDot2 | isToDot;
					UUIItem item5;
					if (num2)
					{
						item5 = (IsCornerLeftOrRight(fromIndex, isFromDot2, from, to, isToDot) ? LinkingLineWithDotCornerLeft.GetRootItem() : LinkingLineWithDotCornerRight.GetRootItem());
					}
					else
					{
						item5 = LinkingLineCorner.GetRootItem();
					}
					UUIItem item6 = LguiUtil.Instance.CopyItem(item5, (USceneComponent?)(object)GridUiItemList[from]);
					LinkingLineItem itemClass3;
					if (num2)
					{
						itemClass3 = (IsCornerLeftOrRight(fromIndex, isFromDot2, from, to, isToDot) ? LinkingLineItem.Create(ELineType.LinkingLineWithDotCornerLeft) : LinkingLineItem.Create(ELineType.LinkingLineWithDotCornerRight));
					}
					else
					{
						itemClass3 = LinkingLineItem.Create(ELineType.LinkingLineCorner);
					}
					GridToggleList[from].ResetCornerLineData(item6, itemClass3, from, to, isToDot);
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("from", from);
					buffer[1] = ("beforeIndex", fromIndex);
					buffer[2] = ("to", to);
					instance.Warn((ELogModule)4, (ELogAuthor)36, "OnSignalDeviceLinking From Error", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
		else
		{
			GridToggleList[from].ClearLineData();
			if ((int)Config[to].Color == 0)
			{
				GridToggleList[to].SetLineHalf();
			}
		}
	}

	private void SetDotUpper(bool isAdd, int from, bool isFromDot, int to, bool isToDot)
	{
		if (isAdd)
		{
			if (isFromDot)
			{
				ENeighborType neighborType = SignalDeviceModel.Instance.NeighboringType(to, from);
				GridToggleList[from].SetDotRay(isActive: true, neighborType);
			}
			if (isToDot)
			{
				ENeighborType neighborType2 = SignalDeviceModel.Instance.NeighboringType(from, to);
				GridToggleList[to].SetDotRay(isActive: true, neighborType2);
			}
		}
		else
		{
			if (isFromDot)
			{
				GridToggleList[from].SetDotRay(isActive: false);
			}
			if (isToDot)
			{
				GridToggleList[to].SetDotRay(isActive: false);
			}
		}
	}

	private bool IsCornerLeftOrRight(int beforeIndex, bool isBeforeDot, int from, int to, bool isToDot)
	{
		if (isBeforeDot)
		{
			if (Math.Abs(from - beforeIndex) == SignalDeviceModel.ROWNUM)
			{
				return (from - beforeIndex) * (to - from) == -SignalDeviceModel.ROWNUM;
			}
			if (Math.Abs(from - beforeIndex) == 1)
			{
				return (from - beforeIndex) * (to - from) == SignalDeviceModel.ROWNUM;
			}
			Log.Instance.Warn((ELogModule)4, (ELogAuthor)36, "IsCornerLeftOrRight Error", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (isToDot)
		{
			if (Math.Abs(from - beforeIndex) == 1)
			{
				return (from - beforeIndex) * (to - from) == -SignalDeviceModel.ROWNUM;
			}
			if (Math.Abs(from - beforeIndex) == SignalDeviceModel.ROWNUM)
			{
				return (from - beforeIndex) * (to - from) == SignalDeviceModel.ROWNUM;
			}
			Log.Instance.Warn((ELogModule)4, (ELogAuthor)36, "IsCornerLeftOrRight Error", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Log.Instance.Warn((ELogModule)4, (ELogAuthor)36, "IsCornerLeftOrRight no dot", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private void OnSignalDeviceLinkingCheck(bool isSuccess, IReadOnlyList<int> indexArray)
	{
		if (isSuccess)
		{
			((UUISelectableComponent)GetButton(0)).SetSelfInteractive(true);
			AudioSystem.Instance.PostEvent("play_amb_interact_signal_ui_conncet");
		}
	}

	private void OnSignalDeviceReset()
	{
		AudioSystem.Instance.PostEvent("play_amb_interact_signal_ui_reset");
	}

	private void OnSignalDeviceFinish()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
		SetBgFx(isOpen: true);
	}

	[AsyncStateMachine(typeof(_003CSetBgFx_003Ed__27))]
	private UniTask SetBgFx(bool isOpen)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetBgFx_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isOpen = isOpen;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetBgFx_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
