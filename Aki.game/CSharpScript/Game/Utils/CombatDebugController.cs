using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.CombatMessage;

namespace CSharpScript.Game.Utils;

[Controller(0)]
public class CombatDebugController : ControllerBase
{
	public int DebugEntityId;

	public const int REFRESH_SERVER_INFO_PERIOD = 300;

	public readonly CombatScriptHelper ScriptHelper = new CombatScriptHelper();

	private readonly Dictionary<EMessageId, bool> LogMessageWhiteMap = new Dictionary<EMessageId, bool>
	{
		[(EMessageId)17489] = true,
		[(EMessageId)19130] = true,
		[(EMessageId)28732] = true,
		[(EMessageId)15873] = true,
		[(EMessageId)26657] = true,
		[(EMessageId)26359] = true,
		[(EMessageId)18260] = true,
		[(EMessageId)17530] = true,
		[(EMessageId)26500] = true,
		[(EMessageId)18681] = true,
		[(EMessageId)22158] = true,
		[(EMessageId)20656] = true,
		[(EMessageId)19915] = true,
		[(EMessageId)19813] = true,
		[(EMessageId)27580] = true,
		[(EMessageId)21435] = true,
		[(EMessageId)17711] = true,
		[(EMessageId)25764] = true,
		[(EMessageId)26008] = true,
		[(EMessageId)27390] = true,
		[(EMessageId)26510] = true,
		[(EMessageId)24482] = true,
		[(EMessageId)23601] = true,
		[(EMessageId)24970] = true,
		[(EMessageId)16553] = true,
		[(EMessageId)26992] = true,
		[(EMessageId)21297] = true,
		[(EMessageId)26903] = true,
		[(EMessageId)15998] = true,
		[(EMessageId)19792] = true
	};

	private double RequestTimeStamp;

	private readonly Dictionary<EAttributeType, string> AttributeNameCache = new Dictionary<EAttributeType, string>();

	private static CombatDebugController? _Instance;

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
				Log.Instance.Info((ELogModule)144, (ELogAuthor)14, text, default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				string text2 = $"[Message][{flag}][{messageName}]";
				Log.Instance.Info((ELogModule)144, (ELogAuthor)14, text2, default(ReadOnlySpan<(string, object)>));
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
				Log.Instance.Info((ELogModule)144, (ELogAuthor)51, text, default(ReadOnlySpan<(string, object)>));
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

	private void RefreshPlayerServerDebugInfo()
	{
		if (DebugEntityId != 0)
		{
			Entity val = EntitySystem.Instance.Get(DebugEntityId);
			RoleBuffComponent roleBuffComponent = ((val != null) ? val.GetComponent<RoleBuffComponent>() : null);
			if (roleBuffComponent != null)
			{
				PlayerBuffComponent? formationBuffComp = roleBuffComponent.GetFormationBuffComp();
				((formationBuffComp != null) ? ((EntityComponent)formationBuffComp).Entity.GetComponent<CharacterGasDebugComponent>() : null)?.ServerDebugInfoRequest();
			}
		}
	}

	public void RefreshServerDebugInfo()
	{
		if (DebugEntityId != 0)
		{
			Entity val = EntitySystem.Instance.Get(DebugEntityId);
			CharacterGasDebugComponent characterGasDebugComponent = ((val != null) ? val.GetComponent<CharacterGasDebugComponent>() : null);
			if (characterGasDebugComponent != null && !(Time.Instance.Now - RequestTimeStamp < 300.0))
			{
				RequestTimeStamp = Time.Instance.Now;
				characterGasDebugComponent?.ServerDebugInfoRequest();
				RefreshPlayerServerDebugInfo();
			}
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
