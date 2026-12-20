using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;

[Model(0)]
public class MapExploreToolModel : ModelBase
{
	private readonly Dictionary<ERouletteSkillId, ERouletteExploreId> MapSkillToPhantomSkill = new Dictionary<ERouletteSkillId, ERouletteExploreId>();

	private readonly Dictionary<ERouletteExploreId, Dictionary<ErrorCode, EMapExploreToolCheckTipId>> RespCodeToTipsId = new Dictionary<ERouletteExploreId, Dictionary<ErrorCode, EMapExploreToolCheckTipId>>();

	private readonly Dictionary<ERouletteExploreId, EMapExploreToolCheckTipId> SkillToNotEnoughTipsId = new Dictionary<ERouletteExploreId, EMapExploreToolCheckTipId>();

	private readonly Dictionary<ERouletteExploreId, HashSet<ErrorCode>> SkillToSuccessRespCode = new Dictionary<ERouletteExploreId, HashSet<ErrorCode>>();

	private readonly Dictionary<ERouletteExploreId, HashSet<ErrorCode>> SkillToCheckPassRespCode = new Dictionary<ERouletteExploreId, HashSet<ErrorCode>>();

	private bool CharExploreSkillIsBusy;

	private readonly Dictionary<ERouletteExploreId, int> SkillToExploreToolPlaceNum = new Dictionary<ERouletteExploreId, int>();

	private static MapExploreToolModel? _Instance;

	public static MapExploreToolModel Instance => _Instance;

	protected override bool OnInit()
	{
		MapSkillToPhantomSkill.Add(ERouletteSkillId.临时传送, ERouletteExploreId.临时传送);
		MapSkillToPhantomSkill.Add(ERouletteSkillId.声匣探测, ERouletteExploreId.声匣探测);
		MapSkillToPhantomSkill.Add(ERouletteSkillId.物资探测, ERouletteExploreId.物资探测);
		RespCodeToTipsId.Add(ERouletteExploreId.临时传送, new Dictionary<ErrorCode, EMapExploreToolCheckTipId>
		{
			{
				(ErrorCode)900039,
				EMapExploreToolCheckTipId.IllegalExploreToolUsingPos
			},
			{
				(ErrorCode)1900008,
				EMapExploreToolCheckTipId.InFight
			},
			{
				(ErrorCode)1500059,
				EMapExploreToolCheckTipId.NotHost
			},
			{
				(ErrorCode)1900012,
				EMapExploreToolCheckTipId.TempTeleporterCostNotEnough
			}
		});
		RespCodeToTipsId.Add(ERouletteExploreId.声匣探测, new Dictionary<ErrorCode, EMapExploreToolCheckTipId>
		{
			{
				(ErrorCode)900039,
				EMapExploreToolCheckTipId.IllegalExploreToolUsingPos
			},
			{
				(ErrorCode)1900008,
				EMapExploreToolCheckTipId.InFight
			},
			{
				(ErrorCode)1500059,
				EMapExploreToolCheckTipId.NotHost
			},
			{
				(ErrorCode)1900009,
				EMapExploreToolCheckTipId.NotHaveCountryAccess
			},
			{
				(ErrorCode)1900010,
				EMapExploreToolCheckTipId.SoundBoxUseReachLimit
			},
			{
				(ErrorCode)1900011,
				EMapExploreToolCheckTipId.Exolore_ShengXiaNoDetect
			},
			{
				(ErrorCode)1900097,
				EMapExploreToolCheckTipId.SoundBoxAllCollected
			},
			{
				(ErrorCode)1900012,
				EMapExploreToolCheckTipId.SoundBoxDetectorCostNotEnough
			}
		});
		RespCodeToTipsId.Add(ERouletteExploreId.物资探测, new Dictionary<ErrorCode, EMapExploreToolCheckTipId>
		{
			{
				(ErrorCode)900039,
				EMapExploreToolCheckTipId.IllegalExploreToolUsingPos
			},
			{
				(ErrorCode)1900008,
				EMapExploreToolCheckTipId.InFight
			},
			{
				(ErrorCode)1500059,
				EMapExploreToolCheckTipId.NotHost
			},
			{
				(ErrorCode)1900009,
				EMapExploreToolCheckTipId.NotHaveCountryAccess
			}
		});
		SkillToNotEnoughTipsId.Add(ERouletteExploreId.临时传送, EMapExploreToolCheckTipId.TempTeleporterCostNotEnough);
		SkillToNotEnoughTipsId.Add(ERouletteExploreId.声匣探测, EMapExploreToolCheckTipId.SoundBoxDetectorCostNotEnough);
		SkillToSuccessRespCode.Add(ERouletteExploreId.声匣探测, new HashSet<ErrorCode>
		{
			(ErrorCode)0,
			(ErrorCode)1900010
		});
		SkillToSuccessRespCode.Add(ERouletteExploreId.物资探测, new HashSet<ErrorCode>
		{
			(ErrorCode)0,
			(ErrorCode)1900015
		});
		SkillToSuccessRespCode.Add(ERouletteExploreId.临时传送, new HashSet<ErrorCode> { (ErrorCode)0 });
		SkillToCheckPassRespCode.Add(ERouletteExploreId.声匣探测, new HashSet<ErrorCode> { (ErrorCode)1900021 });
		SkillToCheckPassRespCode.Add(ERouletteExploreId.物资探测, new HashSet<ErrorCode>
		{
			(ErrorCode)1900021,
			(ErrorCode)1900015
		});
		SkillToCheckPassRespCode.Add(ERouletteExploreId.临时传送, new HashSet<ErrorCode> { (ErrorCode)1900021 });
		CharExploreSkillIsBusy = false;
		EventSystem.Instance.Add<DynamicMarkCreateInfo>(EEventName.CreateMapMark, OnCreateMapMark);
		EventSystem.Instance.Add<EMarkType, int>(EEventName.RemoveMapMark, OnRemoveMapMark);
		return true;
	}

	protected override bool OnClear()
	{
		MapSkillToPhantomSkill.Clear();
		RespCodeToTipsId.Clear();
		SkillToNotEnoughTipsId.Clear();
		SkillToSuccessRespCode.Clear();
		SkillToExploreToolPlaceNum.Clear();
		CharExploreSkillIsBusy = false;
		EventSystem.Instance.Remove(EEventName.CreateMapMark, (Delegate)new Action<DynamicMarkCreateInfo>(OnCreateMapMark));
		EventSystem.Instance.Remove(EEventName.RemoveMapMark, (Delegate)new Action<EMarkType, int>(OnRemoveMapMark));
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		CharExploreSkillIsBusy = false;
		return true;
	}

	protected override bool OnChangeMode()
	{
		return true;
	}

	private void OnCreateMapMark(DynamicMarkCreateInfo info)
	{
		switch (info.MarkType)
		{
		case EMarkType.TemporaryTeleport:
		{
			int markCountByType4 = MapModel.Instance.GetMarkCountByType(info.MarkType);
			SetToolPlaceNum(ERouletteExploreId.临时传送, markCountByType4, isAdd: true);
			break;
		}
		case EMarkType.TreasureBoxDetector:
		{
			int markCountByType3 = MapModel.Instance.GetMarkCountByType(info.MarkType);
			SetToolPlaceNum(ERouletteExploreId.物资探测, markCountByType3, isAdd: true);
			break;
		}
		case EMarkType.SoundBox:
		case EMarkType.CalmingWindBell:
		{
			int markCountByType = MapModel.Instance.GetMarkCountByType(EMarkType.SoundBox);
			int markCountByType2 = MapModel.Instance.GetMarkCountByType(EMarkType.CalmingWindBell);
			SetToolPlaceNum(ERouletteExploreId.声匣探测, markCountByType + markCountByType2, isAdd: true);
			break;
		}
		case EMarkType.TreasureBox:
		case EMarkType.FixedSceneGameplay:
		case EMarkType.LandscapeMark:
			break;
		}
	}

	private void OnRemoveMapMark(EMarkType markType, int markId)
	{
		switch (markType)
		{
		case EMarkType.TemporaryTeleport:
		{
			int markCountByType4 = MapModel.Instance.GetMarkCountByType(markType);
			SetToolPlaceNum(ERouletteExploreId.临时传送, markCountByType4, isAdd: false);
			break;
		}
		case EMarkType.TreasureBoxDetector:
		{
			int markCountByType3 = MapModel.Instance.GetMarkCountByType(markType);
			SetToolPlaceNum(ERouletteExploreId.物资探测, markCountByType3, isAdd: false);
			break;
		}
		case EMarkType.SoundBox:
		case EMarkType.CalmingWindBell:
		{
			int markCountByType = MapModel.Instance.GetMarkCountByType(EMarkType.SoundBox);
			int markCountByType2 = MapModel.Instance.GetMarkCountByType(EMarkType.CalmingWindBell);
			SetToolPlaceNum(ERouletteExploreId.声匣探测, markCountByType + markCountByType2, isAdd: false);
			break;
		}
		case EMarkType.TreasureBox:
		case EMarkType.FixedSceneGameplay:
		case EMarkType.LandscapeMark:
			break;
		}
	}

	public ERouletteExploreId? GetPhantomSkillIdBySkillId(int skillId)
	{
		if (MapSkillToPhantomSkill.TryGetValue((ERouletteSkillId)skillId, out var value))
		{
			return value;
		}
		return null;
	}

	public EMapExploreToolCheckTipId? GetRespTipsId(MapExploreToolUsingInfo usingInfo, ExploreToolResponse response)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (RespCodeToTipsId.TryGetValue((ERouletteExploreId)usingInfo.PhantomSkillId, out Dictionary<ErrorCode, EMapExploreToolCheckTipId> value) && response.Content.HasValue && value.TryGetValue(response.GetErrorCode(), out var value2))
		{
			return value2;
		}
		return null;
	}

	public EMapExploreToolCheckTipId? GetNotEnoughTipsId(MapExploreToolUsingInfo usingInfo)
	{
		if (SkillToNotEnoughTipsId.TryGetValue((ERouletteExploreId)usingInfo.PhantomSkillId, out var value))
		{
			return value;
		}
		return null;
	}

	public EConfirmBoxConfigId? GetConfirmBoxId(MapExploreToolUsingInfo usingInfo, ExploreToolResponse response = null)
	{
		bool flag = response == null;
		switch ((ERouletteExploreId)usingInfo.PhantomSkillId)
		{
		case ERouletteExploreId.临时传送:
			if (flag)
			{
				return IsToolReachPlaceLimit((ERouletteExploreId)usingInfo.PhantomSkillId) ? EConfirmBoxConfigId.UseTempTeleportPointerAtLimit : EConfirmBoxConfigId.UseTempTeleportPointer;
			}
			return null;
		case ERouletteExploreId.声匣探测:
			if (!flag)
			{
				if (IsRespMeanCheckPass(usingInfo, response))
				{
					return EConfirmBoxConfigId.UseSoundBoxDetector;
				}
				return null;
			}
			if (!IsToolReachPlaceLimit((ERouletteExploreId)usingInfo.PhantomSkillId))
			{
				return EConfirmBoxConfigId.UseSoundBoxDetector;
			}
			return null;
		case ERouletteExploreId.物资探测:
			if (flag)
			{
				if (!IsToolReachPlaceLimit((ERouletteExploreId)usingInfo.PhantomSkillId))
				{
					return null;
				}
				return EConfirmBoxConfigId.UseTreasureBoxDetectorAtLimit;
			}
			return null;
		default:
			return null;
		}
	}

	public bool ShowCostConfirmBox(MapExploreToolUsingInfo usingInfo, ExploreToolResponse response = null)
	{
		bool flag = response == null;
		switch ((ERouletteExploreId)usingInfo.PhantomSkillId)
		{
		case ERouletteExploreId.临时传送:
			if (flag)
			{
				return true;
			}
			break;
		case ERouletteExploreId.声匣探测:
			if (!flag && IsRespMeanCheckPass(usingInfo, response))
			{
				return true;
			}
			break;
		case ERouletteExploreId.物资探测:
			if (flag)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public bool IsRespMeanSuccess(MapExploreToolUsingInfo usingInfo, ExploreToolResponse response)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (SkillToSuccessRespCode.TryGetValue((ERouletteExploreId)usingInfo.PhantomSkillId, out HashSet<ErrorCode> value))
		{
			if (response.Content.HasValue)
			{
				return value.Contains(response.GetErrorCode());
			}
			return false;
		}
		return false;
	}

	public bool IsRespMeanCheckPass(MapExploreToolUsingInfo usingInfo, ExploreToolResponse response)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (SkillToCheckPassRespCode.TryGetValue((ERouletteExploreId)usingInfo.PhantomSkillId, out HashSet<ErrorCode> value))
		{
			if (response.Content.HasValue)
			{
				return value.Contains(response.GetErrorCode());
			}
			return false;
		}
		return false;
	}

	public void SetCharExploreSkillBusy(bool isBusy)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("OldVal", CharExploreSkillIsBusy);
		buffer[1] = ("NewVal", isBusy);
		instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 设置CharExploreSkillBusy", (ReadOnlySpan<(string, object)>)buffer);
		CharExploreSkillIsBusy = isBusy;
	}

	public bool GetCharExploreSkillBusy()
	{
		return CharExploreSkillIsBusy;
	}

	public int? GetToolPlaceLimit(ERouletteExploreId phantomSkillId)
	{
		return phantomSkillId switch
		{
			ERouletteExploreId.临时传送 => (int?)RouletteConfig.Instance.GetTempTeleporterPlaceLimit(), 
			ERouletteExploreId.物资探测 => RouletteConfig.Instance.GetTreasureBoxDetectorPlaceLimit(), 
			ERouletteExploreId.声匣探测 => RouletteConfig.Instance.GetSoundBoxPlaceLimit(), 
			_ => null, 
		};
	}

	public bool IsToolHasPlaceLimit(ERouletteExploreId phantomSkillId)
	{
		if (GetToolPlaceLimit(phantomSkillId).HasValue)
		{
			return true;
		}
		return false;
	}

	public bool IsToolReachPlaceLimit(ERouletteExploreId phantomSkillId)
	{
		int? toolPlaceLimit = GetToolPlaceLimit(phantomSkillId);
		if (!toolPlaceLimit.HasValue)
		{
			return false;
		}
		int? toolPlaceNum = GetToolPlaceNum(phantomSkillId);
		if (toolPlaceNum.HasValue && toolPlaceNum.Value >= toolPlaceLimit.Value)
		{
			return true;
		}
		return false;
	}

	public int? GetToolPlaceNum(ERouletteExploreId phantomSkillId)
	{
		if (SkillToExploreToolPlaceNum.TryGetValue(phantomSkillId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetToolPlaceNum(ERouletteExploreId phantomSkillId, int placeNum, bool isAdd)
	{
		int? num = null;
		if (SkillToExploreToolPlaceNum.TryGetValue(phantomSkillId, out var value))
		{
			num = value;
		}
		if (!num.HasValue || placeNum != num.Value)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PhantomSkillId", phantomSkillId);
			buffer[1] = ("PlaceNum", placeNum);
			instance.Info((ELogModule)61, (ELogAuthor)40, "[MapExploreTool] 设置ToolPlaceNum", (ReadOnlySpan<(string, object)>)buffer);
			if (SkillToExploreToolPlaceNum.ContainsKey(phantomSkillId))
			{
				SkillToExploreToolPlaceNum[phantomSkillId] = placeNum;
			}
			else
			{
				SkillToExploreToolPlaceNum.Add(phantomSkillId, placeNum);
			}
			EventSystem.Instance.Emit(EEventName.OnMapExploreToolPlaceNumUpdated, phantomSkillId, placeNum);
		}
	}

	public static MapExploreToolModel GetOrCreateInstance()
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
		_Instance = new MapExploreToolModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapExploreToolModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
