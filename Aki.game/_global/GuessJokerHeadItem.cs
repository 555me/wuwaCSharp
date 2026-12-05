using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuessJokerHeadItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Button = 0;

		public const int RoleTexture = 1;

		public const int HpHorizontalLayout = 2;

		public const int HpItem = 3;

		public const int HeadBgItem = 4;

		public const int SelectItem = 5;

		public const int TimePanel = 6;

		public const int TimeProgressSprite = 7;

		public const int DialoguePanel = 8;

		public const int DialogueText = 9;

		public const int SkillButton = 10;

		public const int LockSprite = 11;

		public const int SkillTexture = 12;

		public const int LockSkillTipsItem = 13;
	}

	public GuessJokerRoleData? RoleData;

	private GenericLayout<GuessJokerHpItem, bool>? HpLayout;

	private bool IsUnlock;

	private int SkillId = -1;

	private bool IsLockSkillTipsClicked;

	private LevelSequencePlayer? SequencePlayer;

	private LevelSequencePlayer? SkillButtonSequencePlayer;

	private readonly Dictionary<string, Action?> SequenceFinishCallbackMap = new Dictionary<string, Action>();

	public int Hp => RoleData?.GetHp() ?? 0;

	private bool IsPlayer
	{
		get
		{
			GuessJokerRoleData? roleData = RoleData;
			if (roleData == null)
			{
				return false;
			}
			return roleData.GetPlayerType() == EGuessJokerPlayerType.Me;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUISprite)),
			(12, typeof(UUITexture)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (10, new Action(OnClickSkillButton)) };
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		HpLayout = new GenericLayout<GuessJokerHpItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateHpItem, (AUIBaseActor)((UActorComponent)GetItem(3)).GetOwner());
		GetItem(6).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		SequencePlayer = new LevelSequencePlayer(RootItem);
		AActor owner = ((UActorComponent)GetButton(10)).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		SkillButtonSequencePlayer = new LevelSequencePlayer((val != null) ? val.GetUIItem() : null);
		SequencePlayer?.BindSequenceCloseEvent(OnSequenceFinish);
		SkillButtonSequencePlayer?.BindSequenceCloseEvent(OnSequenceFinish);
	}

	private void OnSequenceFinish(string sequenceName)
	{
		if (SequenceFinishCallbackMap.TryGetValue(sequenceName, out Action value))
		{
			value?.Invoke();
			SequenceFinishCallbackMap.Remove(sequenceName);
		}
	}

	public void SetRoleData(GuessJokerRoleData roleData)
	{
		RoleData = roleData;
		InitView();
	}

	public void InitView()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData != null)
		{
			EGuessJokerPlayerType playerType = RoleData.GetPlayerType();
			int num = 0;
			num = ((playerType != EGuessJokerPlayerType.Me) ? GuessJokerGamePlayModel.Instance.GetRoleId() : RoleModel.Instance.GetCurSelectMainRoleId().Value);
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
			if (roleConfig.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				SetRoleIcon(value.RoleHeadIconCircle, GetTexture(1), num);
			}
			bool isFinish = GuessJokerGamePlayModel.Instance.IsFinish;
			SetSkillUnlock(isFinish);
			int num2 = RoleData?.GetMaxHp() ?? 0;
			List<bool> list = new List<bool>(num2);
			for (int i = 0; i < num2; i++)
			{
				list.Add(item: false);
			}
			int num3 = RoleData?.GetHp() ?? 0;
			for (int j = 0; j < num3; j++)
			{
				list[j] = true;
			}
			HpLayout.RefreshByData(list);
			GetItem(5).SetUIActive(false);
		}
	}

	public void UpdateHp(Action? completeCallback = null)
	{
		string sequenceName = "PlayerHit";
		if (IsPlayer)
		{
			sequenceName = "MeHit";
		}
		PlayHeadSequence(sequenceName, () =>
		{
			int num = RoleData?.GetMaxHp() ?? 0;
			List<bool> list = new List<bool>(num);
			for (int i = 0; i < num; i++)
			{
				list.Add(item: false);
			}
			int num2 = RoleData?.GetHp() ?? 0;
			for (int j = 0; j < num2; j++)
			{
				list[j] = true;
			}
			HpLayout.RefreshByData(list);
			if (num2 <= 0)
			{
				PlayHeadSequence("Kill", completeCallback);
			}
			else
			{
				completeCallback?.Invoke();
			}
		});
	}

	public void SetSkillUnlock(bool isUnlock)
	{
		IsUnlock = isUnlock;
		bool flag = isUnlock || IsPlayer;
		if (flag)
		{
			UpdateSkill();
		}
		((UUIItem)GetSprite(11)).SetUIActive(!flag);
		((UUIItem)GetTexture(12)).SetUIActive(flag);
		if (flag)
		{
			ShowLockSkillTips(active: false);
		}
	}

	private void UpdateSkill()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData == null)
		{
			return;
		}
		EGuessJokerPlayerType playerType = RoleData.GetPlayerType();
		int num = -1;
		num = (SkillId = ((playerType != EGuessJokerPlayerType.Me) ? GuessJokerGamePlayModel.Instance.GetAiSkillId() : 100001));
		Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(num);
		if (jokerSkill.HasValue)
		{
			UActorComponent componentByClass = ((UActorComponent)GetTexture(12)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
			UUITextureTransitionComponent textureTransitionComp = (UUITextureTransitionComponent)(object)((componentByClass is UUITextureTransitionComponent) ? componentByClass : null);
			JokerSkill value = jokerSkill.Value;
			SetTextureByPath(value.WhiteSkillIconPath, GetTexture(12), null, (bool _) =>
			{
				textureTransitionComp.SetAllStateTexture(((UUITextureBase)GetTexture(12)).GetTexture());
			});
		}
	}

	public void PlayHeadSequence(string sequenceName, Action? finishCallback = null)
	{
		SequencePlayer?.PlaySequencePurely(sequenceName);
		if (finishCallback != null)
		{
			SequenceFinishCallbackMap[sequenceName] = finishCallback;
		}
	}

	public void SetSelfRound(bool isSelfRound)
	{
		if (isSelfRound)
		{
			GetItem(5).SetUIActive(true);
			PlayHeadSequence("Sle");
		}
		else
		{
			PlayHeadSequence("Unsle", () =>
			{
				GetItem(5).SetUIActive(false);
			});
		}
	}

	private void PlaySkillButtonSequence(string sequenceName, Action? finishCallback = null)
	{
		SkillButtonSequencePlayer?.PlaySequencePurely(sequenceName);
		if (finishCallback != null)
		{
			SequenceFinishCallbackMap[sequenceName] = finishCallback;
		}
	}

	private GuessJokerHpItem CreateHpItem()
	{
		return new GuessJokerHpItem();
	}

	public void SetDialogueText(string textKey)
	{
		if (IsPlayer)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), textKey);
		}
	}

	public void SetDialogueItemActive(bool active, Action? onComplete = null)
	{
		if (!IsPlayer)
		{
			return;
		}
		if (active)
		{
			GetItem(8).SetUIActive(true);
			PlayHeadSequence("WordShow", onComplete);
			return;
		}
		PlayHeadSequence("WordHide", () =>
		{
			GetItem(8).SetUIActive(false);
			onComplete?.Invoke();
		});
	}

	public void ShowLockSkillTips(bool active)
	{
		if (IsLockSkillTipsClicked)
		{
			return;
		}
		IsLockSkillTipsClicked = true;
		if (active)
		{
			GetItem(13).SetUIActive(true);
			IsLockSkillTipsClicked = false;
			PlaySkillButtonSequence("TipsShow");
		}
		else
		{
			IsLockSkillTipsClicked = false;
			PlaySkillButtonSequence("TipsHide", () =>
			{
				GetItem(13).SetUIActive(false);
			});
		}
	}

	private void OnClickSkillButton()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnlock && !IsPlayer)
		{
			if (!IsLockSkillTipsClicked)
			{
				bool active = !GetItem(13).bIsUIActive;
				ShowLockSkillTips(active);
			}
			return;
		}
		Nullable jokerSkill = GuessJokerConfig.Instance.GetJokerSkill(SkillId);
		if (jokerSkill.HasValue)
		{
			JokerSkill value = jokerSkill.Value;
			int helpId = value.HelpId;
			if (helpId != 0)
			{
				HelpController.Instance.OpenHelpById(helpId);
			}
		}
	}
}
