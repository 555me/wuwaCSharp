using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleWeeklyRogueButton : FormationExtraButton
{
	private enum EDesktopChildType
	{
		KeyItemPc = 8,
		KeyItemGp
	}

	private enum EChildType
	{
		BtnClick,
		BarTex,
		EmptyBgTex,
		FullBgTex,
		FullItem,
		PointItem,
		IconTex,
		GlowEffect
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleWeeklyRogueButton _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleWeeklyRogueButton battleWeeklyRogueButton = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012e;
				}
				UniTask val2;
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = battleWeeklyRogueButton.GetItem(8);
					battleWeeklyRogueButton.KeyItemPc = new CombineKeyItem();
					val2 = battleWeeklyRogueButton.KeyItemPc.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00a2;
				}
				goto end_IL_000e;
				IL_012e:
				val.GetResult();
				battleWeeklyRogueButton.KeyItemGp.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00a2:
				val.GetResult();
				battleWeeklyRogueButton.KeyItemPc.SetUiActive(visibility: false);
				UUIItem item2 = battleWeeklyRogueButton.GetItem(9);
				battleWeeklyRogueButton.KeyItemGp = new CombineKeyItem();
				val2 = battleWeeklyRogueButton.KeyItemGp.CreateByActorAsync(((UActorComponent)item2).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_012e;
				end_IL_000e:;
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

	private const float MAX_SMOOTH_TIME = 200f;

	private const float CLICK_CD = 500f;

	private CombineKeyItem? KeyItemPc;

	private CombineKeyItem? KeyItemGp;

	public bool IsScoreEnable;

	private int ScoreId;

	private UUITexture? BarTex;

	private UUIItem? PointItem;

	private bool HasValidConfig;

	private float TickStartScore;

	private float TickEndScore;

	private float TickScore;

	private float MaxScore;

	private float SmoothTime;

	private IReadOnlyList<BattleScoreLevelConf>? CurScoreLevelConfigList;

	private Nullable CurScoreLevelConfig;

	private Nullable MinScoreLevelConfig;

	private Nullable MaxScoreLevelConfig;

	private bool IsBursting;

	private bool IsFull;

	private int ArtifactId;

	private Nullable ArtifactConfig;

	private int LoadIconId = -1;

	private double NextClickTime;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((8, typeof(UUIItem)));
			ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		}
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__27))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (!Info.Instance.IsInTouch())
		{
			KeyItemPc?.RefreshAction("Link大招");
			KeyItemGp?.RefreshAction("Link大招");
			RefreshKeyItemVisible();
		}
		BarTex = GetTexture(1);
		PointItem = GetItem(5);
		if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			if (!(IsScoreEnable = WeeklyRogueModel.Instance.CurrentActivityId != 0))
			{
				EventSystem.Instance.Add(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
				SetVisible(visibility: false);
			}
			else
			{
				InitScoreWhenEnable();
			}
		}
		UpdateEnableClickState();
		RefreshNodeVisibleByState();
		EventSystem.Instance.Add<int, int>(EEventName.BattleScoreChanged, BattleScoreChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add<ENewLinkStatus>(EEventName.OnNewLinkStatusChanged, OnWeeklyRogueLinkStageChange);
		InputDistributeController.Instance.BindAction("Link大招", OnInputAction);
	}

	protected override void OnBeforeDestroy()
	{
		if (EventSystem.Instance.Has(EEventName.WeeklyRogueCycleRefresh, OnCycleRefresh))
		{
			EventSystem.Instance.Remove(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
		}
		EventSystem.Instance.Remove(EEventName.BattleScoreChanged, (Delegate)new Action<int, int>(BattleScoreChanged));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnNewLinkStatusChanged, (Delegate)new Action<ENewLinkStatus>(OnWeeklyRogueLinkStageChange));
		InputDistributeController.Instance.UnBindAction("Link大招", OnInputAction);
		if (LoadIconId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadIconId);
			LoadIconId = -1;
		}
		base.OnBeforeDestroy();
	}

	private void OnCycleRefresh()
	{
		EventSystem.Instance.Remove(EEventName.WeeklyRogueCycleRefresh, (Action)OnCycleRefresh);
		InitScoreWhenEnable();
		SetVisible(visibility: true);
	}

	private void InitScoreWhenEnable()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		IsScoreEnable = true;
		ArtifactId = WeeklyRogueModel.Instance.GetArtifactBuffId();
		if (ArtifactId != 0)
		{
			ArtifactConfig = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(ArtifactId);
		}
		int cycleId = WeeklyRogueModel.Instance.ActivityData.CycleId;
		Nullable cycleConfig = WeeklyRogueModel.Instance.ActivityData.GetCycleConfig();
		int? num;
		if (!cycleConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RogueWeeklyCycle valueOrDefault = cycleConfig.GetValueOrDefault();
			num = valueOrDefault.LinkId;
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)17, "周常肉鸽获取不到link配置", new ReadOnlySpan<(string, object)>(("cycleId", (object)cycleId)));
			return;
		}
		Nullable linkDataConfig = BattleLinkConfig.Instance.GetLinkDataConfig(num2.Value);
		int? num3;
		if (!linkDataConfig.HasValue)
		{
			num3 = null;
		}
		else
		{
			LinkData valueOrDefault2 = linkDataConfig.GetValueOrDefault();
			num3 = valueOrDefault2.BattleScoreId;
		}
		int? num4 = num3;
		if (!num4.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("cycleId", cycleId);
			buffer[1] = ("linkId", num2);
			instance.Error((ELogModule)262, (ELogAuthor)17, "周常肉鸽获取不到战斗评分配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		ScoreId = num4.Value;
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(num4.Value, cache: true);
		int? num5;
		if (!scoreConfig.HasValue)
		{
			num5 = null;
		}
		else
		{
			BattleScoreConf valueOrDefault3 = scoreConfig.GetValueOrDefault();
			num5 = valueOrDefault3.LevelGroupId;
		}
		int? num6 = num5;
		if (!num6.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("cycleId", cycleId);
			buffer2[1] = ("linkId", num2);
			buffer2[2] = ("scoreId", num4);
			instance2.Error((ELogModule)262, (ELogAuthor)17, "周常肉鸽获取不到战斗评分等级配置", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			CurScoreLevelConfigList = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(num6.Value);
			if (CurScoreLevelConfigList != null && CurScoreLevelConfigList.Count > 0)
			{
				UpdateMaxAndMinScore();
			}
			else
			{
				Log.Instance.Error((ELogModule)262, (ELogAuthor)17, "周常肉鸽获取不到战斗评分等级配置", new ReadOnlySpan<(string, object)>(("groupId", (object)num6)));
			}
			SetCurScore(0f);
			RefreshIcon();
		}
	}

	private void RefreshIcon()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture iconTexture = GetTexture(6);
		((UUIItem)iconTexture).SetUIActive(false);
		ref Nullable artifactConfig = ref ArtifactConfig;
		object obj;
		if (!artifactConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RogueWeeklyBuffPool valueOrDefault = artifactConfig.GetValueOrDefault();
			obj = valueOrDefault.ButtonIcon;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			LoadIconId = ResourceSystem.Instance.LoadAsync<UTexture2D>(text, (Action<UTexture2D, string>)((UTexture2D? iconTextureData, string _) =>
			{
				LoadIconId = -1;
				if (iconTextureData != null)
				{
					((UUIItem)iconTexture).SetUIActive(true);
					((UUITextureBase)iconTexture).SetTexture((UTexture)(object)iconTextureData);
				}
			}), 103, "js_undefined");
		}
		else
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)17, "[WeeklyRogue]神器图标路径为空", new ReadOnlySpan<(string, object)>(("神器Id", (object)ArtifactId)));
		}
	}

	private void UpdateMaxAndMinScore()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		MinScoreLevelConfig = null;
		MaxScoreLevelConfig = null;
		int num = int.MaxValue;
		int num2 = 0;
		foreach (BattleScoreLevelConf curScoreLevelConfig in CurScoreLevelConfigList)
		{
			BattleScoreLevelConf current = curScoreLevelConfig;
			int level = current.Level;
			if (num > level)
			{
				num = level;
				MinScoreLevelConfig = current;
			}
			if (num2 < level)
			{
				num2 = level;
				MaxScoreLevelConfig = current;
			}
		}
		ref Nullable maxScoreLevelConfig = ref MaxScoreLevelConfig;
		int num3;
		if (!maxScoreLevelConfig.HasValue)
		{
			num3 = 0;
		}
		else
		{
			BattleScoreLevelConf valueOrDefault = maxScoreLevelConfig.GetValueOrDefault();
			num3 = valueOrDefault.LowerUpperLimits(0);
		}
		MaxScore = num3;
		_ = MaxScore;
		_ = 0f;
	}

	private void BattleScoreChanged(int scoreId, int score)
	{
		if (IsScoreEnable && MinScoreLevelConfig.HasValue && IsValidScore(scoreId))
		{
			OnBattleScoreChanged(score);
		}
	}

	private bool IsValidScore(int scoreId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreId == scoreId)
		{
			return true;
		}
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true);
		if (scoreConfig.HasValue)
		{
			BattleScoreConf value = scoreConfig.Value;
			return value.Type == 7;
		}
		return false;
	}

	private void OnBattleScoreChanged(float score)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		BattleScoreLevelConf value = MinScoreLevelConfig.Value;
		if (score < (float)value.LowerUpperLimits(0))
		{
			CurScoreLevelConfig = null;
		}
		else
		{
			value = MaxScoreLevelConfig.Value;
			if (score >= (float)value.LowerUpperLimits(1))
			{
				CurScoreLevelConfig = MaxScoreLevelConfig;
			}
			else
			{
				CurScoreLevelConfig = MinScoreLevelConfig;
			}
		}
		HasValidConfig = CurScoreLevelConfig.HasValue;
		SetTickEndScore(score);
	}

	public override void Tick(float delta)
	{
		if (HasValidConfig && TickScore != TickEndScore && GetActive())
		{
			SmoothTime = Math.Min(200f, SmoothTime + delta);
			float num = SmoothTime / 200f;
			SetCurScore(TickStartScore * (1f - num) + TickEndScore * num);
		}
	}

	private void SetCurScore(float score)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TickScore = score;
		if (MaxScore > 0f)
		{
			float num = TickScore / MaxScore;
			UUIItem? pointItem = PointItem;
			if (pointItem != null)
			{
				FRotator val = new FRotator
				{
					Yaw = num * -360f
				};
				pointItem.SetUIRelativeRotation(ref val);
			}
			UUITexture? barTex = BarTex;
			if (barTex != null)
			{
				barTex.SetFillAmount(num);
			}
		}
		SetIsFull(TickScore >= MaxScore);
	}

	private void SetTickEndScore(float score)
	{
		if (score > 0f)
		{
			TickStartScore = TickScore;
			TickEndScore = score;
			SmoothTime = 0f;
		}
		else
		{
			TickStartScore = TickScore;
			TickEndScore = 0f;
			SmoothTime = 200f;
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshKeyItemVisible();
	}

	private void OnWeeklyRogueLinkStageChange(ENewLinkStatus stage)
	{
		SetIsBursting(stage == ENewLinkStatus.Burst);
	}

	private void RefreshKeyItemVisible()
	{
		KeyItemPc?.SetUiActive(Info.Instance.IsInKeyBoard());
		KeyItemGp?.SetUiActive(Info.Instance.IsInGamepad());
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (GetActive() && actionType == InputDistributeDefine.EActionType.Press)
		{
			LinkAction();
		}
	}

	private void OnClicked()
	{
		LinkAction();
	}

	private void LinkAction()
	{
		if (IsFull && !IsBursting && !(Time.Instance.Now < NextClickTime) && WeeklyRogueController.Instance.RequestNewLinkBurst())
		{
			NextClickTime = Time.Instance.Now + 500.0;
		}
	}

	private void SetIsFull(bool value)
	{
		if (IsFull != value)
		{
			IsFull = value;
			UpdateEnableClickState();
			RefreshNodeVisibleByState();
		}
	}

	private void SetIsBursting(bool value)
	{
		if (IsBursting != value)
		{
			IsBursting = value;
			UpdateEnableClickState();
			RefreshNodeVisibleByState();
			if (value)
			{
				HudUnitController.Instance.TryCreateHud(EHudUnitType.WeeklyRogue);
			}
			EventSystem.Instance.Emit(EEventName.WeeklyRogueBurstEnableChange, IsBursting);
		}
	}

	private void UpdateEnableClickState()
	{
		if (!Info.Instance.IsInTouch())
		{
			bool flag = IsFull && !IsBursting;
			KeyItemPc.SetGray(!flag);
			KeyItemGp.SetGray(!flag);
		}
	}

	private void RefreshNodeVisibleByState()
	{
		if (IsBursting)
		{
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			UUITexture? texture2 = GetTexture(3);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUINiagara? uiNiagara = GetUiNiagara(7);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(false);
			}
			UUITexture? texture3 = GetTexture(1);
			if (texture3 != null)
			{
				((UUIItem)texture3).SetUIActive(false);
			}
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
		else if (IsFull)
		{
			UUITexture? texture4 = GetTexture(2);
			if (texture4 != null)
			{
				((UUIItem)texture4).SetUIActive(false);
			}
			UUITexture? texture5 = GetTexture(3);
			if (texture5 != null)
			{
				((UUIItem)texture5).SetUIActive(true);
			}
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUINiagara? uiNiagara2 = GetUiNiagara(7);
			if (uiNiagara2 != null)
			{
				((UUIItem)uiNiagara2).SetUIActive(true);
			}
			UUITexture? texture6 = GetTexture(1);
			if (texture6 != null)
			{
				((UUIItem)texture6).SetUIActive(true);
			}
			UUIItem? item4 = GetItem(5);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
		else
		{
			UUITexture? texture7 = GetTexture(2);
			if (texture7 != null)
			{
				((UUIItem)texture7).SetUIActive(true);
			}
			UUITexture? texture8 = GetTexture(3);
			if (texture8 != null)
			{
				((UUIItem)texture8).SetUIActive(false);
			}
			UUIItem? item5 = GetItem(4);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			UUINiagara? uiNiagara3 = GetUiNiagara(7);
			if (uiNiagara3 != null)
			{
				((UUIItem)uiNiagara3).SetUIActive(false);
			}
			UUITexture? texture9 = GetTexture(1);
			if (texture9 != null)
			{
				((UUIItem)texture9).SetUIActive(true);
			}
			UUIItem? item6 = GetItem(5);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIButtonComponent? button = GetButton(0);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
