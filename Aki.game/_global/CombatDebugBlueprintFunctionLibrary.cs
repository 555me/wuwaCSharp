using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.AI.StateMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Utils;
using Google.Protobuf.Collections;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Utils/CombatDebugBlueprintFunctionLibrary.CombatDebugBlueprintFunctionLibrary_C")]
public class CombatDebugBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AddPassiveSkillForDebug_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long passiveSkillId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RemovePassiveSkillForDebug_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public long passiveSkillId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDebugMonsterMovePath_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDebugMonsterMovePath_FunctionParams
	{
		[FieldOffset(0)]
		public bool value;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDebugMonsterControl_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDebugMonsterControl_FunctionParams
	{
		[FieldOffset(0)]
		public bool value;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OpenMonsterServerLogic_FunctionParams
	{
		[FieldOffset(0)]
		public bool value;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsDrawEntityBoxEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDrawEntityBoxEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool isEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __IsDrawEntityBoxInfoEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetDrawEntityBoxInfoEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool isEnable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCombatScriptIndexes_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __FilterScript_FunctionParams
	{
		[FieldOffset(0)]
		public FString cmd;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __IsDebugPrintOpened_FunctionParams
	{
		[FieldOffset(0)]
		public FString moduleName;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetDebugPrintOpened_FunctionParams
	{
		[FieldOffset(0)]
		public FString moduleName;

		[FieldOffset(16)]
		public bool isOpen;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TryRefreshServerDebugInfo_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetServerBuffRemainDuration_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetServerBuffTotalDuration_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBuffRemainDuration_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetBuffTotalDuration_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __HasServerBuff_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetAttributeDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetStateAttributeDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetFormationAttributeDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSquadAttributeDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetStateSquadAttributeDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __ExtractInt64ArrayFromString_FunctionParams
	{
		[FieldOffset(0)]
		public FString content;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __ExtractTagNameArrayFromString_FunctionParams
	{
		[FieldOffset(0)]
		public FString content;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetPassiveDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetTagsDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetCueDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __LoadDataTable_FunctionParams
	{
		[FieldOffset(0)]
		public FString assetPath;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetDebugStateMachine_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public byte output;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetSkillDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSkillLogString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ClearSkillLogString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSkillBehaviorLogString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ClearSkillBehaviorLogString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBulletDebugString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetBulletLogString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString filterStr;

		[FieldOffset(24)]
		public nint __WorldContext;

		[FieldOffset(32)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ClearBulletLogString_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEntityDebugMove_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool enable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Utils/CombatDebugBlueprintFunctionLibrary.CombatDebugBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void AddPassiveSkillForDebug(int entityId, long passiveSkillId)
	{
		CharacterPassiveSkillComponent component = EntitySystem.Instance.GetComponent<CharacterPassiveSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.LearnPassiveSkill(passiveSkillId, new AddPassiveSkillParam
			{
				CombatMessageId = -1L,
				PreMessageId = -1L,
				NeedBroadcast = true
			});
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void RemovePassiveSkillForDebug(int entityId, long passiveSkillId)
	{
		CharacterPassiveSkillComponent component = EntitySystem.Instance.GetComponent<CharacterPassiveSkillComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.ForgetPassiveSkill(passiveSkillId, needBroadcast: true);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetDebugMonsterMovePath()
	{
		return CombatDebugDrawController.Instance?.DebugMonsterMovePath ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetDebugMonsterMovePath(bool value)
	{
		CombatDebugDrawController.Instance.DebugMonsterMovePath = value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool GetDebugMonsterControl()
	{
		return CombatDebugDrawController.Instance?.DebugMonsterControl ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetDebugMonsterControl(bool value)
	{
		CombatDebugDrawController.Instance.DebugMonsterControl = value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void OpenMonsterServerLogic(bool value)
	{
		string p = $"CloseMonsterServerLogic#{((!value) ? 1 : 0)}";
		EventSystem.Instance.Emit(EEventName.RunGm, p);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsDrawEntityBoxEnabled()
	{
		return CombatDebugDrawController.Instance?.IsDrawEntityBoxEnabled ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDrawEntityBoxEnabled(bool isEnable)
	{
		CombatDebugDrawController.Instance.IsDrawEntityBoxEnabled = isEnable;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool IsDrawEntityBoxInfoEnabled()
	{
		return CombatDebugDrawController.Instance?.IsDrawEntityBoxInfoEnabled ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetDrawEntityBoxInfoEnabled(bool isEnable)
	{
		CombatDebugDrawController.Instance.IsDrawEntityBoxInfoEnabled = isEnable;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static TArray<string> GetCombatScriptIndexes()
	{
		return CombatDebugController.Instance.ScriptHelper.CombatScriptIndexes;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string FilterScript(string cmd)
	{
		return CombatDebugController.Instance.FilterCmd(cmd);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsDebugPrintOpened(string moduleName)
	{
		if (Enum.TryParse<CombatLog.EDebugModule>(moduleName, out var result))
		{
			return CombatLog.Instance.DebugCombatInfo.Contains(result);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetDebugPrintOpened(string moduleName, bool isOpen)
	{
		if (Enum.TryParse<CombatLog.EDebugModule>(moduleName, out var result))
		{
			if (isOpen)
			{
				CombatLog.Instance.DebugCombatInfo.Add(result);
			}
			else
			{
				CombatLog.Instance.DebugCombatInfo.Remove(result);
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void TryRefreshServerDebugInfo()
	{
		CombatDebugController.Instance?.RefreshServerDebugInfo();
	}

	protected static BaseBuffComponent GetBuffComponent(int entityId, int handle)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseBuffComponent baseBuffComponent = ((val != null) ? val.GetComponent<BaseBuffComponent>() : null);
		if (baseBuffComponent?.GetBuffByHandle(handle) != null)
		{
			return baseBuffComponent;
		}
		if (baseBuffComponent != null && baseBuffComponent is RoleBuffComponent roleBuffComponent && roleBuffComponent.GetFormationBuffComp()?.GetBuffByHandle(handle) != null)
		{
			return roleBuffComponent.GetFormationBuffComp();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetServerBuffRemainDuration(int entityId, int handle)
	{
		BaseBuffComponent buffComponent = GetBuffComponent(entityId, handle);
		return ((buffComponent != null) ? ((EntityComponent)buffComponent).Entity.GetComponent<CharacterGasDebugComponent>() : null)?.GetServerBuffRemainDuration(handle) ?? (-1f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetServerBuffTotalDuration(int entityId, int handle)
	{
		BaseBuffComponent buffComponent = GetBuffComponent(entityId, handle);
		return ((buffComponent != null) ? ((EntityComponent)buffComponent).Entity.GetComponent<CharacterGasDebugComponent>() : null)?.GetServerBuffTotalDuration(handle) ?? (-1f);
	}

	private static ActiveBuffInternal GetDebugBuff(int entityId, int handle)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseBuffComponent baseBuffComponent = ((val != null) ? val.GetComponent<BaseBuffComponent>() : null);
		IActiveBuff activeBuff = baseBuffComponent?.GetBuffByHandle(handle);
		if (activeBuff != null)
		{
			return activeBuff as ActiveBuffInternal;
		}
		if (activeBuff == null && baseBuffComponent is RoleBuffComponent roleBuffComponent)
		{
			return roleBuffComponent.GetFormationBuffComp().GetBuffByHandle(handle) as ActiveBuffInternal;
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetBuffRemainDuration(int entityId, int handle)
	{
		return GetDebugBuff(entityId, handle)?.GetRemainDuration() ?? (-1f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static float GetBuffTotalDuration(int entityId, int handle)
	{
		return GetDebugBuff(entityId, handle)?.Duration ?? (-1f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static bool HasServerBuff(int entityId, int handle)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		CharacterGasDebugComponent characterGasDebugComponent = ((val != null) ? val.GetComponent<CharacterGasDebugComponent>() : null);
		if (characterGasDebugComponent == null)
		{
			return false;
		}
		Entity val2 = EntitySystem.Instance.Get(entityId);
		RoleBuffComponent obj = ((val2 != null) ? val2.GetComponent<RoleBuffComponent>() : null);
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			PlayerBuffComponent? formationBuffComp = obj.GetFormationBuffComp();
			obj2 = ((formationBuffComp != null) ? ((EntityComponent)formationBuffComp).Entity.GetComponent<CharacterGasDebugComponent>() : null);
		}
		CharacterGasDebugComponent characterGasDebugComponent2 = (CharacterGasDebugComponent)obj2;
		if (!characterGasDebugComponent.HasServerBuff(handle) && (characterGasDebugComponent2 == null || !characterGasDebugComponent2.HasServerBuff(handle)))
		{
			if (!characterGasDebugComponent.HasBuffRequest(handle))
			{
				return !(characterGasDebugComponent2?.HasBuffRequest(handle) ?? false);
			}
			return false;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetAttributeDebugString(int entityId, string filterStr = "")
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected I4, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		foreach (object item in Regex.Matches(filterStr, "[0-9]+"))
		{
			if (int.TryParse(item.ToString(), out var result))
			{
				hashSet.Add(result);
			}
		}
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		BaseAttributeComponent component2 = EntitySystem.Instance.GetComponent<BaseAttributeComponent>(entityId);
		if (component == null || component2 == null)
		{
			return "";
		}
		HashSet<EAttributeType> hashSet2 = new HashSet<EAttributeType>(CharacterAttributeTypes.attributeIdsWithMax.Values);
		HashSet<EAttributeType> hashSet3 = new HashSet<EAttributeType>(CharacterAttributeTypes.attrsAutoRecoverSpeedMap.Values);
		HashSet<EAttributeType> hashSet4 = new HashSet<EAttributeType>(CharacterAttributeTypes.attrsAutoRecoverMaxMap.Values);
		StringBuilder stringBuilder = new StringBuilder();
		EntityBattleInfoResponse? serverDebugInfo = component.ServerDebugInfo;
		RepeatedField<GameplayAttributeData> val = ((serverDebugInfo != null) ? serverDebugInfo.Attributes : null);
		Dictionary<int, GameplayAttributeData> dictionary = new Dictionary<int, GameplayAttributeData>();
		if (val != null)
		{
			foreach (GameplayAttributeData item2 in val)
			{
				if (!CharacterAttributeTypes.IsValidAttributeId((EAttributeType)item2.AttributeType))
				{
					CombatLog.Instance.Info(CombatLog.EDebugModule.Attribute, (long)entityId, $"[属性调试] 服务端下发非法属性id attrId={item2.AttributeType}", default(ReadOnlySpan<(string, object)>));
				}
				dictionary[item2.AttributeType] = item2;
			}
		}
		foreach (EAttributeType allAttributeId in CharacterAttributeTypes.allAttributeIds)
		{
			int num = (int)allAttributeId;
			if (!CharacterAttributeTypes.attributeIdsWithMax.ContainsKey(allAttributeId) && !hashSet2.Contains(allAttributeId) && !CharacterAttributeTypes.attrsAutoRecoverSpeedMap.ContainsKey(allAttributeId) && !hashSet3.Contains(allAttributeId) && !hashSet4.Contains(allAttributeId) && (hashSet.Count <= 0 || hashSet.Contains(num)))
			{
				try
				{
					string value = ((object)allAttributeId/*cast due to constrained. prefix*/).ToString();
					float baseValue = component2.GetBaseValue(allAttributeId);
					float currentValue = component2.GetCurrentValue(allAttributeId);
					string value2 = currentValue.ToString("0");
					string value3 = ((currentValue == baseValue) ? "" : (((currentValue > baseValue) ? "(+" : "(") + (currentValue - baseValue).ToString("0") + ")"));
					dictionary.TryGetValue(num, out var value4);
					int num2 = ((value4 != null) ? value4.BaseValue : 0);
					int num3 = ((value4 != null) ? value4.CurrentValue : 0);
					string value5 = num3.ToString("0");
					string value6 = ((num3 == num2) ? "" : (((num3 > num2) ? "(+" : "(") + (num3 - num2).ToString("0") + ")"));
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 6, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" C:");
					handler.AppendFormatted(value2);
					handler.AppendFormatted(value3);
					handler.AppendLiteral(" | S:");
					handler.AppendFormatted(value5);
					handler.AppendFormatted(value6);
					stringBuilder2.AppendLine(ref handler);
				}
				catch (Exception value7)
				{
					CombatLog.Instance.Info(CombatLog.EDebugModule.Attribute, (long)entityId, $"[GetAttributeDebugString] 单属性取值异常已跳过 i={num} err={value7}", default(ReadOnlySpan<(string, object)>));
				}
			}
		}
		return stringBuilder.ToString().Trim();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetStateAttributeDebugString(int entityId, string filterStr = "")
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected I4, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected I4, but got Unknown
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected I4, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected I4, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		foreach (object item in Regex.Matches(filterStr, "[0-9]+"))
		{
			if (int.TryParse(item.ToString(), out var result))
			{
				hashSet.Add(result);
			}
		}
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		BaseAttributeComponent component2 = EntitySystem.Instance.GetComponent<BaseAttributeComponent>(entityId);
		if (component == null || component2 == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		EntityBattleInfoResponse? serverDebugInfo = component.ServerDebugInfo;
		RepeatedField<GameplayAttributeData> val = ((serverDebugInfo != null) ? serverDebugInfo.Attributes : null);
		Dictionary<int, GameplayAttributeData> dictionary = new Dictionary<int, GameplayAttributeData>();
		if (val != null)
		{
			foreach (GameplayAttributeData item2 in val)
			{
				if (!CharacterAttributeTypes.IsValidAttributeId((EAttributeType)item2.AttributeType))
				{
					CombatLog.Instance.Info(CombatLog.EDebugModule.Attribute, (long)entityId, $"[属性调试] 服务端下发非法属性id attrId={item2.AttributeType}", default(ReadOnlySpan<(string, object)>));
				}
				dictionary[item2.AttributeType] = item2;
			}
		}
		foreach (EAttributeType allAttributeId in CharacterAttributeTypes.allAttributeIds)
		{
			int num = (int)allAttributeId;
			if ((!CharacterAttributeTypes.attributeIdsWithMax.ContainsKey(allAttributeId) && !CharacterAttributeTypes.attrsAutoRecoverSpeedMap.ContainsKey(allAttributeId)) || (hashSet.Count > 0 && !hashSet.Contains(num)))
			{
				continue;
			}
			try
			{
				string value = ((object)allAttributeId/*cast due to constrained. prefix*/).ToString();
				string value2 = component2.GetBaseValue(allAttributeId).ToString("0");
				dictionary.TryGetValue(num, out var value3);
				string value4 = ((value3 != null) ? value3.BaseValue : 0).ToString("0");
				if (CharacterAttributeTypes.attrsAutoRecoverSpeedMap.ContainsKey(allAttributeId))
				{
					EAttributeType val2 = CharacterAttributeTypes.attrsAutoRecoverSpeedMap[allAttributeId];
					EAttributeType val3 = CharacterAttributeTypes.attrsAutoRecoverMaxMap[allAttributeId];
					string value5 = component2.GetCurrentValue(val3).ToString("0");
					GameplayAttributeData? valueOrDefault = dictionary.GetValueOrDefault((int)val3);
					string value6 = ((valueOrDefault != null) ? valueOrDefault.CurrentValue : 0).ToString("0");
					string value7 = component2.GetCurrentValue(val2).ToString("0");
					GameplayAttributeData? valueOrDefault2 = dictionary.GetValueOrDefault((int)val2);
					string value8 = ((valueOrDefault2 != null) ? valueOrDefault2.CurrentValue : 0).ToString("0");
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(22, 8, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" C:");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("/");
					handler.AppendFormatted(value5);
					handler.AppendLiteral(" (");
					handler.AppendFormatted(value7);
					handler.AppendLiteral("/s) | S:");
					handler.AppendFormatted(value4);
					handler.AppendLiteral("/");
					handler.AppendFormatted(value6);
					handler.AppendLiteral(" (");
					handler.AppendFormatted(value8);
					handler.AppendLiteral("/s)");
					stringBuilder3.AppendLine(ref handler);
				}
				else if (CharacterAttributeTypes.attributeIdsWithMax.ContainsKey(allAttributeId))
				{
					EAttributeType val4 = CharacterAttributeTypes.attributeIdsWithMax[allAttributeId];
					string value9 = component2.GetCurrentValue(val4).ToString("0");
					GameplayAttributeData? valueOrDefault3 = dictionary.GetValueOrDefault((int)val4);
					string value10 = ((valueOrDefault3 != null) ? valueOrDefault3.CurrentValue : 0).ToString("0");
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(12, 6, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" C:");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("/");
					handler.AppendFormatted(value9);
					handler.AppendLiteral(" | S:");
					handler.AppendFormatted(value4);
					handler.AppendLiteral("/");
					handler.AppendFormatted(value10);
					stringBuilder4.AppendLine(ref handler);
				}
			}
			catch (Exception value11)
			{
				CombatLog.Instance.Info(CombatLog.EDebugModule.Attribute, (long)entityId, $"[GetStateAttributeDebugString] 单属性取值异常已跳过 i={num} err={value11}", default(ReadOnlySpan<(string, object)>));
			}
		}
		return stringBuilder.ToString().Trim();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetFormationAttributeDebugString(int entityId, string filterStr = "")
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		foreach (object item in Regex.Matches(filterStr, "[0-9]+"))
		{
			if (int.TryParse(item.ToString(), out var result))
			{
				hashSet.Add(result);
			}
		}
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		EntityBattleInfoResponse? serverDebugInfo = component.ServerDebugInfo;
		RepeatedField<FormationAttr> val = ((serverDebugInfo != null) ? serverDebugInfo.FormationAttrs : null);
		Dictionary<int, FormationAttr> dictionary = new Dictionary<int, FormationAttr>();
		if (val != null)
		{
			foreach (FormationAttr item2 in val)
			{
				dictionary[item2.AttrId] = item2;
			}
		}
		foreach (FormationProperty config in ConfigFormationPropertyAll.GetConfigList(true))
		{
			FormationProperty current2 = config;
			if (hashSet.Count <= 0 || hashSet.Contains(current2.Id))
			{
				int id = current2.Id;
				EFormationAttributeId eFormationAttributeId = (EFormationAttributeId)id;
				float value = FormationAttributeController.Instance.GetValue(eFormationAttributeId);
				float max = FormationAttributeController.Instance.GetMax(eFormationAttributeId);
				float speed = FormationAttributeController.Instance.GetSpeed(eFormationAttributeId);
				dictionary.TryGetValue((int)eFormationAttributeId, out var value2);
				string value3 = ((value2 != null) ? value2.CurrentValue.ToString("0") : null) ?? "???";
				string value4 = ((value2 != null) ? value2.MaxValue.ToString("0") : null) ?? "???";
				string value5 = ((value2 != null) ? value2.Ratio.ToString("0") : null) ?? "???";
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(21, 7, stringBuilder2);
				handler.AppendLiteral("#");
				handler.AppendFormatted(id);
				handler.AppendLiteral(" C:");
				handler.AppendFormatted(value.ToString("0"));
				handler.AppendLiteral("/");
				handler.AppendFormatted(max.ToString("0"));
				handler.AppendLiteral(" (");
				handler.AppendFormatted(speed.ToString("0"));
				handler.AppendLiteral("/s)");
				handler.AppendLiteral(" | S:");
				handler.AppendFormatted(value3);
				handler.AppendLiteral("/");
				handler.AppendFormatted(value4);
				handler.AppendLiteral(" (");
				handler.AppendFormatted(value5);
				handler.AppendLiteral("/s)");
				stringBuilder2.AppendLine(ref handler);
			}
		}
		return stringBuilder.ToString().Trim();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetSquadAttributeDebugString(int entityId, string filterStr = "")
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected I4, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		foreach (object item in Regex.Matches(filterStr, "[0-9]+"))
		{
			if (int.TryParse(item.ToString(), out var result))
			{
				hashSet.Add(result);
			}
		}
		int playerId = EntitySystem.Instance.GetComponent<CreatureDataComponent>(entityId)?.GetPlayerId() ?? 0;
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		SquadPropComponent squadPropComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<SquadPropComponent>() : null);
		if (squadPropComponent == null)
		{
			return "";
		}
		HashSet<ESquadAttributeType> hashSet2 = new HashSet<ESquadAttributeType>(SquadAttributeTypes.squadAttrIdsWithMax.Values);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 1; i < 3; i++)
		{
			ESquadAttributeType val = (ESquadAttributeType)i;
			if (!SquadAttributeTypes.squadStateAttributeIds.Contains(val) && !hashSet2.Contains(val) && !SquadAttributeTypes.squadAttrIdsWithMax.ContainsKey(val) && (hashSet.Count <= 0 || hashSet.Contains(i)))
			{
				string value = (Enum.IsDefined(typeof(ESquadAttributeType), val) ? ((object)val/*cast due to constrained. prefix*/).ToString() : $"#{i}");
				float baseValue = squadPropComponent.GetBaseValue(val);
				float currentValue = squadPropComponent.GetCurrentValue(val);
				string value2 = currentValue.ToString("0");
				string value3 = ((currentValue == baseValue) ? "" : (((currentValue > baseValue) ? "(+" : "(") + (currentValue - baseValue).ToString("0") + ")"));
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 4, stringBuilder2);
				handler.AppendLiteral("#");
				handler.AppendFormatted((int)val);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" C:");
				handler.AppendFormatted(value2);
				handler.AppendFormatted(value3);
				handler.AppendLiteral(" | S:");
				stringBuilder2.AppendLine(ref handler);
			}
		}
		return stringBuilder.ToString().Trim();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetStateSquadAttributeDebugString(int entityId, string filterStr = "")
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected I4, but got Unknown
		HashSet<int> hashSet = new HashSet<int>();
		foreach (object item in Regex.Matches(filterStr, "[0-9]+"))
		{
			if (int.TryParse(item.ToString(), out var result))
			{
				hashSet.Add(result);
			}
		}
		int playerId = EntitySystem.Instance.GetComponent<CreatureDataComponent>(entityId)?.GetPlayerId() ?? 0;
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		SquadPropComponent squadPropComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<SquadPropComponent>() : null);
		if (squadPropComponent == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 1; i < 3; i++)
		{
			ESquadAttributeType val = (ESquadAttributeType)i;
			if (SquadAttributeTypes.squadStateAttributeIds.Contains(val) && (hashSet.Count <= 0 || hashSet.Contains(i)))
			{
				string value = (Enum.IsDefined(typeof(ESquadAttributeType), val) ? ((object)val/*cast due to constrained. prefix*/).ToString() : $"#{i}");
				string value2 = squadPropComponent.GetCurrentValue(val).ToString("0");
				string value3 = (SquadAttributeTypes.squadAttrIdsWithMax.TryGetValue(val, out var value4) ? squadPropComponent.GetCurrentValue(value4).ToString("0") : "???");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 4, stringBuilder2);
				handler.AppendLiteral("#");
				handler.AppendFormatted((int)val);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(value);
				handler.AppendLiteral(" C:");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("/");
				handler.AppendFormatted(value3);
				handler.AppendLiteral(" | S:");
				stringBuilder2.AppendLine(ref handler);
			}
		}
		return stringBuilder.ToString().Trim();
	}

	protected static Dictionary<string, string> ServerSkillMap(string serverPassiveSkillInfo)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = serverPassiveSkillInfo.Split(new string[1] { "技能:" }, StringSplitOptions.None);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				Match match = Regex.Match(text, "(?<skillId>\\d+)");
				if (match.Success && match.Groups["skillId"] != null)
				{
					string value = match.Groups["skillId"].Value;
					dictionary[value] = "技能:" + text;
				}
			}
		}
		return dictionary;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TArray<long> ExtractInt64ArrayFromString(string content)
	{
		TArray<long> val = new TArray<long>();
		if (string.IsNullOrEmpty(content))
		{
			return val;
		}
		foreach (Match item in Regex.Matches(content, "[-+]?\\d+"))
		{
			string value = item.Value;
			if (!string.IsNullOrEmpty(value))
			{
				val.Add(long.Parse(value));
			}
		}
		return val;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static TArray<string> ExtractTagNameArrayFromString(string content)
	{
		TArray<string> val = new TArray<string>();
		if (string.IsNullOrEmpty(content))
		{
			return val;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Match item in new Regex("[A-Za-z_\\u3400-\\u9fff][A-Za-z0-9_\\u3400-\\u9fff]*(?:\\.[A-Za-z0-9_\\u3400-\\u9fff]+)+").Matches(content))
		{
			string text = item.Value?.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				hashSet.Add(text);
			}
		}
		foreach (string item2 in hashSet)
		{
			val.Add(item2);
		}
		return val;
	}

	protected static string GetPassiveCdString(PassiveSkillCdInfo cdInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, double> item in cdInfo.SkillCdFinishStampMap)
		{
			int key = item.Key;
			double curRemainingCd = cdInfo.GetCurRemainingCd(key);
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 2, stringBuilder2);
			handler.AppendLiteral("entityId: ");
			handler.AppendFormatted(key);
			handler.AppendLiteral(" CD:");
			handler.AppendFormatted(curRemainingCd.ToString("0.00"));
			stringBuilder2.AppendLine(ref handler);
		}
		return stringBuilder.ToString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static string GetPassiveDebugString(int entityId, string filterStr = "")
	{
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		foreach (object item in Regex.Matches(filterStr, "[0-9]+"))
		{
			list.Add(item.ToString());
		}
		CharacterPassiveSkillComponent component = EntitySystem.Instance.GetComponent<CharacterPassiveSkillComponent>(entityId);
		CharacterTriggerComponent component2 = EntitySystem.Instance.GetComponent<CharacterTriggerComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (component.GetAllPassiveSkills().Length != 0)
		{
			BaseSkillCdComponent component3 = EntitySystem.Instance.GetComponent<BaseSkillCdComponent>(entityId);
			stringBuilder.AppendLine("----- 客户端被动技能 -----");
			PassiveSkillData[] allPassiveSkills = component.GetAllPassiveSkills();
			foreach (PassiveSkillData passiveSkillData in allPassiveSkills)
			{
				bool flag = false;
				foreach (string item2 in list)
				{
					if (passiveSkillData.SkillId.ToString().StartsWith(item2))
					{
						flag = true;
						break;
					}
				}
				if (list.Count > 0 && !flag)
				{
					continue;
				}
				Trigger trigger = component2?.GetTrigger(passiveSkillData.TriggerHandle);
				Nullable config = ConfigPassiveSkillById.GetConfig(passiveSkillData.SkillId, true);
				PassiveSkillCdInfo passiveSkillCdInfo = component3?.GetPassiveSkillCdInfo(passiveSkillData.SkillId);
				string value = ((passiveSkillCdInfo != null) ? GetPassiveCdString(passiveSkillCdInfo) : "【无CD组件】");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(13, 2, stringBuilder2);
				handler.AppendLiteral("技能: ");
				handler.AppendFormatted(passiveSkillData.SkillId);
				handler.AppendLiteral(" handle: ");
				handler.AppendFormatted(passiveSkillData.TriggerHandle);
				stringBuilder3.AppendLine(ref handler);
				stringBuilder.Append(value);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
				handler.AppendLiteral("说明: ");
				object value2;
				PassiveSkill valueOrDefault;
				if (!config.HasValue)
				{
					value2 = null;
				}
				else
				{
					valueOrDefault = config.GetValueOrDefault();
					value2 = valueOrDefault.SkillDesc;
				}
				handler.AppendFormatted((string?)value2);
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(7, 2, stringBuilder2);
				handler.AppendLiteral("触发器类型: ");
				object value3;
				if (!config.HasValue)
				{
					value3 = null;
				}
				else
				{
					valueOrDefault = config.GetValueOrDefault();
					value3 = valueOrDefault.TriggerType;
				}
				handler.AppendFormatted((string?)value3);
				Type? typeFromHandle = typeof(ETriggerEvent);
				object value4;
				if (!config.HasValue)
				{
					value4 = null;
				}
				else
				{
					valueOrDefault = config.GetValueOrDefault();
					value4 = valueOrDefault.TriggerType;
				}
				handler.AppendFormatted(Enum.IsDefined(typeFromHandle, value4) ? "" : "(非法类型)");
				stringBuilder5.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
				handler.AppendLiteral("触发时机: ");
				handler.AppendFormatted(trigger?.GetDebugTriggerType());
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
				handler.AppendLiteral("条件公式: ");
				handler.AppendFormatted(trigger?.GetDebugFormulaString());
				stringBuilder7.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
				handler.AppendLiteral("执行类型: ");
				int? num;
				if (!config.HasValue)
				{
					num = null;
				}
				else
				{
					valueOrDefault = config.GetValueOrDefault();
					num = valueOrDefault.ExecuteType;
				}
				int? num2 = num;
				handler.AppendFormatted(((EExecuteType)num2.Value/*cast due to constrained. prefix*/).ToString());
				stringBuilder8.AppendLine(ref handler);
				stringBuilder.AppendLine("触发行为:");
				foreach (SkillActionData action in passiveSkillData.Actions)
				{
					switch (action.Action)
					{
					case ESkillAction.AddBullet:
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder13 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
						handler.AppendLiteral("    添加子弹 ");
						handler.AppendFormatted(string.Join('、', action.BulletRowNames));
						stringBuilder13.AppendLine(ref handler);
						break;
					}
					case ESkillAction.RemoveBullet:
					{
						List<string> list4 = new List<string>();
						int num5 = 0;
						string[] bulletRowNames = action.BulletRowNames;
						foreach (string text in bulletRowNames)
						{
							list4.Add(text + ((action.SummonChild != null && action.SummonChild.Length > num5 && action.SummonChild[num5]) ? "创建子子弹" : "不创建子子弹"));
							num5++;
						}
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder15 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
						handler.AppendLiteral("    移除子弹 ");
						handler.AppendFormatted(string.Join('、', list4));
						stringBuilder15.AppendLine(ref handler);
						break;
					}
					case ESkillAction.AddBuff:
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder14 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
						handler.AppendLiteral("    添加Buff ");
						handler.AppendFormatted(string.Join('、', action.BuffId));
						stringBuilder14.AppendLine(ref handler);
						break;
					}
					case ESkillAction.RemoveBuff:
					{
						List<string> list3 = new List<string>();
						int num4 = 0;
						long[] reduceSkillId = action.BuffId;
						foreach (long value6 in reduceSkillId)
						{
							list3.Add($"{value6}{((action.StackCount != null && action.StackCount.Length > num4 && action.StackCount[num4] > 0) ? $"(移除{action.StackCount[num4]}层)" : "")}");
							num4++;
						}
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder11 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
						handler.AppendLiteral("    移除Buff ");
						handler.AppendFormatted(string.Join('、', list3));
						stringBuilder11.AppendLine(ref handler);
						break;
					}
					case ESkillAction.StartSkill:
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder10 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
						handler.AppendLiteral("    触发主动技能 ");
						handler.AppendFormatted(action.SkillId);
						stringBuilder10.AppendLine(ref handler);
						break;
					}
					case ESkillAction.LockOn:
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder16 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(13, 5, stringBuilder2);
						handler.AppendLiteral("    锁定目标 ");
						handler.AppendFormatted(action.IsHardLock);
						handler.AppendLiteral(" ");
						handler.AppendFormatted(action.LockOnConfigId);
						handler.AppendLiteral(" ");
						handler.AppendFormatted(action.SkillTargetPriority);
						handler.AppendLiteral(" ");
						handler.AppendFormatted(action.ShowTarget);
						handler.AppendLiteral(" ");
						handler.AppendFormatted(action.GlobalTarget);
						stringBuilder16.AppendLine(ref handler);
						break;
					}
					case ESkillAction.Customize:
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder12 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
						handler.AppendLiteral("    自定义行为 ");
						handler.AppendFormatted(action.Formula?.FormulaStr);
						handler.AppendLiteral(" ");
						stringBuilder12.AppendLine(ref handler);
						break;
					}
					case ESkillAction.ReduceSkillCd:
					{
						List<string> list2 = new List<string>();
						int num3 = 0;
						long[] reduceSkillId = action.ReduceSkillId;
						foreach (long value5 in reduceSkillId)
						{
							list2.Add($"{value5}{((action.CdResetType != null && action.CdResetType.Length > num3) ? action.CdResetType[num3].ToString() : "")}{((action.DecreaseRatio != null && action.DecreaseRatio.Length > num3) ? $"({action.DecreaseRatio[num3]})" : "")}{((action.DecreaseMagnitude != null && action.DecreaseMagnitude.Length > num3) ? $"({action.DecreaseMagnitude[num3]})" : "")}");
							num3++;
						}
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
						handler.AppendLiteral("    减少技能CD ");
						handler.AppendFormatted(string.Join('、', list2));
						stringBuilder9.AppendLine(ref handler);
						break;
					}
					default:
						stringBuilder.AppendLine("    未知行为");
						break;
					}
				}
				string text2 = trigger?.GetLastFormulaResult() ?? "";
				if (!string.IsNullOrEmpty(text2))
				{
					stringBuilder.AppendLine("最后触发结果:");
					string[] array = text2.Trim().Split('\n');
					for (int k = 0; k < array.Length; k++)
					{
						array[k] = "    " + array[k];
					}
					stringBuilder.AppendLine(string.Join("\n", array));
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
			}
		}
		CharacterGasDebugComponent component4 = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		object obj;
		if (component4 == null)
		{
			obj = null;
		}
		else
		{
			EntityBattleInfoResponse? serverDebugInfo = component4.ServerDebugInfo;
			obj = ((serverDebugInfo != null) ? serverDebugInfo.EntityPassiveSkillInfo : null);
		}
		string text3 = (string)obj;
		if (!string.IsNullOrEmpty(text3))
		{
			if (list.Count == 0)
			{
				stringBuilder.AppendLine("----- 服务端被动技能 -----");
				stringBuilder.Append(text3);
			}
			else
			{
				foreach (KeyValuePair<string, string> item3 in ServerSkillMap(text3))
				{
					string key = item3.Key;
					string value7 = item3.Value;
					bool flag2 = false;
					for (int l = 0; l < list.Count; l++)
					{
						if (key.StartsWith(list[l]))
						{
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						stringBuilder.Append(value7);
					}
				}
			}
		}
		return stringBuilder.ToString().Trim();
	}

	protected static bool IsRegexFuzzyMatch(string str, string pattern)
	{
		string pattern2 = string.Join(".*", pattern.ToCharArray());
		return Regex.IsMatch(str, pattern2);
	}

	private static bool IsCueFilterMatched(long cueId, List<string> filters)
	{
		if (filters.Count == 0)
		{
			return true;
		}
		string text = cueId.ToString();
		for (int i = 0; i < filters.Count; i++)
		{
			if (text.Contains(filters[i]))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsTagFilterMatched(string tagName, List<string> filters)
	{
		if (filters.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < filters.Count; i++)
		{
			if (IsRegexFuzzyMatch(tagName, filters[i]))
			{
				return true;
			}
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetTagsDebugString(int entityId, string filterStr = "")
	{
		string[] array = filterStr.Split(new char[2] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
		List<string> list = new List<string>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			list.Add(text.Trim());
		}
		TagContainer tagContainer = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId)?.TagContainer;
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component == null || tagContainer == null)
		{
			return "";
		}
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			EntityBattleInfoResponse? serverDebugInfo = component.ServerDebugInfo;
			obj = ((serverDebugInfo != null) ? serverDebugInfo.EntityBattleTagInfo : null);
		}
		RepeatedField<EntityBattleTagInfo> val = (RepeatedField<EntityBattleTagInfo>)obj;
		object obj2;
		if (component == null)
		{
			obj2 = null;
		}
		else
		{
			EntityBattleInfoResponse? serverDebugInfo2 = component.ServerDebugInfo;
			obj2 = ((serverDebugInfo2 != null) ? serverDebugInfo2.PlayerTagInfos : null);
		}
		RepeatedField<EntityBattleTagInfo> val2 = (RepeatedField<EntityBattleTagInfo>)obj2;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<string, Dictionary<int, int>> dictionary2 = new Dictionary<string, Dictionary<int, int>>
		{
			{
				"实体",
				new Dictionary<int, int>()
			},
			{
				"编队",
				new Dictionary<int, int>()
			}
		};
		if (val != null)
		{
			Dictionary<int, int> dictionary3 = dictionary2["实体"];
			foreach (EntityBattleTagInfo item in val)
			{
				if (dictionary.ContainsKey(item.TagId))
				{
					dictionary[item.TagId] += item.Count;
				}
				else
				{
					dictionary[item.TagId] = item.Count;
				}
				dictionary3[item.TagId] = item.Count;
			}
		}
		if (val2 != null)
		{
			Dictionary<int, int> dictionary4 = dictionary2["编队"];
			foreach (EntityBattleTagInfo item2 in val2)
			{
				if (dictionary.ContainsKey(item2.TagId))
				{
					dictionary[item2.TagId] += item2.Count;
				}
				else
				{
					dictionary[item2.TagId] = item2.Count;
				}
				dictionary4[item2.TagId] = item2.Count;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("【客户端】");
		foreach (int allExactTag in tagContainer.GetAllExactTags())
		{
			string nameByTagId = GameplayTagUtils.GetNameByTagId(allExactTag);
			if (!string.IsNullOrEmpty(nameByTagId) && !IsTagFilterMatched(nameByTagId, list))
			{
				continue;
			}
			int exactTagCount = tagContainer.GetExactTagCount(allExactTag);
			StringBuilder stringBuilder2 = new StringBuilder($"{GameplayTagUtils.GetNameByTagId(allExactTag)} x {exactTagCount}(");
			foreach (ETagChannel allChannel in tagContainer.GetAllChannels())
			{
				int rawTagCount = tagContainer.GetRawTagCount(allChannel, allExactTag);
				if (rawTagCount > 0)
				{
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder stringBuilder4 = stringBuilder3;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder3);
					handler.AppendFormatted(TagContainer.channelDebugName[allChannel]);
					handler.AppendLiteral(" x ");
					handler.AppendFormatted(rawTagCount);
					handler.AppendLiteral(" ");
					stringBuilder4.Append(ref handler);
				}
			}
			stringBuilder.AppendLine(stringBuilder2.ToString().TrimEnd() + ")");
		}
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("【服务端】");
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			int key = item3.Key;
			int value = item3.Value;
			string nameByTagId2 = GameplayTagUtils.GetNameByTagId(key);
			if (!string.IsNullOrEmpty(nameByTagId2) && !IsTagFilterMatched(nameByTagId2, list))
			{
				continue;
			}
			StringBuilder stringBuilder5 = new StringBuilder($"{GameplayTagUtils.GetNameByTagId(key)} x {value}(");
			foreach (KeyValuePair<string, Dictionary<int, int>> item4 in dictionary2)
			{
				string key2 = item4.Key;
				if (item4.Value.TryGetValue(key, out var value2) && value2 > 0)
				{
					StringBuilder stringBuilder3 = stringBuilder5;
					StringBuilder stringBuilder6 = stringBuilder3;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder3);
					handler.AppendFormatted(key2);
					handler.AppendLiteral(" x ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral(" ");
					stringBuilder6.Append(ref handler);
				}
			}
			stringBuilder.AppendLine(stringBuilder5.ToString().TrimEnd() + ")");
		}
		return stringBuilder.ToString().Trim();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetCueDebugString(int entityId, string filterStr = "")
	{
		BaseGameplayCueComponent component = EntitySystem.Instance.GetComponent<BaseGameplayCueComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("实体Cue:");
		List<string> list = new List<string>();
		foreach (object item in Regex.Matches(filterStr, "[0-9]+"))
		{
			list.Add(item.ToString());
		}
		foreach (GameplayCueBase item2 in component.GetAllCurrentCueRef())
		{
			if (IsCueFilterMatched(item2.CueConfig.Id, list))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(42, 4, stringBuilder2);
				handler.AppendLiteral("CueId: ");
				handler.AppendFormatted(item2.CueConfig.Id);
				handler.AppendLiteral(" CueHandleId: [");
				handler.AppendFormatted(string.Join(", ", item2.CueHandleIds));
				handler.AppendLiteral("] CueType: ");
				handler.AppendFormatted(item2.CueConfig.CueType);
				handler.AppendLiteral(" BuffId: ");
				handler.AppendFormatted(item2.BuffId);
				stringBuilder3.AppendLine(ref handler);
			}
		}
		bool flag = false;
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities())
		{
			if (teamEntity.Id == entityId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return stringBuilder.ToString();
		}
		stringBuilder.AppendLine("\n编队Cue:");
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		PlayerGameplayCueComponent playerGameplayCueComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerGameplayCueComponent>() : null);
		if (playerGameplayCueComponent == null)
		{
			return stringBuilder.ToString();
		}
		foreach (GameplayCueBase item3 in playerGameplayCueComponent.GetAllCurrentCueRef())
		{
			if (IsCueFilterMatched(item3.CueConfig.Id, list))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(42, 4, stringBuilder2);
				handler.AppendLiteral("CueId: ");
				handler.AppendFormatted(item3.CueConfig.Id);
				handler.AppendLiteral(" CueHandleId: [");
				handler.AppendFormatted(string.Join(", ", item3.CueHandleIds));
				handler.AppendLiteral("] CueType: ");
				handler.AppendFormatted(item3.CueConfig.CueType);
				handler.AppendLiteral(" BuffId: ");
				handler.AppendFormatted(item3.BuffId);
				stringBuilder4.AppendLine(ref handler);
			}
		}
		return stringBuilder.ToString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UDataTable LoadDataTable(string assetPath)
	{
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void GetDebugStateMachine(int entityId, ref TArray<FText> output)
	{
		AiStateMachineGroup aiStateMachineGroup = EntitySystem.Instance.GetComponent<CharacterStateMachineNewComponent>(entityId)?.StateMachineGroup;
		if (aiStateMachineGroup == null)
		{
			output.Add(FText.op_Implicit("无角色状态机组件"));
			output.Add(FText.op_Implicit(""));
			return;
		}
		aiStateMachineGroup.RequestServerDebugInfo();
		string[] array = aiStateMachineGroup.ToString();
		if (array != null)
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				output.Add(FText.op_Implicit(text));
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetSkillDebugString(int entityId)
	{
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component == null)
		{
			return stringBuilder.ToString();
		}
		bool flag = EntitySystem.Instance.GetComponent<CreatureDataComponent>(entityId)?.IsVehicle() ?? false;
		CharacterSkillCdComponent characterSkillCdComponent = (flag ? null : EntitySystem.Instance.GetComponent<CharacterSkillCdComponent>(entityId));
		bool flag2 = false;
		foreach (Skill item in component.GetAllActivatedSkill())
		{
			flag2 = true;
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(27, 5, stringBuilder2);
			handler.AppendLiteral("#");
			handler.AppendFormatted(item.SkillId);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(item.SkillName);
			handler.AppendLiteral(" | 技能组: ");
			handler.AppendFormatted(item.SkillInfo.GroupId);
			handler.AppendLiteral(" | 打断等级: ");
			handler.AppendFormatted(item.InterruptLevel);
			handler.AppendLiteral(" | CD: ");
			handler.AppendFormatted(characterSkillCdComponent?.GetGroupSkillCdInfo(item.SkillId)?.CurRemainingCd.ToString("0.00") ?? "0");
			handler.AppendLiteral("s");
			stringBuilder3.AppendLine(ref handler);
		}
		if (flag2)
		{
			stringBuilder.AppendLine();
		}
		CharacterAnimationComponent characterAnimationComponent = (flag ? null : EntitySystem.Instance.GetComponent<CharacterAnimationComponent>(entityId));
		VehicleAnimationComponent vehicleAnimationComponent = (flag ? EntitySystem.Instance.GetComponent<VehicleAnimationComponent>(entityId) : null);
		UAnimInstance val = characterAnimationComponent?.MainAnimInstance ?? vehicleAnimationComponent?.MainAnimInstance;
		UAnimMontage val2 = ((val != null) ? val.GetCurrentActiveMontage() : null);
		if (val != null && val.IsAnyMontagePlaying() && val2 != null)
		{
			string name = ((UnrealUObject)val2).GetName();
			string value = ((object)val.Montage_GetCurrentSection(val2)/*cast due to constrained. prefix*/).ToString();
			float value2 = val.Montage_GetPosition(val2);
			float playLength = ((UAnimSequenceBase)val2).GetPlayLength();
			float value3 = val.Montage_GetPlayRate(val2);
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(40, 5, stringBuilder2);
			handler.AppendLiteral("Montage: ");
			handler.AppendFormatted(name);
			handler.AppendLiteral(" | Section: ");
			handler.AppendFormatted(value);
			handler.AppendLiteral(" | Time: ");
			handler.AppendFormatted(value2, "0.00");
			handler.AppendLiteral("/");
			handler.AppendFormatted(playLength, "0.00");
			handler.AppendLiteral(" | Rate: ");
			handler.AppendFormatted(value3, "0.00");
			stringBuilder4.Append(ref handler);
		}
		else
		{
			string value4 = ((val != null) ? val.GetMainAnimsDebugText() : null);
			stringBuilder.Append(value4);
		}
		TArray<FAnimNotifyEvent> val3 = ((val != null) ? val.ActiveAnimNotifyState : null);
		if (val3 != null && val3.Num() > 0)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			for (int i = 0; i < val3.Num(); i++)
			{
				UAnimNotifyState notifyStateClass = val3.Get(i).NotifyStateClass;
				UKuroAnimNotifyState val4 = (UKuroAnimNotifyState)(object)((notifyStateClass is UKuroAnimNotifyState) ? notifyStateClass : null);
				if (val4 != null)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 2, stringBuilder2);
					handler.AppendLiteral("exportIndex:");
					handler.AppendFormatted(val4.exportIndex);
					handler.AppendLiteral("--");
					handler.AppendFormatted(((UAnimNotifyState)val4).GetNotifyName());
					stringBuilder5.AppendLine(ref handler);
				}
			}
		}
		return stringBuilder.ToString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetSkillLogString(int entityId, string filterStr = "")
	{
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		return component.GetSkillLogString(filterStr);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ClearSkillLogString(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.ClearSkillLogString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetSkillBehaviorLogString(int entityId, string filterStr = "")
	{
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component == null)
		{
			return "";
		}
		return component.GetSkillBehaviorLogString(filterStr);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ClearSkillBehaviorLogString(int entityId)
	{
		EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId)?.ClearSkillBehaviorLogString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetBulletDebugString(int entityId)
	{
		IReadOnlyCollection<BulletEntity> readOnlyCollection = BulletModel.Instance?.GetBulletSetByAttacker(entityId);
		if (readOnlyCollection == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (BulletEntity item in readOnlyCollection)
		{
			BulletInfo bulletInfo = item.GetBulletInfo();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(32, 4, stringBuilder2);
			handler.AppendLiteral("#RowName:");
			handler.AppendFormatted(bulletInfo.BulletRowName);
			handler.AppendLiteral(", EntityId:");
			handler.AppendFormatted(((ObjectBase)item).Id);
			handler.AppendLiteral(", LiveTime:");
			handler.AppendFormatted(bulletInfo.LiveTime);
			handler.AppendLiteral("/");
			handler.AppendFormatted(bulletInfo.Duration);
			stringBuilder2.AppendLine(ref handler);
		}
		return stringBuilder.ToString();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static string GetBulletLogString(int entityId, string filterStr = "")
	{
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return "";
		}
		return component.GetBulletLogString(filterStr);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ClearBulletLogString(int entityId)
	{
		CharacterGasDebugComponent component = EntitySystem.Instance.GetComponent<CharacterGasDebugComponent>(entityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.ClearBulletLogString();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEntityDebugMove(int entityId, bool enable)
	{
		EntitySystem.Instance.GetComponent<ActorDebugMovementComponent>(entityId)?.SetDebug(enable);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Utils/CombatDebugBlueprintFunctionLibrary.CombatDebugBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public CombatDebugBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public CombatDebugBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected CombatDebugBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_AddPassiveSkillForDebug_Implementation(__AddPassiveSkillForDebug_FunctionParams* __Params)
	{
		AddPassiveSkillForDebug(__Params->entityId, __Params->passiveSkillId);
	}

	protected unsafe static void __CPPCALL_RemovePassiveSkillForDebug_Implementation(__RemovePassiveSkillForDebug_FunctionParams* __Params)
	{
		RemovePassiveSkillForDebug(__Params->entityId, __Params->passiveSkillId);
	}

	protected unsafe static void __CPPCALL_GetDebugMonsterMovePath_Implementation(__GetDebugMonsterMovePath_FunctionParams* __Params)
	{
		__Params->__Result = GetDebugMonsterMovePath();
	}

	protected unsafe static void __CPPCALL_SetDebugMonsterMovePath_Implementation(__SetDebugMonsterMovePath_FunctionParams* __Params)
	{
		SetDebugMonsterMovePath(__Params->value);
	}

	protected unsafe static void __CPPCALL_GetDebugMonsterControl_Implementation(__GetDebugMonsterControl_FunctionParams* __Params)
	{
		__Params->__Result = GetDebugMonsterControl();
	}

	protected unsafe static void __CPPCALL_SetDebugMonsterControl_Implementation(__SetDebugMonsterControl_FunctionParams* __Params)
	{
		SetDebugMonsterControl(__Params->value);
	}

	protected unsafe static void __CPPCALL_OpenMonsterServerLogic_Implementation(__OpenMonsterServerLogic_FunctionParams* __Params)
	{
		OpenMonsterServerLogic(__Params->value);
	}

	protected unsafe static void __CPPCALL_IsDrawEntityBoxEnabled_Implementation(__IsDrawEntityBoxEnabled_FunctionParams* __Params)
	{
		__Params->__Result = IsDrawEntityBoxEnabled();
	}

	protected unsafe static void __CPPCALL_SetDrawEntityBoxEnabled_Implementation(__SetDrawEntityBoxEnabled_FunctionParams* __Params)
	{
		SetDrawEntityBoxEnabled(__Params->isEnable);
	}

	protected unsafe static void __CPPCALL_IsDrawEntityBoxInfoEnabled_Implementation(__IsDrawEntityBoxInfoEnabled_FunctionParams* __Params)
	{
		__Params->__Result = IsDrawEntityBoxInfoEnabled();
	}

	protected unsafe static void __CPPCALL_SetDrawEntityBoxInfoEnabled_Implementation(__SetDrawEntityBoxInfoEnabled_FunctionParams* __Params)
	{
		SetDrawEntityBoxInfoEnabled(__Params->isEnable);
	}

	protected unsafe static void __CPPCALL_GetCombatScriptIndexes_Implementation(__GetCombatScriptIndexes_FunctionParams* __Params)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> combatScriptIndexes = GetCombatScriptIndexes();
		if (combatScriptIndexes != null)
		{
			((UnrealProxyObject)combatScriptIndexes).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_FilterScript_Implementation(__FilterScript_FunctionParams* __Params)
	{
		string cmd = FString.ToString((void*)(&__Params->cmd));
		FString.CopyFrom((void*)(&__Params->__Result), FilterScript(cmd));
	}

	protected unsafe static void __CPPCALL_IsDebugPrintOpened_Implementation(__IsDebugPrintOpened_FunctionParams* __Params)
	{
		string moduleName = FString.ToString((void*)(&__Params->moduleName));
		__Params->__Result = IsDebugPrintOpened(moduleName);
	}

	protected unsafe static void __CPPCALL_SetDebugPrintOpened_Implementation(__SetDebugPrintOpened_FunctionParams* __Params)
	{
		SetDebugPrintOpened(FString.ToString((void*)(&__Params->moduleName)), __Params->isOpen);
	}

	protected unsafe static void __CPPCALL_TryRefreshServerDebugInfo_Implementation(__TryRefreshServerDebugInfo_FunctionParams* __Params)
	{
		TryRefreshServerDebugInfo();
	}

	protected unsafe static void __CPPCALL_GetServerBuffRemainDuration_Implementation(__GetServerBuffRemainDuration_FunctionParams* __Params)
	{
		__Params->__Result = GetServerBuffRemainDuration(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetServerBuffTotalDuration_Implementation(__GetServerBuffTotalDuration_FunctionParams* __Params)
	{
		__Params->__Result = GetServerBuffTotalDuration(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetBuffRemainDuration_Implementation(__GetBuffRemainDuration_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffRemainDuration(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetBuffTotalDuration_Implementation(__GetBuffTotalDuration_FunctionParams* __Params)
	{
		__Params->__Result = GetBuffTotalDuration(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_HasServerBuff_Implementation(__HasServerBuff_FunctionParams* __Params)
	{
		__Params->__Result = HasServerBuff(__Params->entityId, __Params->handle);
	}

	protected unsafe static void __CPPCALL_GetAttributeDebugString_Implementation(__GetAttributeDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetAttributeDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_GetStateAttributeDebugString_Implementation(__GetStateAttributeDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetStateAttributeDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_GetFormationAttributeDebugString_Implementation(__GetFormationAttributeDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetFormationAttributeDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_GetSquadAttributeDebugString_Implementation(__GetSquadAttributeDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetSquadAttributeDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_GetStateSquadAttributeDebugString_Implementation(__GetStateSquadAttributeDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetStateSquadAttributeDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_ExtractInt64ArrayFromString_Implementation(__ExtractInt64ArrayFromString_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TArray<long> val = ExtractInt64ArrayFromString(FString.ToString((void*)(&__Params->content)));
		if (val != null)
		{
			((UnrealProxyObject)val).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_ExtractTagNameArrayFromString_Implementation(__ExtractTagNameArrayFromString_FunctionParams* __Params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TArray<string> val = ExtractTagNameArrayFromString(FString.ToString((void*)(&__Params->content)));
		if (val != null)
		{
			((UnrealProxyObject)val).CopyTo((nint)(&__Params->__Result), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetPassiveDebugString_Implementation(__GetPassiveDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetPassiveDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_GetTagsDebugString_Implementation(__GetTagsDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetTagsDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_GetCueDebugString_Implementation(__GetCueDebugString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetCueDebugString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_LoadDataTable_Implementation(__LoadDataTable_FunctionParams* __Params)
	{
		string assetPath = FString.ToString((void*)(&__Params->assetPath));
		nint* num = &__Params->__Result;
		UDataTable val = LoadDataTable(assetPath);
		*num = ((val != null) ? ((UnrealObject)val).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetDebugStateMachine_Implementation(__GetDebugStateMachine_FunctionParams* __Params)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		TArray<FText> output = new TArray<FText>((nint)(&__Params->output), true, true);
		GetDebugStateMachine(__Params->entityId, ref output);
		if (output != null)
		{
			((UnrealProxyObject)output).CopyTo((nint)(&__Params->output), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_GetSkillDebugString_Implementation(__GetSkillDebugString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetSkillDebugString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetSkillLogString_Implementation(__GetSkillLogString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetSkillLogString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_ClearSkillLogString_Implementation(__ClearSkillLogString_FunctionParams* __Params)
	{
		ClearSkillLogString(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetSkillBehaviorLogString_Implementation(__GetSkillBehaviorLogString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetSkillBehaviorLogString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_ClearSkillBehaviorLogString_Implementation(__ClearSkillBehaviorLogString_FunctionParams* __Params)
	{
		ClearSkillBehaviorLogString(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_GetBulletDebugString_Implementation(__GetBulletDebugString_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&__Params->__Result), GetBulletDebugString(__Params->entityId));
	}

	protected unsafe static void __CPPCALL_GetBulletLogString_Implementation(__GetBulletLogString_FunctionParams* __Params)
	{
		string filterStr = FString.ToString((void*)(&__Params->filterStr));
		FString.CopyFrom((void*)(&__Params->__Result), GetBulletLogString(__Params->entityId, filterStr));
	}

	protected unsafe static void __CPPCALL_ClearBulletLogString_Implementation(__ClearBulletLogString_FunctionParams* __Params)
	{
		ClearBulletLogString(__Params->entityId);
	}

	protected unsafe static void __CPPCALL_SetEntityDebugMove_Implementation(__SetEntityDebugMove_FunctionParams* __Params)
	{
		SetEntityDebugMove(__Params->entityId, __Params->enable);
	}
}
