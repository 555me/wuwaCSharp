using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

[Model(0)]
public class FishingQteModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGameplayStart_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int pbEntityId;

		public FishingQteModel _003C_003E4__this;

		public long creatureDataId;

		private FishingPointData _003CfishingPointData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteModel fishingQteModel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				_003CfishingPointData_003E5__2 = FishingModel.Instance.GetFishingPointDataByPbEntityId(pbEntityId);
				if (_003CfishingPointData_003E5__2 != null)
				{
					if (!_003CfishingPointData_003E5__2.IsValid())
					{
						UniTask val2 = FishingController.Instance.RequestFishingPointInfo(_003CfishingPointData_003E5__2.SceneId, _003CfishingPointData_003E5__2.Id);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGameplayStart_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00bb;
					}
					goto IL_00c2;
				}
				result = false;
				goto end_IL_000e;
				IL_00bb:
				val.GetResult();
				goto IL_00c2;
				IL_00c2:
				Nullable fishingPointConfigById = FishingConfig.Instance.GetFishingPointConfigById(_003CfishingPointData_003E5__2.Id);
				FishingModel instance = FishingModel.Instance;
				FishingPoint value = fishingPointConfigById.Value;
				if (!instance.GetFishingTechUnlock(value.UnlockTech))
				{
					FishingConfig instance2 = FishingConfig.Instance;
					value = fishingPointConfigById.Value;
					FishingTech fishingTechById = instance2.GetFishingTechById(value.UnlockTech);
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Fishing_TechUnlockTip2", (string)null);
					string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(fishingTechById.Name, (string)null);
					string text = StringUtils.Format(localTextNew, new string[1] { localTextNew2 });
					ScrollingTipsController.Instance.ShowTipsByText(text);
					result = false;
				}
				else if (_003CfishingPointData_003E5__2.CurrentCount == 0)
				{
					Log.Instance.Error((ELogModule)107, (ELogAuthor)38, "[FishingQte] 交互点可捕捞次数不足", new ReadOnlySpan<(string, object)>(("捕捞点配置Id", (object)_003CfishingPointData_003E5__2.Id)));
					result = false;
				}
				else
				{
					value = fishingPointConfigById.Value;
					int showItem = value.ShowItem;
					Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(showItem);
					fishingQteModel.CurrentFishingPointCreatureDataId = creatureDataId;
					fishingQteModel.CurrentFishingPointConfigId = _003CfishingPointData_003E5__2.Id;
					fishingQteModel.CurrentGameplayId = _003CfishingPointData_003E5__2.GamePlayId;
					fishingQteModel.CurrentInteractType = EFishingPointType.Config;
					FishingItem value2 = fishingItemConfig.Value;
					fishingQteModel.CurrentFishingIconType = ((value2.Type != 1) ? EFishingIconType.Material : EFishingIconType.Fish);
					result = fishingQteModel.InitialGameInfo(_003CfishingPointData_003E5__2.CurrentCount);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfishingPointData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfishingPointData_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	private const float PERCENT_CONVERT = 0.01f;

	private int CurrentGameplayId;

	public int CurrentFishingPointConfigId;

	public long CurrentFishingPointCreatureDataId;

	public EFishingPointType CurrentInteractType;

	public FishingQteGameInfo GameInfo;

	private Nullable GameDbConfig;

	private FishingQteConfigDbProxy? GameDbConfigProxy;

	private IFishingQteConfig? GameJsonConfig;

	public EFishingIconType CurrentFishingIconType;

	private float FishingQteOnFactor = 1f;

	private float FishingQteAutoFactor = 1f;

	private int AccumulatePerfectComboInternal;

	private Dictionary<int, DockyardItemBlockOriginalData> TempGetDataMap = new Dictionary<int, DockyardItemBlockOriginalData>();

	private Dictionary<int, EFishingQteGetItemTagType> TempGetDataTagMap = new Dictionary<int, EFishingQteGetItemTagType>();

	private List<DockyardItemBlockOriginalData> TempGetDataList = new List<DockyardItemBlockOriginalData>();

	private static FishingQteModel? _Instance;

	public IFishingQteConfig? GameConfig => GameDbConfigProxy;

	public float ScoreUp => (float)GameConfig.ScoreUp * FishingQteAutoFactor;

	public float HitAreaScore => (float)GameConfig.HitAreaScore * FishingQteOnFactor;

	public float PerfectScore => (float)GameConfig.PerfectScore * FishingQteOnFactor;

	private int AccumulatePerfectCombo
	{
		get
		{
			return AccumulatePerfectComboInternal;
		}
		set
		{
			AccumulatePerfectComboInternal = value;
			RefreshAccumulatePerfectCombo();
		}
	}

	public static FishingQteModel Instance => _Instance;

	[AsyncStateMachine(typeof(_003CGameplayStart_003Ed__15))]
	public UniTask<bool> GameplayStart(int pbEntityId, long creatureDataId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CGameplayStart_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.pbEntityId = pbEntityId;
		obj.creatureDataId = creatureDataId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGameplayStart_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool GameplayStartByTempFishPoint(long creatureDataId)
	{
		TempFishingPointData tempFishingPointDataByCreatureDataId = FishingModel.Instance.GetTempFishingPointDataByCreatureDataId(creatureDataId);
		if (tempFishingPointDataByCreatureDataId == null)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)38, "[FishingQte] 无法查到对应临时捕捞点信息", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return false;
		}
		if (tempFishingPointDataByCreatureDataId.CurrentCount == 0)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)38, "[FishingQte] 交互点可捕捞次数不足", new ReadOnlySpan<(string, object)>(("临时捕捞点实体Id", (object)tempFishingPointDataByCreatureDataId.CreatureDataId)));
			return false;
		}
		CurrentFishingPointCreatureDataId = creatureDataId;
		CurrentFishingPointConfigId = 0;
		CurrentGameplayId = tempFishingPointDataByCreatureDataId.GamePlayId;
		CurrentInteractType = EFishingPointType.Temp;
		CurrentFishingIconType = EFishingIconType.Fish;
		return InitialGameInfo(tempFishingPointDataByCreatureDataId.CurrentCount);
	}

	private bool InitialGameInfo(int maxRound)
	{
		InitTechEffect();
		InitialConfig();
		if (GameInfo == null)
		{
			GameInfo = new FishingQteGameInfo();
		}
		GameInfo.Clear();
		EArrowDirection arrowDirection = (GameConfig.IsAnticlockwise ? EArrowDirection.Anticlockwise : EArrowDirection.Clockwise);
		GameInfo.CreateRingInfo(arrowDirection);
		GameInfo.MaxRound = maxRound;
		List<List<int>> invalidArea = GameConfig.InvalidArea;
		GameInfo.GetRingInfo().IsWholeRing = invalidArea.Count == 0;
		AccumulatePerfectCombo = 0;
		TempGetDataMap.Clear();
		TempGetDataTagMap.Clear();
		TempGetDataList.Clear();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("LevelGameplayId", CurrentGameplayId);
		buffer[1] = ("FishingPointId", CurrentFishingPointConfigId);
		buffer[2] = ("cIncId", CurrentFishingPointCreatureDataId);
		instance.Info((ELogModule)107, (ELogAuthor)38, "[FishingQte] 捕鱼玩法开始", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private void InitTechEffect()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		FishingQteAutoFactor = 1f;
		FishingQteOnFactor = 1f;
		Dictionary<int, HashSet<int>> effectType2TechIdsMap = FishingModel.Instance.EffectType2TechIdsMap;
		if (effectType2TechIdsMap.TryGetValue(11, out var value))
		{
			foreach (int item in value)
			{
				if (FishingModel.Instance.GetFishingTechUnlock(item))
				{
					FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(item);
					int techEffectId = fishingTechById.Effect(0);
					FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
					FishingQteAutoFactor += (float)fishingTechEffectById.Params(0) * 0.01f;
				}
			}
		}
		if (!effectType2TechIdsMap.TryGetValue(10, out var value2))
		{
			return;
		}
		foreach (int item2 in value2)
		{
			if (FishingModel.Instance.GetFishingTechUnlock(item2))
			{
				FishingTech fishingTechById2 = FishingConfig.Instance.GetFishingTechById(item2);
				int techEffectId2 = fishingTechById2.Effect(0);
				FishingTechEffect fishingTechEffectById2 = FishingConfig.Instance.GetFishingTechEffectById(techEffectId2);
				FishingQteOnFactor += (float)fishingTechEffectById2.Params(0) * 0.01f;
			}
		}
	}

	private void InitialConfig()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		GameDbConfig = FishingConfig.Instance.GetFishingQteConfig(CurrentGameplayId);
		if (GameDbConfig.HasValue)
		{
			GameDbConfigProxy = new FishingQteConfigDbProxy(GameDbConfig.Value);
		}
		else
		{
			GameDbConfigProxy = null;
		}
	}

	public void EnterNextRound()
	{
		GameInfo.CurrentRound = Math.Min(GameInfo.CurrentRound + 1, GameInfo.MaxRound);
		if (GameInfo.CurrentRound != GameInfo.MaxRound)
		{
			GameInfo.CurrentScore -= GameConfig.MaxScore;
		}
		else
		{
			GameInfo.SetGameStage(EFishingQteStage.End);
		}
	}

	public void OnQteOn()
	{
		GameInfo.CurrentScore += HitAreaScore;
		AccumulatePerfectCombo++;
	}

	public void OnPerfectOn()
	{
		GameInfo.CurrentScore += PerfectScore;
		AccumulatePerfectCombo++;
	}

	public void OnMissOn()
	{
		GameInfo.CurrentScore = Math.Max(0f, GameInfo.CurrentScore - (float)GameConfig.MistakeScore);
		AccumulatePerfectCombo = 0;
	}

	private void RefreshAccumulatePerfectCombo()
	{
		int accumulatePerfectCombo = AccumulatePerfectCombo;
		GameInfo.CursorSpeed = RefreshInfoByKey(accumulatePerfectCombo, GameConfig.CursorSpeed);
		GameInfo.RingSpeed = RefreshInfoByKey(accumulatePerfectCombo, GameConfig.RouletteRotateSpeed);
		GameInfo.PerfectAppearRate = RefreshInfoByKey(accumulatePerfectCombo, GameConfig.PerfectAppearRate);
	}

	private int RefreshInfoByKey(int currentKey, Dictionary<int, int> keyValueMap)
	{
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(keyValueMap);
		for (int i = 0; i < list.Count; i++)
		{
			int key = list[i].Key;
			int value = list[i].Value;
			if (i < list.Count - 1)
			{
				int key2 = list[i + 1].Key;
				if (key <= currentKey && currentKey < key2)
				{
					return value;
				}
				continue;
			}
			return value;
		}
		return 0;
	}

	public void SetTempGetDataListFromServer(IEnumerable<FishingItemInfo> dataList, EFishingQteGetItemTagType tagType)
	{
		foreach (FishingItemInfo data in dataList)
		{
			DockyardItemBlockOriginalData dockyardItemBlockOriginalData = new DockyardItemBlockOriginalData(data);
			TempGetDataMap[data.IncrId] = dockyardItemBlockOriginalData;
			TempGetDataTagMap[data.IncrId] = tagType;
			TempGetDataList.Add(dockyardItemBlockOriginalData);
		}
	}

	public List<DockyardItemBlockOriginalData> GetTempGetDataList()
	{
		List<DockyardItemBlockOriginalData> result = new List<DockyardItemBlockOriginalData>(TempGetDataMap.Values);
		TempGetDataMap.Clear();
		TempGetDataTagMap.Clear();
		TempGetDataList.Clear();
		return result;
	}

	public DockyardItemBlockOriginalData? ShiftTempGetData()
	{
		if (TempGetDataList.Count == 0)
		{
			return null;
		}
		DockyardItemBlockOriginalData result = TempGetDataList[0];
		TempGetDataList.RemoveAt(0);
		return result;
	}

	public bool IsTempGetDataEmpty()
	{
		return TempGetDataList.Count == 0;
	}

	public EFishingQteGetItemTagType GetTempGetDataTag(int incId)
	{
		if (TempGetDataTagMap.TryGetValue(incId, out var value))
		{
			return value;
		}
		return EFishingQteGetItemTagType.None;
	}

	public static FishingQteModel GetOrCreateInstance()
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
		_Instance = new FishingQteModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FishingQteModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
