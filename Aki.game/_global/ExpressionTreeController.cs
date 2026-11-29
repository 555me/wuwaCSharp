using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.World.Model;
using CSharpScript.Utils;

[Controller(0)]
public class ExpressionTreeController : ControllerBase
{
	private readonly Stat GetExpressionStat = Stat.Create("GetDamageExpression", "", "");

	private readonly Stat DoExpressionStat = Stat.Create("DoDamageExpression", "", "");

	private static ExpressionTreeController? _Instance;

	public static ExpressionTreeController Instance => _Instance;

	public ExpressionTree GetDamageExpression(Damage damageData)
	{
		ExpressionTree expressionTree = ExpressionTreeModel.Instance.Get(damageData.Id);
		if (expressionTree != null)
		{
			return expressionTree;
		}
		ExpressionTree expressionTree2 = new ExpressionTree();
		expressionTree2.Parse($"结算{damageData.Id}", damageData.Condition, damageData.ConstVariables());
		ExpressionTreeModel.Instance.Add(damageData.Id, expressionTree2);
		return expressionTree2;
	}

	public void DoDamageExpression(IExpressionContext context, Damage damageData, Entity attacker)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		GetDamageExpression(damageData).Evaluate(context, new Dictionary<string, TFormulaValue> { ["Attacker"] = attacker });
	}

	public long GetEffectDamageId(long damageId, Entity attacker)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageId);
		object value;
		if (!damageConfigById.HasValue)
		{
			value = null;
		}
		else
		{
			Damage valueOrDefault = damageConfigById.GetValueOrDefault();
			value = valueOrDefault.Condition;
		}
		if (!string.IsNullOrEmpty((string?)value))
		{
			long replaceDamageId = 0L;
			DoDamageExpression(new ReplaceDamageContext
			{
				ContextType = EContextType.ReplaceDamage,
				DamageCb = (long id) =>
				{
					replaceDamageId = id;
				}
			}, damageConfigById.Value, attacker);
			return replaceDamageId;
		}
		return damageId;
	}

	public bool ShouldPreResolveDamageIdByExecutionTiming(long damageId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageId);
		if (damageConfigById.HasValue)
		{
			Damage valueOrDefault = damageConfigById.GetValueOrDefault();
			if (valueOrDefault.ExecutionTiming == 1)
			{
				object value;
				if (!damageConfigById.HasValue)
				{
					value = null;
				}
				else
				{
					valueOrDefault = damageConfigById.GetValueOrDefault();
					value = valueOrDefault.Condition;
				}
				return !string.IsNullOrEmpty((string?)value);
			}
		}
		return false;
	}

	public bool CheckReplaceDamageWhenHit(long damageId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageId);
		Damage valueOrDefault;
		if (damageConfigById.HasValue)
		{
			valueOrDefault = damageConfigById.GetValueOrDefault();
			if (valueOrDefault.ExecutionTiming == 0)
			{
				return false;
			}
		}
		object value;
		if (!damageConfigById.HasValue)
		{
			value = null;
		}
		else
		{
			valueOrDefault = damageConfigById.GetValueOrDefault();
			value = valueOrDefault.Condition;
		}
		return !string.IsNullOrEmpty((string?)value);
	}

	public static ExpressionTreeController GetOrCreateInstance()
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
		_Instance = new ExpressionTreeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExpressionTreeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
