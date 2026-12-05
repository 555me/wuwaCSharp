using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Utils;

public class ExpressionTreeModel : ModelBase
{
	private const int DAMAGE_EXPRESSION_CACHE = 100;

	private readonly Dictionary<long, ExpressionTree> _expressionCache = new Dictionary<long, ExpressionTree>();

	private readonly Dictionary<string, Func<IExpressionContext, TFormulaValue[], TFormulaValue>> _builtinFunc = new Dictionary<string, Func<IExpressionContext, TFormulaValue[], TFormulaValue>>();

	private static ExpressionTreeModel? _Instance;

	public static ExpressionTreeModel Instance => _Instance;

	protected override bool OnInit()
	{
		_builtinFunc["EntityTagContainer"] = (IExpressionContext context, TFormulaValue[] args) =>
		{
			if (args.Length < 1 || !args[0].TryGetEntity(out Entity value) || value == null)
			{
				AddContextError(context, "EntityTagContainer函数执行失败: entity为空");
				return default;
			}
			BaseTagComponent component = value.GetComponent<BaseTagComponent>();
			if (component != null)
			{
				return TFormulaValue.FromTagContainer(component.TagContainer);
			}
			AddContextError(context, $"获取实体TagContainer失败 实体ID{((ObjectBase)value).Id}");
			return default;
		};
		_builtinFunc["GetAttr"] = (IExpressionContext context, TFormulaValue[] args) =>
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Invalid comparison between Unknown and I4
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			if (args.Length < 2 || !args[0].TryGetEntity(out Entity value) || value == null)
			{
				AddContextError(context, "GetAttr函数执行失败: entity为空或不是有效实体");
				return TFormulaValue.FromDouble(0.0);
			}
			if (!args[1].TryGetInt(out var value2))
			{
				AddContextError(context, $"GetAttr函数执行失败: attrId不合法 {args[1]}");
				return TFormulaValue.FromDouble(0.0);
			}
			EAttributeType val = (EAttributeType)value2;
			if ((int)val <= 0 || value2 >= 143)
			{
				AddContextError(context, $"GetAttr函数执行失败: attrId不合法 {value2}");
				return TFormulaValue.FromDouble(0.0);
			}
			BaseAttributeComponent component = value.GetComponent<BaseAttributeComponent>();
			if (component == null)
			{
				AddContextError(context, $"GetAttr函数执行失败: 获取实体属性组件失败 实体ID{((ObjectBase)value).Id}");
				return TFormulaValue.FromDouble(0.0);
			}
			return TFormulaValue.FromDouble(Math.Floor(component.GetCurrentValue(val)));
		};
		_builtinFunc["HasAnyTag"] = (IExpressionContext context, TFormulaValue[] args) =>
		{
			if (args.Length < 2 || !args[0].TryGetTagContainer(out TagContainer value) || !args[1].TryGetTagContainer(out TagContainer value2) || value == null || value2 == null)
			{
				AddContextError(context, "HasAnyTag函数执行失败: tagContainerA为空");
				return TFormulaValue.FromBool(value: false);
			}
			return TFormulaValue.FromBool(value.HasAnyTag(value2));
		};
		_builtinFunc["HasAllTag"] = (IExpressionContext context, TFormulaValue[] args) =>
		{
			if (args.Length < 2 || !args[0].TryGetTagContainer(out TagContainer value) || !args[1].TryGetTagContainer(out TagContainer value2) || value == null || value2 == null)
			{
				AddContextError(context, "HasAllTag函数执行失败: tagContainerA为空");
				return TFormulaValue.FromBool(value: false);
			}
			return TFormulaValue.FromBool(value.HasAllTag(value2));
		};
		_builtinFunc["ExecDamage"] = (IExpressionContext context, TFormulaValue[] args) =>
		{
			if (args.Length < 1 || !args[0].TryGetDouble(out var value))
			{
				AddContextError(context, "ExecDamage函数执行失败: damageId为空");
				return TFormulaValue.FromBool(value: false);
			}
			long num = (long)value;
			if (context is BulletDamageContext bulletDamageContext)
			{
				bulletDamageContext.DamageParam.DamageDataId = num;
				BulletDamageResult bulletDamageResult = bulletDamageContext.Victim.ExecuteBulletDamage(bulletDamageContext.BulletEntityId, bulletDamageContext.DamageParam, bulletDamageContext.ContextId);
				BulletDamageResult result = bulletDamageContext.Result;
				result.ToughResult += bulletDamageResult.ToughResult;
				result.IsAddEnergy = result.IsAddEnergy || bulletDamageResult.IsAddEnergy;
				return TFormulaValue.FromBool(value: true);
			}
			if (context is BuffDamageContext buffDamageContext)
			{
				buffDamageContext.DamageParam.DamageDataId = num;
				buffDamageContext.Victim.ExecuteBuffDamage(buffDamageContext.DamageParam, buffDamageContext.Payload, buffDamageContext.ContextId);
				return TFormulaValue.FromBool(value: true);
			}
			if (context is BuffShareDamageContext buffShareDamageContext)
			{
				buffShareDamageContext.DamageParam.DamageDataId = num;
				buffShareDamageContext.Victim.ExecuteBuffShareDamage(buffShareDamageContext.DamageParam, buffShareDamageContext.Payload, buffShareDamageContext.ExtraRate, buffShareDamageContext.ContextId);
				return TFormulaValue.FromBool(value: true);
			}
			if (context is ReplaceDamageContext replaceDamageContext)
			{
				replaceDamageContext.DamageCb(num);
				return TFormulaValue.FromBool(value: true);
			}
			return TFormulaValue.FromBool(value: false);
		};
		_builtinFunc["NotHasAnyTag"] = (IExpressionContext context, TFormulaValue[] args) =>
		{
			if (args.Length < 2 || !args[0].TryGetTagContainer(out TagContainer value) || !args[1].TryGetTagContainer(out TagContainer value2) || value == null || value2 == null)
			{
				AddContextError(context, "NotHasAnyTag函数执行失败: tagContainerA为空");
				return TFormulaValue.FromBool(value: false);
			}
			return TFormulaValue.FromBool(value.NotHasAnyTag(value2));
		};
		_builtinFunc["NotHasAllTag"] = (IExpressionContext context, TFormulaValue[] args) =>
		{
			if (args.Length < 2 || !args[0].TryGetTagContainer(out TagContainer value) || !args[1].TryGetTagContainer(out TagContainer value2) || value == null || value2 == null)
			{
				AddContextError(context, "NotHasAllTag函数执行失败: tagContainerA为空");
				return TFormulaValue.FromBool(value: false);
			}
			return TFormulaValue.FromBool(value.NotHasAllTag(value2));
		};
		return ((ModelBase)this).OnInit();
	}

	protected override bool OnClear()
	{
		_expressionCache.Clear();
		return ((ModelBase)this).OnClear();
	}

	public ExpressionTree? Get(long damageId)
	{
		_expressionCache.TryGetValue(damageId, out ExpressionTree value);
		return value;
	}

	public void Add(long damageId, ExpressionTree expression)
	{
		_expressionCache[damageId] = expression;
		if (_expressionCache.Count <= 100)
		{
			return;
		}
		using Dictionary<long, ExpressionTree>.KeyCollection.Enumerator enumerator = _expressionCache.Keys.GetEnumerator();
		if (enumerator.MoveNext())
		{
			_expressionCache.Remove(enumerator.Current);
		}
	}

	public void Remove(long damageId)
	{
		_expressionCache.Remove(damageId);
	}

	public Func<IExpressionContext, TFormulaValue[], TFormulaValue>? GetBuiltinFunc(string funcName)
	{
		if (_builtinFunc.TryGetValue(funcName, out Func<IExpressionContext, TFormulaValue[], TFormulaValue> value))
		{
			return value;
		}
		return null;
	}

	private static void AddContextError(IExpressionContext? context, string error)
	{
		if (context is BaseContext baseContext)
		{
			BaseContext baseContext2 = baseContext;
			if (baseContext2.ErrorMsg == null)
			{
				baseContext2.ErrorMsg = new List<string>();
			}
			baseContext.ErrorMsg.Add(error);
		}
	}

	public static ExpressionTreeModel GetOrCreateInstance()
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
		_Instance = new ExpressionTreeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExpressionTreeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
