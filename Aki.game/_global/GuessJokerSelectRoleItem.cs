using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GuessJokerSelectRoleItem : GridProxyAbstract<int>
{
	private int LevelId;

	private Action<GuessJokerSelectRoleItem>? ClickCallBack;

	public int Level
	{
		get
		{
			if (LevelId == 0)
			{
				Log.Instance.Error((ELogModule)322, (ELogAuthor)79, "GuessJokerSelectRoleItem获取LevelId为0", default(ReadOnlySpan<(string, object)>));
			}
			return LevelId;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(int levelId, bool isSelected, int gridIndex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		LevelId = levelId;
		GuessJokerLevel value = GuessJokerConfig.Instance.GetJokerLevelById(levelId).Value;
		int aiRole = value.AiRole;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(aiRole);
		RoleInfo value2 = roleConfig.Value;
		SetRoleIcon(value2.RoleHeadIconCircle, GetTexture(1), aiRole);
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		if (activityData != null && activityData.GetGuessJokerGameData(levelId) != null)
		{
			RefreshRedDot();
		}
	}

	public void RefreshRedDot()
	{
		SpringManorData activityData = SpringManorModel.Instance.ActivityData;
		if (activityData != null)
		{
			IGuessJokerLevelInfo guessJokerGameData = activityData.GetGuessJokerGameData(LevelId);
			if (guessJokerGameData != null)
			{
				bool unlock = guessJokerGameData.Unlock;
				bool firstPass = guessJokerGameData.FirstPass;
				bool rewardGet = guessJokerGameData.RewardGet;
				HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.GuessJokerUnlockLevelClicked) ?? new HashSet<int>();
				bool uIActive = (unlock && !firstPass && !hashSet.Contains(LevelId)) || (firstPass && !rewardGet);
				GetItem(2).SetUIActive(uIActive);
				((UUIItem)GetSprite(4)).SetUIActive(firstPass & rewardGet);
				((UUIItem)GetSprite(3)).SetUIActive(!unlock);
			}
		}
	}

	public void BindClickCallBack(Action<GuessJokerSelectRoleItem> clickCallBack)
	{
		ClickCallBack = clickCallBack;
	}

	private void OnClickToggle(EToggleState state)
	{
		ClickCallBack?.Invoke(this);
	}

	public override void OnSelected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	public UUIItem? GuideGetToggleItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
	}
}
