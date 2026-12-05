using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common;

public class CommonFlowTextLogic<T> where T : class
{
	private ULGUIPlayTweenComponent TextAnimComp;

	private ITalkItem TalkData;

	private T? ExtraData;

	private ICommonFlowTextLogicData<T> Data;

	private TimerHandle AnimTimer;

	private void RemoveAnimTimer()
	{
		if (AnimTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(AnimTimer);
			AnimTimer = null;
		}
	}

	private void HandleSubtitleAnimFinished(float _)
	{
		AnimTimer = null;
		Data?.TextAnimFinishDelegate?.Invoke(TalkData, ExtraData);
	}

	private void SetFlowText(UUIText text)
	{
		LguiUtil.Instance.SetLocalTextNew(text, TalkData.TidTalk);
	}

	private void PlayTextAnim(UUIText text, float? totalTime = null)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		RemoveAnimTimer();
		Data?.TextAnimStartDelegate?.Invoke(TalkData, ExtraData);
		int displayCharLength = text.GetDisplayCharLength();
		float num = 1f;
		num = ((!totalTime.HasValue) ? ((float)displayCharLength / PlotModel.Instance.PlotGlobalConfig.TextAnimSpeedLevelD) : totalTime.Value);
		float num2 = Math.Max(num * 1000f, 20f);
		UActorComponent componentByClass = ((UActorComponent)text).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		if (obj != null)
		{
			((UUIEffectTextAnimation)obj).SetSelectorOffset(1f);
		}
		UActorComponent componentByClass2 = ((UActorComponent)text).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextAnimComp = (ULGUIPlayTweenComponent)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		if (TextAnimComp != null)
		{
			TextAnimComp.GetPlayTween().duration = num;
			TextAnimComp.Play();
		}
		AnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)HandleSubtitleAnimFinished, num2, (Stat)null, (string)null, true, 1f);
	}

	public void InitData(ICommonFlowTextLogicData<T> data)
	{
		Data = data;
	}

	public void PlayFlowText(ITalkItem talkData, T? param)
	{
		TalkData = talkData;
		ExtraData = param;
		UUIText val = Data?.GetTextComp?.Invoke(talkData);
		if (val != null)
		{
			PlayAkEvent();
			SetFlowText(val);
			ICaptionParam captionParams = TalkData.CaptionParams;
			PlayTextAnim(val, (captionParams != null) ? captionParams.TotalTime : ((float?)null));
		}
	}

	public void Clear()
	{
		ULGUIPlayTweenComponent textAnimComp = TextAnimComp;
		if (textAnimComp != null)
		{
			textAnimComp.Stop();
		}
		RemoveAnimTimer();
		Data?.ClearDelegate?.Invoke();
		TalkData = null;
		ExtraData = null;
	}

	private void PlayAkEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		IPostAkEventType talkAkEvent = TalkData.TalkAkEvent;
		if (talkAkEvent == null)
		{
			return;
		}
		if ((int)talkAkEvent.Type == 0)
		{
			IPostAkEventGlobal val = (IPostAkEventGlobal)(object)((talkAkEvent is IPostAkEventGlobal) ? talkAkEvent : null);
			string text = AudioSystem.Instance.parseAudioEventPath(val.AkEvent);
			if (text != null)
			{
				AudioSystem.Instance.PostEvent(text);
			}
		}
		else
		{
			if ((int)talkAkEvent.Type != 1)
			{
				return;
			}
			IPostAkEventTargeted val2 = (IPostAkEventTargeted)(object)((talkAkEvent is IPostAkEventTargeted) ? talkAkEvent : null);
			string text2 = AudioSystem.Instance.parseAudioEventPath(val2.AkEvent);
			if (text2 == null)
			{
				return;
			}
			int entityId = val2.EntityId;
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				return;
			}
			WorldEntity? entity = entityByPbDataId.Entity;
			AActor val3 = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
			if (val3 == null || !((UnrealObject)val3).IsValid())
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)27, "未能获取到该实体对应的有效Actor", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			}
			else
			{
				AudioSystem.Instance.PostEvent(text2, val3, (Nullable)null);
			}
		}
	}
}
