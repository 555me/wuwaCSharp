using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SkillItemDisappear : UiPanelBase
{
	private enum EChildType
	{
		SkillIcon
	}

	private const string DISAPPEAR_ANIMATION_NAME = "FadeOut";

	private UiSequencePlayer? SequencePlayer;

	private bool IsReady;

	private bool? PendingDisappearing;

	private Action? OnDisappearFinishedCallback;

	private Action? OnDisappearStartCallback;

	private readonly string? IconPath;

	private bool IsIconLoading;

	private int? LoadIconHandleId;

	public SkillItemDisappear(UUIItem parentItem, string? iconPath = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		IconPath = iconPath;
		UniTaskExtensions.Forget(CreateByResourceIdAsync("UiItem_FightSkill_WaterBox", parentItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
		IsReady = true;
		SyncSkillIconFromPath();
		if (!IsIconLoading)
		{
			FlushPendingAfterIconLoaded();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (LoadIconHandleId.HasValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadIconHandleId.Value);
			LoadIconHandleId = null;
		}
		IsIconLoading = false;
		SequencePlayer?.Clear();
		SequencePlayer = null;
		OnDisappearFinishedCallback = null;
		OnDisappearStartCallback = null;
		PendingDisappearing = null;
		base.OnBeforeDestroy();
	}

	private void SyncSkillIconFromPath()
	{
		if (string.IsNullOrEmpty(IconPath))
		{
			return;
		}
		string iconPath = IconPath;
		UUITexture skillIconTexture = GetTexture(0);
		if (skillIconTexture == null)
		{
			return;
		}
		((UUIItem)skillIconTexture).SetUIActive(false);
		IsIconLoading = true;
		bool hasLoadCallbackRun = false;
		int num = ResourceSystem.Instance.LoadAsync<UTexture>(iconPath, (Action<UTexture, string>)((UTexture? texture, string _) =>
		{
			hasLoadCallbackRun = true;
			IsIconLoading = false;
			LoadIconHandleId = null;
			if (!IsDestroyOrDestroying)
			{
				if (((UnrealObject)skillIconTexture).IsValid())
				{
					if (texture != null && ((UnrealObject)texture).IsValid())
					{
						((UUITextureBase)skillIconTexture).SetTexture(texture);
					}
					((UUIItem)skillIconTexture).SetUIActive(true);
				}
				FlushPendingAfterIconLoaded();
			}
		}), (EResourceLoadPriority)103, "js_undefined");
		if (!hasLoadCallbackRun && num != -1)
		{
			LoadIconHandleId = num;
		}
	}

	private void FlushPendingAfterIconLoaded()
	{
		if (PendingDisappearing.HasValue)
		{
			bool value = PendingDisappearing.Value;
			PendingDisappearing = null;
			ApplyDisappear(value);
		}
	}

	public void SetOnDisappearFinishedCallback(Action? callback)
	{
		OnDisappearFinishedCallback = callback;
	}

	public void SetOnDisappearStartCallback(Action? callback)
	{
		OnDisappearStartCallback = callback;
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (!(sequenceName != "FadeOut"))
		{
			OnDisappearFinishedCallback?.Invoke();
		}
	}

	public void SetDisappear(bool isDisappearing)
	{
		if (!IsReady || IsIconLoading)
		{
			PendingDisappearing = isDisappearing;
		}
		else
		{
			ApplyDisappear(isDisappearing);
		}
	}

	private void ApplyDisappear(bool isDisappearing)
	{
		if (isDisappearing)
		{
			SetUiActive(visibility: true);
			OnDisappearStartCallback?.Invoke();
			SequencePlayer?.PlayOrReplaySequenceByName("FadeOut");
		}
		else
		{
			SequencePlayer?.StopSequenceByKey("FadeOut");
			SetUiActive(visibility: false);
		}
	}
}
