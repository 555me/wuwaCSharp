using System;
using AkiClient.Game.Aki.Data.Fight.UI;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PanelQteView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	protected bool IsMobile;

	protected bool IsPause;

	protected bool IsQteStart = true;

	protected bool IsQteEnd;

	protected bool CameraShakeOnInput;

	protected int LoadCameraShakeHandleId = -1;

	protected UClass? CameraShakeType;

	protected long? BuffId;

	protected Number BuffCd = Number.op_Implicit(0);

	protected Number BuffEnableTime = Number.op_Implicit(0);

	protected override void OnRegisterComponent()
	{
		IsMobile = Info.Instance.IsInTouch();
	}

	protected override void OnAfterShow()
	{
		RefreshVisible();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Add(EEventName.PanelQteEnd, (Delegate)new Action<int, bool>(OnPanelQteEnd));
		if (!IsMobile)
		{
			EventSystem.Instance.Add(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		}
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.PanelQTE, OnVisibleChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnDisActiveBattleView);
		EventSystem.Instance.Remove(EEventName.PanelQteEnd, (Delegate)new Action<int, bool>(OnPanelQteEnd));
		if (!IsMobile)
		{
			EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		}
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.PanelQTE, OnVisibleChanged);
	}

	private void OnVisibleChanged()
	{
		RefreshVisible();
	}

	protected virtual void RefreshVisible()
	{
		bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.PanelQTE);
		SetActive(childVisible);
	}

	private void OnActiveBattleView()
	{
		IsPause = false;
	}

	private void OnDisActiveBattleView()
	{
		IsPause = true;
	}

	private void OnPanelQteEnd(int handleId, bool isQteSuccess)
	{
		if ((int)(OpenParam ?? ((object)0)) == handleId)
		{
			IsQteEnd = true;
			HandleQteEnd();
		}
	}

	protected virtual void HandleQteEnd()
	{
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		InputControllerChangeInner();
	}

	protected virtual void InputControllerChangeInner()
	{
	}

	protected override void OnTick(float delta)
	{
		if (!IsPause && IsQteStart && !IsQteEnd)
		{
			PanelQteModel.Instance.UpdateTime(delta);
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearCameraShake();
		ClearBuff();
		if (PanelQteModel.Instance.IsInQte == true)
		{
			int num = (int)(OpenParam ?? ((object)0));
			PanelQteContext context = PanelQteModel.Instance.GetContext();
			if (num == context.QteHandleId)
			{
				PanelQteController.Instance.StopQte(num, bForce: true);
			}
		}
	}

	protected void InitCameraShake(SPanelQte qteConfig)
	{
		CameraShakeOnInput = qteConfig.CameraShakeOnInput;
		if (CameraShakeOnInput)
		{
			LoadCameraShakeHandleId = ResourceSystem.Instance.LoadAsync<UClass>(((FSoftObjectPtr)qteConfig.CameraShakeType).ToAssetPathName(), (Action<UClass, string>)((UClass? shakeType, string _) =>
			{
				CameraShakeType = shakeType;
				LoadCameraShakeHandleId = -1;
			}), 100, MemoryTag);
		}
	}

	protected void PlayCameraShake()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (CameraShakeType != null)
		{
			Vector cameraLocation = CameraModel.Instance.MainModel.CameraLocation;
			CameraController.Instance.PlayWorldCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(CameraShakeType), cameraLocation.ToUeVector(false), 0f, 500f, 1f, shakeTowardsEpicenter: false);
		}
	}

	protected void ClearCameraShake()
	{
		CameraShakeOnInput = false;
		CameraShakeType = null;
		if (LoadCameraShakeHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadCameraShakeHandleId);
			LoadCameraShakeHandleId = -1;
		}
	}

	protected void InitBuff(SPanelQte qteConfig)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		BuffId = qteConfig.BuffOnInput;
		BuffCd = Number.op_Implicit(Math.Max(qteConfig.BuffCd * (float)TimeUtil.Instance.InverseMillisecond, 1000f));
	}

	protected void AddBuff()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (BuffId.HasValue && BuffId.Value != 0L && !(Number.op_Implicit(Time.Instance.WorldTime) < BuffEnableTime))
		{
			BuffEnableTime = Number.op_Implicit(Time.Instance.WorldTime) + BuffCd;
			PanelQteContext context = PanelQteModel.Instance.GetContext();
			Entity sourceEntity = context.GetSourceEntity();
			if (sourceEntity != null)
			{
				long creatureDataId = sourceEntity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
				sourceEntity.GetComponent<CharacterBuffComponent>()?.AddBuff(BuffId.Value, new AddBuffParam
				{
					InstigatorId = creatureDataId,
					Reason = "界面QTE输入时添加",
					PreMessageId = context.PreMessageId
				});
			}
		}
	}

	protected void ClearBuff()
	{
		BuffId = null;
	}
}
