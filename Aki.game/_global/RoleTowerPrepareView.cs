using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerPrepareView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int UiItemCaption = 0;

		public const int PnlTopTime = 1;

		public const int TxtTime = 2;

		public const int BtnTeamBuff = 3;

		public const int LevelItemScroll = 4;

		public const int UiItemLevelItem = 5;

		public const int PnlRightInfo = 6;

		public const int PnlBottom = 7;

		public const int CurrentStageBtn = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllStageNodes_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPrepareView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPrepareView roleTowerPrepareView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014a;
				}
				UUIItem? item = roleTowerPrepareView.GetItem(5);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				if (roleTowerPrepareView.ScrollView != null)
				{
					UUIItem item2 = roleTowerPrepareView.GetItem(5);
					UUIItem uIItem = ((UUIScrollViewComponent)roleTowerPrepareView.ScrollView).Content.Get().GetUIItem();
					int levelId = roleTowerPrepareView.OpenParam?.LevelId ?? RoleTowerModel.Instance.CurSelectLevel;
					IReadOnlyList<RoleTowerStage> stageCfgListByLevel = RoleTowerModel.Instance.GetStageCfgListByLevel(levelId);
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < stageCfgListByLevel.Count; i++)
					{
						UUIItem val2 = LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)uIItem);
						val2.SetUIActive(true);
						roleTowerPrepareView.StageUiItems.Add(val2);
						RoleTowerStageNode roleTowerStageNode = new RoleTowerStageNode();
						roleTowerPrepareView.StageNodes.Add(roleTowerStageNode);
						list.Add(roleTowerStageNode.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
					}
					UniTask val3 = UniTask.WhenAll(list.ToArray());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllStageNodes_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_014a;
				}
				goto end_IL_000e;
				IL_014a:
				val.GetResult();
				roleTowerPrepareView.RefreshContentWidth();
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
	private struct _003CLoadCurveByResId_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UCurveFloat> _003C_003Et__builder;

		public string resId;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UCurveFloat result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					CustomPromise<UCurveFloat> curvePromise = new CustomPromise<UCurveFloat>();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(resourcePath, (Action<UCurveFloat, string>)((UCurveFloat? result2, string _) =>
					{
						curvePromise.SetResult(result2);
					}), 100, "js_undefined");
					val = curvePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveByResId_003Ed__45>(ref val, ref this);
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
	private struct _003CLoadCurves_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPrepareView _003C_003E4__this;

		private Awaiter<UCurveFloat?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPrepareView roleTowerPrepareView = _003C_003E4__this;
			try
			{
				Awaiter<UCurveFloat> val;
				UCurveFloat result;
				switch (num)
				{
				default:
					val = roleTowerPrepareView.LoadCurveByResId("Curve_MowingTowerXY").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurves_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_007d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e9;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00e9:
					result = val.GetResult();
					roleTowerPrepareView.StageAlphaCurve = result;
					val = roleTowerPrepareView.LoadCurveByResId("Curve_MowingTowerScale").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurves_003Ed__44>(ref val, ref this);
						return;
					}
					break;
					IL_007d:
					result = val.GetResult();
					roleTowerPrepareView.StageXYCurve = result;
					val = roleTowerPrepareView.LoadCurveByResId("Curve_MowingTowerAlpha").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurves_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_00e9;
				}
				result = val.GetResult();
				roleTowerPrepareView.StageScaleCurve = result;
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
	private struct _003COnBeforeStartAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerPrepareView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerPrepareView CS_0024_003C_003E8__locals18 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals18.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals18.GetItem(0));
					CS_0024_003C_003E8__locals18.Caption.SetCloseBtnShowState(state: true);
					CS_0024_003C_003E8__locals18.Caption.SetHomeBtnShowState(state: false);
					CS_0024_003C_003E8__locals18.Caption.SetCloseCallBack(() =>
					{
						RoleTowerPrepareViewParams? openParam = CS_0024_003C_003E8__locals18.OpenParam;
						if (openParam != null && openParam.IsInPrepare)
						{
							RoleTowerModel.Instance.OpenSaveExitConfirmView(stayInDungeon: true);
						}
						else
						{
							RoleTowerPrepareViewParams? openParam2 = CS_0024_003C_003E8__locals18.OpenParam;
							if (openParam2 != null && openParam2.IsCheckPoint)
							{
								RoleTowerModel.Instance.OpenSaveExitConfirmView();
							}
							else
							{
								RoleTowerModel.Instance.ClearFormationSelection();
								if (RoleTowerModel.Instance.IsInRoleTowerDungeon() && !IsActivityMainViewExist())
								{
									RoleTowerModel.Instance.OpenActivityMainView();
								}
								CS_0024_003C_003E8__locals18.CloseMe();
							}
						}
					});
					CS_0024_003C_003E8__locals18.RightPanel = new RoleTowerPrepareRightPanel();
					val2 = CS_0024_003C_003E8__locals18.RightPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00da;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b4;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0156:
					val.GetResult();
					val2 = CS_0024_003C_003E8__locals18.LoadCurves();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_01b4;
					IL_00da:
					val.GetResult();
					CS_0024_003C_003E8__locals18.BottomPanel = new RoleTowerPrepareBottomPanel();
					val2 = CS_0024_003C_003E8__locals18.BottomPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals18.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_0156;
					IL_01b4:
					val.GetResult();
					CS_0024_003C_003E8__locals18.InitScrollGeometry();
					val2 = CS_0024_003C_003E8__locals18.CreateAllStageNodes();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals18.UpdateStageNodesByCurve(0f);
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

	private const int STAGE_STEP_GAP_X = 40;

	private const float CONTENT_WIDTH_PER_STAGE = 667f;

	private const string AlphaCurveResId = "Curve_MowingTowerAlpha";

	private const string ScaleCurveResId = "Curve_MowingTowerScale";

	private const string XYCurveResId = "Curve_MowingTowerXY";

	private PopupCaptionItem? Caption;

	private RoleTowerPrepareRightPanel? RightPanel;

	private RoleTowerPrepareBottomPanel? BottomPanel;

	private readonly List<RoleTowerStageNode> StageNodes = new List<RoleTowerStageNode>();

	private readonly List<UUIItem> StageUiItems = new List<UUIItem>();

	private UUIScrollViewWithScrollbarComponent? ScrollView;

	private UUIItem? ContentItem;

	private UCurveFloat? StageXYCurve;

	private UCurveFloat? StageAlphaCurve;

	private UCurveFloat? StageScaleCurve;

	private float ViewportWidth;

	private float DisplayScrollProgress;

	private bool IsCenterTrackEnabled;

	private bool InitScrollPending;

	private float InitScrollElapsedMs;

	private int InitScrollFrames;

	private const float InitScrollHoldMs = 300f;

	private const int InitScrollMinFrames = 5;

	private const float SnapVelocityThreshold = 100f;

	private const float SnapDurationMs = 250f;

	private bool IsDragging;

	private bool WaitSnap;

	private bool IsSnapping;

	private float SnapFromProgress;

	private float SnapToProgress;

	private float SnapElapsed;

	private int SnapTickId = -1;

	private new RoleTowerPrepareViewParams? OpenParam => base.OpenParam as RoleTowerPrepareViewParams;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickTeamBuff)),
			(8, new Action(OnClickCurrentStage))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__37))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool IsActivityMainViewExist()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.RoleTowerActivityView);
		if (viewByName != null && !viewByName.IsPreOpening && !viewByName.WaitToDestroy)
		{
			return !viewByName.IsDestroyOrDestroying;
		}
		return false;
	}

	protected override void OnStart()
	{
		if (RoleTowerModel.Instance.IsInRoleTowerDungeon())
		{
			foreach (int item in new List<int>(BulletModel.Instance.GetBulletEntityMap().Keys))
			{
				BulletController.Instance.DestroyBullet(item, summonChild: false);
			}
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		if (scrollView != null)
		{
			((UUIScrollViewComponent)scrollView).OnScrollValueChange.Bind((Action<FVector2D>)OnScrollValueChange);
		}
		UUIScrollViewWithScrollbarComponent? scrollView2 = ScrollView;
		if (scrollView2 != null)
		{
			((UUIScrollViewComponent)scrollView2).OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnScrollBeginDrag);
		}
		UUIScrollViewWithScrollbarComponent? scrollView3 = ScrollView;
		if (scrollView3 != null)
		{
			((UUIScrollViewComponent)scrollView3).OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnScrollEndDrag);
		}
		SnapTickId = TickSystem.Instance.Add((Action<float>)OnSnapTick, "RoleTowerPrepareView", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
		InitSelectStage();
		InitScrollPending = true;
		InitScrollElapsedMs = 0f;
		InitScrollFrames = 0;
	}

	protected override void OnBeforeDestroy()
	{
		RoleTowerPrepareViewParams? openParam = OpenParam;
		if (openParam != null && openParam.IsCheckPoint)
		{
			RoleTowerModel.Instance.CloseCheckPointView();
		}
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		if (scrollView != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)scrollView).OnScrollValueChange).Unbind();
		}
		UUIScrollViewWithScrollbarComponent? scrollView2 = ScrollView;
		if (scrollView2 != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)scrollView2).OnPointerBeginDragCallBack).Unbind();
		}
		UUIScrollViewWithScrollbarComponent? scrollView3 = ScrollView;
		if (scrollView3 != null)
		{
			((FScriptDelegate)((UUIScrollViewComponent)scrollView3).OnPointerEndDragCallBack).Unbind();
		}
		if (SnapTickId != -1)
		{
			TickSystem.Instance.Remove(SnapTickId);
			SnapTickId = -1;
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerLevelUpdate, (Delegate)new Action<int>(OnStageSelectChanged));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerLevelUpdate, (Delegate)new Action<int>(OnStageSelectChanged));
	}

	protected override void OnBeforeShow()
	{
		RefreshStageList();
		RefreshRemainTime();
		RefreshAllPanels();
	}

	[AsyncStateMachine(typeof(_003CLoadCurves_003Ed__44))]
	private UniTask LoadCurves()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurves_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurves_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadCurveByResId_003Ed__45))]
	private UniTask<UCurveFloat?> LoadCurveByResId(string resId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveByResId_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UCurveFloat>.Create();
		obj.resId = resId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveByResId_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitScrollGeometry()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ScrollView = GetScrollViewWithScrollbar(4);
		if (ScrollView != null)
		{
			AUIBaseActor val = ((UUIScrollViewComponent)ScrollView).Content.Get();
			ContentItem = ((val != null) ? val.GetUIItem() : null);
			if (ContentItem != null)
			{
				ViewportWidth = ScrollView.GetViewport().GetUIItem().GetWidth();
				((UUIScrollViewComponent)ScrollView).SetRayCastTargetForScrollView(true);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreateAllStageNodes_003Ed__47))]
	private UniTask CreateAllStageNodes()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllStageNodes_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllStageNodes_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshContentWidth()
	{
		if (ContentItem != null)
		{
			int count = StageUiItems.Count;
			float num = (float)count * 667f;
			if (count > 1 && num <= ViewportWidth)
			{
				num = ViewportWidth + 667f;
			}
			ContentItem.SetWidth(num);
		}
	}

	private void InitSelectStage()
	{
		int num = OpenParam?.LevelId ?? RoleTowerModel.Instance.CurSelectLevel;
		RoleTowerModel.Instance.CurSelectLevel = num;
		RoleTowerModel.Instance.CurSelectStage = GetChallengeableStageId(num);
	}

	private int GetChallengeableStageId(int levelId)
	{
		return RoleTowerModel.Instance.GetChallengeableStageId(levelId);
	}

	private void RefreshStageList()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int curSelectStage = RoleTowerModel.Instance.CurSelectStage;
		int challengeableStageId = RoleTowerModel.Instance.GetChallengeableStageId(curSelectLevel);
		IReadOnlyList<RoleTowerStage> stageCfgListByLevel = RoleTowerModel.Instance.GetStageCfgListByLevel(curSelectLevel);
		int num = Math.Min(stageCfgListByLevel.Count, StageNodes.Count);
		for (int i = 0; i < num; i++)
		{
			RoleTowerStageNodeData roleTowerStageNodeData = new RoleTowerStageNodeData();
			RoleTowerStage val = stageCfgListByLevel[i];
			roleTowerStageNodeData.StageId = val.Id;
			roleTowerStageNodeData.StageSeq = i + 1;
			val = stageCfgListByLevel[i];
			roleTowerStageNodeData.IsChallengeable = val.Id == challengeableStageId;
			RoleTowerStageNodeData data = roleTowerStageNodeData;
			RoleTowerStageNode roleTowerStageNode = StageNodes[i];
			val = stageCfgListByLevel[i];
			roleTowerStageNode.Refresh(data, val.Id == curSelectStage);
		}
		UpdateStageNodesByCurve(DisplayScrollProgress);
		RefreshCurrentStageBtn();
	}

	private void RefreshCurrentStageBtn()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int curSelectStage = RoleTowerModel.Instance.CurSelectStage;
		int challengeableStageId = RoleTowerModel.Instance.GetChallengeableStageId(curSelectLevel);
		bool uIActive = challengeableStageId > 0 && curSelectStage != challengeableStageId;
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private void RefreshRemainTime()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		bool flag = OpenParam?.IsInPrepare ?? false;
		bool num = OpenParam?.IsCheckPoint ?? false;
		RoleTowerSaveData curChallengeSave = RoleTowerModel.Instance.GetCurChallengeSave();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		long ms;
		if (num)
		{
			ms = RoleTowerModel.Instance.GetCheckPointRemainTime();
		}
		else if (flag)
		{
			ms = RoleTowerModel.Instance.GetDungeonRemainTime();
		}
		else if (curChallengeSave != null)
		{
			ms = curChallengeSave.DungeonRemainTime;
		}
		else
		{
			int id = OpenParam?.LevelId ?? RoleTowerModel.Instance.CurSelectLevel;
			Nullable levelCfg = RoleTowerModel.Instance.GetLevelCfg(id);
			int num2;
			if (!levelCfg.HasValue)
			{
				num2 = 0;
			}
			else
			{
				RoleTowerLevel valueOrDefault = levelCfg.GetValueOrDefault();
				num2 = valueOrDefault.InitTime;
			}
			ms = num2;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(RoleTowerTimeUtil.Format(ms), true);
		}
	}

	private void RefreshAllPanels()
	{
		int curSelectStage = RoleTowerModel.Instance.CurSelectStage;
		bool isInPrepare = OpenParam?.IsInPrepare ?? false;
		bool isCheckPoint = OpenParam?.IsCheckPoint ?? false;
		RightPanel?.Refresh(curSelectStage);
		BottomPanel?.Refresh(curSelectStage, isInPrepare, isCheckPoint);
	}

	private void OnStageSelectChanged(int stageId)
	{
		RoleTowerModel.Instance.CurSelectStage = stageId;
		RefreshStageList();
		RefreshAllPanels();
		if (!IsDragging && !InitScrollPending)
		{
			ScrollToSelectStage(smooth: true);
		}
	}

	private void SetStageNodeOffset(UUIItem item, int index, int totalCount, float stepOffset, float contentOffsetX)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (totalCount - 1 > 0)
		{
			float num = ((float)index - stepOffset) * GetStepSpacingX();
			float num2 = GetLeftEdgeX() + num - contentOffsetX;
			float num3 = ((StageXYCurve != null) ? StageXYCurve.GetFloatValue(num) : 0f);
			item.SetAnchorOffset(new FVector2D(num2, num3));
			ApplyStageNodeVisual(item, num);
		}
	}

	private void ApplyStageNodeVisual(UUIItem item, float centerDistanceX)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (StageAlphaCurve != null)
		{
			item.SetAlpha(StageAlphaCurve.GetFloatValue(centerDistanceX));
		}
		if (StageScaleCurve != null)
		{
			float floatValue = StageScaleCurve.GetFloatValue(centerDistanceX);
			((USceneComponent)item).SetRelativeScale3D(new FVector(floatValue, floatValue, floatValue));
		}
	}

	private float GetStepSpacingX()
	{
		return ((StageUiItems.Count > 0) ? StageUiItems[0].GetWidth() : 0f) + 40f;
	}

	private float GetLeftEdgeX()
	{
		return GetViewportCenterX();
	}

	private float GetViewportCenterX()
	{
		return ViewportWidth / 2f;
	}

	private void UpdateStageNodesByCurve(float scrollProgress)
	{
		if (StageUiItems.Count != 0)
		{
			int totalStepCount = StageUiItems.Count - 1;
			float maxStepOffset = GetMaxStepOffset(totalStepCount);
			float stepOffset = scrollProgress * Math.Max(maxStepOffset, 0f);
			float contentOffsetX = ((ContentItem != null) ? ContentItem.GetAnchorOffsetX() : 0f);
			for (int i = 0; i < StageUiItems.Count; i++)
			{
				SetStageNodeOffset(StageUiItems[i], i, StageUiItems.Count, stepOffset, contentOffsetX);
			}
			UpdateCenterStageNode(scrollProgress);
		}
	}

	private void UpdateCenterStageNode(float scrollProgress)
	{
		if (IsCenterTrackEnabled && StageNodes.Count != 0)
		{
			int value = (int)Math.Round(scrollProgress * (float)(StageNodes.Count - 1));
			value = Math.Clamp(value, 0, StageNodes.Count - 1);
			for (int i = 0; i < StageNodes.Count; i++)
			{
				StageNodes[i].SetCentered(i == value);
			}
		}
	}

	private void EnableCenterTrack()
	{
		if (!IsCenterTrackEnabled)
		{
			IsCenterTrackEnabled = true;
			UpdateCenterStageNode(DisplayScrollProgress);
		}
	}

	private void OnScrollValueChange(FVector2D progress)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (StageXYCurve != null && StageUiItems.Count != 0 && ScrollView != null)
		{
			float num = MathUtils.Instance.Clamp(((UUIScrollViewComponent)ScrollView).Horizontal ? progress.X : progress.Y, 0f, 1f);
			UpdateStageNodesByCurve(DisplayScrollProgress = 1f - num);
		}
	}

	private void ScrollToSelectStage(bool smooth = false)
	{
		if (StageUiItems.Count != 0 && ScrollView != null)
		{
			int selectStageIndex = GetSelectStageIndex();
			float scrollProgressByIndex = GetScrollProgressByIndex(selectStageIndex);
			if (smooth)
			{
				StartSnapTween(scrollProgressByIndex);
				return;
			}
			IsSnapping = false;
			ApplyScrollProgress(scrollProgressByIndex);
		}
	}

	private void ApplyScrollProgress(float progress)
	{
		DisplayScrollProgress = progress;
		SyncScrollProgress(progress);
		UpdateStageNodesByCurve(progress);
	}

	private bool OnScrollBeginDrag(ULGUIPointerEventData _)
	{
		IsDragging = true;
		InitScrollPending = false;
		EnableCenterTrack();
		WaitSnap = false;
		IsSnapping = false;
		return true;
	}

	private bool OnScrollEndDrag(ULGUIPointerEventData _)
	{
		IsDragging = false;
		WaitSnap = true;
		return true;
	}

	private void OnSnapTick(float delta)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (InitScrollPending)
		{
			UpdateInitScroll(delta);
		}
		else if (IsSnapping)
		{
			UpdateSnapTween(delta);
		}
		else if (WaitSnap && !IsDragging && ScrollView != null)
		{
			FVector2D velocity = ((UUIScrollViewComponent)ScrollView).GetVelocity();
			if (!(Math.Abs(((UUIScrollViewComponent)ScrollView).Horizontal ? velocity.X : velocity.Y) >= 100f))
			{
				WaitSnap = false;
				((UUIScrollViewComponent)ScrollView).StopMovement();
				SnapToNearestStage();
			}
		}
	}

	private void UpdateInitScroll(float deltaMs)
	{
		InitScrollElapsedMs += deltaMs;
		InitScrollFrames++;
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		float? num;
		if (scrollView == null)
		{
			num = null;
		}
		else
		{
			AUIBaseActor viewport = scrollView.GetViewport();
			if (viewport == null)
			{
				num = null;
			}
			else
			{
				UUIItem uIItem = viewport.GetUIItem();
				num = ((uIItem != null) ? new float?(uIItem.GetWidth()) : ((float?)null));
			}
		}
		float? num2 = num;
		float valueOrDefault = num2.GetValueOrDefault();
		if (valueOrDefault > 0f && valueOrDefault != ViewportWidth)
		{
			ViewportWidth = valueOrDefault;
			RefreshContentWidth();
		}
		ScrollToSelectStage();
		if (InitScrollElapsedMs >= 300f && InitScrollFrames >= 5)
		{
			InitScrollPending = false;
			EnableCenterTrack();
		}
	}

	private void SnapToNearestStage()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		int count = StageUiItems.Count;
		if (count == 0)
		{
			return;
		}
		int value = (int)Math.Round(DisplayScrollProgress * (float)(count - 1));
		value = Math.Clamp(value, 0, count - 1);
		IReadOnlyList<RoleTowerStage> stageCfgListByLevel = RoleTowerModel.Instance.GetStageCfgListByLevel(RoleTowerModel.Instance.CurSelectLevel);
		if (value < stageCfgListByLevel.Count)
		{
			RoleTowerStage val = stageCfgListByLevel[value];
			if (val.Id != RoleTowerModel.Instance.CurSelectStage)
			{
				RoleTowerModel instance = RoleTowerModel.Instance;
				val = stageCfgListByLevel[value];
				instance.SelectStage(val.Id);
				return;
			}
		}
		StartSnapTween(GetScrollProgressByIndex(value));
	}

	private void StartSnapTween(float targetProgress)
	{
		WaitSnap = false;
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		if (scrollView != null)
		{
			((UUIScrollViewComponent)scrollView).StopMovement();
		}
		if (Math.Abs(targetProgress - DisplayScrollProgress) < 0.0001f)
		{
			IsSnapping = false;
			ApplyScrollProgress(targetProgress);
			return;
		}
		SnapFromProgress = DisplayScrollProgress;
		SnapToProgress = targetProgress;
		SnapElapsed = 0f;
		IsSnapping = true;
	}

	private void UpdateSnapTween(float deltaMs)
	{
		SnapElapsed += deltaMs;
		float num = MathUtils.Instance.Clamp(SnapElapsed / 250f, 0f, 1f);
		float num2 = 1f - (1f - num) * (1f - num) * (1f - num);
		ApplyScrollProgress(SnapFromProgress + (SnapToProgress - SnapFromProgress) * num2);
		if (num >= 1f)
		{
			IsSnapping = false;
		}
	}

	private int GetSelectStageIndex()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int curSelectStage = RoleTowerModel.Instance.CurSelectStage;
		IReadOnlyList<RoleTowerStage> stageCfgListByLevel = RoleTowerModel.Instance.GetStageCfgListByLevel(curSelectLevel);
		for (int i = 0; i < stageCfgListByLevel.Count; i++)
		{
			RoleTowerStage val = stageCfgListByLevel[i];
			if (val.Id == curSelectStage)
			{
				return i;
			}
		}
		return 0;
	}

	private float GetScrollProgressByIndex(int targetIndex)
	{
		int num = StageUiItems.Count - 1;
		if (num <= 0)
		{
			return 0f;
		}
		float maxStepOffset = GetMaxStepOffset(num);
		if (maxStepOffset <= 0f)
		{
			return 0f;
		}
		float stepSpacingX = GetStepSpacingX();
		if (stepSpacingX <= 0f)
		{
			return 0f;
		}
		float num2 = (float)targetIndex - (GetViewportCenterX() - GetLeftEdgeX()) / stepSpacingX;
		return MathUtils.Instance.Clamp(num2 / maxStepOffset, 0f, 1f);
	}

	private float GetMaxStepOffset(int totalStepCount)
	{
		if (totalStepCount <= 0)
		{
			return 0f;
		}
		return totalStepCount;
	}

	private void SyncScrollProgress(float scrollProgress)
	{
		if (ScrollView != null)
		{
			float num = MathUtils.Instance.Clamp(scrollProgress, 0f, 1f);
			float scrollProgress2 = (((UUIScrollViewComponent)ScrollView).Horizontal ? (1f - num) : num);
			((UUIScrollViewComponent)ScrollView).SetScrollProgress(scrollProgress2);
		}
	}

	private void OnClickTeamBuff()
	{
		if (RoleTowerModel.Instance.GetTeamRoleIds().Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleTowerTeamEmpty");
			return;
		}
		RoleTowerPrepareViewParams? openParam = OpenParam;
		int num;
		if (openParam == null || !openParam.IsInPrepare)
		{
			RoleTowerPrepareViewParams? openParam2 = OpenParam;
			if (openParam2 == null || !openParam2.IsCheckPoint)
			{
				RoleTowerPrepareViewParams? openParam3 = OpenParam;
				if (openParam3 == null || !openParam3.IsFromSave)
				{
					num = (RoleTowerModel.Instance.IsInRoleTowerDungeon() ? 1 : 0);
					goto IL_006f;
				}
			}
		}
		num = 0;
		goto IL_006f;
		IL_006f:
		bool useInitInstData = (byte)num != 0;
		RoleTowerModel.Instance.OpenStarEchoView(ERoleTowerStarEchoTab.Star, useInitInstData);
	}

	private void OnClickCurrentStage()
	{
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int challengeableStageId = RoleTowerModel.Instance.GetChallengeableStageId(curSelectLevel);
		if (challengeableStageId > 0)
		{
			RoleTowerModel.Instance.SelectStage(challengeableStageId);
			FocusStageNode(challengeableStageId);
		}
	}

	private void FocusStageNode(int stageId)
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		foreach (RoleTowerStageNode stageNode in StageNodes)
		{
			if (stageNode.StageId == stageId)
			{
				UUIItem togUiItem = stageNode.GetTogUiItem();
				if (togUiItem != null)
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(togUiItem, checkDirty: true);
				}
				break;
			}
		}
	}
}
