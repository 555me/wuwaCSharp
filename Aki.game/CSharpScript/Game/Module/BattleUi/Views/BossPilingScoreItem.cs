using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BossPilingScoreItem : BaseScoreItem
{
	private enum EChildType
	{
		SprProgress,
		SprProgressLight,
		TextureWhite,
		SprScoreIcon,
		ValueText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadResource_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public ULGUISpriteData_BaseObject?[] spriteDataList;

		public int index;

		private ULGUISpriteData_BaseObject?[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private Awaiter<ULGUISpriteData_BaseObject?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<ULGUISpriteData_BaseObject> val;
				if (num != 0)
				{
					UniTaskCompletionSource<ULGUISpriteData_BaseObject?> promise = new UniTaskCompletionSource<ULGUISpriteData_BaseObject>();
					LguiSpriteManager.Instance.LoadAsync(path, (ULGUISpriteData_BaseObject? spriteData) =>
					{
						promise.TrySetResult(spriteData);
					}, 103);
					_003C_003E7__wrap1 = spriteDataList;
					_003C_003E7__wrap2 = index;
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ULGUISpriteData_BaseObject>, _003CLoadResource_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				ULGUISpriteData_BaseObject result = val.GetResult();
				_003C_003E7__wrap1[_003C_003E7__wrap2] = result;
				_003C_003E7__wrap1 = null;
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
	private struct _003COnCreateAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingScoreItem bossPilingScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < scoreSpritePathList.Length; i++)
					{
						list.Add(bossPilingScoreItem.LoadResource(scoreSpritePathList[i], i, bossPilingScoreItem.BarSpriteDataList));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__19>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHideAsyncImplementImplement_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingScoreItem bossPilingScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = bossPilingScoreItem.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__24>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnShowAsyncImplementImplement_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingScoreItem bossPilingScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = bossPilingScoreItem.LevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__23>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly string[] scoreSpritePathList = new string[5] { "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/BossPiling/Game/SP_BossPilingGameScoreBGrey.SP_BossPilingGameScoreBGrey", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/BossPiling/Game/SP_BossPilingGameScoreB.SP_BossPilingGameScoreB", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/BossPiling/Game/SP_BossPilingGameScoreA.SP_BossPilingGameScoreA", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/BossPiling/Game/SP_BossPilingGameScoreS.SP_BossPilingGameScoreS", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/BossPiling/Game/SP_BossPilingGameScoreSS.SP_BossPilingGameScoreSS" };

	private float CurScoreValue = -1f;

	private int CurScoreGroupId = -1;

	private Nullable LastScoreLevelConfig;

	private Nullable NextScoreLevelConfig;

	private readonly List<float> ScorePhaseValues = new List<float>();

	private float ScoreMaxValue;

	private int ScoreMaxLevel;

	private RogueScoreMachine InstScoreMachine = new RogueScoreMachine();

	private UUISprite BarSprite;

	private UUISprite BarBgSprite;

	private UUITexture BarWhite;

	private UUISprite IconSprite;

	private UUIText ValueText;

	private readonly ULGUISpriteData_BaseObject?[] BarSpriteDataList = new ULGUISpriteData_BaseObject[scoreSpritePathList.Length];

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsPlayingMaxLevel;

	private TimerHandle? TimeoutHd;

	private static readonly FName P1Name = new FName("MainTexRotate");

	private static readonly FName P2Name = new FName("MaskAngle");

	private FLinearColor P1Color = new FLinearColor(0.5f, 0.5f, 0.5f, 1f);

	private float LastMaskValue = -1f;

	private IReadOnlyList<BattleScoreLevelConf>? ScoreLevelConfigList;

	private Nullable ScoreLevelConfigMax;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__19))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadResource_003Ed__20))]
	private UniTask LoadResource(string path, int index, ULGUISpriteData_BaseObject?[] spriteDataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadResource_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.path = path;
		obj.index = index;
		obj.spriteDataList = spriteDataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadResource_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		BarSprite = GetSprite(0);
		BarBgSprite = GetSprite(1);
		BarWhite = GetTexture(2);
		IconSprite = GetSprite(3);
		ValueText = GetText(4);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		SetPercent(0f);
		InstScoreMachine.SetUpdateCallback(OnUpdateScore, PlayUpAnim);
		InitScore();
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		RemoveEvent();
		RemoveTimer();
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__23))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__24))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private (int, int) GetValidScoreId()
	{
		int key2;
		foreach (KeyValuePair<int, int> item in BattleScoreModel.Instance.GetScoreMap())
		{
			item.Deconstruct(out var key, out key2);
			int num = key;
			int num2 = key2;
			if (num2 > 0 && IsValidScore(num))
			{
				return (num, num2);
			}
		}
		foreach (KeyValuePair<int, bool> item2 in BattleScoreModel.Instance.GetScoreEnableMap())
		{
			item2.Deconstruct(out key2, out var value);
			int num3 = key2;
			if (value && IsValidScore(num3))
			{
				return (num3, 0);
			}
		}
		return (0, 0);
	}

	private void InitScore()
	{
		var (num, score) = GetValidScoreId();
		if (num != 0)
		{
			OnBattleScoreChanged(num, score);
		}
		if (num == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(ValueText, "BossPilingActivity_Dungeon20", new _003C_003Ez__ReadOnlySingleElementList<object>("0"));
			return;
		}
		if (GameModeModel.Instance.Loading)
		{
			ShowScoreOnWorldDone();
			return;
		}
		ShowScore();
		OnTick(0f);
	}

	private void RemoveTimer()
	{
		if (TimeoutHd != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeoutHd);
			TimeoutHd = null;
		}
	}

	private void ShowScoreOnWorldDone()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		TimeoutHd = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			RemoveTimer();
			OnWorldDoneAndCloseLoading();
		}), 5000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnWorldDoneAndCloseLoading()
	{
		RemoveEvent();
		RemoveTimer();
		if (GetValidScoreId().Item1 != 0 && !RootItem.IsUIActiveSelf())
		{
			ShowScore();
			OnTick(0f);
		}
	}

	private void RemoveEvent()
	{
		if (EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, OnWorldDoneAndCloseLoading))
		{
			EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		}
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		if (IsHideOrHiding)
		{
			ShowScore();
		}
		UpdateScoreConfig(scoreId, score);
		if (NextScoreLevelConfig.HasValue)
		{
			UpdateScoreValue(score, NextScoreLevelConfig);
			SetUiActive(visibility: true);
		}
	}

	private void UpdateScoreValue(float score, Nullable scoreLevelConfig)
	{
		InstScoreMachine.UpdateTargetScore(score, scoreLevelConfig);
		if (IsMaxScore(score))
		{
			LguiUtil.Instance.SetLocalTextNew(ValueText, "BossPilingActivity_Dungeon20", new _003C_003Ez__ReadOnlySingleElementList<object>(score));
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(ValueText, "BossPilingActivity_Dungeon19", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			score,
			GetNextPhaseScore(scoreLevelConfig)
		}));
	}

	private bool IsMaxScore(float score)
	{
		return score >= ScoreMaxValue;
	}

	private float GetNextPhaseScore(Nullable lvCfg)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (lvCfg.HasValue)
		{
			BattleScoreLevelConf value = lvCfg.Value;
			if (value.Level > 0)
			{
				value = lvCfg.Value;
				if (value.Level - 1 < ScorePhaseValues.Count)
				{
					List<float> scorePhaseValues = ScorePhaseValues;
					value = lvCfg.Value;
					return scorePhaseValues[value.Level - 1];
				}
			}
		}
		return 0f;
	}

	private void OnUpdateScore(float value, Nullable scoreCfg)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (CurScoreValue == value)
		{
			return;
		}
		CurScoreValue = value;
		ref Nullable lastScoreLevelConfig = ref LastScoreLevelConfig;
		int? num;
		BattleScoreLevelConf val;
		if (!lastScoreLevelConfig.HasValue)
		{
			num = null;
		}
		else
		{
			val = lastScoreLevelConfig.GetValueOrDefault();
			num = val.Id;
		}
		int? num2 = num;
		int? num3;
		if (!scoreCfg.HasValue)
		{
			num3 = null;
		}
		else
		{
			val = scoreCfg.GetValueOrDefault();
			num3 = val.Id;
		}
		if (num2 != num3 && scoreCfg.HasValue && LastScoreLevelConfig.HasValue)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("GradeChange");
			val = scoreCfg.Value;
			if (val.Level == ScoreMaxLevel)
			{
				IsPlayingMaxLevel = true;
				LevelSequencePlayer?.PlayLevelSequenceByName("SS_In");
			}
			else if (IsPlayingMaxLevel)
			{
				IsPlayingMaxLevel = false;
				LevelSequencePlayer?.PlayLevelSequenceByName("SS_Out");
			}
			LastScoreLevelConfig = scoreCfg;
		}
		if (IsMaxScore(value))
		{
			SetPercent(1f);
		}
		else if (scoreCfg.HasValue)
		{
			val = scoreCfg.Value;
			int num4 = val.LowerUpperLimits(0);
			val = scoreCfg.Value;
			int num5 = val.LowerUpperLimits(1);
			float percent;
			if (num5 == num4)
			{
				percent = 1f;
			}
			else
			{
				percent = (value - (float)num4) / (float)(num5 - num4);
				percent = Math.Min(percent, 1f);
			}
			SetPercent(percent);
		}
	}

	private void SetLevelSprite(int level)
	{
		ULGUISpriteData_BaseObject val = BarSpriteDataList[level - 1];
		if (val != null && ((UnrealObject)val).IsValid())
		{
			((UUISpriteBase)IconSprite).SetSprite(val, true);
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (eventName == "Sequence_Grade_Change" && NextScoreLevelConfig.HasValue)
		{
			BattleScoreLevelConf value = NextScoreLevelConfig.Value;
			SetLevelSprite(value.Level);
		}
	}

	private void PlayUpAnim()
	{
	}

	private void SetPercent(float percent)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		BarSprite.SetFillAmount(percent);
		BarBgSprite.SetFillAmount(percent);
		P1Color.A = MathUtils.Instance.Lerp(0.25f, -0.75f, percent);
		((UUIBatchGeometryRenderable)BarWhite).SetCustomMaterialVectorParameter(P1Name, P1Color);
		float num = ((percent > 0.5f) ? 0.5f : 0f);
		if (num != LastMaskValue)
		{
			((UUIBatchGeometryRenderable)BarWhite).SetCustomMaterialScalarParameter(P2Name, num);
			LastMaskValue = num;
		}
	}

	public override void OnTick(float delta)
	{
		InstScoreMachine.Tick(delta);
	}

	public override bool IsValidScore(int scoreId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId);
		if (scoreConfig.HasValue)
		{
			BattleScoreConf value = scoreConfig.Value;
			if (value.Type == 10)
			{
				return true;
			}
		}
		return false;
	}

	public override void ShowScore()
	{
		base.ShowScore();
		SetLevelSprite(1);
		SetPercent(0f);
		Show();
	}

	public override void HideScore()
	{
		base.HideScore();
		ResetScore();
		InstScoreMachine?.ResetScore();
		Hide();
	}

	public override void OnShowFirstTime()
	{
		if (IsScoreEnable && CurScoreValue > 0f)
		{
			ShowScore();
		}
	}

	private void UpdateScoreConfig(int scoreId, float score)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId);
		if (!scoreConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "BossPilingScoreItem 没有找到分数配置", new ReadOnlySpan<(string, object)>(("scoreId", (object)scoreId)));
			return;
		}
		BattleScoreConf value = scoreConfig.Value;
		int levelGroupId = value.LevelGroupId;
		BattleScoreLevelConf value2;
		if (CurScoreGroupId != levelGroupId)
		{
			CurScoreGroupId = levelGroupId;
			IReadOnlyList<BattleScoreLevelConf> battleScoreActionConfigByGroupId = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(levelGroupId);
			if (battleScoreActionConfigByGroupId == null || battleScoreActionConfigByGroupId.Count == 0)
			{
				return;
			}
			ScoreLevelConfigList = battleScoreActionConfigByGroupId;
			Nullable scoreLevelConfigMax = null;
			ScorePhaseValues.Clear();
			foreach (BattleScoreLevelConf item in battleScoreActionConfigByGroupId)
			{
				BattleScoreLevelConf current = item;
				ScorePhaseValues.Add(current.LowerUpperLimits(1));
				if (scoreLevelConfigMax.HasValue)
				{
					value2 = scoreLevelConfigMax.Value;
					if (value2.LowerUpperLimits(0) >= current.LowerUpperLimits(0))
					{
						continue;
					}
				}
				scoreLevelConfigMax = current;
			}
			ScorePhaseValues.Sort((float a, float b) => a.CompareTo(b));
			ScoreLevelConfigMax = scoreLevelConfigMax;
			if (scoreLevelConfigMax.HasValue)
			{
				value2 = scoreLevelConfigMax.Value;
				ScoreMaxValue = value2.LowerUpperLimits(0);
				value2 = scoreLevelConfigMax.Value;
				ScoreMaxLevel = value2.Level;
			}
		}
		if (ScoreLevelConfigList == null || ScoreLevelConfigList.Count <= 0)
		{
			return;
		}
		foreach (BattleScoreLevelConf scoreLevelConfig in ScoreLevelConfigList)
		{
			BattleScoreLevelConf current2 = scoreLevelConfig;
			if (score >= (float)current2.LowerUpperLimits(0) && score < (float)current2.LowerUpperLimits(1))
			{
				NextScoreLevelConfig = current2;
				break;
			}
		}
		if (ScoreLevelConfigMax.HasValue)
		{
			value2 = ScoreLevelConfigMax.Value;
			if (score >= (float)value2.LowerUpperLimits(1))
			{
				NextScoreLevelConfig = ScoreLevelConfigMax;
			}
		}
	}

	private void ResetScore()
	{
		CurScoreValue = -1f;
		CurScoreGroupId = -1;
		NextScoreLevelConfig = null;
		LastScoreLevelConfig = null;
	}

	public BossPilingScoreItem()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
	}

	static BossPilingScoreItem()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
	}
}
