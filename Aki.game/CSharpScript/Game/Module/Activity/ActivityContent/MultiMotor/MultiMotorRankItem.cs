using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorRankItem : UiPanelBase
{
	private class EItemComponents
	{
		public const int NameText = 0;

		public const int RoleHeadTexture = 1;

		public const int OnlineNumberSprite = 2;

		public const int RankSprite = 3;

		public const int PingSprite = 4;

		public const int PanelDisconnectItem = 5;

		public const int LeadItem = 6;

		public const int AccelerateItem = 7;

		public const int AccelerateLeftSprite = 8;

		public const int FinishItem = 9;

		public const int FinishSubItem1 = 10;

		public const int FinishSubItem2 = 11;

		public const int FinishSubItem3 = 12;

		public const int SelfItem = 13;

		public const int SelfBgItem = 14;

		public const int FinishNiagara = 15;
	}

	private const float TWEEN_DURATION = 0.3f;

	public int PlayerId;

	private int RankNumber;

	protected LguiIntTween OffsetTween;

	protected UCurveFloat LerpCurve;

	private LevelSequencePlayer FinishSequencePlayer;

	private LevelSequencePlayer LeadSequencePlayer;

	private LevelSequencePlayer AccelerateSequencePlayer;

	private TimerHandle? LeadTimerHandle;

	private TimerHandle? AccelerateTimerHandle;

	private float AccelerateLeftSpriteStartX;

	private float AccelerateLeftSpriteEndX;

	private float AccelerateCountdownElapsed;

	private float AccelerateCountdownTotal;

	private bool IsSelf => PlayerInfoModel.Instance.GetId() == PlayerId;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		OffsetTween = new LguiIntTween();
		OffsetTween.BindUpdateTween(UpdateOffsetY);
		UUISprite sprite = GetSprite(8);
		AccelerateLeftSpriteStartX = ((UUIItem)sprite).GetAnchorOffsetX();
		FinishSequencePlayer = new LevelSequencePlayer(GetItem(9));
		LeadSequencePlayer = new LevelSequencePlayer(GetItem(6));
		AccelerateSequencePlayer = new LevelSequencePlayer(GetItem(7));
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		EventSystem.Instance.Add<int, int>(EEventName.MultiMotorBuffRefresh, OnMultiMotorBuffRefresh);
		EventSystem.Instance.Add<int>(EEventName.MultiMotorPassLine, OnMultiMotorPassLine);
		LeadSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "LeadClose")
			{
				GetItem(6).SetUIActive(false);
			}
		});
		AccelerateSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "GetClose")
			{
				GetItem(7).SetUIActive(false);
			}
		});
	}

	protected override void OnDestroy()
	{
		OffsetTween.Destroy();
		TimerHandle? leadTimerHandle = LeadTimerHandle;
		if (leadTimerHandle != null)
		{
			leadTimerHandle.Remove();
		}
		LeadTimerHandle = null;
		TimerHandle? accelerateTimerHandle = AccelerateTimerHandle;
		if (accelerateTimerHandle != null)
		{
			accelerateTimerHandle.Remove();
		}
		AccelerateTimerHandle = null;
		EventSystem.Instance.Remove(EEventName.MultiMotorBuffRefresh, (Delegate)new Action<int, int>(OnMultiMotorBuffRefresh));
		EventSystem.Instance.Remove(EEventName.MultiMotorPassLine, (Delegate)new Action<int>(OnMultiMotorPassLine));
	}

	public void RefreshRankNumber(int rankNumber)
	{
		RankNumber = rankNumber;
		if (RankNumber == 0)
		{
			((UUIItem)GetSprite(3)).SetUIActive(false);
		}
		else
		{
			RefreshRankInfo();
		}
	}

	public void InitPlayerId(int playerId, UCurveFloat lerpCurve, float offsetY)
	{
		PlayerId = playerId;
		LerpCurve = lerpCurve;
		GetOriginalItem().SetAnchorOffsetY(offsetY);
		RefreshOnlineModelInfo();
	}

	private void OnMultiMotorBuffRefresh(int playerId, int buffId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (playerId != PlayerId)
		{
			return;
		}
		Nullable motorBuffById = MultiMotorConfig.Instance.GetMotorBuffById(buffId);
		if (motorBuffById.HasValue)
		{
			MotorOnlineBuff value = motorBuffById.Value;
			switch ((EMultiMotorBuffType)value.EffectType)
			{
			case EMultiMotorBuffType.Leader:
				value = motorBuffById.Value;
				ShowLeaderState(value.EffectTime);
				break;
			case EMultiMotorBuffType.Accelerate:
				value = motorBuffById.Value;
				ShowAccelerateState(value.EffectTime);
				break;
			}
		}
	}

	private void OnMultiMotorPassLine(int playerId)
	{
		if (playerId == PlayerId)
		{
			ShowFinishState();
		}
	}

	public void ShowLeaderState(int effectTime)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		TimerHandle? leadTimerHandle = LeadTimerHandle;
		if (leadTimerHandle != null)
		{
			leadTimerHandle.Remove();
		}
		LeadTimerHandle = null;
		GetItem(6).SetUIActive(true);
		LeadSequencePlayer.PlayLevelSequenceByName("Lead");
		LeadTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			LeadTimerHandle = null;
			LeadSequencePlayer.PlayLevelSequenceByName("LeadClose");
		}), (float)(effectTime * 1000), (Stat)null, (string)null, true, 1f);
	}

	public void ShowAccelerateState(int effectTime)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		TimerHandle? accelerateTimerHandle = AccelerateTimerHandle;
		if (accelerateTimerHandle != null)
		{
			accelerateTimerHandle.Remove();
		}
		AccelerateTimerHandle = null;
		GetItem(7).SetUIActive(true);
		AccelerateSequencePlayer.PlayLevelSequenceByName("Get");
		UUISprite sprite = GetSprite(8);
		((UUIItem)sprite).SetAnchorOffsetX(AccelerateLeftSpriteStartX);
		AccelerateLeftSpriteEndX = AccelerateLeftSpriteStartX - ((UUIItem)sprite).Width;
		AccelerateCountdownElapsed = 0f;
		AccelerateCountdownTotal = effectTime * 1000;
		AccelerateTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			AccelerateTimerHandle = null;
			AccelerateSequencePlayer.PlayLevelSequenceByName("GetClose");
		}), (float)(effectTime * 1000), (Stat)null, (string)null, true, 1f);
	}

	public void TickAccelerateCountdown(float delta)
	{
		if (!(AccelerateCountdownTotal <= 0f))
		{
			AccelerateCountdownElapsed = Math.Min(AccelerateCountdownElapsed + delta, AccelerateCountdownTotal);
			float num = AccelerateCountdownElapsed / AccelerateCountdownTotal;
			float anchorOffsetX = AccelerateLeftSpriteStartX + num * (AccelerateLeftSpriteEndX - AccelerateLeftSpriteStartX);
			UUISprite? sprite = GetSprite(8);
			if (sprite != null)
			{
				((UUIItem)sprite).SetAnchorOffsetX(anchorOffsetX);
			}
			if (AccelerateCountdownElapsed >= AccelerateCountdownTotal)
			{
				AccelerateCountdownTotal = 0f;
			}
		}
	}

	public void ShowFinishState()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(12);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		UUIItem? item5 = GetItem(14);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		FinishSequencePlayer?.PlayLevelSequenceByName("Up");
		UUINiagara uiNiagara = GetUiNiagara(15);
		if (uiNiagara != null && RankNumber != 0)
		{
			MultiMotorDefine.MultiMotorFinishNiagaraColor.TryGetValue(RankNumber, out string value);
			MultiMotorDefine.MultiMotorFinishNiagaraLineColor.TryGetValue(RankNumber, out string value2);
			FKuroCurveLinearColor val = uiNiagara.ColorParameter.Get("Color");
			FColor val2 = FColor.FromHex(value);
			val.Constant = new FLinearColor(ref val2);
			FKuroCurveLinearColor val3 = uiNiagara.ColorParameter.Get("Line_Color");
			val2 = FColor.FromHex(value2);
			val3.Constant = new FLinearColor(ref val2);
		}
		RefreshRankColor();
	}

	private void RefreshOnlineModelInfo()
	{
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(PlayerId);
		if (currentTeamListById == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PlayerId", PlayerId);
			buffer[1] = ("RankNumber", RankNumber);
			instance.Info((ELogModule)316, (ELogAuthor)5, "联机摩托跑酷，属性排行Item初始化失败,有可能是玩家已退出玩法", (ReadOnlySpan<(string, object)>)buffer);
			NonePlayerState();
			return;
		}
		GetText(0).SetText(currentTeamListById.Name, true);
		int num = SceneTeamModel.Instance.GetTeamPlayerData(PlayerId)?.GetGroup(ETeamGroupType.Battle)?.GetCurrentRole()?.RoleId ?? OnlineModel.Instance.GetWorldTeamPlayerFightInfo(PlayerId)?.CurRoleId ?? 0;
		string text = null;
		if (num > 0)
		{
			int num2 = ((!IsSelf) ? (OnlineModel.Instance.GetWorldTeamPlayerFightInfo(PlayerId)?.GetRoleInfoByConfigId(num)?.RoleSkinId).GetValueOrDefault() : RoleSkinModel.Instance.GetRoleSkinIdByRoleId(num));
			if (num2 > 0)
			{
				Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(num2);
				if (roleSkinConfig.HasValue)
				{
					RoleSkin value = roleSkinConfig.Value;
					text = value.RoleHeadIconBig;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
				if (roleConfig.HasValue)
				{
					RoleInfo value2 = roleConfig.Value;
					text = value2.RoleHeadIconBig;
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			SetTextureByPath(text, GetTexture(1));
		}
		RefreshOnlineNumber(currentTeamListById.PlayerNumber);
		RefreshSelfItem();
		RefreshPing(currentTeamListById.PingState);
	}

	private void RefreshOnlineNumber(int onlineNumber)
	{
		string text = ((!IsSelf) ? "SP_Online{0}PIcon_Self" : "SP_Online{0}PIcon_Self");
		string resourceId = StringUtils.Format(text, new string[1] { onlineNumber.ToString() });
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(2), setSize: false);
	}

	private void RefreshSelfItem()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		bool isSelf = IsSelf;
		GetItem(13).SetUIActive(isSelf);
		GetItem(14).SetUIActive(isSelf);
		if (isSelf)
		{
			((UUIItem)GetText(0)).SetColor(FColor.FromHex("#000000FF"));
		}
	}

	private void RefreshPing(ENetPingState ping)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		string text = null;
		if ((int)ping != 0)
		{
			if ((int)ping == 3)
			{
				text = "SP_SignalPoor";
			}
		}
		else
		{
			text = "SP_SignalUnknown";
		}
		UUISprite sprite = GetSprite(4);
		if (string.IsNullOrEmpty(text))
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
		SetSpriteByPath(resourcePath, sprite, setSize: false);
		((UUIItem)sprite).SetUIActive(true);
	}

	private void NonePlayerState()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_RankRoleHeadEmpty");
		SetTextureByPath(resourcePath, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PrefabTextItem_2689870187_Text");
		((UUIItem)GetSprite(2)).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetItem(14).SetUIActive(false);
		((UUIItem)GetSprite(4)).SetUIActive(false);
	}

	private void RefreshRankInfo()
	{
		RefreshRankSprite();
	}

	private void RefreshRankSprite()
	{
		((UUIItem)GetSprite(3)).SetUIActive(true);
		MultiMotorDefine.MultiMotorBattleRankSprite.TryGetValue(RankNumber, out string value);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(value);
		SetSpriteByPath(resourcePath, GetSprite(3), setSize: false);
	}

	private void RefreshRankColor()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (RankNumber != 0)
		{
			MultiMotorDefine.MultiMotorFinishItem1RankColor.TryGetValue(RankNumber, out string value);
			MultiMotorDefine.MultiMotorFinishItem2RankColor.TryGetValue(RankNumber, out string value2);
			MultiMotorDefine.MultiMotorFinishItem3RankColor.TryGetValue(RankNumber, out string value3);
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetColor(FColor.FromHex(value));
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetColor(FColor.FromHex(value2));
			}
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetColor(FColor.FromHex(value3));
			}
			MultiMotorDefine.MultiMotorNameRankColor.TryGetValue(RankNumber, out string value4);
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetColor(FColor.FromHex(value4));
			}
		}
	}

	public void RefreshOffsetY(float offsetY)
	{
		int start = (int)GetOriginalItem().GetAnchorOffsetY();
		OffsetTween.PlayTween(start, (int)offsetY, 0.3f);
	}

	private void UpdateOffsetY(int value)
	{
		GetOriginalItem().SetAnchorOffsetY((float)value);
	}
}
