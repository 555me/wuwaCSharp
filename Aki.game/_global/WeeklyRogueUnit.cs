using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GenericPrompt;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeeklyRogueUnit : HudUnitBase
{
	private enum EChildType
	{
		BarTex,
		PointItem,
		IconTex,
		DescText,
		ContentItem,
		AniWarn,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueUnit CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.LevelSequencePlayer.StopCurrentSequence();
					CS_0024_003C_003E8__locals9.LevelSequencePlayer.PlaySequencePurely("Close");
					CS_0024_003C_003E8__locals9.DestroyPromise();
					CS_0024_003C_003E8__locals9.DestroyTimer();
					CS_0024_003C_003E8__locals9.Promise = new CustomPromise();
					CS_0024_003C_003E8__locals9.Timer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
					{
						CS_0024_003C_003E8__locals9.Timer = null;
						CS_0024_003C_003E8__locals9.DestroyPromise();
					}), 550f, (Stat)null, (string)null, true, 1f);
					UniTask promise = CS_0024_003C_003E8__locals9.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__27>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeeklyRogueUnit _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeeklyRogueUnit weeklyRogueUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = weeklyRogueUnit.GetItem(6);
					weeklyRogueUnit.KeyItemPc = new CombineKeyItem();
					UniTask val2 = weeklyRogueUnit.KeyItemPc.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				val.GetResult();
				weeklyRogueUnit.KeyItemPc.SetUiActive(visibility: false);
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

	private const float CLOSE_ANIM_TIME = 550f;

	private LevelSequencePlayer? LevelSequencePlayer;

	private CombineKeyItem? KeyItemPc;

	private UUITexture? BarTex;

	private UUIItem? PointItem;

	private FRotator PointRotator;

	private CharacterBuffComponent? BuffComponent;

	private long BuffId;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private int ArtifactId;

	private Nullable ArtifactConfig;

	private Nullable TriggerConfig;

	private int LoadIconId = -1;

	private CustomPromise? Promise;

	private TimerHandle? Timer;

	private bool IsPlayWarnAnim;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((6, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		InitTweenAnim(5);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		ArtifactId = WeeklyRogueModel.Instance.GetArtifactBuffId();
		if (ArtifactId != 0)
		{
			ArtifactConfig = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(ArtifactId);
		}
		Nullable cycleConfig = WeeklyRogueModel.Instance.ActivityData.GetCycleConfig();
		if (cycleConfig.HasValue)
		{
			RogueWeeklyCycle value = cycleConfig.Value;
			long? battleBuffIdMap = value.GetBattleBuffIdMap(ArtifactId);
			if (battleBuffIdMap == 0 || !battleBuffIdMap.HasValue)
			{
				value = cycleConfig.Value;
				battleBuffIdMap = value.GetBattleBuffIdMap(0);
			}
			BuffId = battleBuffIdMap.GetValueOrDefault();
		}
		BarTex = GetTexture(0);
		PointItem = GetItem(1);
		PointRotator = new FRotator(0f, 0f, 0f);
		if (!Info.Instance.IsInTouch())
		{
			KeyItemPc?.SetUiActive(visibility: true);
		}
		RefreshIcon();
	}

	private void RefreshIcon()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture iconTexture = GetTexture(2);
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
			}), 103, MemoryTag);
		}
		else
		{
			Log.Instance.Error((ELogModule)265, (ELogAuthor)17, "神器图标路径为空", new ReadOnlySpan<(string, object)>(("神器Id", (object)ArtifactId)));
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnBattleUiCurRoleDataChanged);
		RefreshRoleData();
		LevelSequencePlayer.PlaySequencePurely("Start");
		RefreshTriggerConfig();
		ref Nullable triggerConfig = ref TriggerConfig;
		object obj;
		RogueWeeklyBuffPool valueOrDefault;
		if (!triggerConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = triggerConfig.GetValueOrDefault();
			obj = valueOrDefault.BuffTriggerActionName;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			KeyItemPc?.RefreshAction(text);
			KeyItemPc?.SetUiActive(visibility: true);
		}
		else
		{
			KeyItemPc?.SetUiActive(visibility: false);
		}
		ref Nullable triggerConfig2 = ref TriggerConfig;
		int? num;
		if (!triggerConfig2.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = triggerConfig2.GetValueOrDefault();
			num = valueOrDefault.BuffTriggerTagId;
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			Log.Instance.Error((ELogModule)265, (ELogAuthor)17, "神器触发tag为空", new ReadOnlySpan<(string, object)>(("神器Id", (object)ArtifactId)));
			return;
		}
		Nullable rogueWeekTagConfig = WeeklyRogueConfig.Instance.GetRogueWeekTagConfig(num2.Value);
		if (!rogueWeekTagConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)265, (ELogAuthor)17, "神器触发tag缺少配置", new ReadOnlySpan<(string, object)>(("BuffTriggerTagId", (object)num2)));
			return;
		}
		RogueWeekTag value = rogueWeekTagConfig.Value;
		string name = value.Name;
		UUIText text2 = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text2, name);
		string text3 = ConfigMultiTextLang.GetLocalTextNew(name, (string)null) ?? name;
		GenericPromptController.Instance.ShowPromptByCode("WeeklyRogueUseArtifact", text3);
	}

	private void RefreshRoleData()
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null)
		{
			BuffComponent = curRoleData.BuffComponent;
		}
	}

	private void OnBattleUiCurRoleDataChanged(int newEntityId, int oldEntityId)
	{
		RefreshRoleData();
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChanged, OnBattleUiCurRoleDataChanged);
	}

	protected override void OnBeforeDestroy()
	{
		StopTweenAnim(5);
		base.OnBeforeDestroy();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		if (LoadIconId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadIconId);
			LoadIconId = -1;
		}
		DestroyPromise();
		DestroyTimer();
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__27))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyPromise()
	{
		if (Promise != null)
		{
			Promise.SetResult();
			Promise = null;
		}
	}

	private void DestroyTimer()
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
	}

	private void RefreshTriggerConfig()
	{
		List<int> buffIdListByType = WeeklyRogueModel.Instance.GetBuffIdListByType(EWeeklyRogueBuffType.Modifier);
		if (buffIdListByType.Count > 0)
		{
			TriggerConfig = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(buffIdListByType[0]);
		}
		else
		{
			TriggerConfig = ArtifactConfig;
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (IsShowOrShowing)
		{
			if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
			{
				Buff = BuffComponent?.GetBuffById(BuffId);
				BuffHandle = Buff?.Handle ?? 0;
			}
			if (Buff != null)
			{
				float remainDuration = Buff.GetRemainDuration();
				SetProgress(remainDuration / Buff.Duration);
				PlayWarnAnim(remainDuration < 1f);
			}
			else
			{
				SetProgress(0f);
			}
		}
	}

	private void SetProgress(float progress)
	{
		PointRotator.Yaw = progress * -360f;
		UUIItem? pointItem = PointItem;
		if (pointItem != null)
		{
			pointItem.SetUIRelativeRotation(ref PointRotator);
		}
		UUITexture? barTex = BarTex;
		if (barTex != null)
		{
			barTex.SetFillAmount(progress);
		}
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim == bPlay)
		{
			return;
		}
		IsPlayWarnAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(5);
			return;
		}
		StopTweenAnim(5);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}
}
