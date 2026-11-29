using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Battle;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class RogueScoreItem : BaseScoreItem
{
	private enum EChildType
	{
		ScoreTexture,
		ScoreBgTexture,
		ScoreNiagara,
		NodeD,
		NodeC,
		NodeB,
		NodeA,
		NodeS,
		NodeSS
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNiagara_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UNiagaraSystem?[] niagaraList;

		public int index;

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
					UNiagaraSystem?[] niagaraList = this.niagaraList;
					int index = this.index;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string _) =>
					{
						niagaraList[index] = niagara;
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNiagara_003Ed__51>(ref val, ref this);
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
	private struct _003CLoadShader_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueScoreItem _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					RogueScoreItem rogueScoreItem = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>(path, (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? collection, string _) =>
					{
						rogueScoreItem.GlobalShaderCollection = collection;
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadShader_003Ed__52>(ref val, ref this);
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
	private struct _003CLoadTexture_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UTexture?[] textureDataList;

		public int index;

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
					UTexture?[] textureDataList = this.textureDataList;
					int index = this.index;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UTexture>(path, (Action<UTexture, string>)((UTexture? textureData, string _) =>
					{
						textureDataList[index] = textureData;
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadTexture_003Ed__50>(ref val, ref this);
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
	private struct _003COnCreateAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueScoreItem rogueScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueScoreItem.ScoreTextureDataList = new UTexture[scoreTexturePathList.Length];
					rogueScoreItem.ScoreBgTextureDataList = new UTexture[scoreBgTexturePathList.Length];
					rogueScoreItem.ScoreNiagaraList = new UNiagaraSystem[scoreNiagaraPathList.Length];
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < scoreTexturePathList.Length; i++)
					{
						list.Add(rogueScoreItem.LoadTexture(scoreTexturePathList[i], i, rogueScoreItem.ScoreTextureDataList));
					}
					for (int j = 0; j < scoreBgTexturePathList.Length; j++)
					{
						list.Add(rogueScoreItem.LoadTexture(scoreBgTexturePathList[j], j, rogueScoreItem.ScoreBgTextureDataList));
					}
					for (int k = 0; k < scoreNiagaraPathList.Length; k++)
					{
						list.Add(rogueScoreItem.LoadNiagara(scoreNiagaraPathList[k], k, rogueScoreItem.ScoreNiagaraList));
					}
					list.Add(rogueScoreItem.LoadShader("/Game/Aki/Render/Shaders/UI/MPC_RGBSplitGlitch_FightScore.MPC_RGBSplitGlitch_FightScore"));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__49>(ref val2, ref this);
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
	private struct _003COnShowAsyncImplement_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueScoreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueScoreItem rogueScoreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueScoreItem.IsPlayingStartAnim = true;
					UniTask val = rogueScoreItem.LevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplement_003Ed__55>(ref val2, ref this);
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
				rogueScoreItem.IsPlayingStartAnim = false;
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

	private const int UP_ANIM_TIME = 600;

	private const int HALF_UP_ANIM_TIME = 0;

	private const int UP_EFFECT_TIME = 100;

	private const string SHADER_PATH = "/Game/Aki/Render/Shaders/UI/MPC_RGBSplitGlitch_FightScore.MPC_RGBSplitGlitch_FightScore";

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]RogueScoreItem", "", "");

	private static readonly FName filledAmount = new FName("FilledAmount");

	private static readonly FName fillColor = new FName("FillColor");

	private static readonly FName flowColorA = new FName("FlowColorA");

	private static readonly FName flowColorB = new FName("FlowColorB");

	private static readonly FName globalInt = new FName("GlobalInt");

	private static readonly FName rgbSplitProgress = new FName("RGBSplit_Progress");

	[StaticVariableRuleIgnore]
	private static readonly string[] scoreTexturePathList = new string[6] { "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreD.T_FightScoreD", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreC.T_FightScoreC", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreB.T_FightScoreB", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreA.T_FightScoreA", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreS.T_FightScoreS", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreSS.T_FightScoreSS" };

	[StaticVariableRuleIgnore]
	private static readonly string[] scoreBgTexturePathList = new string[6] { "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreBgD.T_FightScoreBgD", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreBgC.T_FightScoreBgC", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreBgB.T_FightScoreBgB", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreBgA.T_FightScoreBgA", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreBgS.T_FightScoreBgS", "/Game/Aki/UI/UIResources/UiFight/Image/T_FightScoreBgSS.T_FightScoreBgSS" };

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor[] fillColorList = new FLinearColor[6]
	{
		new FLinearColor(0.0118f, 0.2588f, 1f, 0.5255f),
		new FLinearColor(0.0118f, 0.2588f, 1f, 0.5255f),
		new FLinearColor(1f, 0.2588f, 0.5961f, 0.5255f),
		new FLinearColor(1f, 0.2588f, 0.5961f, 0.5255f),
		new FLinearColor(1f, 0.5725f, 0.1098f, 0.651f),
		new FLinearColor(1f, 0.5725f, 0.1098f, 0.651f)
	};

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor[] flowColorListA = new FLinearColor[6]
	{
		new FLinearColor(0.451f, 0.5922f, 0.949f, 1f),
		new FLinearColor(0.451f, 0.5922f, 0.949f, 1f),
		new FLinearColor(1f, 0.2824f, 0.7098f, 1f),
		new FLinearColor(1f, 0.2824f, 0.7098f, 1f),
		new FLinearColor(1f, 0.8588f, 0.7451f, 1f),
		new FLinearColor(1f, 0.8588f, 0.7451f, 1f)
	};

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor[] flowColorListB = new FLinearColor[6]
	{
		new FLinearColor(0.5686f, 0.6196f, 0.702f, 0.0941f),
		new FLinearColor(0.5686f, 0.6196f, 0.702f, 0.0941f),
		new FLinearColor(0.7255f, 0.5451f, 0.5451f, 0.0941f),
		new FLinearColor(0.7255f, 0.5451f, 0.5451f, 0.0941f),
		new FLinearColor(0.7255f, 0.6471f, 0.1882f, 0.0941f),
		new FLinearColor(0.7255f, 0.6471f, 0.1882f, 0.0941f)
	};

	[StaticVariableRuleIgnore]
	private static readonly string[] scoreNiagaraPathList = new string[4] { "/Game/Aki/Effect/UI/Niagaras/RouGe/PingFen/NS_Fx_LGUI_Rouge_CD.NS_Fx_LGUI_Rouge_CD", "/Game/Aki/Effect/UI/Niagaras/RouGe/PingFen/NS_Fx_LGUI_Rouge_AB.NS_Fx_LGUI_Rouge_AB", "/Game/Aki/Effect/UI/Niagaras/RouGe/PingFen/NS_Fx_LGUI_Rouge_S.NS_Fx_LGUI_Rouge_S", "/Game/Aki/Effect/UI/Niagaras/RouGe/PingFen/NS_Fx_LGUI_Rouge_S02.NS_Fx_LGUI_Rouge_S02" };

	[StaticVariableRuleIgnore]
	private static readonly int[] scoreNiagaraIndexList = new int[6] { 0, 0, 1, 1, 2, 3 };

	[StaticVariableRuleIgnore]
	private static readonly string[] sequenceNameList = new string[6] { "StartD", "StartC", "StartB", "StartA", "StartS", "StartSS" };

	[StaticVariableRuleIgnore]
	private static readonly string[] musicStateList = new string[7] { "none", "d", "c", "b", "a", "s", "ss" };

	private float CurScore;

	private int CurScoreLevelId;

	private Nullable CurScoreLevelConfig;

	private IReadOnlyList<BattleScoreLevelConf>? CurScoreLevelConfigList;

	private Nullable UiScoreLevelConfig;

	private Nullable MinScoreLevelConfig;

	private Nullable MaxScoreLevelConfig;

	private readonly RogueScoreMachine RogueScoreMachine = new RogueScoreMachine();

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUITexture? ScoreTexture;

	private UUITextureTransitionComponent? ScoreTextureTransitionComp;

	private UUITexture? ScoreBgTexture;

	private UUITextureTransitionComponent? ScoreBgTextureTransitionComp;

	private UUINiagara? ScoreNiagara;

	private int CurScoreNiagaraIndex = -1;

	private readonly List<UUIItem> NodeList = new List<UUIItem>();

	private int CurNodeIndex = -1;

	private UTexture?[] ScoreTextureDataList = Array.Empty<UTexture>();

	private UTexture?[] ScoreBgTextureDataList = Array.Empty<UTexture>();

	private UNiagaraSystem?[] ScoreNiagaraList = Array.Empty<UNiagaraSystem>();

	private bool IsPlayingStartAnim;

	private bool IsPlayingUpAnim;

	private readonly SquaredCurve UpAnimCurve = CurveUtils.DefaultPara;

	private double UpAnimStartTime;

	private UMaterialParameterCollection? GlobalShaderCollection;

	private float UpEffectCountdown = -1f;

	private bool IsMobile;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		IsMobile = Info.Instance.IsInTouch();
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__49))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTexture_003Ed__50))]
	private UniTask LoadTexture(string path, int index, UTexture?[] textureDataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTexture_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.path = path;
		obj.index = index;
		obj.textureDataList = textureDataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTexture_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadNiagara_003Ed__51))]
	private UniTask LoadNiagara(string path, int index, UNiagaraSystem?[] niagaraList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNiagara_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.path = path;
		obj.index = index;
		obj.niagaraList = niagaraList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNiagara_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadShader_003Ed__52))]
	private UniTask LoadShader(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadShader_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadShader_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		ScoreTexture = GetTexture(0);
		UActorComponent componentByClass = ((UActorComponent)ScoreTexture).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
		ScoreTextureTransitionComp = (UUITextureTransitionComponent?)(object)((componentByClass is UUITextureTransitionComponent) ? componentByClass : null);
		ScoreBgTexture = GetTexture(1);
		UActorComponent componentByClass2 = ((UActorComponent)ScoreBgTexture).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUITextureTransitionComponent.StaticClass()));
		ScoreBgTextureTransitionComp = (UUITextureTransitionComponent?)(object)((componentByClass2 is UUITextureTransitionComponent) ? componentByClass2 : null);
		ScoreNiagara = GetUiNiagara(2);
		for (int i = 3; i <= 8; i++)
		{
			UUIItem item = GetItem(i);
			NodeList.Add(item);
		}
		SetPercent(0f);
		RogueScoreMachine.SetUpdateCallback(OnUpdateScore, PlayUpAnim);
		int key;
		foreach (KeyValuePair<int, bool> item2 in BattleScoreModel.Instance.GetScoreEnableMap())
		{
			item2.Deconstruct(out key, out var value);
			int scoreId = key;
			if (value)
			{
				UpdateScoreOffset(scoreId);
			}
		}
		foreach (KeyValuePair<int, int> item3 in BattleScoreModel.Instance.GetScoreMap())
		{
			item3.Deconstruct(out key, out var value2);
			int scoreId2 = key;
			int num = value2;
			if (num > 0 && IsValidScore(scoreId2))
			{
				OnBattleScoreChanged(scoreId2, num);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplement_003Ed__55))]
	protected override UniTask OnShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplement_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplement_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		if (IsHideOrHiding)
		{
			ShowScore();
		}
		UpdateScoreConfig(scoreId, score);
		UpdateScore(score, CurScoreLevelConfig);
		if (CurScoreLevelConfig.HasValue)
		{
			SetUiActive(visibility: true);
		}
	}

	public void UpdateScore(int score, Nullable scoreLevelConfig)
	{
		RogueScoreMachine.UpdateTargetScore(score, scoreLevelConfig);
	}

	private void OnUpdateScore(float curScore, Nullable curScoreLevelConfig)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (CurScore == curScore)
		{
			return;
		}
		CurScore = curScore;
		ref Nullable uiScoreLevelConfig = ref UiScoreLevelConfig;
		int? num;
		BattleScoreLevelConf valueOrDefault;
		if (!uiScoreLevelConfig.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = uiScoreLevelConfig.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		int? num2 = num;
		int? num3;
		if (!curScoreLevelConfig.HasValue)
		{
			num3 = null;
		}
		else
		{
			valueOrDefault = curScoreLevelConfig.GetValueOrDefault();
			num3 = valueOrDefault.Id;
		}
		if (num2 != num3)
		{
			ref Nullable uiScoreLevelConfig2 = ref UiScoreLevelConfig;
			int num4;
			if (!uiScoreLevelConfig2.HasValue)
			{
				num4 = 0;
			}
			else
			{
				valueOrDefault = uiScoreLevelConfig2.GetValueOrDefault();
				num4 = valueOrDefault.Level;
			}
			int num5 = num4;
			bool hasValue = UiScoreLevelConfig.HasValue;
			UiScoreLevelConfig = curScoreLevelConfig;
			if (UiScoreLevelConfig.HasValue)
			{
				BattleScoreLevelConf value = UiScoreLevelConfig.Value;
				SetScoreLevelUi(value.Level);
				PlayAudio(value.Level, value.Level > num5);
				if (hasValue)
				{
					PlayChangeAnim(value.Level);
				}
			}
			else
			{
				SetUiActive(visibility: false);
				PlayAudio(0, isLevelUp: false);
			}
		}
		if (UiScoreLevelConfig.HasValue)
		{
			BattleScoreLevelConf value2 = UiScoreLevelConfig.Value;
			int num6 = value2.LowerUpperLimits(0);
			int num7 = value2.LowerUpperLimits(1);
			float percent;
			if (num7 == num6)
			{
				percent = 1f;
			}
			else
			{
				percent = (curScore - (float)num6) / (float)(num7 - num6);
				percent = Math.Min(percent, 1f);
			}
			SetPercent(percent);
		}
	}

	private void SetScoreLevelUi(int level)
	{
		SetScoreTexture(level);
		SetScoreBgTexture(level);
		SetScoreNiagara(level);
		SetNode(level);
	}

	private void SetScoreTexture(int level)
	{
		UTexture val = ScoreTextureDataList[level - 1];
		((UUITextureBase)ScoreTexture).SetTexture(val);
		UUITextureTransitionComponent? scoreTextureTransitionComp = ScoreTextureTransitionComp;
		if (scoreTextureTransitionComp != null)
		{
			scoreTextureTransitionComp.SetAllStateTexture(val);
		}
		((UUITextureBase)ScoreTexture).SetSizeFromTexture();
	}

	private void SetScoreBgTexture(int level)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		UTexture val = ScoreBgTextureDataList[level - 1];
		((UUITextureBase)ScoreBgTexture).SetTexture(val);
		UUITextureTransitionComponent? scoreBgTextureTransitionComp = ScoreBgTextureTransitionComp;
		if (scoreBgTextureTransitionComp != null)
		{
			scoreBgTextureTransitionComp.SetAllStateTexture(val);
		}
		((UUITextureBase)ScoreBgTexture).SetSizeFromTexture();
		((UUIBatchGeometryRenderable)ScoreBgTexture).SetCustomMaterialVectorParameter(fillColor, fillColorList[level - 1]);
		((UUIBatchGeometryRenderable)ScoreBgTexture).SetCustomMaterialVectorParameter(flowColorA, flowColorListA[level - 1]);
		((UUIBatchGeometryRenderable)ScoreBgTexture).SetCustomMaterialVectorParameter(flowColorB, flowColorListB[level - 1]);
	}

	private void SetScoreNiagara(int level)
	{
		int num = scoreNiagaraIndexList[level - 1];
		if (CurScoreNiagaraIndex != num)
		{
			CurScoreNiagaraIndex = num;
			UNiagaraSystem niagaraSystem = ScoreNiagaraList[num];
			ScoreNiagara.SetNiagaraSystem(niagaraSystem);
			ScoreNiagara.ActivateSystem(true);
		}
	}

	private void SetNode(int level)
	{
		int num = level - 1;
		if (CurNodeIndex != num)
		{
			if (CurNodeIndex >= 0)
			{
				NodeList[CurNodeIndex].SetUIActive(false);
			}
			if (num >= 0)
			{
				NodeList[num].SetUIActive(true);
			}
			CurNodeIndex = num;
		}
	}

	private void PlayAudio(int level, bool isLevelUp)
	{
		BattleScoreModel.Instance.RougeScoreMusicState.State = musicStateList[level];
		if (isLevelUp)
		{
			AudioSystem.Instance.PostEvent("play_ui_rogue_combo");
		}
		else
		{
			AudioSystem.Instance.PostEvent("play_ui_rogue_combo_down");
		}
	}

	private void PlayChangeAnim(int level)
	{
		if (!IsPlayingStartAnim)
		{
			LevelSequencePlayer.PlaySequencePurely(sequenceNameList[level - 1]);
		}
	}

	private void SetPercent(float percent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((UUIBatchGeometryRenderable)ScoreBgTexture).SetCustomMaterialScalarParameter(filledAmount, percent);
	}

	private void PlayUpAnim()
	{
		IsPlayingUpAnim = true;
		UpAnimStartTime = Time.Instance.Now;
		UpEffectCountdown = 100f;
		PlayUpEffect(1f);
	}

	private void PlayUpEffect(float param)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalShaderCollection != null)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), GlobalShaderCollection, rgbSplitProgress, param);
		}
	}

	public override void OnTick(float delta)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!GetActive())
		{
			return;
		}
		RogueScoreMachine.Tick(delta);
		if (IsPlayingUpAnim)
		{
			double num = Time.Instance.Now - UpAnimStartTime;
			if (num >= 600.0)
			{
				num = 600.0;
				IsPlayingUpAnim = false;
			}
			double num2 = ((!(num < 0.0)) ? ((600.0 - num) / 600.0) : (num / 0.0));
			float currentValue = ((CurveBase)UpAnimCurve).GetCurrentValue((float)num2);
			((UUIBatchGeometryRenderable)ScoreBgTexture).SetCustomMaterialScalarParameter(globalInt, 0.1f + currentValue * 0.9f);
		}
		if (UpEffectCountdown > 0f)
		{
			UpEffectCountdown -= delta;
			if (UpEffectCountdown <= 0f)
			{
				PlayUpEffect(0f);
				return;
			}
			float currentValue2 = ((CurveBase)UpAnimCurve).GetCurrentValue(UpEffectCountdown / 100f);
			PlayUpEffect(currentValue2);
		}
	}

	public override bool IsValidScore(int scoreId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = BattleScoreModel.Instance?.GetScoreConfig(scoreId);
		if (!val.HasValue)
		{
			return false;
		}
		BattleScoreConf value = val.Value;
		int type = value.Type;
		if (type != 1 && type != 2 && type != 3 && type != 6)
		{
			return false;
		}
		return true;
	}

	public override void ShowScore()
	{
		base.ShowScore();
		SetScoreLevelUi(1);
		SetPercent(0f);
		Show();
		UUINiagara? scoreNiagara = ScoreNiagara;
		if (scoreNiagara != null)
		{
			((UUIItem)scoreNiagara).SetUIActive(true);
		}
	}

	public override void HideScore()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		base.HideScore();
		UUINiagara? scoreNiagara = ScoreNiagara;
		if (scoreNiagara != null)
		{
			((UUIItem)scoreNiagara).SetUIActive(false);
		}
		ResetScore();
		RogueScoreMachine?.ResetScore();
		LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
		if (levelSequencePlayer == null)
		{
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(levelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>()), (Action)(() =>
		{
			if (!IsDestroyOrDestroying && !IsScoreEnable)
			{
				Hide();
			}
		})));
	}

	public override void OnShowFirstTime()
	{
		if (IsScoreEnable && CurScore > 0f)
		{
			ShowScore();
		}
	}

	private void UpdateScoreConfig(int scoreId, int score)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId);
		if (!scoreConfig.HasValue)
		{
			return;
		}
		BattleScoreConf value = scoreConfig.Value;
		int levelGroupId = value.LevelGroupId;
		if (CurScoreLevelId != levelGroupId)
		{
			CurScoreLevelId = levelGroupId;
			CurScoreLevelConfigList = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(levelGroupId);
			UpdateMaxAndMinScore();
		}
		if (CurScoreLevelConfigList == null || CurScoreLevelConfigList.Count == 0)
		{
			return;
		}
		BattleScoreLevelConf value2 = MinScoreLevelConfig.Value;
		if (score < value2.LowerUpperLimits(0))
		{
			CurScoreLevelConfig = null;
			return;
		}
		value2 = MaxScoreLevelConfig.Value;
		if (score >= value2.LowerUpperLimits(1))
		{
			CurScoreLevelConfig = MaxScoreLevelConfig;
			return;
		}
		CurScoreLevelConfig = null;
		foreach (BattleScoreLevelConf curScoreLevelConfig in CurScoreLevelConfigList)
		{
			BattleScoreLevelConf current = curScoreLevelConfig;
			if (current.LowerUpperLimitsLength >= 2 && score >= current.LowerUpperLimits(0) && score < current.LowerUpperLimits(1))
			{
				CurScoreLevelConfig = current;
				break;
			}
		}
	}

	private void UpdateMaxAndMinScore()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		MinScoreLevelConfig = null;
		MaxScoreLevelConfig = null;
		if (CurScoreLevelConfigList == null)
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
		}
	}

	private void UpdateScoreOffset(int scoreId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = BattleScoreModel.Instance?.GetScoreConfig(scoreId);
		int? num;
		BattleScoreConf valueOrDefault;
		if (!val.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			num = valueOrDefault.Type;
		}
		int? num2 = num;
		if (!num2.HasValue)
		{
			Nullable battleScoreConfig = BattleScoreConfig.Instance.GetBattleScoreConfig(scoreId);
			int? num3;
			if (!battleScoreConfig.HasValue)
			{
				num3 = null;
			}
			else
			{
				valueOrDefault = battleScoreConfig.GetValueOrDefault();
				num3 = valueOrDefault.Type;
			}
			num2 = num3;
		}
		if (!num2.HasValue)
		{
			return;
		}
		FVector2D anchorOffset = new FVector2D();
		if (num2.Value == 6)
		{
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("ScoreOffsetLevelPlayReport");
			if (intArrayConfig != null && intArrayConfig.Count >= 4)
			{
				if (IsMobile)
				{
					anchorOffset.Set((float)intArrayConfig[2], (float)intArrayConfig[3]);
				}
				else
				{
					anchorOffset.Set((float)intArrayConfig[0], (float)intArrayConfig[1]);
				}
			}
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(anchorOffset);
		}
	}

	private void ResetScore()
	{
		CurScore = 0f;
		UiScoreLevelConfig = null;
		CurScoreLevelConfig = null;
		CurScoreLevelId = 0;
	}

	static RogueScoreItem()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
	}
}
