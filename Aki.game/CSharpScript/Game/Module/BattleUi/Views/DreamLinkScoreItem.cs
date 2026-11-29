using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class DreamLinkScoreItem : BaseScoreItem
{
	private enum EChildType
	{
		ScoreBarA,
		ScoreBarB,
		ScoreBarC,
		ScoreBarD,
		PointItem,
		ProgressText,
		ScoreNiagara
	}

	private enum EScoreNiagaraType
	{
		LevelUp,
		Full
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNiagara_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EScoreNiagaraType niagaraType;

		public DreamLinkScoreItem _003C_003E4__this;

		public string path;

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
					EScoreNiagaraType niagaraType = this.niagaraType;
					DreamLinkScoreItem dreamLinkScoreItem = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string _) =>
					{
						if (niagaraType == EScoreNiagaraType.LevelUp)
						{
							dreamLinkScoreItem.ScoreLevelUpNiagara = niagara;
						}
						else if (niagaraType == EScoreNiagaraType.Full)
						{
							dreamLinkScoreItem.ScoreFullNiagara = niagara;
						}
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNiagara_003Ed__32>(ref val, ref this);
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
	private struct _003COnCreateAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkScoreItem dreamLinkScoreItem = _003C_003E4__this;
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
						goto IL_00d6;
					}
					val2 = dreamLinkScoreItem.LoadNiagara("/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeIcon_Brust_Weak.NS_Fx_LGUI_RouGeIcon_Brust_Weak", EScoreNiagaraType.LevelUp);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__29>(ref val, ref this);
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
				val2 = dreamLinkScoreItem.LoadNiagara("/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeIcon_Brust.NS_Fx_LGUI_RouGeIcon_Brust", EScoreNiagaraType.Full);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__29>(ref val, ref this);
					return;
				}
				goto IL_00d6;
				IL_00d6:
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

	private const int DREAM_LINK_SCORE_GROUP_ID = 4;

	private const string SCORE_LEVEL_UP_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeIcon_Brust_Weak.NS_Fx_LGUI_RouGeIcon_Brust_Weak";

	private const string SCORE_FULL_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeIcon_Brust.NS_Fx_LGUI_RouGeIcon_Brust";

	private const int MAX_SMOOTH_TIME = 200;

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]DreamLinkScoreItemTick", "", "");

	private LevelSequencePlayer? LevelSequencePlayer;

	private UNiagaraSystem? ScoreFullNiagara;

	private UNiagaraSystem? ScoreLevelUpNiagara;

	private UUINiagara? ScoreNiagara;

	private List<UUISprite>? ScoreBarList;

	private UUIItem? PointItem;

	private UUIText? ProgressText;

	private bool HasValidConfig;

	private int TickStartScore;

	private int TickEndScore;

	private int TickScore;

	private int MaxScore;

	private float SmoothTime;

	private int CurScoreGroup;

	private IReadOnlyList<BattleScoreLevelConf>? CurScoreLevelConfigList;

	private Nullable CurScoreLevelConfig;

	private Nullable MinScoreLevelConfig;

	private Nullable MaxScoreLevelConfig;

	private List<int>? ScoreGroup;

	private List<float>? ScoreProgressGroup;

	private int MaxScoreGroup;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__29))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		ScoreNiagara = GetUiNiagara(6);
		UUINiagara? scoreNiagara = ScoreNiagara;
		if (scoreNiagara != null)
		{
			((UUIItem)scoreNiagara).SetUIActive(false);
		}
		int value = 3;
		List<UUISprite> list = new List<UUISprite>(value);
		CollectionsMarshal.SetCount(list, value);
		Span<UUISprite> span = CollectionsMarshal.AsSpan(list);
		int num = 0;
		span[num] = GetSprite(2);
		num++;
		span[num] = GetSprite(1);
		num++;
		span[num] = GetSprite(0);
		ScoreBarList = list;
		ResetScoreGroup();
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		ProgressText = GetText(5);
		UUIText? progressText = ProgressText;
		if (progressText != null)
		{
			progressText.SetText("0%", true);
		}
		PointItem = GetItem(4);
		CurScoreLevelConfigList = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(4);
		UpdateMaxAndMinScore();
		foreach (KeyValuePair<int, int> item in BattleScoreModel.Instance.GetScoreMap())
		{
			item.Deconstruct(out num, out value);
			int scoreId = num;
			int num2 = value;
			if (num2 > 0)
			{
				OnBattleScoreChanged(scoreId, num2);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CLoadNiagara_003Ed__32))]
	private UniTask LoadNiagara(string path, EScoreNiagaraType niagaraType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNiagara_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.niagaraType = niagaraType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNiagara_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (IsHideOrHiding)
		{
			ShowScore();
		}
		BattleScoreLevelConf value = MinScoreLevelConfig.Value;
		if (score < value.LowerUpperLimits(0))
		{
			CurScoreLevelConfig = null;
		}
		else
		{
			value = MaxScoreLevelConfig.Value;
			if (score >= value.LowerUpperLimits(1))
			{
				CurScoreLevelConfig = MaxScoreLevelConfig;
			}
			else
			{
				CurScoreLevelConfig = null;
				if (CurScoreLevelConfigList != null)
				{
					foreach (BattleScoreLevelConf curScoreLevelConfig in CurScoreLevelConfigList)
					{
						BattleScoreLevelConf current = curScoreLevelConfig;
						if (score >= current.LowerUpperLimits(0) && score < current.LowerUpperLimits(1))
						{
							CurScoreLevelConfig = current;
							break;
						}
					}
				}
			}
		}
		UpdateScore(score, CurScoreLevelConfig);
	}

	private void UpdateScore(int score, Nullable scoreLevelConfig)
	{
		HasValidConfig = scoreLevelConfig.HasValue;
		SetTickEndScore(score);
		if (MaxScore > 0)
		{
			int value = (int)Math.Floor((float)score / (float)MaxScore * 100f);
			UUIText? progressText = ProgressText;
			if (progressText != null)
			{
				progressText.SetText($"{value}%", true);
			}
		}
	}

	public override void OnTick(float delta)
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		if (!HasValidConfig || TickScore == TickEndScore || !GetActive())
		{
			return;
		}
		SmoothTime = Math.Min(200f, SmoothTime + delta);
		float num = SmoothTime / 200f;
		TickScore = (int)((float)TickStartScore * (1f - num) + (float)TickEndScore * num);
		if (MaxScore <= 0)
		{
			return;
		}
		float num2 = (float)TickScore / (float)MaxScore;
		int curScoreGroup = CurScoreGroup;
		if (ScoreBarList != null)
		{
			for (int i = 0; i < ScoreBarList.Count; i++)
			{
				UUISprite val = ScoreBarList[i];
				if (i < CurScoreGroup || TickScore < ScoreGroup[i])
				{
					continue;
				}
				if (TickScore < ScoreGroup[i + 1])
				{
					CurScoreGroup = i;
					val.SetFillAmount(num2);
					continue;
				}
				if (TickScore == ScoreGroup[MaxScoreGroup])
				{
					CurScoreGroup = MaxScoreGroup;
				}
				val.SetFillAmount(ScoreProgressGroup[i + 1]);
			}
		}
		if (curScoreGroup < CurScoreGroup)
		{
			if (CurScoreGroup < MaxScoreGroup)
			{
				UUINiagara? scoreNiagara = ScoreNiagara;
				if (scoreNiagara != null)
				{
					scoreNiagara.SetNiagaraSystem(ScoreLevelUpNiagara);
				}
			}
			else
			{
				UUINiagara? scoreNiagara2 = ScoreNiagara;
				if (scoreNiagara2 != null)
				{
					scoreNiagara2.SetNiagaraSystem(ScoreFullNiagara);
				}
			}
			UUINiagara? scoreNiagara3 = ScoreNiagara;
			if (scoreNiagara3 != null)
			{
				((UUIItem)scoreNiagara3).SetUIActive(true);
			}
			UUINiagara? scoreNiagara4 = ScoreNiagara;
			if (scoreNiagara4 != null)
			{
				scoreNiagara4.ActivateSystem(true);
			}
		}
		UUIItem? pointItem = PointItem;
		if (pointItem != null)
		{
			FRotator val2 = new FRotator
			{
				Yaw = num2 * -360f
			};
			pointItem.SetUIRelativeRotation(ref val2);
		}
	}

	private void SetTickEndScore(int score)
	{
		if (score > 0)
		{
			TickStartScore = TickScore;
			TickEndScore = score;
			SmoothTime = 0f;
		}
		else
		{
			TickStartScore = TickScore;
			TickEndScore = 0;
			SmoothTime = 200f;
			ResetScoreGroup();
		}
	}

	private void ResetScoreGroup()
	{
		CurScoreGroup = 0;
		if (ScoreBarList == null)
		{
			return;
		}
		foreach (UUISprite scoreBar in ScoreBarList)
		{
			scoreBar.SetFillAmount(0f);
		}
	}

	private void UpdateMaxAndMinScore()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		MinScoreLevelConfig = null;
		MaxScoreLevelConfig = null;
		ScoreGroup = new List<int>();
		ScoreProgressGroup = new List<float>();
		if (CurScoreLevelConfigList == null || CurScoreLevelConfigList.Count == 0)
		{
			return;
		}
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
			ScoreGroup.Add(current.LowerUpperLimits(0));
		}
		MaxScoreGroup = ScoreGroup.Count - 1;
		BattleScoreLevelConf value = MaxScoreLevelConfig.Value;
		MaxScore = value.LowerUpperLimits(1);
		if (MaxScore <= 0)
		{
			return;
		}
		foreach (int item in ScoreGroup)
		{
			ScoreProgressGroup.Add((float)item / (float)MaxScore);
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
			if (value.Type == 5)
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
	}

	public override void HideScore()
	{
		base.HideScore();
		Hide();
	}
}
