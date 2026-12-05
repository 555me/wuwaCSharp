using System;
using AkiClient.Game.Aki.Data.Level.SummonGongduola;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.GongduolaSummon;

[Model(0)]
public class GongduolaSummonModel : ModelBase
{
	public readonly string CancelSummonAmPath = "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_CancelSummon.AM_CancelSummon";

	public readonly string SummonAmPath = "/Game/Aki/Character/NPC/AlienNPC/Level_B/SB1Gongduola3/BaseAnim/AM_Summon.AM_Summon";

	private readonly string ConfigDaPath = "/Game/Aki/Data/Level/SummonGongduola/DA_SummonGongduolaConfig.DA_SummonGongduolaConfig";

	public BaseActorComponent? SummonedActorComp;

	public Vector? SummonLocation;

	public Rotator? SummonRotation;

	public Vector? SummonGravityDir;

	public BP_SummonGongduolaConfig_C? SummonConfig;

	public readonly string BanInputReason = "SummonGongduola Ban Input";

	public bool IsLoaded;

	private static GongduolaSummonModel? _Instance;

	public static GongduolaSummonModel Instance => _Instance;

	protected override bool OnInit()
	{
		ResourceSystem.Instance.LoadAsync<BP_SummonGongduolaConfig_C>(ConfigDaPath, (Action<BP_SummonGongduolaConfig_C, string>)((BP_SummonGongduolaConfig_C? result, string _) =>
		{
			if (result == null || !((UnrealObject)result).IsValid())
			{
				Log.Instance.Error((ELogModule)264, (ELogAuthor)32, "[GongduolaSummonModel] Load Config DA Failed", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				SummonConfig = result;
				IsLoaded = true;
			}
		}), 100, "js_undefined");
		return true;
	}

	public static GongduolaSummonModel GetOrCreateInstance()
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
		_Instance = new GongduolaSummonModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GongduolaSummonModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
