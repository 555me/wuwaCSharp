using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeBattleInfoPanel : BattleViewDynamicUiBase
{
	private class EComponents
	{
		public const int LifePanel = 0;

		public const int RoleShowPanel = 1;

		public const int LifeList = 2;

		public const int LifeItem = 3;

		public const int RoleTexture = 4;

		public const int RoleNameText = 5;

		public const int LifeBgNiagara = 6;
	}

	private const string ROLE_SHOW_SEQ_START = "Start";

	private const string ROLE_SHOW_SEQ_CLOSE = "Close";

	private readonly HashSet<int> ActiveQSkillBuffSet = new HashSet<int>();

	private GenericLayout<RoverlikeReviveLifeItem, bool>? LifeLayout;

	private LevelSequencePlayer? RoleShowSequencePlayer;

	private CustomPromise<bool>? StopRoleShowSequencePromise;

	private bool? IsLifeBgNiaVisible;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		LifeLayout = new GenericLayout<RoverlikeReviveLifeItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateLifeItem, (AUIBaseActor)((UActorComponent)GetItem(3)).GetOwner());
		EventSystem.Instance.Add<int, int>(EEventName.RoverlikeReviveTimesUpdate, OnReviveTimesUpdate);
		EventSystem.Instance.Add<int, GameplayCue, bool, int>(EEventName.OnRoverlikeQSkillBuff, OnQSkillBuffChanged);
		RefreshLifeUI();
		UUIItem item = GetItem(1);
		if (item != null)
		{
			RoleShowSequencePlayer = new LevelSequencePlayer(item);
		}
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RefreshQSkillBuffUI();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.RoverlikeReviveTimesUpdate, OnReviveTimesUpdate);
		EventSystem.Instance.Remove<int, GameplayCue, bool, int>(EEventName.OnRoverlikeQSkillBuff, OnQSkillBuffChanged);
		LifeLayout = null;
		IsLifeBgNiaVisible = null;
		ActiveQSkillBuffSet.Clear();
		RoleShowSequencePlayer?.Clear();
		RoleShowSequencePlayer = null;
		StopRoleShowSequencePromise = null;
	}

	private void RefreshLifeUI()
	{
		RoverlikeModel instance = RoverlikeModel.Instance;
		BuildLifeUI(instance.GetReviveTimes(), instance.GetReviveTimesMax());
	}

	private void OnReviveTimesUpdate(int reviveTimes, int reviveTimesMax)
	{
		BuildLifeUI(reviveTimes, reviveTimesMax);
	}

	private void RefreshQSkillBuffUI()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = BattleUiModel.Instance.GetCurRoleData()?.EntityHandle;
		int? num = entityHandle?.Id;
		if (!num.HasValue)
		{
			return;
		}
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterGameplayCueComponent>() : null);
		}
		CharacterGameplayCueComponent characterGameplayCueComponent = (CharacterGameplayCueComponent)obj;
		if (characterGameplayCueComponent == null)
		{
			return;
		}
		foreach (GameplayCueBase item in characterGameplayCueComponent.GetAllCurrentCueRef())
		{
			if (item.CueConfig.CueType == 39)
			{
				OnQSkillBuffChanged(num.Value, item.CueConfig, isAdd: true, item.BuffHandleId);
			}
		}
	}

	private void OnQSkillBuffChanged(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		if (BattleUiModel.Instance.GetCurRoleData()?.EntityHandle?.Id != entityId)
		{
			return;
		}
		if (!isAdd)
		{
			ActiveQSkillBuffSet.Remove(handleId);
			if (ActiveQSkillBuffSet.Count == 0)
			{
				HideQSkillRolePanel();
			}
			return;
		}
		ActiveQSkillBuffSet.Add(handleId);
		if (cue.ParametersLength != 2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("cueId", cue.Id);
			buffer[1] = ("length", cue.ParametersLength);
			instance.Error((ELogModule)35, (ELogAuthor)18, "[RoverlikeBattleInfoPanel] buff特效表参数配置不对，Parameters长度应为2", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!string.IsNullOrEmpty(cue.Parameters(0)))
		{
			UUITexture texture = GetTexture(4);
			if (texture != null)
			{
				SetTextureByPath(cue.Parameters(0), texture);
			}
		}
		if (!string.IsNullOrEmpty(cue.Parameters(1)))
		{
			UUIText text = GetText(5);
			if (text != null)
			{
				LguiUtil.Instance.SetLocalTextNew(text, cue.Parameters(1));
			}
		}
		ShowQSkillRolePanel();
	}

	private void ShowQSkillRolePanel()
	{
		UUIItem item = GetItem(1);
		if (RoleShowSequencePlayer == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[RoverlikeBattleInfoPanel.ShowQSkillRolePanel] RoleShowSequencePlayer 未初始化，无法播放 Start 动效", default(ReadOnlySpan<(string, object)>));
			if (item != null)
			{
				item.SetUIActive(true);
			}
			return;
		}
		if (StopRoleShowSequencePromise != null && !StopRoleShowSequencePromise.IsFulfilled)
		{
			RoleShowSequencePlayer.StopSequenceByKey("Close");
			StopRoleShowSequencePromise = null;
		}
		if (item != null)
		{
			item.SetUIActive(true);
		}
		RoleShowSequencePlayer.PlayLevelSequenceByName("Start");
	}

	private void HideQSkillRolePanel()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		UUIItem roleShowPanel = GetItem(1);
		if (RoleShowSequencePlayer == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[RoverlikeBattleInfoPanel.HideQSkillRolePanel] RoleShowSequencePlayer 未初始化，无法播放 Close 动效", default(ReadOnlySpan<(string, object)>));
			UUIItem val = roleShowPanel;
			if (val != null)
			{
				val.SetUIActive(false);
			}
			return;
		}
		RoleShowSequencePlayer.StopSequenceByKey("Start");
		if (StopRoleShowSequencePromise != null && !StopRoleShowSequencePromise.IsFulfilled)
		{
			StopRoleShowSequencePromise.SetResult(false);
		}
		CustomPromise<bool> promise = new CustomPromise<bool>();
		StopRoleShowSequencePromise = promise;
		UniTaskExtensions.ContinueWith(RoleShowSequencePlayer.PlaySequenceAsync("Close", promise), (Action)(() =>
		{
			if (!IsDestroyOrDestroying && StopRoleShowSequencePromise == promise)
			{
				if (ActiveQSkillBuffSet.Count == 0)
				{
					UUIItem val2 = roleShowPanel;
					if (val2 != null)
					{
						val2.SetUIActive(false);
					}
				}
				StopRoleShowSequencePromise = null;
			}
		}));
	}

	private void BuildLifeUI(int reviveTimes, int reviveTimesMax)
	{
		UpdateLifeBgNiagaraVisible(reviveTimesMax);
		UpdateLifeLayout(reviveTimes, reviveTimesMax);
	}

	private void UpdateLifeBgNiagaraVisible(int reviveTimesMax)
	{
		bool flag = reviveTimesMax > 0;
		if (IsLifeBgNiaVisible != flag)
		{
			IsLifeBgNiaVisible = flag;
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(flag);
			}
		}
	}

	private void UpdateLifeLayout(int reviveTimes, int reviveTimesMax)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < reviveTimesMax; i++)
		{
			list.Add(i < reviveTimes);
		}
		LifeLayout?.RefreshByData(list);
	}

	private RoverlikeReviveLifeItem CreateLifeItem()
	{
		return new RoverlikeReviveLifeItem();
	}
}
