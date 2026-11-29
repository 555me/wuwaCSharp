using System.Collections.Generic;
using CSharpScript.Game;

public class BaseCheckCondition
{
	public List<string>? ParamsArray;

	public List<List<string>>? SuccessParamsArray;

	public string OriginString = "";

	protected bool IsSuccessNode;

	public virtual EComboTeachingCheckType Type { get; set; }

	protected virtual EComboTeachingSuccessCondition SuccessType { get; set; } = EComboTeachingSuccessCondition.Base;

	protected virtual EComboTeachingFailCondition FailType { get; set; } = EComboTeachingFailCondition.Base;

	public int GetConditionType()
	{
		if (!IsSuccessNode)
		{
			return (int)FailType;
		}
		return (int)SuccessType;
	}

	public BaseCheckCondition(string paramsString, bool isSuccessNode)
	{
		OriginString = paramsString;
		IsSuccessNode = isSuccessNode;
		if (paramsString == null || paramsString.Length <= 0)
		{
			return;
		}
		if (isSuccessNode)
		{
			string[] array = paramsString.Substring(1, paramsString.Length - 2).Split('#');
			foreach (string obj in array)
			{
				if (SuccessParamsArray == null)
				{
					SuccessParamsArray = new List<List<string>>();
				}
				string[] collection = obj.Split(',');
				SuccessParamsArray.Add(new List<string>(collection));
			}
		}
		else
		{
			ParamsArray = new List<string>(paramsString.Split('#'));
		}
	}

	public virtual bool Check(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		if (!IsSuccessNode)
		{
			return CheckFail(data, param);
		}
		return CheckSuccess(data, param);
	}

	protected virtual bool CheckSuccess(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		return false;
	}

	protected virtual bool CheckFail(IComboTeachingInfo data, IBaseCheckConditionInfo? param = null)
	{
		return false;
	}

	protected static T? GetPlayerComponent<T>() where T : EntityComponent
	{
		int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
		return EntitySystem.Instance.GetComponent<T>(entityIdNoBlueprint);
	}
}
