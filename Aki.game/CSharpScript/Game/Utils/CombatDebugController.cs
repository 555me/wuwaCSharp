using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.CombatMessage;
using CSharpScript.Game.Utils.CombatDebug;

namespace CSharpScript.Game.Utils;

[Controller(0)]
public class CombatDebugController : ControllerBase
{
	public const int REFRESH_SERVER_INFO_PERIOD = 300;

	public readonly CombatScriptHelper ScriptHelper = new CombatScriptHelper();

	private readonly Dictionary<EMessageId, bool> LogMessageWhiteMap = new Dictionary<EMessageId, bool>
	{
		[(EMessageId)26651] = true,
		[(EMessageId)24920] = true,
		[(EMessageId)18235] = true,
		[(EMessageId)22910] = true,
		[(EMessageId)23377] = true,
		[(EMessageId)23817] = true,
		[(EMessageId)26944] = true,
		[(EMessageId)27600] = true,
		[(EMessageId)26339] = true,
		[(EMessageId)18734] = true,
		[(EMessageId)23588] = true,
		[(EMessageId)24355] = true,
		[(EMessageId)23681] = true,
		[(EMessageId)24210] = true,
		[(EMessageId)18793] = true,
		[(EMessageId)20341] = true,
		[(EMessageId)16810] = true,
		[(EMessageId)24865] = true,
		[(EMessageId)29044] = true,
		[(EMessageId)27968] = true,
		[(EMessageId)26203] = true,
		[(EMessageId)23484] = true,
		[(EMessageId)22298] = true,
		[(EMessageId)29629] = true,
		[(EMessageId)27674] = true,
		[(EMessageId)28938] = true,
		[(EMessageId)24344] = true,
		[(EMessageId)27441] = true,
		[(EMessageId)16588] = true,
		[(EMessageId)25587] = true
	};

	private readonly Dictionary<int, double> RequestTimeStamps = new Dictionary<int, double>();

	private readonly Dictionary<int, string> ActiveEntityIdCache = new Dictionary<int, string>();

	private readonly Dictionary<EAttributeType, string> AttributeNameCache = new Dictionary<EAttributeType, string>();

	private static CombatDebugController? _Instance;

	public int DebugEntityId
	{
		get
		{
			return DebugEntitySelection.Instance.GetPrimary();
		}
		set
		{
			DebugEntitySelection.Instance.SetPrimary(value);
		}
	}

	public static CombatDebugController Instance => _Instance;

	public void CombatInfoMessage(CombatLog.EDebugModule flag, EMessageId messageName, CombatCommon? combatCommon = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (CombatLog.Instance.DebugCombatInfo.Contains(flag) && LogMessageWhiteMap.TryGetValue(messageName, out var value) && value)
		{
			if (combatCommon != null)
			{
				long value2 = MathUtils.Instance.LongToBigInt(combatCommon.EntityId);
				long value3 = MathUtils.Instance.LongToNumber(combatCommon.Originator);
				string text = $"[Message][{flag}][{messageName}][EntityId:{value2}][PlayerId:{value3}]";
				Log.Instance.Info((ELogModule)147, (ELogAuthor)14, text, default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				string text2 = $"[Message][{flag}][{messageName}]";
				Log.Instance.Info((ELogModule)147, (ELogAuthor)14, text2, default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public void CombatContextInfoMessage(CombatLog.EDebugModule flag, EMessageId messageName, CombatRequestData? requestData = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (CombatLog.Instance.DebugCombatInfo.Contains(CombatLog.EDebugModule.Message) && LogMessageWhiteMap.TryGetValue(messageName, out var value) && value)
		{
			CombatCommon val = ((requestData != null) ? requestData.CombatCommon : null);
			if (val != null)
			{
				long value2 = MathUtils.Instance.LongToBigInt(val.EntityId);
				long value3 = MathUtils.Instance.LongToNumber(val.Originator);
				long value4 = MathUtils.Instance.LongToBigInt(val.MessageId);
				long value5 = MathUtils.Instance.LongToBigInt(val.PreMessageId);
				string text = $"[Message][{flag}][{messageName}][EntityId:{value2}][PlayerId:{value3}][MessageId:{value4}][PreMessageId:{value5}]";
				Log.Instance.Info((ELogModule)147, (ELogAuthor)51, text, default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public void DataReport(string eventName, string data)
	{
	}

	public string FilterCmd(string script)
	{
		ScriptHelper.Init();
		return ScriptHelper.FilterCmd(script);
	}

	private void RefreshPlayerServerDebugInfo(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		RoleBuffComponent roleBuffComponent = ((val != null) ? val.GetComponent<RoleBuffComponent>() : null);
		if (roleBuffComponent != null)
		{
			PlayerBuffComponent? formationBuffComp = roleBuffComponent.GetFormationBuffComp();
			((formationBuffComp != null) ? ((EntityComponent)formationBuffComp).Entity.GetComponent<CharacterGasDebugComponent>() : null)?.ServerDebugInfoRequest();
		}
	}

	public void RefreshServerDebugInfo()
	{
		Dictionary<int, string> activeEntityIds = DebugEntitySelection.Instance.GetActiveEntityIds(ActiveEntityIdCache);
		List<int> list = new List<int>();
		foreach (int key in RequestTimeStamps.Keys)
		{
			if (!activeEntityIds.ContainsKey(key))
			{
				list.Add(key);
			}
		}
		foreach (int item in list)
		{
			RequestTimeStamps.Remove(item);
		}
		foreach (int key2 in activeEntityIds.Keys)
		{
			RefreshEntityServerDebugInfo(key2);
		}
	}

	private void RefreshEntityServerDebugInfo(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		CharacterGasDebugComponent characterGasDebugComponent = ((val != null) ? val.GetComponent<CharacterGasDebugComponent>() : null);
		if (characterGasDebugComponent != null && !(Time.Instance.Now - (RequestTimeStamps.TryGetValue(entityId, out var value) ? value : 0.0) < 300.0))
		{
			RequestTimeStamps[entityId] = Time.Instance.Now;
			characterGasDebugComponent.ServerDebugInfoRequest();
			RefreshPlayerServerDebugInfo(entityId);
		}
	}

	public static CombatDebugController GetOrCreateInstance()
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
		_Instance = new CombatDebugController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CombatDebugController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
