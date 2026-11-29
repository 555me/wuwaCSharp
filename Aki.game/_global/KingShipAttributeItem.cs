using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KingShipAttributeItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int IconSprite = 0;

		public const int BarSprite = 1;

		public const int DownItem = 2;

		public const int UpItem = 3;

		public const int RedBarSprite = 4;

		public const int GreenBarSprite = 5;

		public const int StrongEffectItem = 6;

		public const int WeekEffectItem = 7;

		public const int TipsItem = 8;

		public const int TipsText = 9;

		public const int ShowItem = 10;

		public const int Button = 11;
	}

	private int AttributeId;

	private int MaxCount;

	private int MinCount;

	private float BarSpeed;

	private float KingShipValueUseBigEffect;

	public int CurrentCount;

	public bool HaveRefresh;

	private bool IsRedSpriteMoving;

	private bool IsGreenSpriteMoving;

	private UUISprite? RedSprite;

	private UUISprite? GreenSprite;

	private UUISprite? NormalSprite;

	private LevelSequencePlayer? LevelSequencePlayer;

	public Action<bool>? OnClickTipsCallBack;

	private bool UpHideFlag;

	private bool DownHideFlag;

	private readonly Dictionary<int, int> BuffValueList = new Dictionary<int, int>();

	public bool IsShowByKingShip;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (11, new Action(OnClickButton)) };
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		RedSprite = GetSprite(4);
		NormalSprite = GetSprite(1);
		GreenSprite = GetSprite(5);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string name) =>
		{
			if (name == "ArrowOut")
			{
				if (DownHideFlag)
				{
					GetItem(2).SetUIActive(false);
					DownHideFlag = false;
				}
				if (UpHideFlag)
				{
					GetItem(3).SetUIActive(false);
					UpHideFlag = false;
				}
			}
		});
		BarSpeed = ConfigCommonParamById.GetFloatConfig("KingShipStaticAttributeChangeMoveSpeed").GetValueOrDefault();
		KingShipValueUseBigEffect = ConfigCommonParamById.GetFloatConfig("KingShipValueUseBigEffect").GetValueOrDefault();
		GetItem(8).SetUIActive(false);
	}

	public void RefreshItem(IKingShipAttributeItemData data, Action<bool> onClickTipsCallBack)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		HaveRefresh = true;
		AttributeId = data.AttributeId;
		OnClickTipsCallBack = onClickTipsCallBack;
		KingShipAttribute kingShipAttribute = KingShipConfig.Instance.GetKingShipAttribute(data.AttributeId);
		SetSpriteByPath(kingShipAttribute.Icon, GetSprite(0), setSize: false);
		MaxCount = data.MaxCount;
		MinCount = data.MinCount;
		CurrentCount = data.Current;
		UUISprite? normalSprite = NormalSprite;
		if (normalSprite != null)
		{
			normalSprite.SetFillAmount((float)CurrentCount / (float)MaxCount);
		}
		UUISprite? greenSprite = GreenSprite;
		if (greenSprite != null)
		{
			greenSprite.SetFillAmount(0f);
		}
		UUISprite? redSprite = RedSprite;
		if (redSprite != null)
		{
			redSprite.SetFillAmount(0f);
		}
	}

	public void SetIsShow(bool isShow)
	{
		IsShowByKingShip = isShow;
		GetItem(10).SetUIActive(isShow);
		if (isShow)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
		EventSystem.Instance.Emit(EEventName.OnKingShipAttrItemSetShow, AttributeId, isShow);
	}

	public void RefreshAttribute(int valueChange)
	{
		CurrentCount += valueChange;
		CurrentCount = MathUtils.Instance.Clamp(CurrentCount, MinCount, MaxCount);
		IsRedSpriteMoving = false;
		IsGreenSpriteMoving = false;
		if (valueChange < 0)
		{
			UUISprite? redSprite = RedSprite;
			if (redSprite != null)
			{
				UUISprite? normalSprite = NormalSprite;
				redSprite.SetFillAmount((normalSprite != null) ? normalSprite.fillAmount : 0f);
			}
			UUISprite? normalSprite2 = NormalSprite;
			if (normalSprite2 != null)
			{
				normalSprite2.SetFillAmount((float)CurrentCount / (float)MaxCount);
			}
			UUISprite? normalSprite3 = NormalSprite;
			if (normalSprite3 != null)
			{
				((UUIItem)normalSprite3).SetUIActive(false);
			}
			UUISprite? greenSprite = GreenSprite;
			if (greenSprite != null)
			{
				greenSprite.SetFillAmount(0f);
			}
			IsRedSpriteMoving = true;
		}
		else
		{
			UUISprite? greenSprite2 = GreenSprite;
			if (greenSprite2 != null)
			{
				UUISprite? normalSprite4 = NormalSprite;
				greenSprite2.SetFillAmount((normalSprite4 != null) ? normalSprite4.fillAmount : 0f);
			}
			UUISprite? normalSprite5 = NormalSprite;
			if (normalSprite5 != null)
			{
				normalSprite5.SetFillAmount((float)CurrentCount / (float)MaxCount);
			}
			UUISprite? normalSprite6 = NormalSprite;
			if (normalSprite6 != null)
			{
				((UUIItem)normalSprite6).SetUIActive(false);
			}
			UUISprite? redSprite2 = RedSprite;
			if (redSprite2 != null)
			{
				redSprite2.SetFillAmount(0f);
			}
			IsGreenSpriteMoving = true;
		}
	}

	public void RefreshBuffItem(int buffChangeValue, int buffRounds)
	{
		if (buffChangeValue != 0)
		{
			BuffValueList[buffChangeValue] = buffRounds;
		}
	}

	public void RefreshUpDownItem()
	{
		int num = 0;
		if (BuffValueList.Count <= 0)
		{
			SetDownItem(visible: false);
			SetUpItem(visible: false);
			return;
		}
		foreach (KeyValuePair<int, int> buffValue in BuffValueList)
		{
			num += buffValue.Key;
		}
		if (num > 0)
		{
			SetUpItem(visible: true);
			SetDownItem(visible: false);
		}
		else
		{
			SetUpItem(visible: false);
			SetDownItem(visible: true);
		}
	}

	public void RefreshBuffRounds()
	{
		foreach (int item in new List<int>(BuffValueList.Keys))
		{
			int num = BuffValueList[item] - 1;
			if (num <= 0)
			{
				BuffValueList.Remove(item);
			}
			else
			{
				BuffValueList[item] = num;
			}
		}
	}

	public void SetDownItem(bool visible)
	{
		if (GetItem(2).IsUIActiveSelf() != visible)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			if (visible)
			{
				GetItem(2).SetUIActive(true);
				LevelSequencePlayer?.PlayLevelSequenceByName("ArrowIn");
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("ArrowOut");
				DownHideFlag = true;
			}
		}
	}

	public void SetUpItem(bool visible)
	{
		if (GetItem(3).IsUIActiveSelf() != visible)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			if (visible)
			{
				GetItem(3).SetUIActive(true);
				LevelSequencePlayer?.PlayLevelSequenceByName("ArrowIn");
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("ArrowOut");
				UpHideFlag = true;
			}
		}
	}

	public void SetAttributeItem(bool visible, int value = 0)
	{
		if (!visible || value == 0)
		{
			GetItem(6).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			return;
		}
		bool flag = (float)Math.Abs(value) >= KingShipValueUseBigEffect;
		GetItem(6).SetUIActive(flag);
		GetItem(7).SetUIActive(!flag);
		if (flag)
		{
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("GLoop");
		}
		else
		{
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
		}
	}

	public void Update()
	{
		if (GreenSprite == null || NormalSprite == null || RedSprite == null || (!IsRedSpriteMoving && !IsGreenSpriteMoving))
		{
			return;
		}
		if (IsGreenSpriteMoving)
		{
			if (GreenSprite.fillAmount < NormalSprite.fillAmount)
			{
				((UUIItem)GreenSprite).SetUIActive(true);
				GreenSprite.SetFillAmount(GreenSprite.fillAmount + BarSpeed);
			}
			else
			{
				((UUIItem)NormalSprite).SetUIActive(true);
				((UUIItem)GreenSprite).SetUIActive(false);
				IsGreenSpriteMoving = false;
			}
		}
		if (IsRedSpriteMoving)
		{
			if (RedSprite.fillAmount > NormalSprite.fillAmount)
			{
				((UUIItem)RedSprite).SetUIActive(true);
				RedSprite.SetFillAmount(RedSprite.fillAmount - BarSpeed);
			}
			else
			{
				((UUIItem)NormalSprite).SetUIActive(true);
				((UUIItem)RedSprite).SetUIActive(false);
				IsRedSpriteMoving = false;
			}
		}
	}

	private void OnClickButton()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (AttributeId != 0)
		{
			GetItem(8).SetUIActive(true);
			OnClickTipsCallBack?.Invoke(obj: true);
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayOrReplaySequenceByName("InfoIn");
			KingShipAttribute kingShipAttribute = KingShipConfig.Instance.GetKingShipAttribute(AttributeId);
			LguiUtil.Instance.SetLocalTextNew(GetText(9), kingShipAttribute.DesText);
		}
	}

	public void CloseTipsItem()
	{
		GetItem(8).SetUIActive(false);
		OnClickTipsCallBack?.Invoke(obj: false);
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayOrReplaySequenceByName("InfoOut");
	}

	public UUIItem GetShowItem()
	{
		return GetItem(10);
	}
}
