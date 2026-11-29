using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipLevelDetailPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmShipLevelDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmShipLevelDetailPanel rhythmShipLevelDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					rhythmShipLevelDetailPanel.SongDetailPanelIns = new SongLevelDetailPanel();
					list.Add(rhythmShipLevelDetailPanel.SongDetailPanelIns.CreateThenShowByActorAsync(((UActorComponent)rhythmShipLevelDetailPanel.GetItem(0)).GetOwner()));
					rhythmShipLevelDetailPanel.EasyItem = new DifficultyItem();
					list.Add(rhythmShipLevelDetailPanel.EasyItem.CreateThenShowByActorAsync(((UActorComponent)rhythmShipLevelDetailPanel.GetItem(1)).GetOwner()));
					rhythmShipLevelDetailPanel.MiddleItem = new DifficultyItem();
					list.Add(rhythmShipLevelDetailPanel.MiddleItem.CreateThenShowByActorAsync(((UActorComponent)rhythmShipLevelDetailPanel.GetItem(2)).GetOwner()));
					rhythmShipLevelDetailPanel.DifficultyItemIns = new DifficultyItem();
					list.Add(rhythmShipLevelDetailPanel.DifficultyItemIns.CreateThenShowByActorAsync(((UActorComponent)rhythmShipLevelDetailPanel.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				rhythmShipLevelDetailPanel.EasyItem.OnClickToggleCallBack = rhythmShipLevelDetailPanel.OnClickDifficultyItem;
				rhythmShipLevelDetailPanel.MiddleItem.OnClickToggleCallBack = rhythmShipLevelDetailPanel.OnClickDifficultyItem;
				rhythmShipLevelDetailPanel.DifficultyItemIns.OnClickToggleCallBack = rhythmShipLevelDetailPanel.OnClickDifficultyItem;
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

	private int LevelId;

	private int SubLevelId;

	private UUIExtendToggle? CurrentSelectToggle;

	private SongLevelDetailPanel? SongDetailPanelIns;

	private DifficultyItem? EasyItem;

	private DifficultyItem? MiddleItem;

	private DifficultyItem? DifficultyItemIns;

	private GenericLayout<StarItem, bool>? StarLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIItem)),
			(13, typeof(UUITexture)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnClickRankingBtn)),
			(10, new Action(OnClickStartBtn)),
			(14, new Action(OnClickRoleBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(4);
		Func<StarItem> gridProxyCreateFunction = InitStarItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		StarLayout = new GenericLayout<StarItem, bool>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		RefreshRolePanel();
		RefreshRoleRedDotItem();
		EventSystem.Instance.Add(EEventName.OnRhythmShipSelectRoleRefresh, (Action)RefreshRolePanel);
		EventSystem.Instance.Add(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnRhythmShipSelectRoleRefresh, (Action)RefreshRolePanel);
		EventSystem.Instance.Remove(EEventName.OnRhythmShipRedDotRefresh, (Delegate)new Action<List<int>, List<int>, List<int>>(OnRhythmShipRedDotRefresh));
	}

	private StarItem InitStarItem()
	{
		return new StarItem();
	}

	public void RefreshPanelByLevelId(int levelId, int? subLevelId = null)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		LevelId = levelId;
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(levelId);
		if (rhythmShipLevelById.HasValue)
		{
			SongDetailPanelIns?.RefreshPanelByLevelId(LevelId);
			RhythmShipConfig instance = RhythmShipConfig.Instance;
			RhythmShipLevel value = rhythmShipLevelById.Value;
			Nullable rhythmShipPlanetById = instance.GetRhythmShipPlanetById(value.Planet);
			UUIItem? item = GetItem(11);
			int uIActive;
			if (!rhythmShipPlanetById.HasValue)
			{
				uIActive = 1;
			}
			else
			{
				RhythmShipPlanet valueOrDefault = rhythmShipPlanetById.GetValueOrDefault();
				uIActive = ((valueOrDefault.Type != 2) ? 1 : 0);
			}
			item.SetUIActive((byte)uIActive != 0);
			IReadOnlyList<RhythmSubLevel> rhythmShipSubLevelByLevelId = RhythmShipConfig.Instance.GetRhythmShipSubLevelByLevelId(LevelId);
			RhythmShipController instance2 = RhythmShipController.Instance;
			value = rhythmShipLevelById.Value;
			instance2.PlayLoopAudioEvent(value.BgmEvent);
			EasyItem?.RefreshPanel(FindSubLevelId(rhythmShipSubLevelByLevelId, ERhythmShipLevelDifficulty.Easy));
			MiddleItem?.RefreshPanel(FindSubLevelId(rhythmShipSubLevelByLevelId, ERhythmShipLevelDifficulty.Middle));
			DifficultyItemIns?.RefreshPanel(FindSubLevelId(rhythmShipSubLevelByLevelId, ERhythmShipLevelDifficulty.Difficulty));
			SelectDifficultyToggleOnRefresh(rhythmShipSubLevelByLevelId, subLevelId);
		}
	}

	private int FindSubLevelId(IReadOnlyList<RhythmSubLevel>? subLevelList, ERhythmShipLevelDifficulty difficulty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (subLevelList == null)
		{
			return 0;
		}
		foreach (RhythmSubLevel subLevel in subLevelList)
		{
			RhythmSubLevel current = subLevel;
			if (current.Difficulty == (int)difficulty)
			{
				return current.Id;
			}
		}
		return 0;
	}

	private void SelectDifficultyToggleOnRefresh(IReadOnlyList<RhythmSubLevel>? subLevelList, int? subLevelId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (subLevelId.HasValue && RhythmShipModel.Instance.GetSubLevelIsUnlock(subLevelId.Value))
		{
			Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(subLevelId.Value);
			int num2;
			if (!rhythmShipSubLevelById.HasValue)
			{
				num2 = 0;
			}
			else
			{
				RhythmSubLevel valueOrDefault = rhythmShipSubLevelById.GetValueOrDefault();
				num2 = valueOrDefault.Difficulty;
			}
			num = num2;
		}
		else if (subLevelList != null)
		{
			foreach (RhythmSubLevel subLevel in subLevelList)
			{
				RhythmSubLevel current = subLevel;
				Dictionary<int, RhythmSubLevelPb>? subLevelInfoMapBySubLevelId = RhythmShipModel.Instance.GetSubLevelInfoMapBySubLevelId(current.Id);
				RhythmSubLevelPb value = null;
				subLevelInfoMapBySubLevelId?.TryGetValue(current.Id, out value);
				if (RhythmShipModel.Instance.GetSubLevelIsUnlock(current.Id) && (value == null || !value.Cleared) && num < current.Difficulty)
				{
					num = current.Difficulty;
				}
			}
		}
		switch (num)
		{
		case 1:
			EasyItem?.SelectToggle();
			break;
		case 2:
			MiddleItem?.SelectToggle();
			break;
		case 3:
			DifficultyItemIns?.SelectToggle();
			break;
		default:
			EasyItem?.SelectToggle();
			break;
		}
		ReadAllSubLevelRedDot();
	}

	private void ReadAllSubLevelRedDot()
	{
		List<int> list = new List<int>();
		if (IsSubLevelNeedClearRedRot(EasyItem))
		{
			list.Add(EasyItem.SubLevelId);
		}
		if (IsSubLevelNeedClearRedRot(MiddleItem))
		{
			list.Add(MiddleItem.SubLevelId);
		}
		if (IsSubLevelNeedClearRedRot(DifficultyItemIns))
		{
			list.Add(DifficultyItemIns.SubLevelId);
		}
		if (list.Count > 0)
		{
			RhythmShipController.Instance.RhythmSetRedDotRequest(null, list);
		}
	}

	private bool IsSubLevelNeedClearRedRot(DifficultyItem? difficultyItem)
	{
		if (difficultyItem == null)
		{
			return false;
		}
		if (difficultyItem.IsUnLock)
		{
			return difficultyItem.HaveRedDotItem;
		}
		return false;
	}

	private void RefreshPanelAboutDifficulty()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected I4, but got Unknown
		IReadOnlyList<RhythmSubLevel>? obj = RhythmShipConfig.Instance.GetRhythmShipSubLevelByLevelId(LevelId) ?? new List<RhythmSubLevel>();
		int num = 0;
		foreach (RhythmSubLevel item in obj)
		{
			RhythmSubLevel current = item;
			if (current.Id == SubLevelId)
			{
				num = current.StarLevel;
			}
		}
		List<bool> list = new List<bool>();
		for (int i = 1; i <= 9; i++)
		{
			if (i <= num)
			{
				list.Add(item: true);
			}
			else
			{
				list.Add(item: false);
			}
		}
		StarLayout?.RefreshByData(list);
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(SubLevelId);
		UUIItem val = ((ULGUIBehaviour)GetButton(9)).RootUIComp.Get();
		int uIActive;
		if (!rhythmShipSubLevelById.HasValue)
		{
			uIActive = 0;
		}
		else
		{
			RhythmSubLevel valueOrDefault = rhythmShipSubLevelById.GetValueOrDefault();
			uIActive = ((valueOrDefault.Difficulty == 3) ? 1 : 0);
		}
		val.SetUIActive((byte)uIActive != 0);
		Dictionary<int, RhythmSubLevelPb>? subLevelInfoMapBySubLevelId = RhythmShipModel.Instance.GetSubLevelInfoMapBySubLevelId(SubLevelId);
		RhythmSubLevelPb value = null;
		subLevelInfoMapBySubLevelId?.TryGetValue(SubLevelId, out value);
		if (value == null || value.BestScore == 0)
		{
			GetText(6).SetText("----", true);
			GetText(7).SetText("----", true);
			((UUIItem)GetTexture(8)).SetUIActive(false);
		}
		else
		{
			GetText(6).SetText(value.BestScore.ToString(), true);
			GetText(7).SetText(value.BestAccuracy / 100 + "%", true);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(RhythmShipDefine.rhythmShipLevelRatingSettlementTexture[(int)value.BestRank]);
			((UUIItem)GetTexture(8)).SetUIActive(true);
			SetTextureByPath(resourcePath, GetTexture(8));
		}
	}

	private void RefreshRolePanel()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		RhythmShipData activityData = RhythmShipModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		int currentRole = activityData.CurrentRole;
		if (currentRole == 0)
		{
			GetItem(11).SetUIActive(false);
			return;
		}
		Nullable rhythmRoleById = RhythmShipConfig.Instance.GetRhythmRoleById(currentRole);
		if (rhythmRoleById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(12);
			RhythmRole value = rhythmRoleById.Value;
			instance.SetLocalTextNew(text, value.RoleNameText);
			value = rhythmRoleById.Value;
			SetTextureByPath(value.RoleHeadTexture, GetTexture(13));
		}
	}

	private void OnClickRankingBtn()
	{
		RhythmShipRatingViewData param = new RhythmShipRatingViewData
		{
			LevelId = LevelId,
			SubLevelId = SubLevelId
		};
		UiManager.Instance.OpenView(EUiViewName.RhythmShipRatingView, param);
	}

	private void OnClickStartBtn()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (!RhythmShipModel.Instance.GetSubLevelIsUnlock(SubLevelId))
		{
			Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(SubLevelId);
			ScrollingTipsController instance = ScrollingTipsController.Instance;
			object obj;
			if (!rhythmShipSubLevelById.HasValue)
			{
				obj = null;
			}
			else
			{
				RhythmSubLevel valueOrDefault = rhythmShipSubLevelById.GetValueOrDefault();
				obj = valueOrDefault.LockTips;
			}
			if (obj == null)
			{
				obj = "RhythmShipLevelLockTips";
			}
			instance.ShowTipsByTextId((string)obj);
			return;
		}
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(LevelId);
		if (rhythmShipLevelById.HasValue)
		{
			RhythmShipConfig instance2 = RhythmShipConfig.Instance;
			RhythmShipLevel value = rhythmShipLevelById.Value;
			Nullable rhythmShipPlanetById = instance2.GetRhythmShipPlanetById(value.Planet);
			LoadingModel instance3 = LoadingModel.Instance;
			int? specifiedLoadingConfigId;
			if (!rhythmShipPlanetById.HasValue)
			{
				specifiedLoadingConfigId = null;
			}
			else
			{
				RhythmShipPlanet valueOrDefault2 = rhythmShipPlanetById.GetValueOrDefault();
				specifiedLoadingConfigId = valueOrDefault2.LoadingId;
			}
			instance3.SetSpecifiedLoadingConfigId(specifiedLoadingConfigId);
			RhythmShipController.Instance.StartRequest(SubLevelId, LevelId);
		}
	}

	private void OnClickRoleBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipChoseRoleView);
	}

	private void OnClickDifficultyItem(int subLevel, UUIExtendToggle toggle)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (SubLevelId == subLevel)
		{
			return;
		}
		SubLevelId = subLevel;
		if (toggle != CurrentSelectToggle)
		{
			UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
			if (currentSelectToggle == null || (int)currentSelectToggle.ToggleState != 2)
			{
				UUIExtendToggle? currentSelectToggle2 = CurrentSelectToggle;
				if (currentSelectToggle2 != null)
				{
					currentSelectToggle2.SetToggleState((EToggleState)0, false, false, false);
				}
			}
		}
		CurrentSelectToggle = toggle;
		RefreshPanelAboutDifficulty();
	}

	private void RefreshRoleRedDotItem()
	{
		GetItem(15).SetUIActive(RhythmShipModel.Instance.GetAnyRoleRedDotActive());
	}

	private void OnRhythmShipRedDotRefresh(List<int>? planet, List<int>? subLevel, List<int>? role)
	{
		if (role != null)
		{
			RefreshRoleRedDotItem();
		}
	}
}
