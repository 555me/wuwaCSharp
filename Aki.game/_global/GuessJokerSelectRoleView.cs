using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuessJokerSelectRoleView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerSelectRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerSelectRoleView guessJokerSelectRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e3;
					}
					List<UniTask> list = new List<UniTask>();
					guessJokerSelectRoleView.PopupCaption = new PopupCaptionItem(guessJokerSelectRoleView.GetItem(0));
					guessJokerSelectRoleView.PopupCaption.SetCloseCallBack(guessJokerSelectRoleView.OnClickBack);
					guessJokerSelectRoleView.SequencePlayer = new LevelSequencePlayer(guessJokerSelectRoleView.RootItem);
					guessJokerSelectRoleView.SequencePlayer.BindSequenceCloseEvent(guessJokerSelectRoleView.OnSelectViewSequenceFinish);
					guessJokerSelectRoleView.RoleLayout = new GenericLayout<GuessJokerSelectRoleItem, int>((UUILayoutBase)(object)guessJokerSelectRoleView.GetVerticalLayout(1), guessJokerSelectRoleView.CreateRoleItem);
					guessJokerSelectRoleView.RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(guessJokerSelectRoleView.GetScrollViewWithScrollbar(10), guessJokerSelectRoleView.CreateRewardItem);
					guessJokerSelectRoleView.PanelLock = new FunctionalPanelConditionLock();
					list.Add(guessJokerSelectRoleView.PanelLock.CreateThenShowByActorAsync(((UActorComponent)guessJokerSelectRoleView.GetItem(15)).GetOwner()));
					guessJokerSelectRoleView.HeroSkillItem = new GuessJokerHeroSkillItem();
					list.Add(guessJokerSelectRoleView.HeroSkillItem.CreateThenShowByActorAsync(((UActorComponent)guessJokerSelectRoleView.GetItem(16)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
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
				List<int> levelIdList = GuessJokerGamePlayModel.Instance.GetLevelIdList();
				val2 = guessJokerSelectRoleView.RoleLayout.RefreshByDataAsync(levelIdList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_01e3;
				IL_01e3:
				val.GetResult();
				int num2 = (int)guessJokerSelectRoleView.OpenParam;
				List<GuessJokerSelectRoleItem> layoutItemList = guessJokerSelectRoleView.RoleLayout.GetLayoutItemList();
				GuessJokerSelectRoleItem guessJokerSelectRoleItem = null;
				List<GuessJokerSelectRoleItem>.Enumerator enumerator = layoutItemList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						GuessJokerSelectRoleItem current = enumerator.Current;
						if (current.Level == num2)
						{
							guessJokerSelectRoleItem = current;
							break;
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (guessJokerSelectRoleItem == null)
				{
					guessJokerSelectRoleItem = layoutItemList[0];
				}
				guessJokerSelectRoleView.ChangeRole(guessJokerSelectRoleItem);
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

	public PopupCaptionItem PopupCaption;

	private GenericLayout<GuessJokerSelectRoleItem, int> RoleLayout;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private FunctionalPanelConditionLock PanelLock;

	private GuessJokerSelectRoleItem? CurSelectRoleItem;

	private string? CurCameraName;

	private string? CurCameraSettingName;

	private GuessJokerHeroSkillItem? HeroSkillItem;

	private LevelSequencePlayer? SequencePlayer;

	private readonly Dictionary<string, Action?> SequenceFinishCallbackMap = new Dictionary<string, Action>();

	private bool IsConfirmHide;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUISprite)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUISprite)),
			(13, typeof(UUISprite)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIText)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIExtendToggle)),
			(21, typeof(UUIButtonComponent)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIButtonComponent)),
			(24, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(14, new Action(OnClickConfirm)),
			(17, new Action(OnClickMaskButton)),
			(20, new Action<EToggleState>(OnHideToggleClick)),
			(21, new Action(OnClickGetReward))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
		UiCameraModel.Instance.DisablePlayerActor();
	}

	protected override void OnBeforeHide()
	{
		if (IsConfirmHide)
		{
			IsConfirmHide = false;
		}
		else
		{
			UiCameraModel.Instance.EnablePlayerActor();
		}
		ResumeTimeDilation();
	}

	protected void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("GuessJokerSelectRoleView");
	}

	protected void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("GuessJokerSelectRoleView");
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (CurCameraName != null)
		{
			UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)CurCameraName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (CurCameraName != null)
		{
			UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)CurCameraName, nextViewName, closeViewId, operationType);
		}
	}

	private GuessJokerSelectRoleItem CreateRoleItem()
	{
		GuessJokerSelectRoleItem guessJokerSelectRoleItem = new GuessJokerSelectRoleItem();
		guessJokerSelectRoleItem.BindClickCallBack(OnClickRoleItem);
		return guessJokerSelectRoleItem;
	}

	private ActivitySmallItemGrid CreateRewardItem()
	{
		return new ActivitySmallItemGrid();
	}

	private void OnSelectViewSequenceFinish(string sequenceName)
	{
		SequenceFinishCallbackMap.TryGetValue(sequenceName, out Action value);
		if (value != null)
		{
			value();
			SequenceFinishCallbackMap.Remove(sequenceName);
		}
	}

	private void ChangeRole(GuessJokerSelectRoleItem roleItem)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectRoleItem == roleItem)
		{
			return;
		}
		if (CurSelectRoleItem != null)
		{
			CurSelectRoleItem.OnDeselected(fireEvent: true);
		}
		roleItem.OnSelected(fireEvent: true);
		CurSelectRoleItem = roleItem;
		int level = CurSelectRoleItem.Level;
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(level);
		if (jokerLevelById.HasValue)
		{
			GuessJokerLevel value = jokerLevelById.Value;
			int aiRole = value.AiRole;
			Nullable jokerAiConfigByRoleId = GuessJokerConfig.Instance.GetJokerAiConfigByRoleId(aiRole);
			if (jokerAiConfigByRoleId.HasValue)
			{
				CheckClick(level);
				roleItem.RefreshRedDot();
				GuessJokerAiConfig value2 = jokerAiConfigByRoleId.Value;
				int selectRoleCameraId = value2.SelectRoleCameraId;
				string cameraNameByCameraId = GuessJokerUtils.GetCameraNameByCameraId(selectRoleCameraId);
				CurCameraName = cameraNameByCameraId;
				CurCameraSettingName = GuessJokerUtils.GetCameraSettingNameByCameraId(selectRoleCameraId);
				RefreshDetailView(roleItem.Level);
			}
		}
	}

	private void CheckClick(int levelId)
	{
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		IGuessJokerLevelInfo guessJokerGameData = activityData.GetGuessJokerGameData(levelId);
		if (guessJokerGameData != null && guessJokerGameData.Unlock && !guessJokerGameData.FirstPass)
		{
			HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.GuessJokerUnlockLevelClicked) ?? new HashSet<int>();
			if (!hashSet.Contains(levelId))
			{
				hashSet.Add(levelId);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.GuessJokerUnlockLevelClicked, hashSet);
				EventSystem.Instance.Emit(EEventName.OnGuessJokerRedDotNotify);
			}
		}
	}

	private void PushCamera()
	{
		if (CurCameraSettingName != null)
		{
			Log.Instance.Info((ELogModule)325, (ELogAuthor)79, "【action】Push Camera：" + CurCameraSettingName, default(ReadOnlySpan<(string, object)>));
			UiCameraModel.Instance.PushCameraHandleByHandleName(CurCameraSettingName, blend: true, playSequence: true, "1001");
		}
	}

	private void RefreshDetailView(int levelId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(levelId);
		GuessJokerLevel value = jokerLevelById.Value;
		int aiRole = value.AiRole;
		RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(aiRole).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null);
		GetText(3).SetText(localTextNew, true);
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		IGuessJokerLevelInfo guessJokerGameData = activityData.GetGuessJokerGameData(levelId);
		if (guessJokerGameData == null)
		{
			return;
		}
		bool isFinished = guessJokerGameData.FirstPass;
		bool unlock = guessJokerGameData.Unlock;
		bool rewardGet = guessJokerGameData.RewardGet;
		GetItem(5).SetUIActive(guessJokerGameData.PlayerWin);
		((UUIItem)GetSprite(12)).SetUIActive(!unlock || !isFinished);
		((UUIItem)GetSprite(13)).SetUIActive(isFinished & rewardGet);
		((ULGUIBehaviour)GetButton(21)).RootUIComp.Get().SetUIActive(isFinished && !rewardGet);
		value = jokerLevelById.Value;
		int aiCardSkill = value.AiCardSkill;
		Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(aiCardSkill);
		UUIText? text = GetText(6);
		string text2;
		JokerSkill value3;
		if (!isFinished)
		{
			text2 = "GuessJoker_SkillNameLockText";
		}
		else
		{
			value3 = jokerSkill.Value;
			text2 = value3.SkillName;
		}
		text.ShowTextNew(text2);
		UUIText? text3 = GetText(7);
		string text4;
		if (!isFinished)
		{
			text4 = "GuessJoker_SkillDescLockText";
		}
		else
		{
			value3 = jokerSkill.Value;
			text4 = value3.SkillDesc;
		}
		text3.ShowTextNew(text4);
		string textStringId = (isFinished ? "GuessJoker_RematchConfirmText" : "GuessJoker_ConfirmText");
		LguiUtil.Instance.SetLocalTextNew(GetText(18), textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
		value3 = jokerSkill.Value;
		SetTextureByPath(value3.SkillIconPath, GetTexture(9));
		value = jokerLevelById.Value;
		int passReward = value.PassReward;
		RefreshRewardData(passReward, rewardGet);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(unlock);
		if (!unlock)
		{
			FunctionalPanelConditionLock panelLock = PanelLock;
			value = jokerLevelById.Value;
			panelLock.SetTextByTextId(value.LockText);
		}
		PanelLock.SetUiActive(!unlock);
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.GuessJokerFirstFinishAnim) ?? new HashSet<int>();
		if (hashSet.Contains(levelId))
		{
			PlaySelectViewSequence("Unlock", () =>
			{
				((UUIItem)GetTexture(9)).SetUIActive(isFinished);
				((UUIItem)GetSprite(8)).SetUIActive(!isFinished);
			});
			hashSet.Remove(levelId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.GuessJokerFirstFinishAnim, hashSet);
		}
		else
		{
			((UUIItem)GetTexture(9)).SetUIActive(isFinished);
			((UUIItem)GetSprite(8)).SetUIActive(!isFinished);
		}
	}

	private void PlaySelectViewSequence(string sequenceName, Action? finishCallback = null)
	{
		SequencePlayer?.PlaySequencePurely(sequenceName);
		if (finishCallback != null)
		{
			SequenceFinishCallbackMap[sequenceName] = finishCallback;
		}
	}

	private void RefreshRewardData(int dropId, bool isClaimed)
	{
		if (dropId == 0)
		{
			RewardScrollView.SetActive(bActive: false);
			return;
		}
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(dropId))
		{
			ItemGridData item = new ItemGridData
			{
				Item = dropPackagePreviewItem,
				HasClaimed = isClaimed
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
		RewardScrollView.SetActive(list.Count > 0);
	}

	private void OnClickRoleItem(GuessJokerSelectRoleItem roleItem)
	{
		ChangeRole(roleItem);
		PlaySelectViewSequence("Switch");
		PushCamera();
	}

	private void OnClickMaskButton()
	{
		HeroSkillItem?.CloseDetail();
	}

	private void OnClickConfirm()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectRoleItem != null)
		{
			int level = CurSelectRoleItem.Level;
			Nullable jokerLevelById = GuessJokerConfig.Instance.GetJokerLevelById(level);
			GuessJokerConfig instance = GuessJokerConfig.Instance;
			GuessJokerLevel value = jokerLevelById.Value;
			Nullable jokerAiConfigByRoleId = instance.GetJokerAiConfigByRoleId(value.AiRole);
			if (jokerAiConfigByRoleId.HasValue)
			{
				GuessJokerGamePlayModel instance2 = GuessJokerGamePlayModel.Instance;
				GuessJokerAiConfig value2 = jokerAiConfigByRoleId.Value;
				instance2.ShowOnlyGuessJokerNpc(value2.NpcId);
			}
			value = jokerLevelById.Value;
			string[] array = value.FirstEnterFlow();
			if (array.Length == 3)
			{
				FlowController.Instance.StartFlow(array[0], int.Parse(array[1]), int.Parse(array[2]), null, 0L);
			}
			IsConfirmHide = true;
			CloseMe();
		}
	}

	private void OnHideToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = (int)state != 1;
		GetItem(19).SetUIActive(uIActive);
		GetItem(22).SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(23)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(24)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void OnClickBack()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
		if (levelId != -1)
		{
			GuessJokerLevel value = GuessJokerConfig.Instance.GetJokerLevelById(levelId).Value;
			int aiRole = value.AiRole;
			Nullable jokerAiConfigByRoleId = GuessJokerConfig.Instance.GetJokerAiConfigByRoleId(aiRole);
			if (!jokerAiConfigByRoleId.HasValue)
			{
				CloseMe();
				return;
			}
			GuessJokerAiConfig value2 = jokerAiConfigByRoleId.Value;
			int npcId = value2.NpcId;
			if (npcId != 0)
			{
				GuessJokerGamePlayModel.Instance.ShowOnlyGuessJokerNpc(npcId);
			}
		}
		else
		{
			GuessJokerGamePlayModel.Instance.HideAllGuessJokerNpc();
		}
		UiManager.Instance.ResetToBattleView();
	}

	private void OnClickGetReward()
	{
		if (CurSelectRoleItem != null)
		{
			int levelId = CurSelectRoleItem.Level;
			GuessJokerController.Instance.JokerGuessRewardRequest(levelId, () =>
			{
				RefreshDetailView(levelId);
				CurSelectRoleItem?.RefreshRedDot();
			});
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Role")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = RoleLayout.GetLayoutItemByIndex(index)?.GuideGetToggleItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
