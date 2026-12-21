using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views.InGame;

public class MechaSyncLinkBar : UiPanelBase
{
	protected class MechaSyncLinkButtonControl : UiPanelBase
	{
		private enum EChildType
		{
			LinkButton,
			ScoreNiagara,
			PointItem,
			TexIcon,
			NiaReady,
			TexIconMale,
			TexIconFemale
		}

		protected override void OnRegisterComponent()
		{
			int num = 7;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (1, typeof(UUINiagara));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUITexture));
			num2++;
			span[num2] = (4, typeof(UUINiagara));
			num2++;
			span[num2] = (5, typeof(UUITexture));
			num2++;
			span[num2] = (6, typeof(UUITexture));
			ComponentRegisterInfos = list;
		}

		protected override void OnStart()
		{
			base.OnStart();
			bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
			UUITexture? texture = GetTexture(5);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag);
			}
			UUITexture? texture2 = GetTexture(6);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(!flag);
			}
			UUITexture? texture3 = GetTexture(3);
			if (texture3 != null)
			{
				((UUIItem)texture3).SetUIActive(false);
			}
			SetUiActive(visibility: true);
		}
	}

	public enum EControlType
	{
		None,
		Role,
		Mecha
	}

	private enum EChildType
	{
		PnlLevel,
		TexLight3,
		TexLevelIcon,
		SprMechaNone,
		SprMechaBar,
		SprRoleNone,
		SprRoleBar,
		PnlLink,
		LinkItem,
		PnlL,
		TexFrameL,
		SldBarL,
		TexBarL,
		PnlR,
		TexFrameR,
		SldBarR,
		TexBarR,
		SprLockIconL,
		SprLockIconR,
		SprRoleFemaleNone,
		SprRoleFemaleBar,
		NiaUpGrade,
		NiaOpenL,
		NiaOpenR,
		AniNor,
		AniUpMax,
		AniUpGrade,
		AniLockL,
		AniLockR,
		AniUnlockL,
		AniUnlockR,
		AniOpenL,
		AniOpenR,
		AniMaxL,
		AniMaxR,
		TexFrameLGlow,
		TexFrameRGlow,
		AniFlash,
		PnlBar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaSyncLinkBar _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaSyncLinkBar mechaSyncLinkBar = _003C_003E4__this;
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
						goto IL_00e8;
					}
					val2 = ((UiPanelBase)mechaSyncLinkBar).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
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
				mechaSyncLinkBar.ButtonControl = new MechaSyncLinkButtonControl();
				val2 = mechaSyncLinkBar.ButtonControl.CreateByActorAsync(((UActorComponent)mechaSyncLinkBar.GetItem(8)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
					return;
				}
				goto IL_00e8;
				IL_00e8:
				val.GetResult();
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

	[StaticVariableRuleIgnore]
	private static readonly int DebuffCheckTag = GameplayTagDefine.EGameplayTagId["系统.活动.机甲战斗活动.不可获取同步率"];

	[StaticVariableRuleIgnore]
	private static readonly int HighLightTag = GameplayTagDefine.EGameplayTagId["系统.活动.机甲战斗活动.高亮T键"];

	[StaticVariableRuleIgnore]
	private static readonly int LockOnTag = GameplayTagDefine.EGameplayTagId["角色.机甲通用.技能.探索模式技能.E技能.锁定目标"];

	protected EControlType CurrentControlType;

	protected SpecialEnergyBarPercentMachine RoleScoreMachine = new SpecialEnergyBarPercentMachine();

	protected SpecialEnergyBarPercentMachine MechaScoreMachine = new SpecialEnergyBarPercentMachine();

	protected MechaSyncLinkButtonControl? ButtonControl;

	protected int CurrentSyncLevel = -1;

	private int CurrentWindowLinkId;

	private int ScoreWindowLength;

	private float ScoreWindowFinishTime = -1f;

	private PlayerTagComponent? TagComp;

	private ITagTask? DebuffTagTask;

	private ITagTask? LockOnTagTask;

	protected MechaSyncInGameData? Data;

	private readonly HashSet<int> PendingTextureLoadIds = new HashSet<int>();

	private readonly Dictionary<string, UTexture> PreloadedTextures = new Dictionary<string, UTexture>();

	protected UUISprite? RoleSprite;

	private UUISprite? MechaSprite;

	private UUISprite? FilledHeadIconSprite;

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	protected bool IsMechaInLock;

	protected bool IsRoleInLock;

	protected bool IsInDebuff;

	protected bool IsInBurst;

	protected float BurstEndTime = -1f;

	protected float BurstDuration = -1f;

	protected float LockProtectTime = -1f;

	protected bool HasAddHighLightTag;

	protected bool IsLFrameLight;

	protected bool IsRFrameLight;

	protected bool IsInFlash;

	protected float StartFlashClamp = 0.3f;

	private bool IsRoleEnergyFull;

	private bool IsMechaEnergyFull;

	protected override void OnRegisterComponent()
	{
		int num = 39;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUISliderComponent));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUISliderComponent));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUISprite));
		num2++;
		span[num2] = (19, typeof(UUISprite));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		num2++;
		span[num2] = (21, typeof(UUINiagara));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUITexture));
		num2++;
		span[num2] = (36, typeof(UUITexture));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnCreateAsync()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> paths = new HashSet<string>();
		foreach (var value in MechaSyncDefine.LinkLevelBarMap.Values)
		{
			AddTextureLoad(value.FrameResKey);
			AddTextureLoad(value.BarResKey);
			AddTextureLoad(value.HighLightFrameResKey);
		}
		foreach (string value2 in MechaSyncDefine.LinkLevelIconMap.Values)
		{
			AddTextureLoad(value2);
		}
		return UniTask.CompletedTask;
		void AddTextureLoad(string resourceKey)
		{
			if (!string.IsNullOrEmpty(resourceKey))
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceKey);
				if (!string.IsNullOrEmpty(resourcePath) && paths.Add(resourcePath))
				{
					PreloadTexture(resourcePath);
				}
			}
		}
	}

	private void PreloadTexture(string path)
	{
		bool isCompleted = false;
		int loadId = -1;
		loadId = ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? texture, string _) =>
		{
			isCompleted = true;
			PendingTextureLoadIds.Remove(loadId);
			if (!WaitToDestroy && !IsDestroyOrDestroying && texture != null && ((UnrealObject)texture).IsValid())
			{
				PreloadedTextures[path] = texture;
				RefreshLevelTextures(path);
			}
		}), (EResourceLoadPriority)101, "Ui.GameplayUi");
		if (!isCompleted && loadId != -1)
		{
			PendingTextureLoadIds.Add(loadId);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__41))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		StartFlashClamp = ConfigCommonParamById.GetFloatConfig("StartFlashClamp") ?? StartFlashClamp;
		InitTweenAnims();
		RefreshNiaColor();
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag);
		}
		UUISprite? sprite3 = GetSprite(19);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(!flag);
		}
		UUISprite? sprite4 = GetSprite(20);
		if (sprite4 != null)
		{
			((UUIItem)sprite4).SetUIActive(!flag);
		}
		if (flag)
		{
			RoleSprite = GetSprite(6);
		}
		else
		{
			RoleSprite = GetSprite(20);
		}
		MechaSprite = GetSprite(4);
		UUISprite? roleSprite = RoleSprite;
		if (roleSprite != null)
		{
			roleSprite.SetFillAmount(0f);
		}
		UUISprite? mechaSprite = MechaSprite;
		if (mechaSprite != null)
		{
			mechaSprite.SetFillAmount(0f);
		}
		FilledHeadIconSprite = null;
		EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Add(EEventName.MechaSyncScoreWindowUpdate, (Delegate)new Action<int, long, long>(OnUpdateScoreWindow));
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		TagComp = ((playerEntity != null) ? ((Entity)playerEntity).CheckGetComponent<PlayerTagComponent>() : null);
		DebuffTagTask = TagComp?.ListenForTagAddOrRemove(DebuffCheckTag, OnDebuffTagChanged);
		OnDebuffTagChanged(DebuffCheckTag, TagComp?.HasTag(DebuffCheckTag) ?? false);
		OnChangeRole(SceneTeamModel.Instance.GetCurrentEntity, null);
		UpdateScoreWindowLength(BattleLinkModel.Instance.GetNewLinkId());
		ScoreWindowFinishTime = ActivityMechaSyncController.Instance.GetScoreWindowEndTime();
		RefreshHeadIconFill();
		SetUiActive(visibility: true);
	}

	private void InitTweenAnims()
	{
		InitTweenAnim(24);
		InitTweenAnim(25);
		InitTweenAnim(26);
		InitTweenAnim(27);
		InitTweenAnim(28);
		InitTweenAnim(29);
		InitTweenAnim(30);
		InitTweenAnim(31);
		InitTweenAnim(32);
		InitTweenAnim(33);
		InitTweenAnim(34);
		InitTweenAnim(37);
	}

	private void OnDebuffTagChanged(int tagId, bool tagExist)
	{
		SetIsInDebuff(tagExist);
	}

	public void OnUpdateScoreWindow(int linkId, long curEntity, long remainingTime)
	{
		UpdateScoreWindowLength(linkId);
		ScoreWindowFinishTime = GetCurrentTime() + (float)remainingTime;
	}

	private void UpdateScoreWindowLength(int linkId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentWindowLinkId != linkId)
		{
			Nullable mechaSyncRateByLinkId = MechaSyncConfig.Instance.GetMechaSyncRateByLinkId(linkId);
			if (!mechaSyncRateByLinkId.HasValue)
			{
				CurrentWindowLinkId = 0;
				ScoreWindowLength = 0;
			}
			else
			{
				CurrentWindowLinkId = linkId;
				MechaSyncRate value = mechaSyncRateByLinkId.Value;
				ScoreWindowLength = value.ScoreWindowMs;
			}
		}
	}

	protected float GetCurrentTime()
	{
		return (float)Time.Instance.FlowTime;
	}

	private void RefreshNiaColor()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		switch (CurrentSyncLevel)
		{
		case 1:
		{
			UUIItem? item3 = GetItem(22);
			if (item3 != null)
			{
				item3.SetColor(FColor.FromHex("A8D8FFFF"));
			}
			UUIItem? item4 = GetItem(23);
			if (item4 != null)
			{
				item4.SetColor(FColor.FromHex("A8D8FFFF"));
			}
			UUINiagara? uiNiagara2 = GetUiNiagara(21);
			if (uiNiagara2 != null)
			{
				Nullable val = null;
				((UUIItem)uiNiagara2).SetChangeColor(false, ref val);
			}
			break;
		}
		case 2:
		{
			UUIItem? item5 = GetItem(22);
			if (item5 != null)
			{
				item5.SetColor(FColor.FromHex("BBA7F2FF"));
			}
			UUIItem? item6 = GetItem(23);
			if (item6 != null)
			{
				item6.SetColor(FColor.FromHex("BBA7F2FF"));
			}
			UUINiagara? uiNiagara3 = GetUiNiagara(21);
			if (uiNiagara3 != null)
			{
				Nullable val = null;
				((UUIItem)uiNiagara3).SetChangeColor(false, ref val);
			}
			break;
		}
		case 3:
		{
			UUIItem? item = GetItem(22);
			if (item != null)
			{
				item.SetColor(FColor.FromHex("F2CC98FF"));
			}
			UUIItem? item2 = GetItem(23);
			if (item2 != null)
			{
				item2.SetColor(FColor.FromHex("F2CC98FF"));
			}
			UUINiagara? uiNiagara = GetUiNiagara(21);
			if (uiNiagara != null)
			{
				Nullable val = null;
				((UUIItem)uiNiagara).SetChangeColor(true, ref val);
			}
			break;
		}
		}
	}

	public void SetControlType(EControlType controlType)
	{
		if (CurrentControlType != controlType)
		{
			CurrentControlType = controlType;
			ResetLockProtectTime();
			RefreshLockState();
			RefreshHighLightTag();
			switch (CurrentControlType)
			{
			case EControlType.None:
				StopTweenAnim(31);
				StopTweenAnim(32);
				break;
			case EControlType.Role:
				StopTweenAnim(31);
				PlayTweenAnim(32);
				break;
			case EControlType.Mecha:
				StopTweenAnim(32);
				PlayTweenAnim(31);
				break;
			}
		}
	}

	public void UpdateRoleScorePercent(float percent, bool isStart = false)
	{
		if (isStart)
		{
			RoleScoreMachine.Init(percent);
		}
		else
		{
			RoleScoreMachine.SetTargetPercent(percent);
		}
		RefreshRoleScorePercent();
	}

	public void RefreshRoleScorePercent()
	{
		if (!IsInBurst)
		{
			float num = ((CurrentSyncLevel == 4) ? 1f : RoleScoreMachine.GetCurPercent());
			UUISliderComponent? slider = GetSlider(15);
			if (slider != null)
			{
				slider.SetValue(num, true);
			}
			RefreshHighLightTag();
			SetRoleFrameHighLight(num >= 1f);
			CheckEnergyFullForGuide(num, ref IsRoleEnergyFull);
		}
	}

	public void UpdateMechaScorePercent(float percent, bool isStart = false)
	{
		if (isStart)
		{
			MechaScoreMachine.Init(percent);
		}
		else
		{
			MechaScoreMachine.SetTargetPercent(percent);
		}
		RefreshMechaScorePercent();
	}

	public void RefreshMechaScorePercent()
	{
		if (!IsInBurst)
		{
			float num = ((CurrentSyncLevel == 4) ? 1f : MechaScoreMachine.GetCurPercent());
			UUISliderComponent? slider = GetSlider(11);
			if (slider != null)
			{
				slider.SetValue(num, true);
			}
			RefreshHighLightTag();
			SetMechaFrameHighLight(num >= 1f);
			CheckEnergyFullForGuide(num, ref IsMechaEnergyFull);
		}
	}

	private void CheckEnergyFullForGuide(float percent, ref bool wasFull)
	{
		bool flag = percent >= 1f;
		bool num = flag && !wasFull;
		wasFull = flag;
		if (num)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "MechaSyncEnergyFull");
		}
	}

	public void OnTick(float delta)
	{
		if (RoleScoreMachine.Update(delta))
		{
			RefreshRoleScorePercent();
		}
		if (MechaScoreMachine.Update(delta))
		{
			RefreshMechaScorePercent();
		}
		TickLockProtectTime(delta);
		RefreshBurstCountDown();
		RefreshHeadIconFill();
	}

	public void SetSyncLevel(int level)
	{
		if (CurrentSyncLevel != level)
		{
			int currentSyncLevel = CurrentSyncLevel;
			CurrentSyncLevel = level;
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(CurrentSyncLevel < 4);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(CurrentSyncLevel == 3);
			}
			RefreshLevelTextures();
			RefreshLockState();
			RefreshNiaColor();
			RefreshRoleScorePercent();
			RefreshMechaScorePercent();
			PlayLevelChangeAnim(currentSyncLevel, CurrentSyncLevel);
		}
	}

	private void RefreshLevelTextures(string? completedPath = null)
	{
		if (MechaSyncDefine.LinkLevelBarMap.TryGetValue(CurrentSyncLevel, out (string, string, string) value))
		{
			SetPreloadedTexture(value.Item1, EChildType.TexFrameL, EChildType.TexFrameR);
			SetPreloadedTexture(value.Item2, EChildType.TexBarL, EChildType.TexBarR);
			SetPreloadedTexture(value.Item3, EChildType.TexFrameLGlow, EChildType.TexFrameRGlow);
		}
		if (MechaSyncDefine.LinkLevelIconMap.TryGetValue(CurrentSyncLevel, out string value2))
		{
			SetPreloadedTexture(value2, EChildType.TexLevelIcon);
		}
		void SetPreloadedTexture(string resourceKey, EChildType childType, EChildType? otherChildType = null)
		{
			if (!string.IsNullOrEmpty(resourceKey))
			{
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceKey);
				if ((completedPath == null || !(resourcePath != completedPath)) && PreloadedTextures.TryGetValue(resourcePath, out UTexture value3) && ((UnrealObject)value3).IsValid())
				{
					UUITexture texture = GetTexture((int)childType);
					if (texture != null && ((UnrealObject)texture).IsValid())
					{
						((UUITextureBase)texture).SetTexture(value3);
					}
					if (otherChildType.HasValue)
					{
						UUITexture texture2 = GetTexture((int)otherChildType.Value);
						if (texture2 != null && ((UnrealObject)texture2).IsValid())
						{
							((UUITextureBase)texture2).SetTexture(value3);
						}
					}
				}
			}
		}
	}

	private void PlayLevelChangeAnim(int oldLevel, int newLevel)
	{
		if (oldLevel < 0)
		{
			return;
		}
		if (oldLevel > newLevel)
		{
			StopTweenAnim(25);
			StopTweenAnim(26);
			PlayTweenAnim(24);
			return;
		}
		if (newLevel == 4)
		{
			StopTweenAnim(24);
			StopTweenAnim(26);
			PlayTweenAnim(25);
			AudioSystem.Instance.PostEvent("play_ui_mechasync_linkbar_relink", (AActor)(object)Global.BaseCharacter, (Nullable)null);
		}
		else
		{
			StopTweenAnim(24);
			StopTweenAnim(25);
			PlayTweenAnim(26);
			AudioSystem.Instance.PostEvent("play_ui_mechasync_linkbar_level", (AActor)(object)Global.BaseCharacter, (Nullable)null);
		}
		SetRoleFrameHighLight(active: true);
		SetMechaFrameHighLight(active: true);
	}

	private void Clear()
	{
		IsRoleEnergyFull = false;
		IsMechaEnergyFull = false;
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.MechaSyncScoreWindowUpdate, (Delegate)new Action<int, long, long>(OnUpdateScoreWindow));
		SetFlashActive(active: false);
		RefreshHighLightTagImpl(add: false);
		DebuffTagTask?.EndTask();
		DebuffTagTask = null;
		LockOnTagTask?.EndTask();
		LockOnTagTask = null;
	}

	protected override void OnBeforeDestroy()
	{
		foreach (int pendingTextureLoadId in PendingTextureLoadIds)
		{
			ResourceSystem.Instance.CancelAsyncLoad(pendingTextureLoadId);
		}
		PendingTextureLoadIds.Clear();
		PreloadedTextures.Clear();
		Clear();
	}

	public void SetData(MechaSyncInGameData data)
	{
		Data = data;
	}

	protected void OnChangeRole(EntityHandle newEntity, EntityHandle? lastEntity)
	{
		WorldEntity? entity = newEntity.Entity;
		if (entity != null && ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha() == true)
		{
			SetControlType(EControlType.Mecha);
			if (LockOnTagTask == null)
			{
				RoleTagComponent component = ((Entity)newEntity.Entity).GetComponent<RoleTagComponent>();
				LockOnTagTask = component.ListenForTagAddOrRemove(LockOnTag, OnLockOnTagChanged);
			}
		}
		else
		{
			SetControlType(EControlType.Role);
		}
	}

	private void OnLockOnTagChanged(int tagId, bool tagExist)
	{
		SetUiActive(!tagExist);
	}

	private void RefreshHeadIconFill()
	{
		float num = ScoreWindowFinishTime - GetCurrentTime();
		UUISprite val = ((!(num > 0f) || ScoreWindowLength <= 0) ? null : (CurrentControlType switch
		{
			EControlType.Role => RoleSprite, 
			EControlType.Mecha => MechaSprite, 
			_ => (UUISprite)null, 
		}));
		UUISprite val2 = val;
		if (FilledHeadIconSprite != val2)
		{
			UUISprite? filledHeadIconSprite = FilledHeadIconSprite;
			if (filledHeadIconSprite != null)
			{
				filledHeadIconSprite.SetFillAmount(0f);
			}
			FilledHeadIconSprite = val2;
		}
		if (val2 != null)
		{
			float fillAmount = num / (float)ScoreWindowLength * 0.9f + 0.1f;
			val2.SetFillAmount(fillAmount);
		}
	}

	private void SetMechaInLock(bool inLock)
	{
		if (IsMechaInLock != inLock)
		{
			IsMechaInLock = inLock;
			if (inLock)
			{
				StopTweenAnim(29);
				PlayTweenAnim(27);
			}
			else
			{
				StopTweenAnim(27);
				PlayTweenAnim(29);
			}
		}
	}

	private void SetRoleInLock(bool inLock)
	{
		if (IsRoleInLock != inLock)
		{
			IsRoleInLock = inLock;
			if (inLock)
			{
				StopTweenAnim(30);
				PlayTweenAnim(28);
			}
			else
			{
				StopTweenAnim(28);
				PlayTweenAnim(30);
			}
		}
	}

	protected void RefreshLockState()
	{
		bool flag = CurrentSyncLevel == 4;
		SetMechaInLock(IsInDebuff && !flag && CurrentControlType == EControlType.Mecha && LockProtectTime <= 0f);
		SetRoleInLock(IsInDebuff && !flag && CurrentControlType == EControlType.Role && LockProtectTime <= 0f);
	}

	public void SetIsInDebuff(bool isInDebuff)
	{
		if (IsInDebuff != isInDebuff)
		{
			IsInDebuff = isInDebuff;
			ClearLockProtectTime();
			RefreshLockState();
		}
	}

	public void StartBurstCountDown()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		IsInBurst = true;
		IsRoleEnergyFull = false;
		IsMechaEnergyFull = false;
		float currentTime = GetCurrentTime();
		MechaSyncInGameData? data = Data;
		float? num;
		if (data == null)
		{
			num = null;
		}
		else
		{
			ref Nullable linkData = ref data.LinkData;
			if (!linkData.HasValue)
			{
				num = null;
			}
			else
			{
				LinkData valueOrDefault = linkData.GetValueOrDefault();
				num = valueOrDefault.BrustDuration;
			}
		}
		float? num2 = num;
		float valueOrDefault2 = num2.GetValueOrDefault();
		BurstDuration = valueOrDefault2 * 1000f;
		BurstEndTime = valueOrDefault2 * 1000f + currentTime;
		RefreshBurstCountDown();
	}

	public void StopBurstCountDown()
	{
		if (IsInBurst)
		{
			IsInBurst = false;
			BurstEndTime = -1f;
			RefreshBurstCountDown();
			SetFlashActive(active: false);
			RefreshMechaScorePercent();
			RefreshRoleScorePercent();
		}
	}

	public void RefreshBurstCountDown()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInBurst)
		{
			return;
		}
		float currentTime = GetCurrentTime();
		float num = BurstEndTime - currentTime;
		MechaSyncInGameData? data = Data;
		float? num2;
		if (data == null)
		{
			num2 = null;
		}
		else
		{
			ref Nullable linkData = ref data.LinkData;
			if (!linkData.HasValue)
			{
				num2 = null;
			}
			else
			{
				LinkData valueOrDefault = linkData.GetValueOrDefault();
				num2 = valueOrDefault.BrustDuration;
			}
		}
		float? num3 = num2;
		float valueOrDefault2 = num3.GetValueOrDefault();
		float num4 = 0f;
		if (valueOrDefault2 > 0f)
		{
			num4 = num / valueOrDefault2 / 1000f;
		}
		UUISliderComponent? slider = GetSlider(11);
		if (slider != null)
		{
			slider.SetValue(num4, true);
		}
		UUISliderComponent? slider2 = GetSlider(15);
		if (slider2 != null)
		{
			slider2.SetValue(num4, true);
		}
		SetFlashActive(num4 < StartFlashClamp);
	}

	protected void RefreshHighLightTag()
	{
		if (CurrentSyncLevel == 4)
		{
			RefreshHighLightTagImpl(add: false);
			return;
		}
		if (CurrentControlType == EControlType.Role)
		{
			RefreshHighLightTagImpl(RoleScoreMachine.GetCurPercent() >= 1f);
		}
		if (CurrentControlType == EControlType.Mecha)
		{
			RefreshHighLightTagImpl(MechaScoreMachine.GetCurPercent() >= 1f);
		}
	}

	protected void RefreshHighLightTagImpl(bool add)
	{
		if (HasAddHighLightTag != add && TagComp != null)
		{
			if (add)
			{
				TagComp?.AddTag(HighLightTag);
			}
			else
			{
				TagComp?.RemoveTag(HighLightTag);
			}
			HasAddHighLightTag = add;
		}
	}

	protected void ResetLockProtectTime()
	{
		LockProtectTime = 1500f;
		RefreshLockState();
	}

	protected void ClearLockProtectTime()
	{
		LockProtectTime = -1f;
		RefreshLockState();
	}

	protected void TickLockProtectTime(float delta)
	{
		if (!(LockProtectTime <= 0f))
		{
			LockProtectTime -= delta;
			if (LockProtectTime <= 0f)
			{
				RefreshLockState();
			}
		}
	}

	protected void SetRoleFrameHighLight(bool active, bool force = false)
	{
		if (active == IsRFrameLight && !force)
		{
			return;
		}
		IsRFrameLight = active;
		if (active)
		{
			PlayTweenAnim(34);
			if (IsLFrameLight)
			{
				PlayTweenAnim(33);
			}
		}
	}

	protected void SetMechaFrameHighLight(bool active, bool force = false)
	{
		if (active == IsLFrameLight && !force)
		{
			return;
		}
		IsLFrameLight = active;
		if (active)
		{
			PlayTweenAnim(33);
			if (IsRFrameLight)
			{
				PlayTweenAnim(34);
			}
		}
	}

	protected void SetFlashActive(bool active)
	{
		if (IsInFlash == active)
		{
			return;
		}
		IsInFlash = active;
		if (active)
		{
			PlayTweenAnim(37);
			return;
		}
		StopTweenAnim(37);
		UUIItem? item = GetItem(38);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}

	protected void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer?.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer?.StopTweenAnim(componentType);
	}

	protected virtual void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear();
	}

	protected void SetTweenTimeScale(int componentType, float timeScale)
	{
		TweenAnimPlayer?.SetTweenTimeScale(componentType, timeScale);
	}
}
