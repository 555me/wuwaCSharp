using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Aki.Protocol;
using UnrealEngine;

public class CombatLog : Singleton
{
	public enum ELogType
	{
		Info,
		Debug,
		Warn,
		Error
	}

	public enum EDebugModule
	{
		Notify,
		Request,
		Ai,
		Buff,
		Cue,
		Skill,
		Hit,
		Control,
		Animation,
		Caught,
		Message,
		LogicState,
		Move,
		StateMachine,
		StateMachineNew,
		Actor,
		Material,
		Part,
		UnifiedState,
		BehaviorTree,
		FightState,
		Attribute,
		PassiveSkill,
		Bullet,
		BattleUi,
		Damage,
		Death,
		LockOn,
		Vehicle
	}

	public HashSet<EDebugModule> DebugCombatInfo = new HashSet<EDebugModule>();

	[StaticVariableRuleIgnore]
	private static StringBuilder Sb;

	private static CombatLog? _instance;

	public static CombatLog Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CombatLog();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void GetEntityLogInfo(Entity? entity, out long entityId, out string entityTypeName, out string actorName)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		entityId = 0L;
		entityTypeName = string.Empty;
		actorName = string.Empty;
		if (entity == null)
		{
			return;
		}
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			entityId = component.GetCreatureDataId();
			entityTypeName = Enum.GetName<EEntityType>(component.GetEntityType()) ?? string.Empty;
		}
		CharacterActorComponent component2 = entity.GetComponent<CharacterActorComponent>();
		if (component2 != null)
		{
			TsBaseCharacter actor = component2.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
			{
				actorName = ((UnrealUObject)component2.Actor).GetName();
			}
		}
	}

	private void LogInternal(int logType, EDebugModule flag, long entityId, string entityTypeName, string actorName, string message, ReadOnlySpan<(string, object?)> pairs, Exception? stack = null)
	{
		string text = $"[{flag}][EntityId:{entityId}:{entityTypeName}:{actorName}] {message}";
		switch ((ELogType)logType)
		{
		case ELogType.Info:
			Log.Instance.Info((ELogModule)147, (ELogAuthor)14, text, pairs);
			break;
		case ELogType.Warn:
			Log.Instance.Warn((ELogModule)147, (ELogAuthor)14, text, pairs);
			break;
		case ELogType.Error:
			if (stack != null)
			{
				Log.Instance.ErrorWithStack((ELogModule)147, (ELogAuthor)14, text, stack, pairs);
			}
			else
			{
				Log.Instance.Error((ELogModule)147, (ELogAuthor)14, text, pairs);
			}
			break;
		case ELogType.Debug:
			break;
		}
	}

	public void Info(EDebugModule flag, Entity? entity, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (Log.Instance.CheckInfo())
		{
			GetEntityLogInfo(entity, out long entityId, out string entityTypeName, out string actorName);
			LogInternal(0, flag, entityId, entityTypeName, actorName, message, pairs);
		}
	}

	public void Info(EDebugModule flag, long entityId, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (Log.Instance.CheckInfo())
		{
			LogInternal(0, flag, entityId, string.Empty, string.Empty, message, pairs);
		}
	}

	[Conditional("DEBUG")]
	public void Debug(EDebugModule flag, Entity? entity, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	[Conditional("DEBUG")]
	public void Debug(EDebugModule flag, long entityId, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	[Conditional("DEBUG")]
	public void DebugEx(EDebugModule flag, Entity? entity, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	[Conditional("DEBUG")]
	public void DebugEx(EDebugModule flag, long entityId, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public void Warn(EDebugModule flag, Entity? entity, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (Log.Instance.CheckWarn())
		{
			GetEntityLogInfo(entity, out long entityId, out string entityTypeName, out string actorName);
			LogInternal(2, flag, entityId, entityTypeName, actorName, message, pairs);
		}
	}

	public void Warn(EDebugModule flag, long entityId, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (Log.Instance.CheckWarn())
		{
			LogInternal(2, flag, entityId, string.Empty, string.Empty, message, pairs);
		}
	}

	public void Error(EDebugModule flag, Entity? entity, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		GetEntityLogInfo(entity, out long entityId, out string entityTypeName, out string actorName);
		StringBuilder sb = Sb;
		sb.Clear();
		sb.Append(message);
		ReadOnlySpan<(string, object)> readOnlySpan = pairs;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			(string, object) tuple = readOnlySpan[i];
			string item = tuple.Item1;
			object item2 = tuple.Item2;
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder);
			handler.AppendLiteral("[");
			handler.AppendFormatted(item);
			handler.AppendLiteral(":");
			handler.AppendFormatted((item2 != null) ? item2.ToString() : "null");
			handler.AppendLiteral("]");
			stringBuilder.Append(ref handler);
		}
		sb.ToString();
		LogInternal(3, flag, entityId, entityTypeName, actorName, message, pairs);
	}

	public void Error(EDebugModule flag, long entityId, string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		StringBuilder sb = Sb;
		sb.Clear();
		sb.Append(message);
		ReadOnlySpan<(string, object)> readOnlySpan = pairs;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			(string, object) tuple = readOnlySpan[i];
			string item = tuple.Item1;
			object item2 = tuple.Item2;
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder);
			handler.AppendLiteral("[");
			handler.AppendFormatted(item);
			handler.AppendLiteral(":");
			handler.AppendFormatted((item2 != null) ? item2.ToString() : "null");
			handler.AppendLiteral("]");
			stringBuilder.Append(ref handler);
		}
		LogInternal(3, flag, entityId, string.Empty, string.Empty, message, pairs);
	}

	[Conditional("DEBUG")]
	private void PrintOnScreen(string message, FLinearColor color)
	{
	}

	public void ErrorWithStack(EDebugModule flag, Entity? entity, string message, Exception e, params ReadOnlySpan<(string, object?)> pairs)
	{
		GetEntityLogInfo(entity, out long entityId, out string entityTypeName, out string actorName);
		LogInternal(3, flag, entityId, entityTypeName, actorName, message, pairs, e);
	}

	public void ErrorWithStack(EDebugModule flag, long entityId, string message, Exception e, params ReadOnlySpan<(string, object?)> pairs)
	{
		LogInternal(3, flag, entityId, string.Empty, string.Empty, message, pairs, e);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CombatLog? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CombatLog()
	{
		Sb = new StringBuilder(256);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
