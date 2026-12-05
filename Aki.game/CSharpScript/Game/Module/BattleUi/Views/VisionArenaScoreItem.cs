using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class VisionArenaScoreItem : BaseScoreItem
{
	private enum EChildType
	{
		WaveNiagara,
		NowSprite,
		TextureBg,
		ProgressNiagara,
		BurstNiagara,
		BurstAnimationActor,
		NextSprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CHideScore_003Eg__HideAfterAnimation_007C18_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionArenaScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionArenaScoreItem visionArenaScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (visionArenaScoreItem.LevelSequencePlayer == null)
					{
						goto IL_0090;
					}
					UniTask val = visionArenaScoreItem.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CHideScore_003Eg__HideAfterAnimation_007C18_0_003Ed>(ref val2, ref this);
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
				goto IL_0090;
				IL_0090:
				if (!visionArenaScoreItem.IsScoreEnable)
				{
					visionArenaScoreItem.Hide();
				}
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
	private struct _003CLoadNiagara_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public VisionArenaScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					string path = this.path;
					VisionArenaScoreItem visionArenaScoreItem = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string _) =>
					{
						if (path == "/Game/Aki/Effect/UI/Niagaras/Shengyuan/NI_Fx_LGUI_SoundRing.NI_Fx_LGUI_SoundRing")
						{
							visionArenaScoreItem.WaveNiagara = niagara;
						}
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNiagara_003Ed__14>(ref val, ref this);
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
	private struct _003COnCreateAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionArenaScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionArenaScoreItem visionArenaScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visionArenaScoreItem.LoadNiagara("/Game/Aki/Effect/UI/Niagaras/Shengyuan/NI_Fx_LGUI_SoundRing.NI_Fx_LGUI_SoundRing");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__10>(ref val2, ref this);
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

	private const string WAVE_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/Shengyuan/NI_Fx_LGUI_SoundRing.NI_Fx_LGUI_SoundRing";

	private LevelSequencePlayer? LevelSequencePlayer;

	private UNiagaraSystem? WaveNiagara;

	private UUINiagara? WaveUiNiagara;

	private IReadOnlyList<BattleScoreLevelConf>? ScoreLevelConfigList;

	private Nullable CurrentLevelConfig;

	private bool IsDirty;

	private int CurrentLevel;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUINiagara));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__10))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAnimationClose(string sequenceName)
	{
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnAnimationClose);
		WaveUiNiagara = GetUiNiagara(0);
		if (WaveNiagara != null)
		{
			UUINiagara? waveUiNiagara = WaveUiNiagara;
			if (waveUiNiagara != null)
			{
				waveUiNiagara.SetNiagaraSystem(WaveNiagara);
			}
		}
		bool flag = false;
		foreach (var (scoreId, num3) in BattleScoreModel.Instance.GetScoreMap())
		{
			if (num3 >= 0 && IsValidScore(scoreId))
			{
				OnBattleScoreChanged(scoreId, num3);
				flag = true;
			}
		}
		if (!flag)
		{
			int scoreId2 = (int)OpenParam;
			OnBattleScoreChanged(scoreId2, 0);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CLoadNiagara_003Ed__14))]
	private UniTask LoadNiagara(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNiagara_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNiagara_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (IsHideOrHiding)
		{
			ShowScore();
		}
		if (ScoreLevelConfigList == null)
		{
			Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true);
			if (!scoreConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)35, "VisionArenaScoreItem 没有找到分数配置", new ReadOnlySpan<(string, object)>(("scoreId", (object)scoreId)));
				return;
			}
			BattleScoreConfig instance = BattleScoreConfig.Instance;
			BattleScoreConf value = scoreConfig.Value;
			ScoreLevelConfigList = instance.GetBattleScoreActionConfigByGroupId(value.LevelGroupId);
		}
		UpdateCurrentLevel(score);
		if (CurrentLevelConfig.HasValue)
		{
			BattleScoreLevelConf value2 = CurrentLevelConfig.Value;
			if (value2.LowerUpperLimits(1) > 0)
			{
				UUINiagara? uiNiagara = GetUiNiagara(3);
				if (uiNiagara != null)
				{
					uiNiagara.SetNiagaraVarFloat("Dissolve", (float)(score - value2.LowerUpperLimits(0)) / (float)(value2.LowerUpperLimits(1) - value2.LowerUpperLimits(0)));
				}
			}
		}
		if (IsDirty)
		{
			UpdateSpine();
			UpdateWaveEffect();
			IsDirty = false;
		}
	}

	public override bool IsValidScore(int scoreId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true);
		if (scoreConfig.HasValue)
		{
			BattleScoreConf value = scoreConfig.Value;
			if (value.Type == 8)
			{
				return true;
			}
		}
		return false;
	}

	public override void ShowScore()
	{
		base.ShowScore();
		Show();
		UUINiagara? waveUiNiagara = WaveUiNiagara;
		if (waveUiNiagara != null)
		{
			((UUIItem)waveUiNiagara).SetUIActive(true);
		}
		UUINiagara? waveUiNiagara2 = WaveUiNiagara;
		if (waveUiNiagara2 != null)
		{
			waveUiNiagara2.ActivateSystem(true);
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlaySequencePurely("Start");
	}

	public override void HideScore()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		base.HideScore();
		UUINiagara? waveUiNiagara = WaveUiNiagara;
		if (waveUiNiagara != null)
		{
			((UUIItem)waveUiNiagara).SetUIActive(false);
		}
		LevelSequencePlayer?.StopCurrentSequence();
		UniTaskExtensions.Forget(HideAfterAnimation());
		[AsyncStateMachine(typeof(_003C_003CHideScore_003Eg__HideAfterAnimation_007C18_0_003Ed))]
		UniTask HideAfterAnimation()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CHideScore_003Eg__HideAfterAnimation_007C18_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CHideScore_003Eg__HideAfterAnimation_007C18_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void UpdateCurrentLevel(int score)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (ScoreLevelConfigList == null)
		{
			return;
		}
		foreach (BattleScoreLevelConf scoreLevelConfig in ScoreLevelConfigList)
		{
			BattleScoreLevelConf current = scoreLevelConfig;
			if (score >= current.LowerUpperLimits(0) && score < current.LowerUpperLimits(1) && CurrentLevel != current.Level)
			{
				CurrentLevel = current.Level;
				CurrentLevelConfig = current;
				IsDirty = true;
			}
		}
	}

	private void UpdateSpine()
	{
		LevelSequencePlayer?.StopCurrentSequence();
		switch (CurrentLevel)
		{
		case 1:
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("VisionArenaScoreIte_Idle");
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false, null, (bool _) =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				AActor owner = ((UActorComponent)GetSprite(1)).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteAnimator.StaticClass())) : null);
				((UUISpriteAnimator)((obj is UUISpriteAnimator) ? obj : null)).ResetSpriteImporter();
				LevelSequencePlayer?.PlayLevelSequenceByName("Switch2to1");
				LevelSequencePlayer?.PlayLevelSequenceByName("Loop1");
			});
			break;
		}
		case 2:
		{
			string resourcePath4 = UiResourceConfig.Instance.GetResourcePath("VisionArenaScoreIte_B");
			SetSpriteByPath(resourcePath4, GetSprite(6), setSize: false, null, (bool _) =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				AActor owner = ((UActorComponent)GetSprite(6)).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteAnimator.StaticClass())) : null);
				((UUISpriteAnimator)((obj is UUISpriteAnimator) ? obj : null)).ResetSpriteImporter();
				LevelSequencePlayer?.PlayLevelSequenceByName("Switch1to2");
				LevelSequencePlayer?.PlayLevelSequenceByName("Loop2");
			});
			break;
		}
		case 3:
		{
			string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("VisionArenaScoreIte_A");
			SetSpriteByPath(resourcePath3, GetSprite(1), setSize: false, null, (bool _) =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				AActor owner = ((UActorComponent)GetSprite(1)).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteAnimator.StaticClass())) : null);
				((UUISpriteAnimator)((obj is UUISpriteAnimator) ? obj : null)).ResetSpriteImporter();
				LevelSequencePlayer?.PlayLevelSequenceByName("Switch2to1");
				LevelSequencePlayer?.PlayLevelSequenceByName("Loop1");
			});
			break;
		}
		case 4:
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("VisionArenaScoreIte_S");
			SetSpriteByPath(resourcePath2, GetSprite(6), setSize: false, null, (bool _) =>
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				AActor owner = ((UActorComponent)GetSprite(6)).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteAnimator.StaticClass())) : null);
				((UUISpriteAnimator)((obj is UUISpriteAnimator) ? obj : null)).ResetSpriteImporter();
				LevelSequencePlayer?.PlayLevelSequenceByName("Switch1to2");
				LevelSequencePlayer?.PlayLevelSequenceByName("Loop2");
			});
			break;
		}
		default:
			LevelSequencePlayer?.PlayLevelSequenceByName("Loop1");
			break;
		}
		string resourcePath5 = UiResourceConfig.Instance.GetResourcePath($"VisionArena_ScoreItem_Bg_{CurrentLevel}");
		if (!string.IsNullOrEmpty(resourcePath5))
		{
			SetTextureShowUntilLoaded(resourcePath5, GetTexture(2));
		}
	}

	private void UpdateWaveEffect()
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = CurrentLevel > 1;
		UUINiagara uiNiagara = GetUiNiagara(3);
		UUINiagara uiNiagara2 = GetUiNiagara(0);
		if (uiNiagara2 != null)
		{
			((UUIItem)uiNiagara2).SetUIActive(uIActive);
		}
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(uIActive);
		}
		string text = null;
		switch (CurrentLevel)
		{
		case 1:
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(false);
			}
			break;
		case 2:
			text = ConfigCommonParamById.GetStringConfig("VisionArenaScoreEffectConfigB");
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(true);
			}
			break;
		case 3:
			text = ConfigCommonParamById.GetStringConfig("VisionArenaScoreEffectConfigA");
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(true);
			}
			break;
		case 4:
			text = ConfigCommonParamById.GetStringConfig("VisionArenaScoreEffectConfigS");
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(true);
			}
			break;
		}
		if (text == null)
		{
			return;
		}
		try
		{
			foreach (JsonProperty item3 in JsonDocument.Parse(text).RootElement.EnumerateObject())
			{
				switch (item3.Name)
				{
				case "Wave":
					Func(uiNiagara2, item3.Value);
					break;
				case "Progress":
					Func(uiNiagara, item3.Value);
					break;
				case "Burst":
				{
					UUINiagara uiNiagara3 = GetUiNiagara(4);
					if (uiNiagara3 != null)
					{
						((UUIItem)uiNiagara3).SetUIActive(true);
						Func(uiNiagara3, item3.Value);
					}
					UUIItem? item = GetItem(5);
					object obj;
					if (item == null)
					{
						obj = null;
					}
					else
					{
						AActor owner = ((UActorComponent)item).GetOwner();
						obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
					}
					ULGUIPlayTweenComponent val = (ULGUIPlayTweenComponent)((obj is ULGUIPlayTweenComponent) ? obj : null);
					if (val != null)
					{
						val.Play();
					}
					break;
				}
				}
			}
		}
		catch (Exception item2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("config", text);
			buffer[1] = ("error", item2);
			instance.Error((ELogModule)35, (ELogAuthor)35, "VisionArenaScoreItem 解析配置失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		static void Func(UUINiagara? niagara, in JsonElement configData)
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			if (configData.ValueKind == JsonValueKind.Null)
			{
				return;
			}
			foreach (JsonProperty item4 in configData.EnumerateObject())
			{
				if (item4.Value.ValueKind != JsonValueKind.Null)
				{
					if (item4.Name.Contains("Color"))
					{
						if (niagara != null)
						{
							string name = item4.Name;
							FColor val2 = FColor.FromHex(item4.Value.GetString());
							niagara.SetNiagaraVarLinearColor(name, new FLinearColor(ref val2));
						}
					}
					else if (niagara != null)
					{
						niagara.SetNiagaraVarFloat(item4.Name, float.Parse(item4.Value.GetString()));
					}
				}
			}
		}
	}
}
