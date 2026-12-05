using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LifePoint;

public class LifePointModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDataAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LifePointModel _003C_003E4__this;

		public ILifePoint config;

		public int entityId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Expected Obj, but got Unknown
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Expected Obj, but got Unknown
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LifePointModel lifePointModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0219;
				}
				if (!lifePointModel.IsDataInit)
				{
					lifePointModel.Config = config;
					lifePointModel.Entity = EntitySystem.Instance.Get(entityId);
					if (lifePointModel.Config.MaxStepRewardRule != null)
					{
						lifePointModel.BonusRules = lifePointModel.Config.MaxStepRewardRule.ToArray();
						Array.Sort(lifePointModel.BonusRules, (ILifePointMaxStepRewardRuleItem a, ILifePointMaxStepRewardRuleItem b) => b.PaintCount.CompareTo(a.PaintCount));
					}
					Log.Instance.Info((ELogModule)107, (ELogAuthor)27, "生命点资源开始加载", default(ReadOnlySpan<(string, object)>));
					List<UniTask> list = new List<UniTask>();
					Dictionary<EPieceColorType, string[]>.Enumerator enumerator = lifePointModel.ColorMap.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LifePointModel lifePointModel2 = lifePointModel;
							KeyValuePair<EPieceColorType, string[]> kvp = enumerator.Current;
							UniTaskCompletionSource promise = new UniTaskCompletionSource();
							list.Add(promise.Task);
							ResourceSystem.Instance.LoadAsync<UTexture2D>(kvp.Value[2], (Action<UTexture2D, string>)((UTexture2D? texture, string _) =>
							{
								//IL_005c: Unknown result type (might be due to invalid IL or missing references)
								if (!ObjectUtils.IsValid((UObject)(object)texture))
								{
									Log.Instance.Error((ELogModule)107, (ELogAuthor)27, "生命点资源加载错误", new ReadOnlySpan<(string, object)>(("path", (object)kvp.Value[2])));
								}
								else
								{
									lifePointModel2.GridTextureMap[kvp.Key] = texture;
									promise.TrySetResult();
								}
							}), 100, "js_undefined");
							UniTaskCompletionSource promise2 = new UniTaskCompletionSource();
							list.Add(promise2.Task);
							ResourceSystem.Instance.LoadAsync<UTexture2D>(kvp.Value[3], (Action<UTexture2D, string>)((UTexture2D? texture, string _) =>
							{
								//IL_005c: Unknown result type (might be due to invalid IL or missing references)
								if (!ObjectUtils.IsValid((UObject)(object)texture))
								{
									Log.Instance.Error((ELogModule)107, (ELogAuthor)27, "生命点资源加载错误", new ReadOnlySpan<(string, object)>(("path", (object)kvp.Value[2])));
								}
								else
								{
									lifePointModel2.HitGridTextureMap[kvp.Key] = texture;
									promise2.TrySetResult();
								}
							}), 100, "js_undefined");
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDataAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_0219;
				}
				goto end_IL_000e;
				IL_0219:
				val.GetResult();
				lifePointModel.IsDataInit = true;
				Log.Instance.Info((ELogModule)107, (ELogAuthor)27, "生命点资源加载完毕", default(ReadOnlySpan<(string, object)>));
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

	public bool IsDataInit;

	public ILifePoint? Config;

	private readonly Dictionary<EPieceColorType, string[]> ColorMap = new Dictionary<EPieceColorType, string[]>();

	public Dictionary<EPieceColorType, UTexture2D> GridTextureMap = new Dictionary<EPieceColorType, UTexture2D>();

	public Dictionary<EPieceColorType, UTexture2D> HitGridTextureMap = new Dictionary<EPieceColorType, UTexture2D>();

	public Dictionary<EDirection, float> DirectionParam = new Dictionary<EDirection, float>();

	public FName ParamName = new FName("LocalFadeInoutRotate");

	public FColor InitColor = FColor.FromHex("FFFF00FF");

	public AnimParam AnimParam = new AnimParam();

	public string AudioEvent = "play_interact_life_point_click";

	public string RtpcCount = "mini_game_lifepoint_spreads_counting";

	public string RtpcGrids = "mini_game_lifepoint_spreading_grids";

	public string RtpcSpeed = "mini_game_lifepoint_spreading_speed";

	public Dictionary<int, float[]> AudioMap = new Dictionary<int, float[]>();

	public FColor DangerStepColor = FColor.FromHex("FF7D6EFF");

	public FColor NormalStepColor = FColor.FromHex("FFCB3FFF");

	private Entity? Entity;

	private ILifePointMaxStepRewardRuleItem[]? BonusRules;

	private static LifePointModel? _Instance;

	public static LifePointModel Instance => _Instance;

	public string GetText(EPieceColorType color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ColorMap[color][4];
	}

	public string GetColorHex(EPieceColorType color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ColorMap[color][0];
	}

	public string GetFramePath(EPieceColorType color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ColorMap[color][1];
	}

	protected override bool OnInit()
	{
		ColorMap[(EPieceColorType)3] = new string[5] { "77CBFFFF", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_LeftPointFrmBlie.T_LeftPointFrmBlie", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureBlueNor.T_BgTextureBlueNor", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureBlue.T_BgTextureBlue", "LifePlay_Blue_Text" };
		ColorMap[(EPieceColorType)1] = new string[5] { "FF8E90FF", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_LeftPointFrmRed.T_LeftPointFrmRed", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureRedNor.T_BgTextureRedNor", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureRed.T_BgTextureRed", "LifePlay_Red_Text" };
		ColorMap[(EPieceColorType)2] = new string[5] { "FFCE89FF", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_LeftPointFrmYellow.T_LeftPointFrmYellow", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureYellowNor.T_BgTextureYellowNor", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureYellow.T_BgTextureYellow", "LifePlay_Yellow_Text" };
		ColorMap[(EPieceColorType)4] = new string[5] { "ACFFB6FF", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_LeftPointFrmGreen.T_LeftPointFrmGreen", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureGreenNor.T_BgTextureGreenNor", "/Game/Aki/UI/UIResources/UiLevel/Image/LifePoint/T_BgTextureGreen.T_BgTextureGreen", "LifePlay_Green_Text" };
		DirectionParam[EDirection.Center] = -1f;
		DirectionParam[EDirection.Down] = 0.75f;
		DirectionParam[EDirection.Left] = 0.5f;
		DirectionParam[EDirection.Up] = 0.25f;
		DirectionParam[EDirection.Right] = 0f;
		AnimParam.MaxTime = ConfigCommonParamById.GetIntConfig("LifePoint_MaxTime").Value;
		AnimParam.AccelerationRes = ConfigCommonParamById.GetFloatConfig("LifePoint_AccelerationResis").Value;
		AnimParam.MinInterval = ConfigCommonParamById.GetIntConfig("LifePoint_MinInterval").Value;
		AnimParam.GridMinRate = ConfigCommonParamById.GetFloatConfig("LifePoint_GridMinSpeed").Value;
		AnimParam.GridMaxRate = ConfigCommonParamById.GetFloatConfig("LifePoint_GridMaxSpeed").Value;
		AnimParam.GridAccelerationTime = ConfigCommonParamById.GetIntConfig("LifePoint_GridDuration").Value;
		return true;
	}

	protected override bool OnClear()
	{
		ColorMap.Clear();
		GridTextureMap.Clear();
		HitGridTextureMap.Clear();
		DirectionParam.Clear();
		return true;
	}

	public float CalcCountDownTime(int order)
	{
		return (float)((double)AnimParam.MaxTime * (0.0 - Math.Exp((float)(-order) * AnimParam.AccelerationRes) + 1.0) + (double)(AnimParam.MinInterval * (float)order));
	}

	public float CalPlayRate(float time)
	{
		return MathUtils.Instance.Clamp((AnimParam.GridMinRate + (AnimParam.GridMaxRate - AnimParam.GridMinRate) * time) / AnimParam.GridAccelerationTime, AnimParam.GridMinRate, AnimParam.GridMaxRate);
	}

	public float BlendDirectionParam(float a1, EDirection a2Direction)
	{
		if (a1 < 0f)
		{
			return a1;
		}
		float num = DirectionParam[a2Direction];
		if (Math.Abs(a1 - num) == 0.5f)
		{
			return a1;
		}
		float num2 = 0f;
		num2 = ((!(Math.Abs(a1 - num) > 0.5f)) ? ((a1 + num) / 2f) : ((a1 + num - 1f) / 2f));
		if (num2 < 0f)
		{
			num2++;
		}
		return num2;
	}

	[AsyncStateMachine(typeof(_003CLoadDataAsync_003Ed__26))]
	public UniTask LoadDataAsync(ILifePoint config, int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDataAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.entityId = entityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDataAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UnloadData()
	{
		Entity = null;
		Config = null;
		GridTextureMap.Clear();
		HitGridTextureMap.Clear();
		IsDataInit = false;
		AudioMap.Clear();
		BonusRules = null;
	}

	public void AddStep()
	{
		LevelGeneralNetworks.RequestEntitySendEvent(Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId(), "LifePointPaint");
	}

	public int GetStepBonus()
	{
		if (BonusRules == null)
		{
			return 0;
		}
		VarDefinePb? entityVar = Entity.GetComponent<CreatureDataComponent>().GetEntityVar("染色次数");
		long? num = ((entityVar != null) ? new long?(entityVar.Int) : ((long?)null));
		if (!num.HasValue)
		{
			return 0;
		}
		long num2 = MathUtils.Instance.LongToNumber(num.Value);
		ILifePointMaxStepRewardRuleItem[] bonusRules = BonusRules;
		foreach (ILifePointMaxStepRewardRuleItem val in bonusRules)
		{
			if (num2 >= val.PaintCount)
			{
				return val.AddStep;
			}
		}
		return 0;
	}

	public static LifePointModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new LifePointModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LifePointModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public LifePointModel()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
	}
}
