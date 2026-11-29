using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Utils;

public class CharacterTriggerComponent : EntityComponent, IStaticVariableResetter
{
	private readonly Dictionary<int, Trigger> TriggerMap = new Dictionary<int, Trigger>();

	private readonly Dictionary<string, Func<TFormulaValue[], TFormulaValue>> BuildInFunctions = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>();

	private static Dictionary<string, Func<TFormulaValue[], TFormulaValue>>? _builtinFunc;

	private static int _triggerHandleCounter;

	public Dictionary<string, Func<TFormulaValue[], TFormulaValue>> TriggerFormulaFunc => BuildInFunctions;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	static CharacterTriggerComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnStart()
	{
		if (_builtinFunc != null)
		{
			foreach (KeyValuePair<string, Func<TFormulaValue[], TFormulaValue>> item in _builtinFunc)
			{
				BuildInFunctions[item.Key] = item.Value;
			}
		}
		BuildInFunctions["GetSelfTeamAttributeByID"] = (TFormulaValue[] args) =>
		{
			int attrId = (int)args[0];
			SceneTeamItem? teamItem = SceneTeamModel.Instance.GetTeamItem(((ObjectBase)((EntityComponent)this).Entity).Id, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			});
			return (teamItem != null && teamItem.IsMyRole()) ? TFormulaValue.FromFloat(FormationAttributeController.Instance.GetValue((EFormationAttributeId)attrId)) : TFormulaValue.FromFloat(0f);
		};
		BuildInFunctions["GetSelfTeamMaxAttributeByID"] = (TFormulaValue[] args) =>
		{
			int attrId = (int)args[0];
			SceneTeamItem? teamItem = SceneTeamModel.Instance.GetTeamItem(((ObjectBase)((EntityComponent)this).Entity).Id, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.EntityId
			});
			return (teamItem != null && teamItem.IsMyRole()) ? TFormulaValue.FromFloat(FormationAttributeController.Instance.GetMax((EFormationAttributeId)attrId)) : TFormulaValue.FromFloat(0f);
		};
		return true;
	}

	protected override bool OnClear()
	{
		BuildInFunctions.Clear();
		foreach (int item in new List<int>(TriggerMap.Keys))
		{
			RemoveTrigger(item);
		}
		TriggerMap.Clear();
		return true;
	}

	public int AddTrigger(ITriggerConfig? config, TTriggerCallback callback, TTriggerChecker? checker = null, long instigatorId = 0L)
	{
		if (config == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)20, "添加Trigger失败，找不到对应配置", new ReadOnlySpan<(string, object)>(("owner", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return -1;
		}
		if (!Enum.TryParse<ETriggerEvent>(config.Type, out var result))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("owner", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("triggerType", config.Type);
			instance.Error((ELogModule)35, (ELogAuthor)20, "添加Trigger失败, 找不到对应的Trigger类型或客户端未作实现", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		int num = _triggerHandleCounter++;
		try
		{
			Dictionary<string, Func<TFormulaValue[], TFormulaValue>> functions = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>(BuildInFunctions);
			Trigger trigger = Trigger.Create(result, config, num, this, functions, callback, checker);
			if (trigger == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("owner", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer2[1] = ("triggerType", config.Type);
				buffer2[2] = ("formula", config.Formula);
				instance2.Error((ELogModule)35, (ELogAuthor)20, "创建Trigger实例失败", (ReadOnlySpan<(string, object)>)buffer2);
				return -1;
			}
			trigger.OnInitParams(config.Preset);
			trigger.SetInstigatorId(instigatorId);
			TriggerMap[num] = trigger;
			return num;
		}
		catch (Exception ex)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
			buffer3[0] = ("owner", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer3[1] = ("triggerType", config.Type);
			buffer3[2] = ("formula", config.Formula);
			buffer3[3] = ("error", ex.Message);
			instance3.ErrorWithStack((ELogModule)35, (ELogAuthor)20, "创建Trigger实例失败", ex, (ReadOnlySpan<(string, object)>)buffer3);
			return -1;
		}
	}

	public Trigger? GetTrigger(int handle)
	{
		return TriggerMap.GetValueOrDefault(handle);
	}

	public void RemoveTrigger(int handle)
	{
		Trigger valueOrDefault = TriggerMap.GetValueOrDefault(handle);
		if (valueOrDefault != null)
		{
			valueOrDefault.Destroy();
			TriggerMap.Remove(handle);
		}
	}

	public void SetTriggerActive(int handle, bool active)
	{
		TriggerMap.GetValueOrDefault(handle)?.SetActive(active);
	}

	public static void CreateStaticDefaultValue()
	{
		_builtinFunc = new Dictionary<string, Func<TFormulaValue[], TFormulaValue>>
		{
			["GetTags"] = (TFormulaValue[] args) =>
			{
				IEnumerable<int> allExactTags = ((Entity)args[0]).CheckGetComponent<BaseTagComponent>().TagContainer.GetAllExactTags();
				List<string> list = new List<string>();
				if (allExactTags != null)
				{
					foreach (int item in allExactTags)
					{
						string nameByTagId = GameplayTagUtils.GetNameByTagId(item);
						if (nameByTagId != null)
						{
							list.Add(nameByTagId);
						}
					}
				}
				return TFormulaValue.FromStringArray(list.ToArray());
			},
			["GetAttributeByID"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				int num = (int)args[1];
				return TFormulaValue.FromFloat(val.CheckGetComponent<BaseAttributeComponent>().GetCurrentValue((EAttributeType)num));
			},
			["HasInt"] = (TFormulaValue[] args) =>
			{
				long num = (long)args[0];
				long[] array = args[1];
				if (array.Length == 0)
				{
					return TFormulaValue.FromBool(value: false);
				}
				long[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] == num)
					{
						return TFormulaValue.FromBool(value: true);
					}
				}
				return TFormulaValue.FromBool(value: false);
			},
			["MatchAnyInt"] = (TFormulaValue[] args) =>
			{
				long[] array = args[0];
				long[] array2 = args[1];
				if (array.Length == 0 || array2.Length == 0)
				{
					return TFormulaValue.FromBool(value: false);
				}
				long[] array3 = array;
				foreach (long num in array3)
				{
					long[] array4 = array2;
					foreach (long num2 in array4)
					{
						if (num == num2)
						{
							return TFormulaValue.FromBool(value: true);
						}
					}
				}
				return TFormulaValue.FromBool(value: false);
			},
			["MatchAllInt"] = (TFormulaValue[] args) =>
			{
				long[] array = args[0];
				long[] array2 = args[1];
				if (array.Length == 0 || array2.Length == 0)
				{
					return TFormulaValue.FromBool(value: false);
				}
				long[] array3 = array;
				foreach (long num in array3)
				{
					bool flag = false;
					long[] array4 = array2;
					foreach (long num2 in array4)
					{
						if (num == num2)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						return TFormulaValue.FromBool(value: false);
					}
				}
				return TFormulaValue.FromBool(value: true);
			},
			["MatchAnyTag"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				string[] array = (string[])args[1];
				List<int> list = new List<int>();
				string[] array2 = array;
				foreach (string text in array2)
				{
					list.Add(GameplayTagUtils.GetTagIdByName(text));
				}
				return TFormulaValue.FromBool(val.CheckGetComponent<BaseTagComponent>().HasAnyTag(list));
			},
			["MatchAllTags"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				string[] array = (string[])args[1];
				List<int> list = new List<int>();
				string[] array2 = array;
				foreach (string text in array2)
				{
					list.Add(GameplayTagUtils.GetTagIdByName(text));
				}
				return TFormulaValue.FromBool(val.CheckGetComponent<BaseTagComponent>().HasAllTag(list));
			},
			["GetShieldValue"] = (TFormulaValue[] args) => TFormulaValue.FromFloat(((Entity)args[0]).CheckGetComponent<CharacterShieldComponent>()?.ShieldTotal ?? 0f),
			["Distance"] = (TFormulaValue[] args) =>
			{
				Entity val = (args[0].TryGetEntity(out Entity value) ? value : null);
				Entity val2 = (args[1].TryGetEntity(out Entity value2) ? value2 : null);
				CreatureModel instance = CreatureModel.Instance;
				CreatureDataComponent creatureDataComponent = ((val != null) ? val.GetComponent<CreatureDataComponent>() : null);
				CreatureDataComponent creatureDataComponent2 = ((val2 != null) ? val2.GetComponent<CreatureDataComponent>() : null);
				Vector val3 = (Vector)((creatureDataComponent == null || !creatureDataComponent.IsRole()) ? ((object)((val == null) ? null : val.CheckGetComponent<CharacterActorComponent>()?.ActorLocationProxy)) : ((object)instance.GetScenePlayerData(creatureDataComponent.GetPlayerId())?.GetLocation()));
				Vector val4 = (Vector)((creatureDataComponent2 == null || !creatureDataComponent2.IsRole()) ? ((object)((val2 == null) ? null : val2.CheckGetComponent<CharacterActorComponent>()?.ActorLocationProxy)) : ((object)instance.GetScenePlayerData(creatureDataComponent2.GetPlayerId())?.GetLocation()));
				return (val3 == null || val4 == null) ? TFormulaValue.FromFloat(float.PositiveInfinity) : TFormulaValue.FromFloat((float)Vector.Dist(val3, val4));
			},
			["Distance2D"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				Entity val2 = (Entity)args[1];
				CreatureModel instance = CreatureModel.Instance;
				CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
				CreatureDataComponent component2 = val2.GetComponent<CreatureDataComponent>();
				Vector val3 = (Vector)((component == null || !component.IsRole()) ? ((object)val.CheckGetComponent<CharacterActorComponent>()?.ActorLocationProxy) : ((object)instance.GetScenePlayerData(component.GetPlayerId())?.GetLocation()));
				Vector val4 = (Vector)((component2 == null || !component2.IsRole()) ? ((object)val2.CheckGetComponent<CharacterActorComponent>()?.ActorLocationProxy) : ((object)instance.GetScenePlayerData(component2.GetPlayerId())?.GetLocation()));
				return (val3 == null || val4 == null) ? TFormulaValue.FromFloat(float.PositiveInfinity) : TFormulaValue.FromFloat((float)Vector.Dist2D(val3, val4));
			},
			["GetBattleScore"] = (TFormulaValue[] args) => TFormulaValue.FromFloat(BattleScoreModel.Instance.GetCurScore()),
			["GetBuffStack"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				long buffId = (long)args[1];
				RoleBuffComponent component = val.GetComponent<RoleBuffComponent>();
				return (component != null) ? TFormulaValue.FromInt((component.GetFormationBuffComp()?.GetFormationBuffTotalStackById(buffId) ?? 0) + component.GetBuffTotalStackById(buffId)) : TFormulaValue.FromInt(val.CheckGetComponent<BaseBuffComponent>()?.GetBuffTotalStackById(buffId) ?? 0);
			},
			["MatchAnyBattleFlags"] = (TFormulaValue[] args) =>
			{
				string[] array = (string[])args[0];
				string[] array2 = (string[])args[1];
				if (array.Length == 0 || array2.Length == 0)
				{
					return TFormulaValue.FromBool(value: false);
				}
				string[] array3 = array;
				foreach (string text in array3)
				{
					string[] array4 = array2;
					foreach (string text2 in array4)
					{
						if (text == text2)
						{
							return TFormulaValue.FromBool(value: true);
						}
					}
				}
				return TFormulaValue.FromBool(value: false);
			},
			["GetTagStackCount"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				string text = (string)args[1];
				return TFormulaValue.FromInt(val.GetComponent<BaseTagComponent>()?.GetTagCount(GameplayTagUtils.GetTagIdByName(text)) ?? 0);
			},
			["MatchAnyBuff"] = (TFormulaValue[] args) =>
			{
				Entity obj = (args[0].TryGetEntity(out Entity value) ? value : null);
				long[] array = args[1];
				bool excludeRequestRemove = args.Length > 2 && (bool)args[2];
				BaseBuffComponent baseBuffComponent = ((obj != null) ? obj.GetComponent<BaseBuffComponent>() : null);
				if (baseBuffComponent == null || array.Length == 0)
				{
					return TFormulaValue.FromBool(value: false);
				}
				long[] array2 = array;
				foreach (long buffId in array2)
				{
					if (baseBuffComponent.HasBuff(buffId, excludeRequestRemove))
					{
						return TFormulaValue.FromBool(value: true);
					}
				}
				return TFormulaValue.FromBool(value: false);
			},
			["MatchAllBuff"] = (TFormulaValue[] args) =>
			{
				Entity obj = (args[0].TryGetEntity(out Entity value) ? value : null);
				long[] array = args[1];
				bool excludeRequestRemove = args.Length > 2 && (bool)args[2];
				BaseBuffComponent baseBuffComponent = ((obj != null) ? obj.GetComponent<BaseBuffComponent>() : null);
				if (baseBuffComponent == null || array.Length == 0)
				{
					return TFormulaValue.FromBool(value: false);
				}
				long[] array2 = array;
				foreach (long buffId in array2)
				{
					if (!baseBuffComponent.HasBuff(buffId, excludeRequestRemove))
					{
						return TFormulaValue.FromBool(value: false);
					}
				}
				return TFormulaValue.FromBool(value: true);
			},
			["GetMaxTagCountIndex"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				string[] array = (string[])args[1];
				int value = 0;
				int num = 0;
				BaseTagComponent component = val.GetComponent<BaseTagComponent>();
				if (component == null || array.Length == 0)
				{
					return TFormulaValue.FromInt(value);
				}
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i];
					int tagCount = component.GetTagCount(GameplayTagUtils.GetTagIdByName(text));
					if (tagCount > num)
					{
						num = tagCount;
						value = i;
					}
				}
				return TFormulaValue.FromInt(value);
			},
			["GetEntityCountCheckAttr"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				long num = (long)args[1];
				int attrId = (int)args[2];
				int checkType = (int)args[3];
				float num2 = (float)args[4];
				int num3 = 0;
				if (num == 0L)
				{
					return TFormulaValue.FromInt(CheckRoleAttr(val, checkType, attrId, num2));
				}
				List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities();
				int playerId = val.GetComponent<CreatureDataComponent>().GetPlayerId();
				foreach (EntityHandle item2 in teamEntities)
				{
					if (num == 1)
					{
						WorldEntity? entity = item2.Entity;
						if (entity == null || ((Entity)entity).GetComponent<CreatureDataComponent>().GetPlayerId() != playerId)
						{
							continue;
						}
					}
					num3 += CheckRoleAttr((Entity?)(object)item2.Entity, checkType, attrId, num2);
				}
				return TFormulaValue.FromInt(num3);
			},
			["GetContainTagEntityCount"] = (TFormulaValue[] args) =>
			{
				Entity val = (Entity)args[0];
				int num = (int)args[1];
				string text = (string)args[2];
				int num2 = 0;
				if (num == 0)
				{
					BaseTagComponent component = val.GetComponent<BaseTagComponent>();
					if (component != null && component.HasTag(GameplayTagUtils.GetTagIdByName(text)))
					{
						return TFormulaValue.FromInt(1);
					}
					return TFormulaValue.FromInt(0);
				}
				List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities();
				int playerId = val.GetComponent<CreatureDataComponent>().GetPlayerId();
				foreach (EntityHandle item3 in teamEntities)
				{
					if (num == 1)
					{
						WorldEntity? entity = item3.Entity;
						if (entity == null || ((Entity)entity).GetComponent<CreatureDataComponent>().GetPlayerId() != playerId)
						{
							continue;
						}
					}
					WorldEntity? entity2 = item3.Entity;
					if (entity2 != null && ((Entity)entity2).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagUtils.GetTagIdByName(text)) == true)
					{
						num2++;
					}
				}
				return TFormulaValue.FromInt(num2);
			},
			["GetArrayElement"] = (TFormulaValue[] args) =>
			{
				int num = (int)args[1];
				if (args[0].TryGetArrayElement(num, out var value))
				{
					return value;
				}
				Log.Instance.Error((ELogModule)35, (ELogAuthor)86, "被动获取数组元素异常index不合法", new ReadOnlySpan<(string, object)>(("index", (object)num)));
				return default;
			},
			["Max"] = (TFormulaValue[] args) =>
			{
				if (args.Length == 0)
				{
					return TFormulaValue.FromDouble(0.0);
				}
				double num = (double)args[0];
				for (int i = 1; i < args.Length; i++)
				{
					num = Math.Max(num, (double)args[i]);
				}
				return TFormulaValue.FromDouble(num);
			},
			["Min"] = (TFormulaValue[] args) =>
			{
				if (args.Length == 0)
				{
					return TFormulaValue.FromDouble(0.0);
				}
				double num = (double)args[0];
				for (int i = 1; i < args.Length; i++)
				{
					num = Math.Min(num, (double)args[i]);
				}
				return TFormulaValue.FromDouble(num);
			},
			["GetVirtualHp"] = (TFormulaValue[] args) =>
			{
				CombatValComponent component = ((Entity)args[0]).GetComponent<CombatValComponent>();
				return (component != null) ? TFormulaValue.FromInt((int)component.GetValue((CombatValType)1)) : TFormulaValue.FromInt(0);
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_builtinFunc = null;
		_triggerHandleCounter = 0;
	}

	private static int CheckRoleAttr(Entity? entity, int checkType, int attrId, float threshold)
	{
		float? num = ((entity != null) ? entity.GetComponent<BaseAttributeComponent>() : null)?.GetCurrentValue((EAttributeType)attrId);
		if (!num.HasValue || num.Value == 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("owner", ((ObjectBase)(entity?)).Id);
			buffer[1] = ("attrId", attrId);
			instance.Warn((ELogModule)35, (ELogAuthor)86, "被动获取不到属性", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		return checkType switch
		{
			0 => (num.Value < threshold) ? 1 : 0, 
			1 => (Math.Abs(num.Value - threshold) < 1.1754944E-38f) ? 1 : 0, 
			2 => (num.Value > threshold) ? 1 : 0, 
			_ => 0, 
		};
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterTriggerComponent characterTriggerComponent = (CharacterTriggerComponent)(object)componentTemplate;
		if (characterTriggerComponent.TriggerMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TriggerMap), "TriggerMap"))
		{
			return false;
		}
		if (characterTriggerComponent.BuildInFunctions != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuildInFunctions), "BuildInFunctions"))
		{
			return false;
		}
		return true;
	}
}
