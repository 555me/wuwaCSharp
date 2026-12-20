using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomInteractSummonView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ENode
	{
		ItemVisionList,
		ItemCaption,
		BtnEdit,
		ItemLongPressTip,
		TxtLongPressTip,
		ItemPanelPhantomTip,
		ItemRedDot,
		BtnBlank
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractSummonView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractSummonView phantomInteractSummonView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					phantomInteractSummonView.CaptionItem = new PopupCaptionItem(phantomInteractSummonView.GetItem(1));
					phantomInteractSummonView.CaptionItem.SetCloseCallBack(phantomInteractSummonView.OnClickedCloseButton);
					phantomInteractSummonView.VisionList = new PhantomInteractListPanel(Info.Instance.IsInTouch());
					UUIItem item = phantomInteractSummonView.GetItem(0);
					if (item != null)
					{
						UniTask item2 = phantomInteractSummonView.VisionList.CreateByActorAsync(((UActorComponent)item).GetOwner());
						list.Add(item2);
					}
					phantomInteractSummonView.DetailPanelGroup = new PhantomInteractDetailPanelGroup();
					UniTask item3 = phantomInteractSummonView.DetailPanelGroup.CreateWithParent(phantomInteractSummonView.GetItem(5));
					list.Add(item3);
					phantomInteractSummonView.RedDotItem = phantomInteractSummonView.GetItem(6);
					list.Add(phantomInteractSummonView.PreloadSceneEffect("/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Post_SimpleLight.DA_Fx_Group_Post_SimpleLight"));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				phantomInteractSummonView.VisionList.SetUiActive(visibility: true);
				phantomInteractSummonView.VisionList.OnClickCb = phantomInteractSummonView.OnListItemClick;
				Action<IPhantomInteractItemData, bool> onHoverCb = (Info.Instance.IsInTouch() ? new Action<IPhantomInteractItemData, bool>(phantomInteractSummonView.OnListItemLongPress) : new Action<IPhantomInteractItemData, bool>(phantomInteractSummonView.OnListItemHover));
				phantomInteractSummonView.VisionList.OnHoverCb = onHoverCb;
				phantomInteractSummonView.SeqPlayer = new LevelSequencePlayer(phantomInteractSummonView.GetRootItem());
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
	private struct _003CPreloadSceneEffect_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractSummonView _003C_003E4__this;

		public string effectPath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractSummonView phantomInteractSummonView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
					FTransformDouble value = new FTransformDouble();
					WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
					if (worldEntity != null)
					{
						BaseActorComponent component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
						if (component != null)
						{
							FVectorDouble actorLocation = component.ActorLocation;
							value.SetLocation(ref actorLocation);
						}
					}
					phantomInteractSummonView.PostFxHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), effectPath, "PhantomInteractSummonView_PreloadSceneEffect", null, EEffectType.Scene, null, (ELoadEffectResult result, int handle) =>
					{
						if (result == ELoadEffectResult.Success)
						{
							customPromise.TrySetResult();
						}
						else
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("result", result);
							buffer[1] = ("handle", handle);
							instance.Warn((ELogModule)318, (ELogAuthor)96, "[PhantomInteractSummonView.PreloadSceneEffect] 特效预加载失败", (ReadOnlySpan<(string, object)>)buffer);
							customPromise.TrySetResult();
						}
					});
					if (phantomInteractSummonView.PostFxHandle == 0)
					{
						customPromise.TrySetResult();
					}
					UniTask task = customPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadSceneEffect_003Ed__16>(ref val, ref this);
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

	private const string POST_FX_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Post_SimpleLight.DA_Fx_Group_Post_SimpleLight";

	private PopupCaptionItem? CaptionItem;

	private PhantomInteractListPanel? VisionList;

	private PhantomInteractDetailPanelGroup? DetailPanelGroup;

	private bool ShowDetail;

	private readonly PhantomInteractDetailViewModel DetailViewModel = new PhantomInteractDetailViewModel();

	private UUIItem? RedDotItem;

	private LevelSequencePlayer? SeqPlayer;

	private int? PostFxHandle;

	private int LongPressDetailMonsterId;

	private readonly Dictionary<int, int> DisabledEntityHandles = new Dictionary<int, int>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickEditBtn)),
			(7, new Action(OnClickBlank))
		};
	}

	private void OnClickedCloseButton()
	{
		CloseMe();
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

	[AsyncStateMachine(typeof(_003CPreloadSceneEffect_003Ed__16))]
	private UniTask PreloadSceneEffect(string effectPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadSceneEffect_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effectPath = effectPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadSceneEffect_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
		if (PostFxHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(PostFxHandle.Value, "PhantomInteractSummonView_Destroy", immediately: true);
			PostFxHandle = null;
		}
	}

	protected override void OnStart()
	{
		bool uIActive = Info.Instance.IsInTouch();
		GetItem(3).SetUIActive(uIActive);
		PhantomInteractModel.Instance.DisableAutoExposureOnViewOpen();
	}

	protected override void OnAddEventListener()
	{
		if (!EventSystem.Instance.HasWithTarget<HitInformation, HitContext>(SceneTeam.Local, EEventName.CharBeHitLocal, OnCharBeHit))
		{
			EventSystem.Instance.AddWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit));
		}
	}

	protected override void OnRemoveEventListener()
	{
		RemoveCharBeHitListener();
	}

	protected override void OnBeforeShow()
	{
		PhantomInteractModel instance = PhantomInteractModel.Instance;
		Refresh(instance.InteractInfoData);
		DetailPanelGroup?.RefreshDetailPanel(isShow: false);
		VisionList?.SetSelectedItem(-1);
		if (RedDotItem != null)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotPhantomInteractEditEntry, RedDotItem);
		}
		SetOtherTeamEntitiesEnable(isEnable: false);
	}

	protected override void OnAfterHide()
	{
		DetailPanelGroup?.RefreshDetailPanel(isShow: false);
		ShowDetail = false;
		if (RedDotItem != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPhantomInteractEditEntry, RedDotItem);
		}
		SetOtherTeamEntitiesEnable(isEnable: true);
	}

	protected override void OnAfterDestroy()
	{
		PhantomInteractModel.Instance?.ReEnableAutoExposureOnViewClose();
	}

	public void Refresh(PhantomInteractInfoData viewData)
	{
		VisionList.Refresh(new List<IPhantomInteractItemData>(viewData.EquippedVisionData), showIndex: false, needAnim: false);
	}

	private void OnListItemClick(IPhantomInteractItemData itemData)
	{
		VisionList.SetSelectedItem(itemData.ItemIndex);
		if (itemData.MonsterId > 0)
		{
			PhantomInteractController.Instance.BeginVisionSkill(itemData.MonsterId);
			CloseMe();
		}
		else
		{
			PhantomInteractController.Instance.OpenPhantomVisionEditView(itemData.ItemIndex, fromSummonView: true);
		}
	}

	private void OnListItemLongPress(IPhantomInteractItemData itemData, bool isHover)
	{
		if (isHover && (!ShowDetail || LongPressDetailMonsterId != itemData.MonsterId))
		{
			PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
			IPhantomInteractGridViewModel gridViewModel = null;
			if (editViewModel.GridViewModelMap.TryGetValue(itemData.MonsterId, out PhantomInteractEditGridViewModel value))
			{
				gridViewModel = value;
			}
			VisionList?.SetSelectedItem(itemData.ItemIndex);
			DetailViewModel.RefreshData(gridViewModel);
			DetailPanelGroup?.RefreshDetailPanel(isShow: true, DetailViewModel);
			LongPressDetailMonsterId = itemData.MonsterId;
			ShowDetail = true;
		}
	}

	private void OnListItemHover(IPhantomInteractItemData itemData, bool isHover)
	{
		bool flag = isHover && (itemData?.MonsterId ?? 0) > 0;
		if (flag && !ShowDetail)
		{
			PhantomInteractEditViewModel editViewModel = PhantomInteractModel.Instance.EditViewModel;
			IPhantomInteractGridViewModel gridViewModel = null;
			if (editViewModel.GridViewModelMap.TryGetValue(itemData.MonsterId, out PhantomInteractEditGridViewModel value))
			{
				gridViewModel = value;
			}
			DetailViewModel.RefreshData(gridViewModel);
			DetailPanelGroup?.RefreshDetailPanel(isShow: true, DetailViewModel);
		}
		else
		{
			DetailPanelGroup?.RefreshDetailPanel(isShow: false);
		}
		ShowDetail = flag;
	}

	private static void OnClickEditBtn()
	{
		PhantomInteractController.Instance.OpenPhantomVisionEditView(0, fromSummonView: true);
	}

	private void OnClickBlank()
	{
		if (ShowDetail)
		{
			ShowDetail = false;
			DetailPanelGroup?.RefreshDetailPanel(isShow: false);
			VisionList?.SetSelectedItem(-1);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnCharBeHit(HitInformation hitData, HitContext hitContext)
	{
		RemoveCharBeHitListener();
		UiManager.Instance.ResetToBattleView();
	}

	private void RemoveCharBeHitListener()
	{
		if (EventSystem.Instance.HasWithTarget<HitInformation, HitContext>(SceneTeam.Local, EEventName.CharBeHitLocal, OnCharBeHit))
		{
			EventSystem.Instance.RemoveWithTarget(SceneTeam.Local, EEventName.CharBeHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnCharBeHit));
		}
	}

	private void SetOtherTeamEntitiesEnable(bool isEnable)
	{
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities())
		{
			Entity entity = (Entity)(object)teamEntity.Entity;
			if (!entity || entity.GetComponent<CharacterActorComponent>().IsAutonomousProxy)
			{
				continue;
			}
			if (isEnable)
			{
				if (DisabledEntityHandles.TryGetValue(((ObjectBase)entity).Id, out var value))
				{
					entity.Enable(value, "PhantomInteractSummonView_Show");
					DisabledEntityHandles.Remove(((ObjectBase)entity).Id);
				}
			}
			else
			{
				int value2 = entity.Disable("PhantomInteractSummonView_Show");
				DisabledEntityHandles[((ObjectBase)entity).Id] = value2;
			}
		}
		if (isEnable)
		{
			DisabledEntityHandles.Clear();
		}
	}
}
