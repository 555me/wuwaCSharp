using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Ai;
using Aki.Protocol.Debug;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;
using CSharpScript.Game.World.Model;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnrealEngine;

public class CharacterGasDebugComponent : EntityComponent, IStaticVariableResetter
{
	public class EntityInfo
	{
		public string Name = "";

		public string Type = "";

		public string ConfigId = "";
	}

	[StaticVariableRuleIgnore]
	private static readonly StringBuilder Sb;

	private const int MAX_DEBUG_STRING_NUMS = 50;

	private static EAttributeType[]? _attributeIdArray;

	private UBaseAbilitySystemComponent? DebugGasComponent;

	public bool EnableCollisionDebugDraw;

	private int GeDebugId;

	private UAsyncTaskEffectDebugString? GeDebugTask;

	private readonly List<string> DebugStrings = new List<string>();

	private readonly List<string> SkillLogStrings = new List<string>();

	private readonly List<string> SkillBehaviorLogStrings = new List<string>();

	private readonly List<string> ShieldDebugStrings = new List<string>();

	private readonly List<string> BulletDebugStrings = new List<string>();

	private readonly List<string> AttributeDebugStrings = new List<string>();

	private readonly List<string> MovementDebugStrings = new List<string>();

	private static bool IsServerLogOnInternal;

	private static bool ShouldRecord;

	private static double RecordStartTime;

	private static double RecordStartTimeStamp;

	private static List<string>? _moveRecordStrings;

	private static List<string>? _damageRecordStrings;

	private static Dictionary<int, RecordMoveSum>? _moveSumTable;

	private static Dictionary<string, RecordDamageSum>? _roleDamageSumTable;

	private static Dictionary<string, RecordDamageSum>? _monsterDamageSumTable;

	private static Dictionary<int, string[]>? _bulletCreateMap;

	private static List<int>? _bulletCreateEntityId;

	private const string SavePath = "Statistics/FightDataRecord/";

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<long, string> DamageIdToString;

	public EntityBattleInfoResponse? ServerDebugInfo;

	public bool ServerDebugInfoDirty;

	private readonly HashSet<int> HasRequestServerBuff = new HashSet<int>();

	private readonly Dictionary<int, HashSet<int>> WaitResponseBuff = new Dictionary<int, HashSet<int>>();

	private int InnerRequestHandle;

	private static List<string>? _buffRecordArray;

	private static Dictionary<int, PriorityQueue<DamageRecordDsp>>? DamageRecordDspMap;

	private static List<string>? _damageRecordSnipeshotArray;

	private static List<string>? _damageRecordAttrArray;

	private static bool InTimeStop;

	private static float TimeStopSpanTime;

	private static long FrameUpdateSpanTime;

	private static EAttributeType[] AttributeIdArray => _attributeIdArray;

	public static bool IsServerLogOff => IsServerLogOnInternal;

	private static List<string> MoveRecordStrings => _moveRecordStrings;

	private static List<string> DamageRecordStrings => _damageRecordStrings;

	private static Dictionary<int, RecordMoveSum> MoveSumTable => _moveSumTable;

	private static Dictionary<string, RecordDamageSum> RoleDamageSumTable => _roleDamageSumTable;

	private static Dictionary<string, RecordDamageSum> MonsterDamageSumTable => _monsterDamageSumTable;

	private static Dictionary<int, string[]> BulletCreateMap => _bulletCreateMap;

	private static List<int> BulletCreateEntityId => _bulletCreateEntityId;

	private static List<string> BuffRecordArray => _buffRecordArray;

	private static List<string> DamageRecordSnipeshotArray => _damageRecordSnipeshotArray;

	private static List<string> DamageRecordAttrArray => _damageRecordAttrArray;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterGasDebugComponent()
	{
		Sb = new StringBuilder(256);
		IsServerLogOnInternal = false;
		ShouldRecord = false;
		RecordStartTime = 0.0;
		RecordStartTimeStamp = 0.0;
		DamageIdToString = new Dictionary<long, string>
		{
			{ 1001L, "1001(风蚀)" },
			{ 1002L, "1002(电磁)" },
			{ 1003L, "1003(霜渐)" },
			{ 1004L, "1004(聚爆)" },
			{ 1005L, "1005(光噪)" },
			{ 1006L, "1006(虚湮)" }
		};
		DamageRecordDspMap = null;
		InTimeStop = false;
		TimeStopSpanTime = 0f;
		FrameUpdateSpanTime = 0L;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		EAttributeType[] array = new EAttributeType[68];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E.C441E20D5B71E095C10A8AEB434B662CCFFEBA5EA1F0511CF111616566293A46));
		_attributeIdArray = array;
		_moveRecordStrings = new List<string>();
		_damageRecordStrings = new List<string>();
		_moveSumTable = new Dictionary<int, RecordMoveSum>();
		_roleDamageSumTable = new Dictionary<string, RecordDamageSum>();
		_monsterDamageSumTable = new Dictionary<string, RecordDamageSum>();
		_bulletCreateMap = new Dictionary<int, string[]>();
		_bulletCreateEntityId = new List<int>();
		_buffRecordArray = new List<string>();
		_damageRecordSnipeshotArray = new List<string>();
		_damageRecordAttrArray = new List<string>();
	}

	public static void ResetStaticDefaultValue()
	{
		_attributeIdArray = null;
		IsServerLogOnInternal = false;
		ShouldRecord = false;
		RecordStartTime = 0.0;
		RecordStartTimeStamp = 0.0;
		_moveRecordStrings = null;
		_damageRecordStrings = null;
		_moveSumTable = null;
		_roleDamageSumTable = null;
		_monsterDamageSumTable = null;
		_bulletCreateMap = null;
		_bulletCreateEntityId = null;
		_buffRecordArray = null;
		_damageRecordSnipeshotArray = null;
		_damageRecordAttrArray = null;
		DamageRecordDspMap = null;
		InTimeStop = false;
		TimeStopSpanTime = 0f;
		FrameUpdateSpanTime = 0L;
	}

	protected override bool OnStart()
	{
		CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		DebugGasComponent = ((component != null) ? ((ABaseCharacter)component.Actor).AbilitySystemComponent : null);
		BeginDebugTask();
		StartListenMovementHistory();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharRecordOperate, (Delegate)new Action<EntityHandle, int, IReadOnlyList<ESkillGenre>>(RecordMove));
		EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnBeginSkill);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.BulletCreate, (Delegate)new Action<BulletInfo>(OnBulletCreate));
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (InTimeStop && Time.Instance.Frame > FrameUpdateSpanTime)
		{
			TimeStopSpanTime += delta * 0.001f;
			FrameUpdateSpanTime = Time.Instance.Frame;
		}
		if (!EnableCollisionDebugDraw)
		{
			return;
		}
		BaseActorComponent component = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		if (component != null)
		{
			AActor? owner = component.Owner;
			TArray<UActorComponent> val = ((owner != null) ? owner.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UCapsuleComponent.StaticClass())) : null);
			int num = 0;
			while (val != null && num < val.Num())
			{
				UActorComponent val2 = val.Get(num);
				UCapsuleComponent val3 = (UCapsuleComponent)(object)((val2 is UCapsuleComponent) ? val2 : null);
				UKismetSystemLibrary.D_DrawDebugCapsule((UObject)(object)component.Owner, ((USceneComponent)val3).D_K2_GetComponentLocation(), val3.CapsuleHalfHeight, val3.CapsuleRadius, ((USceneComponent)val3).K2_GetComponentRotation(), (Nullable)new FLinearColor(1f, 1f, 0f, 1f), 0f, 1f);
				num++;
			}
		}
	}

	protected override bool OnEnd()
	{
		UAsyncTaskEffectDebugString? geDebugTask = GeDebugTask;
		if (geDebugTask != null)
		{
			geDebugTask.EndTask();
		}
		GeDebugTask = null;
		EndListenMovementHistory();
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharRecordOperate, (Delegate)new Action<EntityHandle, int, IReadOnlyList<ESkillGenre>>(RecordMove));
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnBeginSkill);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.BulletCreate, (Delegate)new Action<BulletInfo>(OnBulletCreate));
		return true;
	}

	private void BeginDebugTask()
	{
		if (DebugGasComponent != null)
		{
			GeDebugTask = UAsyncTaskEffectDebugString.ListenForGameplayEffectExecutedDebugString((UAbilitySystemComponent)(object)DebugGasComponent);
			UAsyncTaskEffectDebugString? geDebugTask = GeDebugTask;
			if (geDebugTask != null)
			{
				geDebugTask.OnAnyGameplayEffectExecuted.Add((Action<string>)GeDebugTaskCallback);
			}
		}
	}

	private void GeDebugTaskCallback(string debugInfo)
	{
		if (!debugInfo.Contains("Tag"))
		{
			GeDebugId++;
			DebugStrings.Insert(0, "Num " + GeDebugId + ": " + debugInfo);
			if (DebugStrings.Count > 50)
			{
				DebugStrings.RemoveAt(DebugStrings.Count - 1);
			}
		}
	}

	public string GetGeDebugStrings()
	{
		return string.Join(" ", DebugStrings);
	}

	public string GetTagDebugStrings()
	{
		return ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.TagContainer.GetDebugString() ?? "找不到tag组件";
	}

	public void AddSkillLogString(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (SkillLogStrings.Count >= 50)
		{
			SkillLogStrings.RemoveAt(0);
		}
		StringBuilder sb = Sb;
		sb.Clear();
		sb.Append('#');
		sb.Append(message);
		ReadOnlySpan<(string, object)> readOnlySpan = pairs;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			var (value, obj) = readOnlySpan[i];
			sb.Append(' ');
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
			handler.AppendLiteral("[");
			handler.AppendFormatted(value);
			handler.AppendLiteral(": ");
			handler.AppendFormatted((obj != null) ? obj.ToString() : "null");
			handler.AppendLiteral("]");
			stringBuilder.Append(ref handler);
		}
		string text = sb.ToString();
		if (text.Contains("BeginSkill"))
		{
			text = "\n" + text;
		}
		SkillLogStrings.Add(text);
	}

	public string GetSkillLogString(string filterStr)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(filterStr))
		{
			MatchCollection matchCollection = Regex.Matches(filterStr, "[0-9]+");
			for (int i = 0; i < matchCollection.Count; i++)
			{
				string value = matchCollection[i].Value;
				list.Add(value);
			}
		}
		List<string> list2 = new List<string>();
		for (int j = 0; j < SkillLogStrings.Count; j++)
		{
			string text = SkillLogStrings[j];
			if (list.Count > 0)
			{
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					string value2 = list[k];
					if (text.Contains(value2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			list2.Add(text);
		}
		return string.Join("\n", list2);
	}

	public void ClearSkillLogString()
	{
		SkillLogStrings.Clear();
	}

	public void AddSkillBehaviorLogString(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (SkillBehaviorLogStrings.Count >= 50)
		{
			SkillBehaviorLogStrings.RemoveAt(0);
		}
		StringBuilder sb = Sb;
		sb.Clear();
		sb.Append('#');
		sb.Append(message);
		ReadOnlySpan<(string, object)> readOnlySpan = pairs;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			var (value, obj) = readOnlySpan[i];
			sb.Append(' ');
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
			handler.AppendLiteral("[");
			handler.AppendFormatted(value);
			handler.AppendLiteral(": ");
			handler.AppendFormatted((obj != null) ? obj.ToString() : "null");
			handler.AppendLiteral("]");
			stringBuilder.Append(ref handler);
		}
		string item = sb.ToString();
		SkillBehaviorLogStrings.Add(item);
	}

	public string GetSkillBehaviorLogString(string filterStr)
	{
		List<string> list = new List<string>();
		foreach (Match item in Regex.Matches(filterStr, "[0-9]+"))
		{
			list.Add(item.Value);
		}
		List<string> list2 = new List<string>();
		foreach (string skillBehaviorLogString in SkillBehaviorLogStrings)
		{
			if (list.Count > 0)
			{
				bool flag = false;
				foreach (string item2 in list)
				{
					if (skillBehaviorLogString.Contains(item2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			list2.Add(skillBehaviorLogString);
		}
		return string.Join("\n", list2);
	}

	public void ClearSkillBehaviorLogString()
	{
		SkillBehaviorLogStrings.Clear();
	}

	public void AddBulletDebugLogString(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (BulletDebugStrings.Count >= 50)
		{
			BulletDebugStrings.RemoveAt(0);
		}
		StringBuilder sb = Sb;
		sb.Clear();
		sb.Append('#');
		sb.Append(message);
		if (pairs.Length > 0)
		{
			sb.Append(' ');
			ReadOnlySpan<(string, object)> readOnlySpan = pairs;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				(string, object) tuple = readOnlySpan[i];
				StringBuilder stringBuilder = sb;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
				handler.AppendLiteral("[");
				handler.AppendFormatted(tuple.Item1);
				handler.AppendLiteral(": ");
				handler.AppendFormatted((tuple.Item2 != null) ? tuple.Item2.ToString() : "null");
				handler.AppendLiteral("]");
				stringBuilder.Append(ref handler);
			}
		}
		BulletDebugStrings.Add(sb.ToString());
	}

	public void AddBulletDebugLogString(string message, params IReadOnlyCollection<(string, object?)> pairs)
	{
		if (BulletDebugStrings.Count >= 50)
		{
			BulletDebugStrings.RemoveAt(0);
		}
		StringBuilder sb = Sb;
		sb.Clear();
		sb.Append("#");
		sb.Append(message);
		if (pairs.Count > 0)
		{
			sb.Append(' ');
			foreach (var pair in pairs)
			{
				StringBuilder stringBuilder = sb;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder);
				handler.AppendLiteral("[");
				handler.AppendFormatted(pair.Item1);
				handler.AppendLiteral(": ");
				handler.AppendFormatted((pair.Item2 != null) ? pair.Item2.ToString() : "null");
				handler.AppendLiteral("]");
				stringBuilder.Append(ref handler);
			}
		}
		BulletDebugStrings.Add(sb.ToString());
	}

	public string GetBulletLogString(string filterStr)
	{
		List<string> list = new List<string>();
		foreach (Match item in Regex.Matches(filterStr, "[0-9]+"))
		{
			list.Add(item.Value);
		}
		List<string> list2 = new List<string>();
		foreach (string bulletDebugString in BulletDebugStrings)
		{
			if (list.Count > 0)
			{
				bool flag = false;
				foreach (string item2 in list)
				{
					if (bulletDebugString.Contains(item2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			list2.Add(bulletDebugString);
		}
		return string.Join("\n", list2);
	}

	public void ClearBulletLogString()
	{
		BulletDebugStrings.Clear();
	}

	public string GetTagContainerDebugString(FGameplayTagContainer tagContainer)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = tagContainer.GameplayTags?.Num() ?? 0;
		if (num <= 0)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < num; i++)
		{
			string text2 = text;
			FName tagName = tagContainer.GameplayTags.Get(i).TagName;
			text = text2 + ((object)tagName/*cast due to constrained. prefix*/).ToString() + " ";
		}
		return text;
	}

	public string GetBuffEffectDebugString(string searchStr)
	{
		string text = "";
		foreach (BuffEffect allEffect in ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>().BuffEffectManager.GetAllEffects())
		{
			if (MatchBuffId(searchStr, allEffect.BuffId.ToString()))
			{
				text += $"{allEffect.GetType().Name} buffId:{allEffect.BuffId} handle:{allEffect.ActiveHandleId}\n";
			}
		}
		return text;
	}

	public string GetShieldDebugString(string filterStr = "")
	{
		ShieldDebugStrings.Clear();
		MatchCollection matchCollection = Regex.Matches(filterStr, "[0-9]+");
		string[] array = new string[matchCollection.Count];
		for (int i = 0; i < matchCollection.Count; i++)
		{
			array[i] = matchCollection[i].Value;
		}
		CharacterShieldComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterShieldComponent>();
		if (component != null)
		{
			foreach (var (_, characterShield2) in component.GetDebugShieldInfo())
			{
				if (array.Length != 0)
				{
					bool flag = false;
					for (int j = 0; j < array.Length; j++)
					{
						if (characterShield2.TemplateId.ToString().StartsWith(array[j]))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
				}
				float shieldValue = characterShield2.ShieldValue;
				int priority = characterShield2.Priority;
				int templateId = characterShield2.TemplateId;
				string item = $"Shield magnitude: {shieldValue} priority: {priority} templateId: {templateId}";
				ShieldDebugStrings.Add(item);
			}
		}
		string text = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>()?.GetLockDebugString(array) ?? "";
		return "\n\nShields:\n" + string.Join("\n", ShieldDebugStrings) + text;
	}

	public string GetAttributeDebugStrings()
	{
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Expected I4, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent component = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		if (component == null)
		{
			return "Invalid";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (EAttributeType allAttributeId in CharacterAttributeTypes.allAttributeIds)
		{
			try
			{
				int value = (int)allAttributeId;
				float baseValue = component.GetBaseValue(allAttributeId);
				float currentValue = component.GetCurrentValue(allAttributeId);
				string value2 = ((object)allAttributeId/*cast due to constrained. prefix*/).ToString();
				if (CharacterAttributeTypes.stateAttributeIds.Contains(allAttributeId) || currentValue == baseValue)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\t= ");
					handler.AppendFormatted(currentValue.ToString("F0"));
					handler.AppendLiteral("\n");
					stringBuilder3.Append(ref handler);
				}
				else if (currentValue > baseValue)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(9, 4, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\t= ");
					handler.AppendFormatted(currentValue.ToString("F0"));
					handler.AppendLiteral("(+");
					handler.AppendFormatted((currentValue - baseValue).ToString("F0"));
					handler.AppendLiteral(")\n");
					stringBuilder4.Append(ref handler);
				}
				else
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(8, 4, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\t= ");
					handler.AppendFormatted(currentValue.ToString("F0"));
					handler.AppendLiteral("(");
					handler.AppendFormatted((currentValue - baseValue).ToString("F0"));
					handler.AppendLiteral(")\n");
					stringBuilder5.Append(ref handler);
				}
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("attrId", (int)allAttributeId);
				buffer[1] = ("err", ex.ToString());
				instance.Error((ELogModule)35, (ELogAuthor)103, "[GetAttributeDebugStrings] 单属性异常已跳过", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		stringBuilder.Append("\n队伍属性：\n").Append(GetFormationAttributeDebugStrings());
		return stringBuilder.ToString();
	}

	public string GetAllAttributeDebugStrings()
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected I4, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		AttributeDebugStrings.Clear();
		BaseAttributeComponent component = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		foreach (EAttributeType allAttributeId in CharacterAttributeTypes.allAttributeIds)
		{
			try
			{
				int value = (int)allAttributeId;
				float baseValue = component.GetBaseValue(allAttributeId);
				float currentValue = component.GetCurrentValue(allAttributeId);
				string value2 = ((object)allAttributeId/*cast due to constrained. prefix*/).ToString();
				string item = $"Attribute ID: {value}   {value2}  \n    Base: {baseValue.ToString("F0")}    Current: {currentValue.ToString("F0")} \n";
				AttributeDebugStrings.Add(item);
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("attrId", (int)allAttributeId);
				buffer[1] = ("err", ex.ToString());
				instance.Error((ELogModule)35, (ELogAuthor)103, "[GetAllAttributeDebugStrings] 单属性异常已跳过", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		return string.Join("\n", AttributeDebugStrings);
	}

	public static string GetFormationAttributeDebugStrings()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		foreach (FormationProperty config in ConfigFormationPropertyAll.GetConfigList(true))
		{
			FormationProperty current = config;
			int id = current.Id;
			EFormationAttributeId attrId = (EFormationAttributeId)id;
			float value = FormationAttributeController.Instance.GetValue(attrId);
			float max = FormationAttributeController.Instance.GetMax(attrId);
			float speed = FormationAttributeController.Instance.GetSpeed(attrId);
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 4, stringBuilder2);
			handler.AppendLiteral("#");
			handler.AppendFormatted(id);
			handler.AppendLiteral(" = ");
			handler.AppendFormatted(value.ToString("F0"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(max.ToString("F0"));
			handler.AppendLiteral(" (");
			handler.AppendFormatted(speed.ToString("F0"));
			handler.AppendLiteral("/s)\n");
			stringBuilder2.Append(ref handler);
		}
		return stringBuilder.ToString();
	}

	public string GetAllAttributeDebugInfo()
	{
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Expected I4, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected I4, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent component = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		if (component == null)
		{
			return "Invalid";
		}
		StringBuilder stringBuilder = new StringBuilder();
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		RepeatedField<GameplayAttributeData> val = ((serverDebugInfo != null) ? serverDebugInfo.Attributes : null);
		Dictionary<int, GameplayAttributeData> dictionary = new Dictionary<int, GameplayAttributeData>();
		if (val != null)
		{
			foreach (GameplayAttributeData item in val)
			{
				if (!CharacterAttributeTypes.IsValidAttributeId((EAttributeType)item.AttributeType))
				{
					Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, "[GetAllAttributeDebugInfo] 服务端下发非法属性id", new ReadOnlySpan<(string, object)>(("attrId", (object)item.AttributeType)));
				}
				dictionary[item.AttributeType] = item;
			}
		}
		foreach (EAttributeType allAttributeId in CharacterAttributeTypes.allAttributeIds)
		{
			try
			{
				int num = (int)allAttributeId;
				float baseValue = component.GetBaseValue(allAttributeId);
				float currentValue = component.GetCurrentValue(allAttributeId);
				string value = currentValue.ToString("F0");
				string text = (currentValue - baseValue).ToString("F0");
				if (currentValue >= baseValue)
				{
					text = "+" + text;
				}
				text = ((currentValue == baseValue) ? "" : ("(" + text + ")"));
				string value2 = ((object)allAttributeId/*cast due to constrained. prefix*/).ToString().Replace("Proto_", "");
				dictionary.TryGetValue(num, out var value3);
				string value4 = ((value3 != null) ? value3.CurrentValue.ToString("F0") : null) ?? "0";
				string text2 = ((value3 != null) ? (value3.CurrentValue - value3.BaseValue).ToString("F0") : "0");
				if (value3 != null && value3.CurrentValue > value3.BaseValue)
				{
					text2 = "+" + text2;
				}
				text2 = ((((value3 != null) ? new int?(value3.CurrentValue) : ((int?)null)) == ((value3 != null) ? new int?(value3.BaseValue) : ((int?)null))) ? "" : ("(" + text2 + ")"));
				if (CharacterAttributeTypes.stateAttributeIds.Contains(allAttributeId) || currentValue == baseValue)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(12, 4, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\t C:");
					handler.AppendFormatted(value);
					handler.AppendLiteral(" | S:");
					handler.AppendFormatted(value4);
					handler.AppendLiteral("\n");
					stringBuilder3.Append(ref handler);
				}
				else
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(16, 6, stringBuilder2);
					handler.AppendLiteral("#");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("\t C:");
					handler.AppendFormatted(value);
					handler.AppendLiteral("(");
					handler.AppendFormatted(text);
					handler.AppendLiteral(") | S:");
					handler.AppendFormatted(value4);
					handler.AppendLiteral("(");
					handler.AppendFormatted(text2);
					handler.AppendLiteral(")\n");
					stringBuilder4.Append(ref handler);
				}
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("attrId", (int)allAttributeId);
				buffer[1] = ("err", ex.ToString());
				instance.Error((ELogModule)35, (ELogAuthor)103, "[GetAllAttributeDebugInfo] 单属性异常已跳过", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		stringBuilder.Append("\n队伍属性：\n");
		EntityBattleInfoResponse? serverDebugInfo2 = ServerDebugInfo;
		RepeatedField<FormationAttr> val2 = ((serverDebugInfo2 != null) ? serverDebugInfo2.FormationAttrs : null);
		Dictionary<int, FormationAttr> dictionary2 = new Dictionary<int, FormationAttr>();
		if (val2 != null)
		{
			foreach (FormationAttr item2 in val2)
			{
				dictionary2[item2.AttrId] = item2;
			}
		}
		foreach (FormationProperty config in ConfigFormationPropertyAll.GetConfigList(true))
		{
			FormationProperty current4 = config;
			int id = current4.Id;
			EFormationAttributeId attrId = (EFormationAttributeId)id;
			float value5 = FormationAttributeController.Instance.GetValue(attrId);
			float max = FormationAttributeController.Instance.GetMax(attrId);
			float speed = FormationAttributeController.Instance.GetSpeed(attrId);
			dictionary2.TryGetValue(id, out var value6);
			string value7 = ((value6 != null) ? value6.CurrentValue.ToString("F0") : null) ?? "???";
			string value8 = ((value6 != null) ? value6.MaxValue.ToString("F0") : null) ?? "???";
			string value9 = ((value6 != null) ? value6.Ratio.ToString("F0") : null) ?? "???";
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 7, stringBuilder2);
			handler.AppendLiteral("#");
			handler.AppendFormatted(id);
			handler.AppendLiteral("\t C:");
			handler.AppendFormatted(value5.ToString("F0"));
			handler.AppendLiteral("/");
			handler.AppendFormatted(max.ToString("F0"));
			handler.AppendLiteral(" (");
			handler.AppendFormatted(speed.ToString("F0"));
			handler.AppendLiteral("/s)");
			handler.AppendLiteral(" | S:");
			handler.AppendFormatted(value7);
			handler.AppendLiteral("/");
			handler.AppendFormatted(value8);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(value9);
			handler.AppendLiteral("/s)\n");
			stringBuilder5.Append(ref handler);
		}
		return stringBuilder.ToString();
	}

	private void StartListenMovementHistory()
	{
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(MoveStateChangeHandler));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(PositionStateChangeHandler));
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnSetNewBeHit, (Delegate)new Action<bool>(NewBeHitChangeHandler));
	}

	private void EndListenMovementHistory()
	{
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, (Delegate)new Action<ECharMoveState, ECharMoveState>(MoveStateChangeHandler));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, (Delegate)new Action<ECharPositionState, ECharPositionState>(PositionStateChangeHandler));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharOnSetNewBeHit, (Delegate)new Action<bool>(NewBeHitChangeHandler));
	}

	private void OnCharacterMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		int num = (int)prevMovementMode;
		int num2 = (int)newMovementMode;
		string text;
		if (num < 0 || num >= Enum.GetNames<EMovementModeName>().Length)
		{
			text = ((object)prevMovementMode/*cast due to constrained. prefix*/).ToString();
		}
		else
		{
			EMovementModeName eMovementModeName = (EMovementModeName)num;
			text = eMovementModeName.ToString();
		}
		string text2 = text;
		string text3;
		if (num2 < 0 || num2 >= Enum.GetNames<EMovementModeName>().Length)
		{
			text3 = ((object)newMovementMode/*cast due to constrained. prefix*/).ToString();
		}
		else
		{
			EMovementModeName eMovementModeName = (EMovementModeName)num2;
			text3 = eMovementModeName.ToString();
		}
		string text4 = text3;
		MovementDebugStrings.Insert(0, text2 + "." + prevCustomMode + " ->" + text4 + "." + newCustomMode);
	}

	private void MoveStateChangeHandler(ECharMoveState oldState, ECharMoveState newState)
	{
		MovementDebugStrings.Insert(0, oldState.ToString() + " ->" + newState);
	}

	private void PositionStateChangeHandler(ECharPositionState oldState, ECharPositionState newState)
	{
		MovementDebugStrings.Insert(0, oldState.ToString() + " ->" + newState);
	}

	private void NewBeHitChangeHandler(bool beHit)
	{
		MovementDebugStrings.Insert(0, "Set NewBeHit:" + beHit);
	}

	public string GetAllMovementHistory()
	{
		if (MovementDebugStrings.Count > 50)
		{
			MovementDebugStrings.RemoveAt(MovementDebugStrings.Count - 1);
		}
		return string.Join("\n", MovementDebugStrings);
	}

	public void DebugResetBaseValue(int id, float val)
	{
		if (CharacterAttributeTypes.IsValidAttributeId((EAttributeType)id))
		{
			((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>()?.SetBaseValue((EAttributeType)id, val);
		}
	}

	public static void ReceiveSwitchServerLogMode(bool isClientControl)
	{
		IsServerLogOnInternal = isClientControl;
	}

	public static void RequestSwitchServerMode(bool isClientControl)
	{
		SwitchBattleModeRequest val = SwitchBattleModeRequest.Create();
		val.Client = isClientControl;
		val.ClientControllerModule = (BattleModule)2;
		Net.Instance.Call((ERequestMessageId)27095, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			SwitchBattleModeResponse val2 = (SwitchBattleModeResponse)msg;
			if (val2 != null)
			{
				ReceiveSwitchServerLogMode(val2.Client);
			}
		}), 0);
	}

	public static string SecondsSinceStartup()
	{
		return (Time.Instance.WorldTimeSeconds - RecordStartTime - (double)TimeStopSpanTime).ToString("F2");
	}

	public static void SetDistanceMax(float max)
	{
	}

	public static void BeginRecord()
	{
		TimeStopSpanTime = 0f;
		ShouldRecord = true;
		RecordStartTime = Time.Instance.WorldTimeSeconds;
		RecordStartTimeStamp = Time.Instance.ServerTimeStamp;
		SetDamageRecord(enable: true);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		DamageRecordDspMap = null;
		OnChangeRoleInternal(Global.BaseCharacter.EntityId, inGame: true, outGame: false);
		EventSystem.Instance.Add<bool, float>(EEventName.OnAbsoluteTimeStop, OnAbsoluteTimeStop);
	}

	public static string EndRecord()
	{
		if (ShouldRecord)
		{
			ShouldRecord = false;
			SetDamageRecord(enable: false);
			EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			EventSystem.Instance.Remove(EEventName.OnAbsoluteTimeStop, (Delegate)new Action<bool, float>(OnAbsoluteTimeStop));
			string result = Output();
			CleanupRecord();
			return result;
		}
		return "";
	}

	private static string Output()
	{
		List<string> list = new List<string>();
		string text = "";
		string text2 = "X秒,当前时间,对象,对象ID,对象名称,技能ID,技能类型,攻击,暴击,爆伤,生命,防御,伤害加成\n";
		UKuroStaticLibrary.SaveStringToFile(text2 + string.Join("\n", MoveRecordStrings), UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/SkillRecord.csv", true);
		List<string> list2 = new List<string>();
		text2 = "X秒,当前时间,对象,对象ID,对象名称,子弹ID,子弹名称,伤害ID,技能ID,技能类型,子弹是否命中\n";
		foreach (int item in BulletCreateEntityId)
		{
			string[] array = BulletCreateMap[item];
			string[] array2 = new string[array.Length + 1];
			Array.Copy(array, array2, array.Length);
			array2[array.Length] = (BulletModel.Instance.IsBulletHit(item) ? "1" : "0");
			list2.Add(string.Join(",", array2));
		}
		UKuroStaticLibrary.SaveStringToFile(text2 + string.Join("\n", list2), UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/BulletRecord.csv", true);
		text2 = "X秒,当前时间,对象,对象ID,对象名称,伤害来源,结算ID,子弹名称,伤害值,技能ID,技能名称,唯一ID,Config ID,攻击,暴击,爆伤,生命,防御,伤害加成\n";
		UKuroStaticLibrary.SaveStringToFile(text2 + string.Join("\n", DamageRecordStrings), UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/DamageRecord.csv", true);
		text2 = "X秒,当前时间,对象,对象ID,对象名称,伤害来源,结算ID,子弹名称,伤害值,期望伤害,技能ID,技能名称,是否暴击,唯一ID,协奏能量,基础攻击,倍率系数,当前生效增伤,伤害总深,伤害加深,伤害修正,受击者集协buff层数,集协乘区伤害提升,防御承伤系数,抗性承伤系数,实际生效防御值,共鸣能量变动,实时暴击率,是否弱点伤害类型,弱点伤害增幅系数,怪物类型系数,受击方通用伤害减免,受击方属性伤害减免,偏谐值,实时当前生命值,实时生命值上限,实时攻击,暴击,实时暴击伤害,实时防御,实时共鸣效率,实时共鸣能量上限,实时共鸣能量,实时普攻速度,实时重击速度,实时共鸣技能伤害加成,实时通用伤害加成,实时声骸技能伤害加成,实时普攻伤害加成,实时蓄力攻击伤害加成,实时共鸣解放伤害加成,实时连携技能伤害加成,实时物理伤害加成,实时冷凝伤害加成,实时热熔伤害加成,实时导电伤害加成,实时气动伤害加成,实时衍射伤害加成,实时解离伤害加成,实时无视物理伤害抗性,实时无视属性1伤害抗性,实时无视属性2伤害抗性,实时无视属性3伤害抗性,实时无视属性4伤害抗性,实时无视属性5伤害抗性,实时无视属性6伤害抗性,实时物理伤害抗性,实时冷凝伤害抗性,实时热熔伤害抗性,实时导电伤害抗性,实时气动伤害抗性,实时衍射伤害抗性,实时解离伤害抗性,实时治疗效果加成,实时受治疗效果加成,实时通用受伤减免,实时物理伤害减免,实时冷凝伤害减免,实时热熔伤害减免,实时导电伤害减免,实时气动伤害减免,实时衍射伤害减免,实时解离伤害减免,实时韧性上限,实时韧性,实时韧性恢复速度,实时削韧倍率,实时被削韧倍率,实时狂暴上限,实时狂暴,实时狂暴恢复,实时空狂暴惩罚时间,实时破狂暴倍率,实时被破狂暴倍率,实时共振度上限,实时共振度上限,实时共振度恢复速度,实时空共振度惩罚时间,实时破共振度倍率,实时被破共振度倍率,实时弱点击破速率,实时弱点增幅,当前生命值,生命值上限,攻击,暴击,暴击伤害,防御,共鸣效率,共鸣能量上限,共鸣能量,普攻速度,重击速度,共鸣技能伤害加成,通用伤害加成,声骸技能伤害加成,普攻伤害加成,蓄力攻击伤害加成,共鸣解放伤害加成,连携技能伤害加成,物理伤害加成,冷凝伤害加成,热熔伤害加成,导电伤害加成,气动伤害加成,衍射伤害加成,解离伤害加成,无视物理伤害抗性,无视属性1伤害抗性,无视属性2伤害抗性,无视属性3伤害抗性,无视属性4伤害抗性,无视属性5伤害抗性,无视属性6伤害抗性,物理伤害抗性,冷凝伤害抗性,热熔伤害抗性,导电伤害抗性,气动伤害抗性,衍射伤害抗性,解离伤害抗性,治疗效果加成,受治疗效果加成,通用受伤减免,物理伤害减免,冷凝伤害减免,热熔伤害减免,导电伤害减免,气动伤害减免,衍射伤害减免,解离伤害减免,韧性上限,韧性,韧性恢复速度,削韧倍率,被削韧倍率,狂暴上限,狂暴,狂暴恢复,空狂暴惩罚时间,破狂暴倍率,被破狂暴倍率,共振度上限,共振度上限,共振度恢复速度,空共振度惩罚时间,破共振度倍率,被破共振度倍率,弱点击破速率,弱点增幅,被击者实时当前生命值,被击者实时生命值上限,被击者实时攻击,被击者实时暴击,被击者实时暴击伤害,被击者实时防御,被击者实时共鸣效率,被击者实时共鸣能量上限,被击者实时共鸣能量,被击者实时普攻速度,被击者实时重击速度,被击者实时共鸣技能伤害加成,被击者实时通用伤害加成,被击者实时声骸技能伤害加成,被击者实时普攻伤害加成,被击者实时蓄力攻击伤害加成,被击者实时共鸣解放伤害加成,被击者实时连携技能伤害加成,被击者实时物理伤害加成,被击者实时冷凝伤害加成,被击者实时热熔伤害加成,被击者实时导电伤害加成,被击者实时气动伤害加成,被击者实时衍射伤害加成,被击者实时解离伤害加成,被击者实时无视物理伤害抗性,被击者实时无视属性1伤害抗性,被击者实时无视属性2伤害抗性,被击者实时无视属性3伤害抗性,被击者实时无视属性4伤害抗性,被击者实时无视属性5伤害抗性,被击者实时无视属性6伤害抗性,被击者实时物理伤害抗性,被击者实时冷凝伤害抗性,被击者实时热熔伤害抗性,被击者实时导电伤害抗性,被击者实时气动伤害抗性,被击者实时衍射伤害抗性,被击者实时解离伤害抗性,被击者实时治疗效果加成,被击者实时受治疗效果加成,被击者实时通用受伤减免,被击者实时物理伤害减免,被击者实时冷凝伤害减免,被击者实时热熔伤害减免,被击者实时导电伤害减免,被击者实时气动伤害减免,被击者实时衍射伤害减免,被击者实时解离伤害减免,被击者实时韧性上限,被击者实时韧性,被击者实时韧性恢复速度,被击者实时削韧倍率,被击者实时被削韧倍率,被击者实时狂暴上限,被击者实时狂暴,被击者实时狂暴恢复,被击者实时空狂暴惩罚时间,被击者实时破狂暴倍率,被击者实时被破狂暴倍率,被击者实时共振度上限,被击者实时共振度上限,被击者实时共振度恢复速度,被击者实时空共振度惩罚时间,被击者实时破共振度倍率,被击者实时被破共振度倍率,被击者实时弱点击破速率,被击者实时弱点增幅,被击者当前生命值,被击者生命值上限,被击者攻击,被击者暴击,被击者暴击伤害,被击者防御,被击者共鸣效率,被击者共鸣能量上限,被击者共鸣能量,被击者普攻速度,被击者重击速度,被击者共鸣技能伤害加成,被击者通用伤害加成,被击者声骸技能伤害加成,被击者普攻伤害加成,被击者蓄力攻击伤害加成,被击者共鸣解放伤害加成,被击者连携技能伤害加成,被击者物理伤害加成,被击者冷凝伤害加成,被击者热熔伤害加成,被击者导电伤害加成,被击者气动伤害加成,被击者衍射伤害加成,被击者解离伤害加成,被击者无视物理伤害抗性,被击者无视属性1伤害抗性,被击者无视属性2伤害抗性,被击者无视属性3伤害抗性,被击者无视属性4伤害抗性,被击者无视属性5伤害抗性,被击者无视属性6伤害抗性,被击者物理伤害抗性,被击者冷凝伤害抗性,被击者热熔伤害抗性,被击者导电伤害抗性,被击者气动伤害抗性,被击者衍射伤害抗性,被击者解离伤害抗性,被击者治疗效果加成,被击者受治疗效果加成,被击者通用受伤减免,被击者物理伤害减免,被击者冷凝伤害减免,被击者热熔伤害减免,被击者导电伤害减免,被击者气动伤害减免,被击者衍射伤害减免,被击者解离伤害减免,被击者韧性上限,被击者韧性,被击者韧性恢复速度,被击者削韧倍率,被击者被削韧倍率,被击者狂暴上限,被击者狂暴,被击者狂暴恢复,被击者空狂暴惩罚时间,被击者破狂暴倍率,被击者被破狂暴倍率,被击者共振度上限,被击者共振度上限,被击者共振度恢复速度,被击者空共振度惩罚时间,被击者破共振度倍率,被击者被破共振度倍率,被击者弱点击破速率,被击者弱点增幅,结算表HardnessLv,结算表Percent0,结算表Percent1,结算表ToughLv,结算表Energy,结算表ElementPowerType,结算表ElementPower,攻击者BuffID,攻击者Buff名称,受击者存在的BuffID,受击者存在的Buff名称\n";
		UKuroStaticLibrary.SaveStringToFile(text2 + string.Join("\n", DamageRecordAttrArray), UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/DamageRecord_Attr.csv", true);
		text2 = "X秒,当前时间,对象,对象ID,对象名称,伤害来源,结算ID,子弹名称,伤害值,技能ID,技能名称,唯一ID,是否暴击,被击者当前生命值,被击者生命值上限,被击者攻击,被击者暴击,被击者暴击伤害,被击者防御,被击者共鸣效率,被击者共鸣能量上限,被击者共鸣能量,被击者普攻速度,被击者重击速度,被击者共鸣技能伤害加成,被击者通用伤害加成,被击者声骸技能伤害加成,被击者普攻伤害加成,被击者蓄力攻击伤害加成,被击者共鸣解放伤害加成,被击者连携技能伤害加成,被击者物理伤害加成,被击者冷凝伤害加成,被击者热熔伤害加成,被击者导电伤害加成,被击者气动伤害加成,被击者衍射伤害加成,被击者解离伤害加成,被击者无视物理伤害抗性,被击者无视属性1伤害抗性,被击者无视属性2伤害抗性,被击者无视属性3伤害抗性,被击者无视属性4伤害抗性,被击者无视属性5伤害抗性,被击者无视属性6伤害抗性,被击者物理伤害抗性,被击者冷凝伤害抗性,被击者热熔伤害抗性,被击者导电伤害抗性,被击者气动伤害抗性,被击者衍射伤害抗性,被击者解离伤害抗性,被击者治疗效果加成,被击者受治疗效果加成,被击者通用受伤减免,被击者物理伤害减免,被击者冷凝伤害减免,被击者热熔伤害减免,被击者导电伤害减免,被击者气动伤害减免,被击者衍射伤害减免,被击者解离伤害减免,被击者韧性上限,被击者韧性,被击者韧性恢复速度,被击者削韧倍率,被击者被削韧倍率,被击者狂暴上限,被击者狂暴,被击者狂暴恢复,被击者空狂暴惩罚时间,被击者破狂暴倍率,被击者被破狂暴倍率,被击者共振度上限,被击者共振度上限,被击者共振度恢复速度,被击者空共振度惩罚时间,被击者破共振度倍率,被击者被破共振度倍率,被击者弱点击破速率,被击者弱点增幅,当前生命值,生命值上限,攻击,暴击,暴击伤害,防御,共鸣效率,共鸣能量上限,共鸣能量,普攻速度,重击速度,共鸣技能伤害加成,通用伤害加成,声骸技能伤害加成,普攻伤害加成,蓄力攻击伤害加成,共鸣解放伤害加成,连携技能伤害加成,物理伤害加成,冷凝伤害加成,热熔伤害加成,导电伤害加成,气动伤害加成,衍射伤害加成,解离伤害加成,无视物理伤害抗性,无视属性1伤害抗性,无视属性2伤害抗性,无视属性3伤害抗性,无视属性4伤害抗性,无视属性5伤害抗性,无视属性6伤害抗性,物理伤害抗性,冷凝伤害抗性,热熔伤害抗性,导电伤害抗性,气动伤害抗性,衍射伤害抗性,解离伤害抗性,治疗效果加成,受治疗效果加成,通用受伤减免,物理伤害减免,冷凝伤害减免,热熔伤害减免,导电伤害减免,气动伤害减免,衍射伤害减免,解离伤害减免,韧性上限,韧性,韧性恢复速度,削韧倍率,被削韧倍率,狂暴上限,狂暴,狂暴恢复,空狂暴惩罚时间,破狂暴倍率,被破狂暴倍率,共振度上限,共振度上限,共振度恢复速度,空共振度惩罚时间,破共振度倍率,被破共振度倍率,弱点击破速率,弱点增幅,削刃,大招能量,元素能量类型,元素能量,存在的BuffID,存在的Buff名称,存在的BuffID,存在的Buff名称\n";
		UKuroStaticLibrary.SaveStringToFile(text2 + string.Join("\n", DamageRecordSnipeshotArray), UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/DamageRecord_Snipeshot.csv", true);
		text2 = "X秒,当前时间,对象,对象ID,对象名称,BuffId,Buff名称,添加or删除\n";
		string text3 = text2 + string.Join("\n", BuffRecordArray);
		UKuroStaticLibrary.SaveStringToFile(text3, UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/BuffRecord.csv", true);
		foreach (RecordMoveSum value in MoveSumTable.Values)
		{
			list.Add(string.Join(",", value.ToCsv()));
		}
		text2 = "对象ID,对象名称,唯一Id,普攻,蓄力,E技能,大招,QTE,极限闪避反击,地面闪避,极限闪避,被动技能,战斗幻想技,探索幻象技,空中闪避\n";
		text3 = text2 + string.Join("\n", list);
		UKuroStaticLibrary.SaveStringToFile(text3, UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/MoveSum.csv", true);
		list.Clear();
		text = text + text3 + "\n";
		text2 = "角色ID,角色名称,受伤来源ConfigId,受伤来源名称,受伤来源唯一ID,总伤害,普攻,蓄力,E技能,大招,QTE,极限闪避反击,地面闪避,极限闪避,被动技能,战斗幻想技,探索幻象技,空中闪避\n";
		foreach (RecordDamageSum value2 in RoleDamageSumTable.Values)
		{
			list.Add(string.Join(",", value2.ToCsvForRole()));
		}
		text3 = text2 + string.Join("\n", list);
		UKuroStaticLibrary.SaveStringToFile(text3, UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/RoleDamageSum.csv", true);
		list.Clear();
		text = text + text3 + "\n";
		text2 = "怪物ConfigID,怪物名称,怪物唯一Id,攻击者ConfigId,攻击者名称,总伤害,普攻,蓄力,E技能,大招,QTE,极限闪避反击,地面闪避,极限闪避,被动技能,战斗幻想技,探索幻象技,空中闪避\n";
		foreach (RecordDamageSum value3 in MonsterDamageSumTable.Values)
		{
			list.Add(string.Join(",", value3.ToCsvForMonster()));
		}
		text3 = text2 + string.Join("\n", list);
		UKuroStaticLibrary.SaveStringToFile(text3, UBlueprintPathsLibrary.ProjectSavedDir() + "Statistics/FightDataRecord/MonsterDamageSum.csv", true);
		list.Clear();
		text = text + text3 + "\n";
		SaveRoleDsp();
		return text;
	}

	private static void SaveRoleDsp()
	{
	}

	private bool CheckDistance(Entity entity)
	{
		return CharacterStatisticsComponent.IsInRecordArea(entity);
	}

	private static string SkillGenreNames(IReadOnlyList<ESkillGenre> skillGenres)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < skillGenres.Count; i++)
		{
			int num = (int)skillGenres[i];
			string item;
			if (num < 0 || num >= Enum.GetNames<ESkillGenreName>().Length)
			{
				item = "";
			}
			else
			{
				ESkillGenreName eSkillGenreName = (ESkillGenreName)num;
				item = eSkillGenreName.ToString();
			}
			list.Add(item);
		}
		return string.Join("|", list);
	}

	private static string DamageIdToDesc(long damageId)
	{
		if (DamageIdToString.ContainsKey(damageId))
		{
			return DamageIdToString[damageId];
		}
		return damageId.ToString();
	}

	public static void RecordDamage(Entity attackerEntity, DamageRecordNotify data, string secondSinceStartup, string currTimeString)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		list.Add(secondSinceStartup);
		list.Add(currTimeString);
		EntityInfo entityInfo = GetEntityInfo(attackerEntity);
		if (entityInfo == null)
		{
			return;
		}
		list.Add(entityInfo.Type);
		list.Add(entityInfo.ConfigId);
		list.Add(entityInfo.Name);
		if (attackerEntity.GetComponent<RoleGrowComponent>() != null)
		{
			list.Add("角色");
		}
		else
		{
			CreatureDataComponent component = attackerEntity.GetComponent<CreatureDataComponent>();
			if (component != null && (int)component.GetEntityType() == 12)
			{
				list.Add("场景伤害");
			}
			else
			{
				list.Add("怪物");
			}
		}
		list.Add(DamageIdToDesc(data.DamageConfId));
		BulletDataMain bulletData = BulletConfig.Instance.GetBulletData(attackerEntity, data.BulletId.ToString(), errorEnable: false);
		Entity val = null;
		if (bulletData == null)
		{
			int customEntityId = WorldController.Instance.GetCustomEntityId(((ObjectBase)attackerEntity).Id, 1);
			val = EntitySystem.Instance.Get(customEntityId);
			if (val != null && ((ObjectBase)val).Valid)
			{
				bulletData = BulletConfig.Instance.GetBulletData(val, data.BulletId.ToString());
			}
		}
		int skillId = (int)data.SkillId;
		list.Add(bulletData?.BulletName ?? "");
		list.Add(data.DamageValue.ToString("F0"));
		list.Add(skillId.ToString("F0"));
		BaseSkillComponent baseSkillComponent = attackerEntity.GetComponent<BaseSkillComponent>();
		SSkillInfo sSkillInfo = baseSkillComponent?.GetSkillInfo(skillId);
		if ((UnrealScriptStructProxy)(object)sSkillInfo == (UnrealScriptStructProxy)null)
		{
			baseSkillComponent = ((val != null) ? val.GetComponent<BaseSkillComponent>() : null);
			sSkillInfo = baseSkillComponent?.GetSkillInfo(skillId);
		}
		list.Add(((sSkillInfo != null) ? ((object)sSkillInfo.SkillName/*cast due to constrained. prefix*/).ToString() : null) ?? "");
		list.Add(data.Attacker.EntityId.ToString());
		string item = attackerEntity.GetComponent<CreatureDataComponent>().GetPbDataId().ToString();
		list.Add(item);
		int count = list.Count;
		foreach (GameplayAttributeData item2 in data.Victim.Attr)
		{
			if (item2.AttributeType == 7)
			{
				while (list.Count <= count)
				{
					list.Add("");
				}
				list[count] = item2.CurrentValue.ToString("F0");
			}
			else if (item2.AttributeType == 8)
			{
				while (list.Count <= count + 1)
				{
					list.Add("");
				}
				list[count + 1] = item2.CurrentValue.ToString("F0");
			}
			else if (item2.AttributeType == 9)
			{
				while (list.Count <= count + 2)
				{
					list.Add("");
				}
				list[count + 2] = item2.CurrentValue.ToString("F0");
			}
			else if (item2.AttributeType == 3)
			{
				while (list.Count <= count + 3)
				{
					list.Add("");
				}
				list[count + 3] = item2.CurrentValue.ToString("F0");
			}
			else if (item2.AttributeType == 10)
			{
				while (list.Count <= count + 4)
				{
					list.Add("");
				}
				list[count + 4] = item2.CurrentValue.ToString("F0");
			}
			else if (item2.AttributeType == 15)
			{
				while (list.Count <= count + 5)
				{
					list.Add("");
				}
				list[count + 5] = item2.CurrentValue.ToString("F0");
			}
		}
		DamageRecordStrings.Add(string.Join(",", list));
		int entityId = CreatureModel.Instance.GetEntityId(MathUtils.Instance.LongToNumber(data.Victim.EntityId));
		RecordDamageSumTable(EntitySystem.Instance.Get(entityId), attackerEntity, data.DamageValue, baseSkillComponent?.GetSkillGenres(skillId) ?? Array.Empty<ESkillGenre>());
	}

	private void OnBulletCreate(BulletInfo bulletInfo)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (!ShouldRecord)
		{
			return;
		}
		Entity attacker = bulletInfo.Attacker;
		if (!CheckDistance(attacker))
		{
			return;
		}
		List<string> list = new List<string>();
		list.Add(SecondsSinceStartup());
		list.Add(TimeStringFromStamp(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
		CreatureDataComponent component = attacker.GetComponent<CreatureDataComponent>();
		EEntityType entityType = component.GetEntityType();
		if ((int)entityType == 0)
		{
			list.Add("角色");
			list.Add(component.GetPbDataId().ToString("F0"));
			int id = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
			if (baseRoleId == 0)
			{
				return;
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
			string text;
			if (!roleConfig.HasValue)
			{
				text = "";
			}
			else
			{
				RoleConfig instance = RoleConfig.Instance;
				RoleInfo value = roleConfig.Value;
				text = instance.GetRoleName(value.Name);
			}
			string item = text;
			list.Add(item);
		}
		else if ((int)entityType == 2)
		{
			list.Add("怪物");
			list.Add(component.GetPbDataId().ToString("F0"));
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
			list.Add(configTextByKey);
		}
		else
		{
			if ((int)entityType != 10 || !IsMoto(attacker))
			{
				return;
			}
			string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
			list.Add("摩托车");
			list.Add(component.GetPbDataId().ToString("F0"));
			list.Add(configTextByKey2);
		}
		list.Add(bulletInfo.BulletRowName);
		list.Add(bulletInfo.BulletDataMain?.BulletName ?? "0");
		list.Add(bulletInfo.CollisionInfo.DamageId.ToString());
		int skillId = bulletInfo.BulletInitParams.SkillId;
		list.Add((skillId != 0) ? skillId.ToString() : "");
		BaseSkillComponent component2 = attacker.GetComponent<BaseSkillComponent>();
		IReadOnlyList<ESkillGenre> skillGenres;
		if (skillId == 0)
		{
			IReadOnlyList<ESkillGenre> readOnlyList = Array.Empty<ESkillGenre>();
			skillGenres = readOnlyList;
		}
		else
		{
			skillGenres = component2.GetSkillGenres(skillId);
		}
		list.Add(SkillGenreNames(skillGenres));
		int id2 = ((ObjectBase)bulletInfo.Entity).Id;
		BulletCreateMap[id2] = list.ToArray();
		BulletCreateEntityId.Add(id2);
	}

	private static void RecordDamageSumTable(Entity? target, Entity source, float damageMagnitude, IReadOnlyList<ESkillGenre> skillGenres)
	{
		Dictionary<string, RecordDamageSum> dictionary = RoleDamageSumTable;
		if (((target != null) ? target.GetComponent<RoleGrowComponent>() : null) == null)
		{
			dictionary = MonsterDamageSumTable;
		}
		string key = ((ObjectBase)target).Id.ToString() + ((ObjectBase)source).Id;
		RecordDamageSum recordDamageSum = (dictionary.ContainsKey(key) ? dictionary[key] : null);
		if (recordDamageSum != null)
		{
			recordDamageSum.TotalDamage += (int)damageMagnitude;
			for (int i = 0; i < skillGenres.Count; i++)
			{
				ESkillGenre key2 = skillGenres[i];
				int num = (recordDamageSum.RecordDamage.ContainsKey(key2) ? recordDamageSum.RecordDamage[key2] : 0);
				recordDamageSum.RecordDamage[key2] = num + (int)damageMagnitude;
			}
			return;
		}
		RecordDamageSum recordDamageSum2 = new RecordDamageSum();
		recordDamageSum2.ConfigId = ((target == null) ? ((int?)null) : target.GetComponent<CreatureDataComponent>()?.GetPbDataId()).GetValueOrDefault();
		recordDamageSum2.UniqueId = ((ObjectBase)target).Id;
		object obj;
		if (target == null)
		{
			obj = null;
		}
		else
		{
			BaseActorComponent component = target.GetComponent<BaseActorComponent>();
			if (component == null)
			{
				obj = null;
			}
			else
			{
				AActor? owner = component.Owner;
				obj = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
			}
		}
		if (obj == null)
		{
			obj = "";
		}
		recordDamageSum2.Name = (string)obj;
		recordDamageSum2.DamageSourceConfigId = (source.GetComponent<CreatureDataComponent>()?.GetPbDataId()).GetValueOrDefault();
		BaseActorComponent component2 = source.GetComponent<BaseActorComponent>();
		object obj2;
		if (component2 == null)
		{
			obj2 = null;
		}
		else
		{
			AActor? owner2 = component2.Owner;
			obj2 = ((owner2 != null) ? ((UnrealUObject)owner2).GetName() : null);
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		recordDamageSum2.SourceName = (string)obj2;
		recordDamageSum2.SourceUniqueId = ((ObjectBase)source).Id;
		recordDamageSum2.TotalDamage = (int)damageMagnitude;
		for (int j = 0; j < skillGenres.Count; j++)
		{
			ESkillGenre key3 = skillGenres[j];
			int num2 = (recordDamageSum2.RecordDamage.ContainsKey(key3) ? recordDamageSum2.RecordDamage[key3] : 0);
			recordDamageSum2.RecordDamage[key3] = num2 + (int)damageMagnitude;
		}
		dictionary[key] = recordDamageSum2;
	}

	public void RecordMove(EntityHandle? handle, int skillId, IReadOnlyList<ESkillGenre> skillGenres)
	{
		if (ShouldRecord && handle != null && handle.Valid && CheckDistance(((EntityComponent)this).Entity))
		{
			Entity entity = ((EntityComponent)this).Entity;
			List<string> list = new List<string>();
			list.Add(SecondsSinceStartup());
			list.Add(TimeStringFromStamp(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
			if (((entity != null) ? entity.GetComponent<RoleGrowComponent>() : null) != null)
			{
				list.Add("角色");
			}
			else
			{
				list.Add("怪物");
			}
			list.Add(((entity == null) ? ((int?)null) : entity.GetComponent<CreatureDataComponent>()?.GetPbDataId()).GetValueOrDefault().ToString("F0"));
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
				obj = ((component != null) ? ((UnrealUObject)component.Actor).GetName() : null);
			}
			if (obj == null)
			{
				obj = "";
			}
			string item = (string)obj;
			list.Add(item);
			list.Add(skillId.ToString());
			list.Add(SkillGenreNames(skillGenres));
			BaseAttributeComponent component2 = entity.GetComponent<BaseAttributeComponent>();
			list.Add(component2.GetCurrentValue((EAttributeType)7).ToString("F0"));
			list.Add(component2.GetCurrentValue((EAttributeType)8).ToString("F0"));
			list.Add(component2.GetCurrentValue((EAttributeType)9).ToString("F0"));
			list.Add(component2.GetCurrentValue((EAttributeType)3).ToString("F0"));
			list.Add(component2.GetCurrentValue((EAttributeType)10).ToString("F0"));
			list.Add(component2.GetCurrentValue((EAttributeType)15).ToString("F0"));
			MoveRecordStrings.Add(string.Join(",", list));
			for (int i = 0; i < skillGenres.Count; i++)
			{
				RecordMoveSumTable(entity, (Entity?)(object)handle.Entity, skillGenres[i]);
			}
		}
	}

	private static void RecordMoveSumTable(Entity? entity1, Entity? entity2, ESkillGenre skillGenre)
	{
		string name = ((entity1 != null) ? ((UnrealUObject)entity1.GetComponent<CharacterActorComponent>().Actor).GetName() : null) ?? "";
		int num = ((entity1 != null) ? entity1.GetComponent<CreatureDataComponent>().GetPbDataId() : 0);
		long num2 = ((ObjectBase)(entity2?)).Id ?? 0;
		RecordMoveSum recordMoveSum = (MoveSumTable.ContainsKey(num + (int)num2) ? MoveSumTable[num + (int)num2] : null);
		if (recordMoveSum != null)
		{
			recordMoveSum.RecordNum[skillGenre] = ((!recordMoveSum.RecordNum.TryGetValue(skillGenre, out var value)) ? 1 : (value + 1));
			return;
		}
		RecordMoveSum recordMoveSum2 = new RecordMoveSum();
		recordMoveSum2.ConfigId = num;
		recordMoveSum2.Name = name;
		recordMoveSum2.TargetUniqueId = (int)num2;
		recordMoveSum2.RecordNum[skillGenre] = 1;
		MoveSumTable[num + (int)num2] = recordMoveSum2;
	}

	private bool MatchBuffId(string searchStr, string buffId)
	{
		if (!string.IsNullOrEmpty(searchStr) && !buffId.Contains(searchStr))
		{
			return searchStr.Contains(buffId);
		}
		return true;
	}

	public string GetServerBuffString()
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		object obj;
		if (serverDebugInfo == null)
		{
			obj = null;
		}
		else
		{
			FightBuffComponentPb fightBuffComponentPb = serverDebugInfo.FightBuffComponentPb;
			obj = ((fightBuffComponentPb != null) ? fightBuffComponentPb.FightBuffInfos : null);
		}
		if (obj == null)
		{
			return "";
		}
		string text = "";
		foreach (FightBuffInformation fightBuffInfo in ServerDebugInfo.FightBuffComponentPb.FightBuffInfos)
		{
			long buffId = fightBuffInfo.BuffId;
			string instigatorId = fightBuffInfo.InstigatorId.ToString();
			BuffDefinition buffDefinition = BuffController.Instance.GetBuffDefinition(buffId);
			string desc = ((buffDefinition != null) ? buffDefinition.Desc : "");
			text += GetServerBuffInfoString(buffId.ToString(), fightBuffInfo.HandleId, desc, fightBuffInfo.StackCount, fightBuffInfo.Level, fightBuffInfo.IsActive, instigatorId, fightBuffInfo.LeftDuration, fightBuffInfo.Duration);
		}
		if (ServerDebugInfo.FightBuffComponentPb.ListBuffEffectCd.Count > 0)
		{
			text += "\nCD : \n";
			foreach (BuffEffectCd item in ServerDebugInfo.FightBuffComponentPb.ListBuffEffectCd)
			{
				if (item.ListCdRemaining.Count <= 0)
				{
					continue;
				}
				text = text + "[" + item.BuffId + "] ";
				foreach (int item2 in item.ListCdRemaining)
				{
					text = text + item2.ToString("F0") + ", ";
				}
			}
		}
		return text;
	}

	public float GetServerBuffRemainDuration(int handle)
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		object obj;
		if (serverDebugInfo == null)
		{
			obj = null;
		}
		else
		{
			FightBuffComponentPb fightBuffComponentPb = serverDebugInfo.FightBuffComponentPb;
			obj = ((fightBuffComponentPb != null) ? fightBuffComponentPb.FightBuffInfos : null);
		}
		if (obj == null)
		{
			return -1f;
		}
		float result = -1f;
		foreach (FightBuffInformation fightBuffInfo in ServerDebugInfo.FightBuffComponentPb.FightBuffInfos)
		{
			if (fightBuffInfo.HandleId == handle)
			{
				result = fightBuffInfo.LeftDuration;
				break;
			}
		}
		return result;
	}

	public float GetServerBuffTotalDuration(int handle)
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		object obj;
		if (serverDebugInfo == null)
		{
			obj = null;
		}
		else
		{
			FightBuffComponentPb fightBuffComponentPb = serverDebugInfo.FightBuffComponentPb;
			obj = ((fightBuffComponentPb != null) ? fightBuffComponentPb.FightBuffInfos : null);
		}
		if (obj == null)
		{
			return -1f;
		}
		float result = 0f;
		foreach (FightBuffInformation fightBuffInfo in ServerDebugInfo.FightBuffComponentPb.FightBuffInfos)
		{
			if (fightBuffInfo.HandleId == handle)
			{
				result = fightBuffInfo.Duration;
				break;
			}
		}
		return result;
	}

	public bool HasBuffRequest(int handle)
	{
		return HasRequestServerBuff.Contains(handle);
	}

	public bool HasServerBuff(int handle)
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		object obj;
		if (serverDebugInfo == null)
		{
			obj = null;
		}
		else
		{
			FightBuffComponentPb fightBuffComponentPb = serverDebugInfo.FightBuffComponentPb;
			obj = ((fightBuffComponentPb != null) ? fightBuffComponentPb.FightBuffInfos : null);
		}
		if (obj == null)
		{
			return false;
		}
		foreach (FightBuffInformation fightBuffInfo in ServerDebugInfo.FightBuffComponentPb.FightBuffInfos)
		{
			if (fightBuffInfo.HandleId == handle)
			{
				return true;
			}
		}
		return false;
	}

	private string GetServerBuffInfoString(string id, int handle, string desc, int stackCount, int level, bool isActive, string instigatorId, float leftDuration, float duration)
	{
		return "[" + id + ", " + handle + "] " + stackCount + "层," + level + "级," + (isActive ? "激活. " : "失效. ") + "施:" + instigatorId + ". 时:" + leftDuration.ToString("F1") + "/" + duration + ". " + desc + "\n";
	}

	public string GetServerTagString()
	{
		string text = "";
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		if (((serverDebugInfo != null) ? serverDebugInfo.EntityBattleTagInfo : null) != null)
		{
			foreach (EntityBattleTagInfo item in ServerDebugInfo.EntityBattleTagInfo)
			{
				text = text + GameplayTagUtils.GetNameByTagId(item.TagId) + " " + item.Count + "\n";
			}
		}
		EntityBattleInfoResponse? serverDebugInfo2 = ServerDebugInfo;
		if (((serverDebugInfo2 != null) ? serverDebugInfo2.PlayerTagInfos : null) != null)
		{
			foreach (EntityBattleTagInfo playerTagInfo in ServerDebugInfo.PlayerTagInfos)
			{
				text = text + "[编] " + GameplayTagUtils.GetNameByTagId(playerTagInfo.TagId) + " " + playerTagInfo.Count + "\n";
			}
		}
		return text;
	}

	public string GetServerAttributeString()
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		if (((serverDebugInfo != null) ? serverDebugInfo.Attributes : null) == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GameplayAttributeData attribute in ServerDebugInfo.Attributes)
		{
			stringBuilder.Append(attribute.AttributeType).Append(" ").Append((object)(EAttributeType)attribute.AttributeType)
				.Append(":[")
				.Append(attribute.BaseValue.ToString())
				.Append("][")
				.Append(attribute.CurrentValue.ToString())
				.Append("]\n");
		}
		stringBuilder.Append("\n队伍属性：\n");
		foreach (FormationAttr formationAttr in ServerDebugInfo.FormationAttrs)
		{
			stringBuilder.Append(formationAttr.AttrId.ToString()).Append("=").Append(formationAttr.CurrentValue.ToString())
				.Append("/")
				.Append(formationAttr.MaxValue.ToString())
				.Append("(")
				.Append(formationAttr.Ratio.ToString())
				.Append("/s)\n");
		}
		return stringBuilder.ToString();
	}

	public string GetServerPartString()
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		object obj;
		if (serverDebugInfo == null)
		{
			obj = null;
		}
		else
		{
			PartComponentPb partComponentPb = serverDebugInfo.PartComponentPb;
			obj = ((partComponentPb != null) ? partComponentPb.PartLifeInfos : null);
		}
		if (obj == null)
		{
			return "";
		}
		string text = "";
		foreach (PartInformation partLifeInfo in ServerDebugInfo.PartComponentPb.PartLifeInfos)
		{
			text = text + partLifeInfo.PartId + " :  " + partLifeInfo.LifeValue.ToString("F1") + " / " + partLifeInfo.LifeMax.ToString("F1") + ", " + partLifeInfo.Activated + "\n";
		}
		return text;
	}

	public string GetServerHateString()
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		if (((serverDebugInfo != null) ? serverDebugInfo.HateList : null) == null)
		{
			return "";
		}
		string text = "";
		foreach (AiHateEntity hate in ServerDebugInfo.HateList)
		{
			text = text + hate.EntityId + " : " + hate.HatredValue.ToString("F1") + "\n";
		}
		return text;
	}

	public string GetServerShieldString()
	{
		EntityBattleInfoResponse? serverDebugInfo = ServerDebugInfo;
		if (((serverDebugInfo != null) ? serverDebugInfo.ShieldComponentPb : null) == null)
		{
			return "";
		}
		string text = "护盾总值: " + ServerDebugInfo.ShieldComponentPb.ShieldValueTotal + "\n";
		foreach (ShieldInfoPb shieldInfoPb in ServerDebugInfo.ShieldComponentPb.ShieldInfoPbList)
		{
			text = text + "[" + shieldInfoPb.ConfigId + "," + shieldInfoPb.Handle + "] " + (shieldInfoPb.IsValid ? "生效" : "失效") + ", " + shieldInfoPb.ShieldValue + "," + shieldInfoPb.BuffHandle + "," + shieldInfoPb.Priority + "\n";
		}
		return text;
	}

	public HashSet<int> GetCltBuffHandleSet()
	{
		HashSet<int> hashSet = new HashSet<int>();
		IActiveBuff[] array = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>()?.GetAllBuffs();
		if (array != null)
		{
			IActiveBuff[] array2 = array;
			foreach (IActiveBuff activeBuff in array2)
			{
				hashSet.Add(activeBuff.Handle);
			}
		}
		return hashSet;
	}

	public void Union(HashSet<int> left, HashSet<int> right)
	{
		foreach (int item in right)
		{
			if (!left.Contains(item))
			{
				left.Add(item);
			}
		}
	}

	public void ServerDebugInfoRequest()
	{
		InnerRequestHandle++;
		int key = InnerRequestHandle;
		HashSet<int> cltBuffHandleSet = GetCltBuffHandleSet();
		List<int> list = new List<int>();
		foreach (int item in HasRequestServerBuff)
		{
			if (!cltBuffHandleSet.Contains(item))
			{
				list.Add(item);
			}
		}
		foreach (int item2 in list)
		{
			HasRequestServerBuff.Remove(item2);
		}
		WaitResponseBuff[key] = cltBuffHandleSet;
		EntityBattleInfoRequest val = EntityBattleInfoRequest.Create();
		val.EntityId = MathUtils.Instance.NumberToLong(CreatureModel.Instance.GetCreatureDataId(((ObjectBase)((EntityComponent)this).Entity).Id));
		Net.Instance.Call((ERequestMessageId)29755, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			EntityBattleInfoResponse val2 = (EntityBattleInfoResponse)msg;
			if (WaitResponseBuff.ContainsKey(key))
			{
				Union(HasRequestServerBuff, WaitResponseBuff[key]);
				WaitResponseBuff.Remove(key);
			}
			if (val2 != null)
			{
				ServerDebugInfo = val2;
				ServerDebugInfoDirty = true;
			}
		}), 0);
	}

	public void OnBuffAdded(ActiveBuffInternal buff)
	{
		if (ShouldRecord)
		{
			string[] array = OnBuffRecord(buff, "添加");
			if (array != null)
			{
				BuffRecordArray.Add(string.Join(",", array));
			}
		}
	}

	public void OnBuffRemoved(ActiveBuffInternal buff)
	{
		if (ShouldRecord)
		{
			string[] array = OnBuffRecord(buff, "删除");
			if (array != null)
			{
				BuffRecordArray.Add(string.Join(",", array));
			}
		}
	}

	private string[]? OnBuffRecord(ActiveBuffInternal buff, string opt)
	{
		List<string> list = new List<string>();
		list.Add(SecondsSinceStartup());
		list.Add(TimeStringFromStamp(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
		Entity instigator = buff.GetInstigator();
		EntityInfo entityInfo = ((instigator != null) ? GetEntityInfo(instigator) : null);
		if (entityInfo == null)
		{
			return null;
		}
		list.Add(entityInfo.Type);
		list.Add(entityInfo.ConfigId);
		list.Add(entityInfo.Name);
		list.Add(buff.Config.Id.ToString());
		list.Add(buff.Config.Desc);
		list.Add(opt);
		return list.ToArray();
	}

	private static EntityInfo? GetEntityInfo(Entity attacker)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = attacker.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		EEntityType entityType = component.GetEntityType();
		if ((int)entityType == 0)
		{
			int id = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
			if (baseRoleId == 0)
			{
				return null;
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
			string text;
			if (!roleConfig.HasValue)
			{
				text = "";
			}
			else
			{
				RoleConfig instance = RoleConfig.Instance;
				RoleInfo value = roleConfig.Value;
				text = instance.GetRoleName(value.Name);
			}
			string name = text;
			return new EntityInfo
			{
				Name = name,
				Type = "角色",
				ConfigId = component.GetPbDataId().ToString()
			};
		}
		if ((int)entityType == 2)
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
			return new EntityInfo
			{
				Name = configTextByKey,
				Type = "怪物",
				ConfigId = component.GetPbDataId().ToString()
			};
		}
		if ((int)entityType == 12)
		{
			string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
			return new EntityInfo
			{
				Name = configTextByKey2,
				Type = "场景实体",
				ConfigId = component.GetPbDataId().ToString()
			};
		}
		if ((int)entityType == 10 && IsMoto(attacker))
		{
			string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
			return new EntityInfo
			{
				Name = configTextByKey3,
				Type = "摩托车",
				ConfigId = component.GetPbDataId().ToString()
			};
		}
		return null;
	}

	public static void SetDamageRecord(bool enable)
	{
		EnableDamageRecordRequest val = EnableDamageRecordRequest.Create();
		val.Enable = enable;
		Net.Instance.Call((ERequestMessageId)24954, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			_ = (EnableDamageRecordResponse)msg;
		}), 0);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnDamageRecordNotify(Entity? owner, DamageRecordNotify data, CombatCommon? combatCommon = null)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		Entity val = EntitySystem.Instance.Get(CreatureModel.Instance.GetEntityId(data.Attacker.EntityId));
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		if (component == null || (int)component.GetEntityType() != 12)
		{
			CreatureDataComponent component2 = val.GetComponent<CreatureDataComponent>();
			if (component2 == null || (int)component2.GetEntityType() != 10 || !IsMoto(val))
			{
				CharacterStatisticsComponent component3 = val.GetComponent<CharacterStatisticsComponent>();
				if (component3 == null || !component3.GetStatisticsEnable())
				{
					return;
				}
			}
		}
		string secondSinceStartup = (((double)data.TimestampMs - RecordStartTimeStamp) * 0.0010000000474974513 - (double)TimeStopSpanTime).ToString("F2");
		string currTimeString = TimeStringFromStamp(data.TimestampMs);
		RecordDamage(val, data, secondSinceStartup, currTimeString);
		OnDamageRecordAttr(val, data, secondSinceStartup, currTimeString);
		OnDamageRecordSnapshot(val, data, secondSinceStartup, currTimeString);
		OnDamageRecordDsp(val, data);
	}

	private static bool IsMoto(Entity entity)
	{
		return entity.GetComponent<MotorcyclePerformComponent>() != null;
	}

	private static int RecordDspCompare(DamageRecordDsp a, DamageRecordDsp b)
	{
		return (int)(a.TimeStamp - b.TimeStamp);
	}

	private static void OnDamageRecordDsp(Entity attackerEntity, DamageRecordNotify data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = attackerEntity.GetComponent<CreatureDataComponent>();
		if (component != null && (int)component.GetEntityType() == 0)
		{
			if (DamageRecordDspMap == null)
			{
				DamageRecordDspMap = new Dictionary<int, PriorityQueue<DamageRecordDsp>>();
			}
			int id = ((ObjectBase)attackerEntity).Id;
			PriorityQueue<DamageRecordDsp> val = (DamageRecordDspMap.ContainsKey(id) ? DamageRecordDspMap[id] : null);
			if (val == null)
			{
				val = new PriorityQueue<DamageRecordDsp>((Comparison<DamageRecordDsp>)RecordDspCompare);
				DamageRecordDspMap[id] = val;
			}
			DamageRecordDsp damageRecordDsp = new DamageRecordDsp((float)(Time.Instance.WorldTimeSeconds - (double)TimeStopSpanTime), data.DamageValue, QteBegin: false, InGame: false, OutGame: false, OutGameSkill: false);
			val.Push(damageRecordDsp);
		}
	}

	private void OnBeginSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		BaseSkillComponent component = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		if (DamageRecordDspMap == null)
		{
			DamageRecordDspMap = new Dictionary<int, PriorityQueue<DamageRecordDsp>>();
		}
		int id = ((ObjectBase)((EntityComponent)this).Entity).Id;
		IReadOnlyList<ESkillGenre> readOnlyList = component?.GetSkillGenres(skillId) ?? Array.Empty<ESkillGenre>();
		bool flag = false;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList[i] == ESkillGenre.QTE4)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			PriorityQueue<DamageRecordDsp> val = (DamageRecordDspMap.ContainsKey(id) ? DamageRecordDspMap[id] : null);
			if (val == null)
			{
				val = new PriorityQueue<DamageRecordDsp>((Comparison<DamageRecordDsp>)RecordDspCompare);
				DamageRecordDspMap[id] = val;
			}
			DamageRecordDsp damageRecordDsp = new DamageRecordDsp((float)(Time.Instance.WorldTimeSeconds - (double)TimeStopSpanTime), -1f, QteBegin: true, InGame: false, OutGame: false, OutGameSkill: false);
			val.Push(damageRecordDsp);
		}
		bool flag2 = false;
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			if (readOnlyList[j] == ESkillGenre.退场技12)
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			PriorityQueue<DamageRecordDsp> val2 = (DamageRecordDspMap.ContainsKey(id) ? DamageRecordDspMap[id] : null);
			if (val2 == null)
			{
				val2 = new PriorityQueue<DamageRecordDsp>((Comparison<DamageRecordDsp>)RecordDspCompare);
				DamageRecordDspMap[id] = val2;
			}
			DamageRecordDsp damageRecordDsp2 = new DamageRecordDsp((float)(Time.Instance.WorldTimeSeconds - (double)TimeStopSpanTime), -1f, QteBegin: false, InGame: false, OutGame: false, OutGameSkill: true);
			val2.Push(damageRecordDsp2);
		}
	}

	private static void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		OnChangeRoleInternal(newEntity.Id, inGame: true, outGame: false);
		if (oldEntity != null)
		{
			OnChangeRoleInternal(oldEntity.Id, inGame: false, outGame: true);
		}
	}

	private static void OnChangeRoleInternal(int entityId, bool inGame, bool outGame)
	{
		if (DamageRecordDspMap == null)
		{
			DamageRecordDspMap = new Dictionary<int, PriorityQueue<DamageRecordDsp>>();
		}
		PriorityQueue<DamageRecordDsp> val = (DamageRecordDspMap.ContainsKey(entityId) ? DamageRecordDspMap[entityId] : null);
		if (val == null)
		{
			val = new PriorityQueue<DamageRecordDsp>((Comparison<DamageRecordDsp>)RecordDspCompare);
			DamageRecordDspMap[entityId] = val;
		}
		DamageRecordDsp damageRecordDsp = new DamageRecordDsp((float)(Time.Instance.WorldTimeSeconds - (double)TimeStopSpanTime), -1f, QteBegin: false, inGame, outGame, OutGameSkill: false);
		val.Push(damageRecordDsp);
	}

	private static void OnDamageRecordSnapshot(Entity attackerEntity, DamageRecordNotify data, string secondSinceStartup, string currTimeString)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		long damageConfId = data.DamageConfId;
		Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageConfId);
		if (!damageConfigById.HasValue)
		{
			string item = "";
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("伤害ID", damageConfId);
			buffer[1] = ("Name", item);
			instance.Error((ELogModule)86, (ELogAuthor)21, "伤害配置为空", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Damage value = damageConfigById.Value;
		List<string> list = new List<string>();
		list.Add(secondSinceStartup);
		list.Add(currTimeString);
		EntityInfo entityInfo = GetEntityInfo(attackerEntity);
		if (entityInfo == null)
		{
			return;
		}
		list.Add(entityInfo.Type);
		list.Add(entityInfo.ConfigId);
		list.Add(entityInfo.Name);
		list.Add(((int)data.DamageSourceType == 0) ? "子弹" : "Buff");
		list.Add(DamageIdToDesc(data.DamageConfId));
		BulletDataMain bulletData = BulletConfig.Instance.GetBulletData(attackerEntity, data.BulletId.ToString(), errorEnable: false);
		Entity val = null;
		if (bulletData == null)
		{
			int customEntityId = WorldController.Instance.GetCustomEntityId(((ObjectBase)attackerEntity).Id, 1);
			val = EntitySystem.Instance.Get(customEntityId);
			if (val != null && ((ObjectBase)val).Valid)
			{
				bulletData = BulletConfig.Instance.GetBulletData(val, data.BulletId.ToString());
			}
		}
		list.Add(bulletData?.BulletName ?? "");
		list.Add(data.DamageValue.ToString("F0"));
		int skillId = (int)data.SkillId;
		list.Add(skillId.ToString("F0"));
		BaseSkillComponent component = attackerEntity.GetComponent<BaseSkillComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			SSkillInfo? skillInfo = component.GetSkillInfo(skillId);
			obj = ((skillInfo != null) ? ((object)skillInfo.SkillName/*cast due to constrained. prefix*/).ToString() : null);
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			object obj2;
			if (val == null)
			{
				obj2 = null;
			}
			else
			{
				BaseSkillComponent component2 = val.GetComponent<BaseSkillComponent>();
				if (component2 == null)
				{
					obj2 = null;
				}
				else
				{
					SSkillInfo? skillInfo2 = component2.GetSkillInfo(skillId);
					obj2 = ((skillInfo2 != null) ? ((object)skillInfo2.SkillName/*cast due to constrained. prefix*/).ToString() : null);
				}
			}
			text = (string)obj2;
		}
		list.Add(text ?? "");
		list.Add(data.Attacker.EntityId.ToString());
		list.Add(data.IsCritical ? "1" : "0");
		int count = list.Count;
		int num = AttributeIdArray.Length;
		ColletSnapshot((IReadOnlyList<GameplayAttributeData>)data.Victim.AttrSnapshot, list, count);
		ColletSnapshot((IReadOnlyList<GameplayAttributeData>)data.Attacker.AttrSnapshot, list, count + num);
		int skillLevel = data.SkillLevel;
		int num2 = count + num * 2;
		int index = num2 + 1;
		int index2 = num2 + 2;
		int index3 = num2 + 3;
		int index4 = num2 + 4;
		int index5 = num2 + 5;
		int index6 = num2 + 6;
		int num3 = num2 + 7;
		while (list.Count <= num3)
		{
			list.Add("");
		}
		list[num2] = AbilityUtils.GetLevelValue(value.GetToughLvArray(), skillLevel, 0).ToString();
		list[index] = AbilityUtils.GetLevelValue(value.GetEnergyArray(), skillLevel, 0).ToString();
		list[index2] = value.ElementPowerType.ToString();
		list[index3] = AbilityUtils.GetLevelValue(value.GetElementPowerArray(), skillLevel, 0).ToString();
		List<string> list2 = new List<string>();
		List<long> list3 = new List<long>();
		foreach (long buffId in data.Attacker.BuffIds)
		{
			list2.Add(BuffController.Instance.GetBuffDefinition(buffId)?.Desc ?? "");
			list3.Add(buffId);
		}
		list[index4] = string.Join("|", list3);
		list[index5] = string.Join("|", list2);
		list2.Clear();
		list3.Clear();
		foreach (long buffId2 in data.Victim.BuffIds)
		{
			list2.Add(BuffController.Instance.GetBuffDefinition(buffId2)?.Desc ?? "");
			list3.Add(buffId2);
		}
		list[index6] = string.Join("|", list3);
		list[num3] = string.Join("|", list2);
		string item2 = string.Join(",", list);
		DamageRecordSnipeshotArray.Add(item2);
	}

	private static void ColletSnapshot(IReadOnlyList<GameplayAttributeData> attrsSnapshot, List<string> result, int baseIndexBase)
	{
		for (int i = 0; i < attrsSnapshot.Count; i++)
		{
			GameplayAttributeData val = attrsSnapshot[i];
			int j = 0;
			for (int num = AttributeIdArray.Length; j < num; j++)
			{
				if (val.AttributeType == (int)AttributeIdArray[j])
				{
					while (result.Count <= baseIndexBase + j)
					{
						result.Add("");
					}
					result[baseIndexBase + j] = ResolveSnapshotValue(val).ToString();
					break;
				}
			}
		}
	}

	private static string TimeStringFromStamp(long timestampMs)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(MathUtils.Instance.LongToNumber(timestampMs));
		return StringUtils.Format("{0}月{1}日{2}:{3}:{4}:{5}", new string[6]
		{
			(dateTime.Month - 1).ToString(),
			dateTime.Day.ToString(),
			dateTime.Hour.ToString(),
			dateTime.Minute.ToString(),
			dateTime.Second.ToString(),
			dateTime.Millisecond.ToString()
		});
	}

	private static void OnDamageRecordAttr(Entity attackerEntity, DamageRecordNotify data, string secondSinceStartup, string currTimeString)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		long damageConfId = data.DamageConfId;
		Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageConfId);
		if (!damageConfigById.HasValue)
		{
			string item = "";
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("伤害ID", damageConfId);
			buffer[1] = ("Name", item);
			instance.Error((ELogModule)86, (ELogAuthor)21, "伤害配置为空", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Damage value = damageConfigById.Value;
		List<string> list = new List<string>();
		list.Add(secondSinceStartup);
		list.Add(currTimeString);
		EntityInfo entityInfo = GetEntityInfo(attackerEntity);
		if (entityInfo == null)
		{
			return;
		}
		list.Add(entityInfo.Type);
		list.Add(entityInfo.ConfigId);
		list.Add(entityInfo.Name);
		list.Add(((int)data.DamageSourceType == 0) ? "子弹" : "Buff");
		list.Add(DamageIdToDesc(data.DamageConfId));
		BulletDataMain bulletData = BulletConfig.Instance.GetBulletData(attackerEntity, data.BulletId.ToString(), errorEnable: false);
		Entity val = null;
		if (bulletData == null)
		{
			int customEntityId = WorldController.Instance.GetCustomEntityId(((ObjectBase)attackerEntity).Id, 1);
			val = EntitySystem.Instance.Get(customEntityId);
			if (val != null && ((ObjectBase)val).Valid)
			{
				bulletData = BulletConfig.Instance.GetBulletData(val, data.BulletId.ToString());
			}
		}
		list.Add(bulletData?.BulletName ?? "");
		list.Add(data.DamageValue.ToString("F0"));
		list.Add(data.DamageCalculationDetails.ExceptedDamageValue.ToString("F2"));
		int skillId = (int)data.SkillId;
		list.Add(skillId.ToString());
		BaseSkillComponent component = attackerEntity.GetComponent<BaseSkillComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			SSkillInfo? skillInfo = component.GetSkillInfo(skillId);
			obj = ((skillInfo != null) ? ((object)skillInfo.SkillName/*cast due to constrained. prefix*/).ToString() : null);
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			object obj2;
			if (val == null)
			{
				obj2 = null;
			}
			else
			{
				BaseSkillComponent component2 = val.GetComponent<BaseSkillComponent>();
				if (component2 == null)
				{
					obj2 = null;
				}
				else
				{
					SSkillInfo? skillInfo2 = component2.GetSkillInfo(skillId);
					obj2 = ((skillInfo2 != null) ? ((object)skillInfo2.SkillName/*cast due to constrained. prefix*/).ToString() : null);
				}
			}
			text = (string)obj2;
		}
		list.Add(text ?? "");
		list.Add(data.IsCritical ? "1" : "0");
		list.Add(data.Attacker.EntityId.ToString());
		int count = list.Count;
		list.Add("0");
		foreach (GameplayAttributeData item3 in data.Attacker.Attr)
		{
			if (item3.AttributeType == 77)
			{
				list[count] = item3.BaseValue.ToString("F0");
				break;
			}
		}
		DamageCalculationDetails damageCalculationDetails = data.DamageCalculationDetails;
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.ABaseAttackValue : 0).ToString());
		list.Add((((damageCalculationDetails != null) ? damageCalculationDetails.ARate : 0f) * 100f).ToString("F2"));
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.ADamageFactor : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.ADamageBonusRate : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.HitDamageBonusRate : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.ADamageBonusRate2 : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.VWeaknessBuffStack : 0).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.WeakDamageBonusRate : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.VDefFactor : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.VResistanceFactor : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.VEffectiveDefense : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.AEnergyChange : 0).ToString());
		list.Add((damageCalculationDetails != null && damageCalculationDetails.ACritChance != 0L) ? MathUtils.Instance.LongToNumber(damageCalculationDetails.ACritChance).ToString() : "0");
		list.Add(data.IsWeakness ? "1" : "0");
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.AWeaknessMasteryCoefficient : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.VMonsterTypeRate : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.VbDamageReduce : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.VbElementReduce : 0f).ToString());
		list.Add(((damageCalculationDetails != null) ? damageCalculationDetails.WeaknessLvValue : 0f).ToString());
		count = list.Count;
		int num = AttributeIdArray.Length;
		CollectAttr((IReadOnlyList<GameplayAttributeData>)data.Attacker.Attr, (IReadOnlyList<GameplayAttributeData>)data.Attacker.AttrSnapshot, list, count, count + num);
		CollectAttr((IReadOnlyList<GameplayAttributeData>)data.Victim.Attr, (IReadOnlyList<GameplayAttributeData>)data.Victim.AttrSnapshot, list, count + num * 2, count + num * 3);
		int skillLevel = data.SkillLevel;
		int num2 = count + num * 4;
		while (list.Count <= num2)
		{
			list.Add("");
		}
		list[num2] = AbilityUtils.GetLevelValue(value.GetHardnessLvArray(), skillLevel, 0).ToString();
		list.Add(AbilityUtils.GetLevelValue(value.GetPercent0Array(), skillLevel, 0).ToString());
		list.Add(AbilityUtils.GetLevelValue(value.GetPercent1Array(), skillLevel, 0).ToString());
		list.Add(AbilityUtils.GetLevelValue(value.GetToughLvArray(), skillLevel, 0).ToString());
		list.Add(AbilityUtils.GetLevelValue(value.GetEnergyArray(), skillLevel, 0).ToString());
		list.Add(value.ElementPowerType.ToString());
		list.Add(AbilityUtils.GetLevelValue(value.GetElementPowerArray(), skillLevel, 0).ToString());
		List<string> list2 = new List<string>();
		List<long> list3 = new List<long>();
		foreach (long buffId in data.Attacker.BuffIds)
		{
			list2.Add(BuffController.Instance.GetBuffDefinition(buffId)?.Desc ?? "");
			list3.Add(buffId);
		}
		list.Add(string.Join("|", list3));
		list.Add(string.Join("|", list2));
		list2.Clear();
		list3.Clear();
		foreach (long buffId2 in data.Victim.BuffIds)
		{
			list2.Add(BuffController.Instance.GetBuffDefinition(buffId2)?.Desc ?? "");
			list3.Add(buffId2);
		}
		list.Add(string.Join("|", list3));
		list.Add(string.Join("|", list2));
		string item2 = string.Join(",", list);
		DamageRecordAttrArray.Add(item2);
	}

	private static int ResolveSnapshotValue(GameplayAttributeData attrSnapshot)
	{
		if (attrSnapshot.CurrentValue == int.MinValue)
		{
			return 0;
		}
		if (attrSnapshot.CurrentValue == 0)
		{
			return attrSnapshot.BaseValue;
		}
		return attrSnapshot.CurrentValue;
	}

	private static void CollectAttr(IReadOnlyList<GameplayAttributeData> attrs, IReadOnlyList<GameplayAttributeData> attrsSnapshot, List<string> result, int baseIndexCurrent, int baseIndexBase)
	{
		int i = 0;
		for (int num = AttributeIdArray.Length; i < num; i++)
		{
			foreach (GameplayAttributeData item in attrsSnapshot)
			{
				if (item.AttributeType == (int)AttributeIdArray[i])
				{
					while (result.Count <= baseIndexCurrent + i)
					{
						result.Add("");
					}
					result[baseIndexCurrent + i] = ResolveSnapshotValue(item).ToString();
					break;
				}
			}
			foreach (GameplayAttributeData attr in attrs)
			{
				if (attr.AttributeType == (int)AttributeIdArray[i])
				{
					while (result.Count <= baseIndexBase + i)
					{
						result.Add("");
					}
					result[baseIndexBase + i] = attr.BaseValue.ToString();
					break;
				}
			}
		}
	}

	public static void CleanupRecord()
	{
		InTimeStop = false;
		TimeStopSpanTime = 0f;
		MoveRecordStrings.Clear();
		DamageRecordStrings.Clear();
		MoveSumTable.Clear();
		RoleDamageSumTable.Clear();
		MonsterDamageSumTable.Clear();
		BulletCreateMap.Clear();
		BulletCreateEntityId.Clear();
		BuffRecordArray.Clear();
		DamageRecordDspMap?.Clear();
		DamageRecordSnipeshotArray.Clear();
		DamageRecordAttrArray.Clear();
	}

	private static void OnAbsoluteTimeStop(bool open, float _)
	{
		InTimeStop = open;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterGasDebugComponent characterGasDebugComponent = (CharacterGasDebugComponent)(object)componentTemplate;
		if (characterGasDebugComponent.DebugGasComponent == null)
		{
			DebugGasComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugGasComponent), "DebugGasComponent"))
		{
			return false;
		}
		EnableCollisionDebugDraw = characterGasDebugComponent.EnableCollisionDebugDraw;
		GeDebugId = characterGasDebugComponent.GeDebugId;
		if (characterGasDebugComponent.GeDebugTask == null)
		{
			GeDebugTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GeDebugTask), "GeDebugTask"))
		{
			return false;
		}
		if (characterGasDebugComponent.DebugStrings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugStrings), "DebugStrings"))
		{
			return false;
		}
		if (characterGasDebugComponent.SkillLogStrings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillLogStrings), "SkillLogStrings"))
		{
			return false;
		}
		if (characterGasDebugComponent.SkillBehaviorLogStrings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillBehaviorLogStrings), "SkillBehaviorLogStrings"))
		{
			return false;
		}
		if (characterGasDebugComponent.ShieldDebugStrings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ShieldDebugStrings), "ShieldDebugStrings"))
		{
			return false;
		}
		if (characterGasDebugComponent.BulletDebugStrings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletDebugStrings), "BulletDebugStrings"))
		{
			return false;
		}
		if (characterGasDebugComponent.AttributeDebugStrings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeDebugStrings), "AttributeDebugStrings"))
		{
			return false;
		}
		if (characterGasDebugComponent.MovementDebugStrings != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovementDebugStrings), "MovementDebugStrings"))
		{
			return false;
		}
		if (characterGasDebugComponent.ServerDebugInfo == null)
		{
			ServerDebugInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ServerDebugInfo), "ServerDebugInfo"))
		{
			return false;
		}
		ServerDebugInfoDirty = characterGasDebugComponent.ServerDebugInfoDirty;
		if (characterGasDebugComponent.HasRequestServerBuff != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(HasRequestServerBuff), "HasRequestServerBuff"))
		{
			return false;
		}
		if (characterGasDebugComponent.WaitResponseBuff != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaitResponseBuff), "WaitResponseBuff"))
		{
			return false;
		}
		InnerRequestHandle = characterGasDebugComponent.InnerRequestHandle;
		return true;
	}
}
