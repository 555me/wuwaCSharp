using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class NewSoundTypeItem : SyncGridProxyAbstract<INewSoundTypeItemData>
{
	private enum ENodeDefine
	{
		Icon,
		TypeText,
		SubText,
		Toggle,
		DoubleTip,
		RedDotItem,
		SprIconR,
		TagItem
	}

	private EDungeonType TypeId = EDungeonType.Mat;

	private EUiTabViewName? FromTabViewName;

	private Action<int, UUIExtendToggle>? ToggleFunc;

	private Func<int, bool>? OnCanToggleClicked;

	private UUIExtendToggle? Toggle;

	private bool RedDotState;

	private NewSoundTypeTagItem? Tag;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Toggle = GetExtendToggle(3);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		}
		UUIItem item = GetItem(7);
		if (item != null)
		{
			Tag = new NewSoundTypeTagItem();
			UniTaskExtensions.Forget(Tag.CreateByActorAsync(((UActorComponent)item).GetOwner()));
		}
	}

	public void BindOnToggleFunc(Action<int, UUIExtendToggle> toggleFunc)
	{
		ToggleFunc = (int curId, UUIExtendToggle toggle) =>
		{
			toggleFunc(curId, toggle);
			if (GetRedDotState())
			{
				AdventureGuideModel.Instance.RecordAllDetectionBySecondary(TypeId);
				RefreshRedDotState();
				if (FromTabViewName.HasValue)
				{
					if (FromTabViewName == EUiTabViewName.NewSoundAreaView)
					{
						EventSystem.Instance.Emit(EEventName.RedDotNewSoundAreaTabUpdate);
					}
					else if (FromTabViewName == EUiTabViewName.DisposableChallengeView)
					{
						EventSystem.Instance.Emit(EEventName.RedDotAdventureChallengeTabUpdate);
					}
				}
			}
		};
	}

	public void BindCanToggleExecuteChange(Func<int, bool> toggle)
	{
		OnCanToggleClicked = toggle;
	}

	private bool CanToggleExecuteChange()
	{
		if (OnCanToggleClicked != null)
		{
			return OnCanToggleClicked((int)TypeId);
		}
		return true;
	}

	public override void Refresh(INewSoundTypeItemData data)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		TypeId = data.TypeId;
		FromTabViewName = data.FromTabViewName;
		SecondaryGuideData value = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf((int)TypeId).Value;
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, value.Text);
		UUIText text2 = GetText(2);
		LguiUtil.Instance.TrySetLocalTextNew(text2, value.SubText);
		SetSpriteByPath(value.Icon, GetSprite(0), setSize: false);
		SetSpriteByPath(value.Icon, GetSprite(6), setSize: false);
		Toggle.SetToggleState((EToggleState)0, false, false, false);
		RefreshDoubleIcon();
		RefreshRedDotState();
	}

	public void RefreshDoubleIcon()
	{
		RefreshAllTagState();
	}

	public void RefreshRedDotState()
	{
		bool flag = AdventureGuideModel.Instance.CheckRedDotSecondary(TypeId);
		bool flag2 = AdventureGuideModel.Instance.CheckExtraRedDotSecondary(TypeId);
		RedDotState = flag | flag2;
		RefreshAllTagState();
	}

	public bool GetRedDotState()
	{
		return RedDotState;
	}

	private void RefreshAllTagState()
	{
		bool flag = ActivityDoubleRewardController.Instance.GetAdventureUpActivity(TypeId) != null || ActivityRegressModel.Instance.IsHasDoubleDrop(TypeId);
		bool flag2 = !flag && CheckIsActivityTag();
		bool flag3 = !flag && !flag2 && AdventureGuideModel.Instance.GetIsDetectionPreOpenByDungeonType(TypeId);
		bool uIActive = !flag && !flag2 && !flag3 && RedDotState;
		GetItem(4).SetUIActive(flag);
		GetItem(5).SetUIActive(uIActive);
		if (flag2)
		{
			GetItem(7).SetUIActive(true);
			Tag?.RefreshItem(isActivity: true);
		}
		else if (flag3)
		{
			GetItem(7).SetUIActive(true);
			Tag?.RefreshItem(isActivity: false);
		}
		else
		{
			GetItem(7).SetUIActive(false);
		}
	}

	private bool CheckIsActivityTag()
	{
		if (TypeId != EDungeonType.NoSoundArea)
		{
			return false;
		}
		List<EAdventurePreOpenPlayType> playerType = AdventureGuideController.Instance.GetPlayerType();
		if (!playerType.Contains(EAdventurePreOpenPlayType.Regress))
		{
			return playerType.Contains(EAdventurePreOpenPlayType.Beginner);
		}
		return true;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleFunc((int)TypeId, Toggle);
		}
	}

	public void OnSelected(bool bFireEvent)
	{
		if (bFireEvent)
		{
			SetSelectToggle((EToggleState)1);
		}
	}

	public void SetSelectToggle(EToggleState state = (EToggleState)1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(3).SetToggleStateForce(state, false, false, true);
		ToggleFunc((int)TypeId, Toggle);
	}

	public UUIExtendToggle? GetSelfToggle()
	{
		return GetExtendToggle(3);
	}

	public UUIItem? GetButtonItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
	}
}
