using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhoneMsgTipViewB(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponent
	{
		BtnClick,
		ItemProgressBar
	}

	private Nullable MsgData;

	private float CloseTimerDown = 4000f;

	private bool HaveClosed;

	private LevelSequencePlayer? SeqPlayer;

	private LguiFloatTween LocationXTween;

	private LguiFloatTween LocationYTween;

	private readonly UCurveFloat CurveX;

	private readonly UCurveFloat CurveY;

	private const float CLOSE_TIME = 4000f;

	protected Vector TipsWorldPos = Vector.Create(0.0, 0.0, 0.0);

	private bool needShowTips;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(TurnToPhoneMsgPanel)) };
	}

	protected override void OnStart()
	{
		MsgData = OpenParam as Nullable;
		SeqPlayer = new LevelSequencePlayer(RootItem);
		if (!MsgData.HasValue)
		{
			CloseMe();
		}
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
	}

	protected override void OnTick(float delta)
	{
		if (!HaveClosed)
		{
			CloseTimerDown -= delta;
			float fillAmount = CloseTimerDown / 4000f;
			GetSprite(1).SetFillAmount(fillAmount);
			if (CloseTimerDown <= 0f)
			{
				HaveClosed = true;
				SeqPlayer?.StopSequenceByKey("Out");
				SeqPlayer?.PlayLevelSequenceByName("Out");
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		SeqPlayer?.Clear();
		SeqPlayer = null;
		LocationXTween?.Destroy();
		LocationYTween?.Destroy();
	}

	public int? GetMessageDataId()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!MsgData.HasValue)
		{
			return null;
		}
		ShortMessage value = MsgData.Value;
		return value.Id;
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (eventName == "Close_UI")
		{
			CloseMe();
		}
		if (!(eventName == "Particle_In"))
		{
			return;
		}
		UUIItem val = null;
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
		if (viewByName != null && viewByName.OpenParam is BattleViewProxy battleViewProxy)
		{
			val = battleViewProxy.GetTopPanelPhoneMsgButtonItem();
			if (val != null)
			{
				FlyToLocation(val);
			}
		}
	}

	private void FlyToLocation(UUIItem item)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		LocationXTween = new LguiFloatTween();
		LocationXTween.BindUpdateTween((float value) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			TipsWorldPos.X = value;
			UUIItem? rootItem = RootItem;
			FVector val3 = TipsWorldPos.ToUeVectorOld();
			rootItem.SetUIWorldLocation(ref val3);
		});
		LocationYTween = new LguiFloatTween();
		LocationYTween.BindUpdateTween((float value) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			TipsWorldPos.Z = value;
			UUIItem? rootItem = RootItem;
			FVector val3 = TipsWorldPos.ToUeVectorOld();
			rootItem.SetUIWorldLocation(ref val3);
		});
		float time = 0.25f;
		FVectorDouble val = ((USceneComponent)RootItem).D_K2_GetComponentLocation();
		FVectorDouble val2 = ((USceneComponent)item).D_K2_GetComponentLocation();
		TipsWorldPos.DeepCopy(ref val);
		LocationXTween.PlayTween((float)val.X, (float)val2.X, time, CurveX);
		LocationYTween.PlayTween((float)val.Z, (float)val2.Z, time, CurveY);
	}

	private void TurnToPhoneMsgPanel()
	{
		needShowTips = true;
		CloseMe();
	}

	protected override void OnAfterDestroyImplement()
	{
		if (needShowTips)
		{
			UiManager.Instance.OpenView(EUiViewName.PhoneMsgPanelViewBig, MsgData);
		}
	}
}
