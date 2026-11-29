using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardShopPlotPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Name = 0;

		public const int Content = 1;
	}

	private string PerformId = string.Empty;

	public int EntityId;

	private double LastTimeStamp;

	private const int COOLDOWN_TIME = 5000;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	private void PlayPlot()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		FishingNpcPerform fishingNpcPerform = FishingConfig.Instance.GetFishingNpcPerform(PerformId);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), fishingNpcPerform.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), fishingNpcPerform.Content);
	}

	private void PlayNpcMontage(string montageName)
	{
		int entityIdByPbDataId = CreatureModel.Instance.GetEntityIdByPbDataId(EntityId);
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityIdByPbDataId);
		if (entityById != null)
		{
			object obj;
			if (entityById == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityById.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<NpcPerformComponent>() : null);
			}
			object obj2;
			if (entityById == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity2 = entityById.Entity;
				obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseAnimationComponent>() : null);
			}
			BaseAnimationComponent baseAnimationComponent = (BaseAnimationComponent)obj2;
			((BasePerformComponent)obj)?.PlayPerformMontage(EPerformMode.Action, new IPlayMontageParam
			{
				MontagePath = baseAnimationComponent?.GetMontageResPathByName(montageName)
			}, (Action<int>?)null, (Action<int>?)null, false);
		}
	}

	private void PlayAudio(string audioEvent)
	{
		AudioSystem.Instance.PostEvent(audioEvent);
	}

	private void PlayOther()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		double serverTimeStamp = Time.Instance.ServerTimeStamp;
		if (!(serverTimeStamp - LastTimeStamp < 5000.0))
		{
			LastTimeStamp = serverTimeStamp;
			FishingNpcPerform fishingNpcPerform = FishingConfig.Instance.GetFishingNpcPerform(PerformId);
			PlayNpcMontage(fishingNpcPerform.MontagePath);
			PlayAudio(fishingNpcPerform.AudioEvent);
		}
	}

	private void Refresh()
	{
		PlayPlot();
		PlayOther();
	}

	public void ShowPanel(string performId)
	{
		PerformId = performId;
		Refresh();
		SetActive(visibility: true);
	}

	public void HidePanel()
	{
		SetActive(visibility: false);
	}
}
