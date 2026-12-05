using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCaption_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrMainView CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals5.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals5.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__21>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals5.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals5.CloseMe();
				});
				CS_0024_003C_003E8__locals5.Caption.SetHelpCallBack(() =>
				{
					int mainHelpId = VillageInfrConfig.Instance.GetMainHelpId();
					HelpController.Instance.OpenHelpById(mainHelpId);
				});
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
	private struct _003CCreateTreeItems_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrMainView villageInfrMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<int>.Enumerator enumerator = villageInfrMainView.TreeCompList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							VillageInfrTreeItem villageInfrTreeItem = new VillageInfrTreeItem();
							list.Add(villageInfrTreeItem.CreateThenShowByActorAsync(((UActorComponent)villageInfrMainView.GetItem(current)).GetOwner()));
							villageInfrMainView.TreeList.Add(villageInfrTreeItem);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTreeItems_003Ed__22>(ref val2, ref this);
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
	private struct _003CCreateVillageItem_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrMainView villageInfrMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = villageInfrMainView.VillageItem.CreateThenShowByActorAsync(((UActorComponent)villageInfrMainView.GetItem(6)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateVillageItem_003Ed__23>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VillageInfrMainView villageInfrMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					villageInfrMainView.SetOpenParam();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						villageInfrMainView.CreateCaption(),
						villageInfrMainView.CreateTreeItems(),
						villageInfrMainView.CreateVillageItem(),
						UniTask<bool>.op_Implicit(VillageInfrController.Instance.RequestInfrV2Info())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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

	private int SelectedId;

	private EVillageInfrSelectType SelectType;

	private readonly List<VillageInfrTreeItem> TreeList = new List<VillageInfrTreeItem>();

	private readonly List<int> TreeCompList = new List<int> { 2, 3, 4, 5 };

	private readonly Dictionary<int, int> TreeDict = new Dictionary<int, int>();

	private readonly VillageInfrTreeItem VillageItem = new VillageInfrTreeItem();

	private readonly PopupCaptionItem Caption = new PopupCaptionItem();

	private VillageInfrTreeItem? SelectedItem;

	private LevelSequencePlayer? SeqPlayer;

	private EVillageInfrSelectType FinishType;

	public int FinishId;

	private ULTweener? PosTweener;

	private FLTweenVector2SetterDynamic? Delegate;

	public bool IsTween;

	private readonly Vector2D StartPos = Vector2D.Create();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickBtnReward)),
			(11, new Action(OnClickBtnCloseMask))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.VillageInfrTreeDataUpdate, (Action)OnTreeDataUpdate);
		EventSystem.Instance.Add(EEventName.VillageInfrActivityTaskDataUpdate, (Action)OnTaskDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.VillageInfrTreeDataUpdate, (Action)OnTreeDataUpdate);
		EventSystem.Instance.Remove(EEventName.VillageInfrActivityTaskDataUpdate, (Action)OnTaskDataUpdate);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetOpenParam()
	{
		if (OpenParam != null)
		{
			IVillageInfrMainParam villageInfrMainParam = OpenParam as IVillageInfrMainParam;
			FinishType = (villageInfrMainParam?.BuildFinishParam?.SelectType).GetValueOrDefault();
			FinishId = (villageInfrMainParam?.BuildFinishParam?.SelectId).GetValueOrDefault();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__21))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateTreeItems_003Ed__22))]
	private UniTask CreateTreeItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTreeItems_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTreeItems_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateVillageItem_003Ed__23))]
	private UniTask CreateVillageItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateVillageItem_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateVillageItem_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshBtnVisible();
		RefreshSequence();
		RefreshPanelEffect();
		InitPosTweener();
		RedDotController.Instance.BindRedDot(ERedDotName.VillageInfrTask, GetItem(9));
	}

	protected override void OnBeforeShow()
	{
		RefreshTreeItems();
		RefreshVillageItem();
		RefreshBtnReward();
		if (FinishType != EVillageInfrSelectType.Tree)
		{
			return;
		}
		VillageInfrTreeItem villageInfrTreeItem = null;
		foreach (VillageInfrTreeItem tree in TreeList)
		{
			if (tree.Id == FinishId)
			{
				villageInfrTreeItem = tree;
				break;
			}
		}
		bool flag = Array.IndexOf(VillageInfrDefine.villageInfrNeedMoveTreeId, SelectedId) >= 0;
		villageInfrTreeItem?.PlayLevelSequenceByName(flag ? "GetR" : "GetL");
	}

	private void RefreshSequence()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	private void RefreshPanelEffect()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		IReadOnlyList<InfrV2TreeBuild> infrTreeBuildAll = VillageInfrConfig.Instance.GetInfrTreeBuildAll();
		bool uIActive = true;
		foreach (InfrV2TreeBuild item in infrTreeBuildAll)
		{
			InfrV2TreeBuild current = item;
			IVillageInfrTreeData? treeData = VillageInfrModel.Instance.GetTreeData(current.Id);
			if (treeData == null || (int)treeData.Status != 2)
			{
				uIActive = false;
				break;
			}
		}
		GetItem(10).SetUIActive(uIActive);
	}

	protected override void OnBeforeDestroy()
	{
		ClearPosTweener();
		RedDotController.Instance.UnBindRedDot(ERedDotName.VillageInfrTask);
	}

	private void RefreshTreeItems()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		TreeDict.Clear();
		IReadOnlyList<InfrV2TreeBuild> infrTreeBuildAll = VillageInfrConfig.Instance.GetInfrTreeBuildAll();
		for (int i = 0; i < TreeList.Count; i++)
		{
			VillageInfrTreeItem villageInfrTreeItem = TreeList[i];
			int value = TreeCompList[i];
			Dictionary<int, int> treeDict = TreeDict;
			InfrV2TreeBuild val = infrTreeBuildAll[i];
			treeDict[val.Id] = value;
			val = infrTreeBuildAll[i];
			villageInfrTreeItem.Refresh(val.Id, EVillageInfrSelectType.Tree, (OpenParam as IVillageInfrMainParam)?.BuildFinishParam);
			villageInfrTreeItem.SetSelectCb(OnClickTreeItem);
			villageInfrTreeItem.SetOnGetSeqEnd(() =>
			{
				if (FinishType != EVillageInfrSelectType.None)
				{
					UiManager.Instance.OpenView(EUiViewName.VillageInfrBuildFinishTipView, (OpenParam as IVillageInfrMainParam).BuildFinishParam);
					FinishType = EVillageInfrSelectType.None;
				}
			});
		}
	}

	private void RefreshVillageItem()
	{
		VillageItem.Refresh(VillageInfrModel.Instance.GetVillageLevel(), EVillageInfrSelectType.Village);
		VillageItem.SetSelectCb(OnClickVillageItem);
	}

	private void RefreshBtnReward()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		List<VillageInfrLimitTaskData> activityTaskDataList = VillageInfrModel.Instance.GetActivityTaskDataList();
		int num = 0;
		foreach (VillageInfrLimitTaskData item in activityTaskDataList)
		{
			if ((int)item.Status == 2)
			{
				num++;
			}
		}
		GetText(8).SetText($"{num}/{activityTaskDataList.Count}", true);
	}

	private void RefreshBtnVisible()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		Caption.SetUiActive(SelectType == EVillageInfrSelectType.None);
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(SelectType == EVillageInfrSelectType.None);
		}
		if (SelectType == EVillageInfrSelectType.None)
		{
			SeqPlayer?.PlayLevelSequenceByName("Restore");
		}
		else
		{
			SeqPlayer?.PlayLevelSequenceByName("Switch");
		}
		if (SelectType == EVillageInfrSelectType.Village || (SelectType == EVillageInfrSelectType.Tree && Array.IndexOf(VillageInfrDefine.villageInfrNeedMoveTreeId, SelectedId) >= 0))
		{
			int valueOrDefault = ConfigCommonParamById.GetIntConfig("VillageInfrMainMoveOffset").GetValueOrDefault();
			MoveToTargetPosWithTween(new Vector2D(StartPos.X - (double)valueOrDefault, StartPos.Y), (LTweenEase)12);
		}
		else
		{
			MoveToTargetPosWithTween(new Vector2D(StartPos.X, StartPos.Y), (LTweenEase)12);
		}
	}

	private void InitPosTweener()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenUpdate));
		FVector2D anchorOffset = GetItem(1).GetAnchorOffset();
		StartPos.Set((double)anchorOffset.X, (double)anchorOffset.Y);
	}

	private void ClearPosTweener()
	{
		KillPosTweener();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenUpdate));
	}

	public void MoveToTargetPosWithTween(Vector2D targetPos, LTweenEase tweenEase = (LTweenEase)12)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		IsTween = true;
		KillPosTweener();
		float num = (float)ConfigCommonParamById.GetIntConfig("VillageInfrMainMoveInterval").GetValueOrDefault() / (float)TimeUtil.Instance.InverseMillisecond;
		PosTweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, Delegate, GetItem(1).GetAnchorOffset(), targetPos.ToUeVector2D(false), num, 0f, tweenEase);
		PosTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			IsTween = false;
		}));
	}

	private void KillPosTweener()
	{
		if (PosTweener != null)
		{
			PosTweener.Kill(false);
			PosTweener = null;
		}
	}

	private void OnTweenUpdate(FVector2D targetPos)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetItem(1).SetAnchorOffset(targetPos);
	}

	private void OnTreeDataUpdate()
	{
		RefreshTreeItems();
		RefreshVillageItem();
		RefreshPanelEffect();
	}

	private void OnTaskDataUpdate()
	{
		RefreshBtnReward();
	}

	private void OnClickBtnReward()
	{
		UiManager.Instance.OpenView(EUiViewName.VillageInfrTaskMainView);
	}

	private void OnClickBtnCloseMask()
	{
		EventSystem.Instance.Emit(EEventName.CloseVillageInfrBuildInfoView);
	}

	private void OnClickTreeItem(int id, EVillageInfrSelectType type)
	{
		SelectedItem?.SetSelected(isSelected: false);
		SelectedId = id;
		SelectType = type;
		VillageInfrTreeItem selectedItem = null;
		foreach (VillageInfrTreeItem tree in TreeList)
		{
			if (tree.Id == id)
			{
				selectedItem = tree;
				break;
			}
		}
		SelectedItem = selectedItem;
		ProcessBuildInfoView(new VillageInfrBuildInfoParam
		{
			SelectType = SelectType,
			SelectId = SelectedId,
			IsDelivery = false,
			CloseCb = SelectCloseCb
		});
		RefreshBtnVisible();
	}

	private void OnClickVillageItem(int id, EVillageInfrSelectType type)
	{
		SelectedItem?.SetSelected(isSelected: false);
		SelectedId = id;
		SelectType = type;
		SelectedItem = VillageItem;
		ProcessBuildInfoView(new VillageInfrBuildInfoParam
		{
			SelectType = SelectType,
			SelectId = VillageInfrModel.Instance.GetVillageLevel(),
			IsDelivery = false,
			CloseCb = SelectCloseCb
		});
		RefreshBtnVisible();
	}

	private void ProcessBuildInfoView(IVillageInfrBuildInfoParam param)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.VillageInfrBuildInfoView))
		{
			EventSystem.Instance.Emit(EEventName.VillageInfrMainViewOnSelect, param);
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.VillageInfrBuildInfoView, param, (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void SelectCloseCb()
	{
		SelectedItem?.SetSelected(isSelected: false);
		SelectedItem = null;
		SelectType = EVillageInfrSelectType.None;
		RefreshBtnVisible();
	}
}
