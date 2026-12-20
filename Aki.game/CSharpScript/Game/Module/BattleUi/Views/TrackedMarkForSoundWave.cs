using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TrackedMarkForSoundWave(ITrackData trackData, TrackMarkViewConfig_CustomPrefab markViewConfig) : TrackedMark(trackData)
{
	private enum EUiComponent
	{
		NiaVoice
	}

	private const float SUB_SCALE = 0.8f;

	private UUINiagara? VoiceNiagara;

	public override void Initialize(UUIItem parent)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByPathAsync(markViewConfig.PrefabPath, parent, usePool: true));
	}

	public override void OnUiShow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			FVector val = new FVector(IsSubTrack ? 0.8f : 1f);
			((USceneComponent)rootItem).D_SetRelativeScale3D(FVectorDouble.op_Implicit(ref val));
		}
		if (!EventSystem.Instance.Has(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnTrackUpdateResetShowTime)))
		{
			EventSystem.Instance.Add<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, OnTrackUpdateResetShowTime);
		}
		if (!EventSystem.Instance.Has(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnNodeStatusResetShowTime)))
		{
			EventSystem.Instance.Add<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusResetShowTime);
		}
	}

	public override void OnUiHide()
	{
		RemoveShowTimeResetListeners();
	}

	private void RemoveShowTimeResetListeners()
	{
		if (EventSystem.Instance.Has(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnTrackUpdateResetShowTime)))
		{
			EventSystem.Instance.Remove(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnTrackUpdateResetShowTime));
		}
		if (EventSystem.Instance.Has(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnNodeStatusResetShowTime)))
		{
			EventSystem.Instance.Remove(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnNodeStatusResetShowTime));
		}
	}

	private void OnTrackUpdateResetShowTime(BtType contextType, long? _)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)contextType == 1 || (int)contextType == 5)
		{
			CurShowTime = 0f;
		}
	}

	private void OnNodeStatusResetShowTime(GeneralContext context, NodeStatus oldStatus, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (context is GeneralLogicTreeContext generalLogicTreeContext && ((int)generalLogicTreeContext.BtType == 1 || (int)generalLogicTreeContext.BtType == 5))
		{
			CurShowTime = 0f;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		VoiceNiagara = GetUiNiagara(0);
		UUINiagara? voiceNiagara = VoiceNiagara;
		if (voiceNiagara != null)
		{
			((UUIItem)voiceNiagara).SetUIActive(true);
		}
		OnUiShow();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		RemoveShowTimeResetListeners();
		VoiceNiagara = null;
	}

	public override void Update(float delta)
	{
		if (GlobalData.World == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "【疑难杂症】标记固定在屏幕中心，GameWorld为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (UiLayer.Instance.UiRootItem == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "【疑难杂症】标记固定在屏幕中心，RootItem为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (RootItem != null)
		{
			CurShowTime += delta / 1000f;
			if (!IsShowTrackingMark())
			{
				RootItem.SetUIActive(false);
				return;
			}
			RootItem.SetUIActive(true);
			UpdatePositionAndRotation(delta);
		}
	}

	protected override void UpdatePositionAndRotation(float delta)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		FVectorDouble val = TempTrackPosition.ToUeVector(false);
		bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
		if (!flag)
		{
			FTransformDouble value = CameraModel.Instance.MainModel.CameraTransform.Value;
			FVectorDouble val2 = value.InverseTransformPositionNoScale(ref val);
			val2.X = 0.0 - val2.X;
			FVectorDouble val3 = value.TransformPositionNoScale(ref val2);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val3, ref ScreenPositionRef, false);
		}
		FVector2D screenPositionRef = ScreenPositionRef;
		ScreenPosition.Set((double)screenPositionRef.X, (double)screenPositionRef.Y);
		if (!LastScreenPosition.Equals(ScreenPosition, 1.0) || NiagaraNeedActivateNextTick)
		{
			LastScreenPosition.DeepCopy(ScreenPosition);
			BattleUiModel instance = BattleUiModel.Instance;
			ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
			InRange = ClampToEllipse(ScreenPosition, flag);
			Vector2D val4 = ScreenPosition.AdditionEqual(TrackDefine.center);
			RootItem.SetAnchorOffset(val4.ToUeVector2D(false));
		}
	}
}
