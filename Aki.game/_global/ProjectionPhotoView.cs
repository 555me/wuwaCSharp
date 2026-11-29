using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class ProjectionPhotoView : UiTickViewBase
{
	private enum EViewComponent
	{
		ItemCaption,
		ItemShow,
		SliderHorizontal,
		SliderVertical,
		BtnPhotoA,
		BtnPhotoB,
		PnlTouch,
		BtnDragPhoto,
		PnlPhoto,
		PnlDescTips,
		TxtDescTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ProjectionPhotoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ProjectionPhotoView CS_0024_003C_003E8__locals64 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0357;
				}
				if (CS_0024_003C_003E8__locals64.OpenParam != null)
				{
					CS_0024_003C_003E8__locals64.FinishCallback = CS_0024_003C_003E8__locals64.OpenParam.FinishCallback ?? ((Action<bool>)((bool _) =>
					{
					}));
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals64.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals64.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals64.FinishCallback(obj: false);
						CS_0024_003C_003E8__locals64.CloseMe();
					});
					list.Add(CS_0024_003C_003E8__locals64.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals64.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals64.PhotoDragItem = new ProjectionPhotoDragItem(null);
					list.Add(CS_0024_003C_003E8__locals64.PhotoDragItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals64.GetButton(7)).GetOwner()));
					CS_0024_003C_003E8__locals64.PhotoDragItem.SetHidden(isHidden: true);
					CS_0024_003C_003E8__locals64.PhotoItem = new ProjectionPhotoItem(CS_0024_003C_003E8__locals64.OpenParam.Config.PhotoAsset);
					list.Add(CS_0024_003C_003E8__locals64.PhotoItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals64.GetButton(5)).GetOwner()));
					CS_0024_003C_003E8__locals64.PhotoItem.SetHidden(InventoryModel.Instance.GetItemCountByConfigId(CS_0024_003C_003E8__locals64.OpenParam.Config.ItemId) <= 0);
					CS_0024_003C_003E8__locals64.PhotoItem.SetDragItem(CS_0024_003C_003E8__locals64.PhotoDragItem);
					CS_0024_003C_003E8__locals64.FixedPhotoItem = new ProjectionPhotoItem(null);
					list.Add(CS_0024_003C_003E8__locals64.FixedPhotoItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals64.GetButton(4)).GetOwner()));
					CS_0024_003C_003E8__locals64.FixedPhotoItem.SetHidden(CS_0024_003C_003E8__locals64.OpenParam.Config.HideFixedPhoto == true);
					CS_0024_003C_003E8__locals64.FixedPhotoItem.SetDisable(isDisable: true);
					CS_0024_003C_003E8__locals64.ItemShow = new ProjectionPhotoShowItem();
					list.Add(CS_0024_003C_003E8__locals64.ItemShow.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals64.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals64.SliderHorizontalPanel = new ProjectionPhotoSlider();
					list.Add(CS_0024_003C_003E8__locals64.SliderHorizontalPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals64.GetSlider(2)).GetOwner()));
					ProjectionPhotoSlider? sliderHorizontalPanel = CS_0024_003C_003E8__locals64.SliderHorizontalPanel;
					IProjectionMachinePhotoFilter photoFilter = CS_0024_003C_003E8__locals64.OpenParam.Config.PhotoFilter;
					float originValue = ((photoFilter != null) ? photoFilter.DefaultParam1 : (-1f));
					IProjectionMachinePhotoFilter photoFilter2 = CS_0024_003C_003E8__locals64.OpenParam.Config.PhotoFilter;
					sliderHorizontalPanel.SetConfig(originValue, (photoFilter2 != null) ? photoFilter2.TargetParam1 : (-1f), CS_0024_003C_003E8__locals64.SliderTolerance, isHorizontal: true);
					CS_0024_003C_003E8__locals64.SliderVerticalPanel = new ProjectionPhotoSlider();
					list.Add(CS_0024_003C_003E8__locals64.SliderVerticalPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals64.GetSlider(3)).GetOwner()));
					ProjectionPhotoSlider? sliderVerticalPanel = CS_0024_003C_003E8__locals64.SliderVerticalPanel;
					IProjectionMachinePhotoFilter photoFilter3 = CS_0024_003C_003E8__locals64.OpenParam.Config.PhotoFilter;
					float originValue2 = ((photoFilter3 != null) ? photoFilter3.DefaultParam2 : (-1f));
					IProjectionMachinePhotoFilter photoFilter4 = CS_0024_003C_003E8__locals64.OpenParam.Config.PhotoFilter;
					sliderVerticalPanel.SetConfig(originValue2, (photoFilter4 != null) ? photoFilter4.TargetParam2 : (-1f), CS_0024_003C_003E8__locals64.SliderTolerance, isHorizontal: false);
					CS_0024_003C_003E8__locals64.IsSliderDisabled = CS_0024_003C_003E8__locals64.OpenParam.Config.PhotoFilter == null;
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0357;
				}
				Log.Instance.Error((ELogModule)109, (ELogAuthor)32, "ProjectionPhotoView OpenParam is undefined", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0357:
				val.GetResult();
				Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("ProjectionPhotoGameplay.SliderTolerance", true);
				GlobalConfigFromCsv value;
				if (config.HasValue)
				{
					value = config.Value;
					CS_0024_003C_003E8__locals64.SliderTolerance = float.Parse(value.Value);
				}
				Nullable config2 = ConfigGlobalConfigFromCsvByName.GetConfig("ProjectionPhotoGameplay.AutoFinishTime", true);
				if (config2.HasValue)
				{
					value = config2.Value;
					CS_0024_003C_003E8__locals64.AutoFinishTime = float.Parse(value.Value);
				}
				EventSystem.Instance.Add(EEventName.OnProjectionPhotoItemPointDown, (Action)CS_0024_003C_003E8__locals64.OnProjectionPhotoItemPointDown);
				EventSystem.Instance.Add(EEventName.OnProjectionPhotoItemPointUp, (Action)CS_0024_003C_003E8__locals64.OnProjectionPhotoItemPointUp);
				EventSystem.Instance.Add(EEventName.OnProjectionPhotoItemStartDrag, (Action)CS_0024_003C_003E8__locals64.OnProjectionPhotoItemPointDown);
				EventSystem.Instance.Add(EEventName.OnProjectionPhotoItemEndDrag, (Action)CS_0024_003C_003E8__locals64.OnProjectionPhotoItemPointUp);
				EventSystem.Instance.Add(EEventName.OnProjectionPhotoFinishDrag, (Action)CS_0024_003C_003E8__locals64.OnProjectionPhotoFinishDrag);
				EventSystem.Instance.Add(EEventName.OnProjectionPhotoSliderEndDrag, (Action)CS_0024_003C_003E8__locals64.OnSliderEndDrag);
				CS_0024_003C_003E8__locals64.PnlDescTips = CS_0024_003C_003E8__locals64.GetItem(9);
				UUIItem? pnlDescTips = CS_0024_003C_003E8__locals64.PnlDescTips;
				if (pnlDescTips != null)
				{
					pnlDescTips.SetUIActive(false);
				}
				CS_0024_003C_003E8__locals64.SyncPnlDescTipsAnchorX();
				CS_0024_003C_003E8__locals64.SequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals64.RootItem);
				CS_0024_003C_003E8__locals64.SequencePlayer.BindSequenceCloseEvent(CS_0024_003C_003E8__locals64.OnSequenceClose);
				EventSystem.Instance.Add(EEventName.OnHorizontalSliderValueFirstChange, (Action)CS_0024_003C_003E8__locals64.OnHorizontalSliderValueFirstChange);
				EventSystem.Instance.Add(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(CS_0024_003C_003E8__locals64.OnInputControllerChange));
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

	private const string DragFinishEvent = "ProjectionMachine_Choice";

	private const int SHOW_TIPS_ENTITY_ID = 687700167;

	private const float PnlDescTipsAnchorXAtSliderMin = -565f;

	private const float PnlDescTipsAnchorXAtSliderMax = 1055f;

	private PopupCaptionItem? CaptionItem;

	private ProjectionPhotoItem? PhotoItem;

	private ProjectionPhotoItem? FixedPhotoItem;

	private ProjectionPhotoDragItem? PhotoDragItem;

	private ProjectionPhotoShowItem? ItemShow;

	private ProjectionPhotoSlider? SliderHorizontalPanel;

	private ProjectionPhotoSlider? SliderVerticalPanel;

	private UUIItem? PnlDescTips;

	private LevelSequencePlayer? SequencePlayer;

	private float SliderTolerance = 0.1f;

	private Action<bool> FinishCallback = (bool _) =>
	{
	};

	private bool IsSliderDisabled;

	private float AutoFinishTime = 1.5f;

	private float AutoFinishTimer = -1f;

	private new ProjectionPhotoViewParams? OpenParam => base.OpenParam as ProjectionPhotoViewParams;

	public ProjectionPhotoView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUISliderComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoItemPointDown, (Action)OnProjectionPhotoItemPointDown);
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoItemPointUp, (Action)OnProjectionPhotoItemPointUp);
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoItemStartDrag, (Action)OnProjectionPhotoItemPointDown);
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoItemEndDrag, (Action)OnProjectionPhotoItemPointUp);
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoFinishDrag, (Action)OnProjectionPhotoFinishDrag);
		EventSystem.Instance.Remove(EEventName.OnProjectionPhotoSliderEndDrag, (Action)OnSliderEndDrag);
		EventSystem.Instance.Remove(EEventName.OnHorizontalSliderValueFirstChange, (Action)OnHorizontalSliderValueFirstChange);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Close2" || sequenceName == "Activate")
		{
			CloseMe();
		}
	}

	private void OnSliderEndDrag()
	{
		CheckAllFinish();
	}

	private void OnHorizontalSliderValueFirstChange()
	{
		UUIItem? pnlDescTips = PnlDescTips;
		if (pnlDescTips != null)
		{
			pnlDescTips.SetUIActive(false);
		}
	}

	private void OnProjectionPhotoItemPointDown()
	{
		CaptionItem?.SetCloseBtnActive(state: false);
	}

	private void OnProjectionPhotoItemPointUp()
	{
		CaptionItem?.SetCloseBtnActive(state: true);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		CaptionItem?.SetCloseBtnActive(state: true);
	}

	private void SyncPnlDescTipsAnchorX()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (PnlDescTips != null && !IsSliderDisabled && OpenParam != null)
		{
			IProjectionMachinePhotoFilter photoFilter = OpenParam.Config.PhotoFilter;
			float num = ((photoFilter != null) ? photoFilter.DefaultParam1 : (-1f));
			float num2 = ((photoFilter != null) ? photoFilter.TargetParam1 : (-1f));
			if (num != -1f || num2 != -1f)
			{
				float num3 = Math.Clamp(num, 0f, 1f);
				float num4 = 1620f;
				float num5 = -565f + num3 * num4;
				FVector2D anchorOffset = PnlDescTips.GetAnchorOffset();
				PnlDescTips.SetAnchorOffset(new FVector2D(num5, anchorOffset.Y));
			}
		}
	}

	private void CheckAllFinish()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (!SliderHorizontalPanel.IsFinish() || !SliderVerticalPanel.IsFinish())
		{
			return;
		}
		FinishCallback(obj: true);
		RequestHandInItem();
		if (IsSliderDisabled)
		{
			SequencePlayer?.PlayLevelSequenceByName("Activate");
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SequencePlayer?.PlayLevelSequenceByName("Close2");
		}), 0.7f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnTick(float delta)
	{
		if (AutoFinishTimer > 0f)
		{
			AutoFinishTimer -= delta / 1000f;
			if (AutoFinishTimer <= 0f)
			{
				AutoFinishTimer = -1f;
				CheckAllFinish();
			}
		}
	}

	private void OnProjectionPhotoFinishDrag()
	{
		if (OpenParam != null)
		{
			LevelGeneralNetworks.RequestEntitySendEvent(OpenParam.EntityId, "ProjectionMachine_Choice");
		}
		PhotoItem.SetHidden(isHidden: true);
		if (!IsSliderDisabled)
		{
			ProjectionPhotoViewParams? openParam = OpenParam;
			if (openParam != null && openParam.PbDataId == 687700167)
			{
				UUIItem? pnlDescTips = PnlDescTips;
				if (pnlDescTips != null)
				{
					pnlDescTips.SetUIActive(true);
				}
			}
		}
		if (IsSliderDisabled)
		{
			AutoFinishTimer = AutoFinishTime;
		}
		else
		{
			SequencePlayer?.PlayLevelSequenceByName("Change");
		}
	}

	private void RequestHandInItem()
	{
		NewHandInItemRequest val = NewHandInItemRequest.Create();
		NewHandInItemsProjectionMachinePb val2 = NewHandInItemsProjectionMachinePb.Create();
		WorldEntity worldEntity = CreatureModel.Instance.GetEntity(OpenParam.EntityId)?.Entity;
		if (!(Entity)(object)worldEntity)
		{
			return;
		}
		CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
		val2.EntityCfgId = component.GetPbDataId();
		val2.ItemId = OpenParam.Config.ItemId;
		val.ProjectionMachine = val2;
		Net.Instance.Call((ERequestMessageId)26670, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			NewHandInItemResponse val3 = (NewHandInItemResponse)msg;
			if ((int)val3.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("ErrorCode", (val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null));
				instance.Error((ELogModule)109, (ELogAuthor)32, "ProjectionPhotoView RequestHandInItem failed", new ReadOnlySpan<(string, object)>(in reference));
			}
		}), 0);
	}
}
