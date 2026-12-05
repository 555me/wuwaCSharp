using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Qte;

public class CommonQteGroupContext : CommonQteContextBase
{
	public Dictionary<int, CommonQteContextBase>? ContextMap;

	public CommonQteContextBase? MainQteContext;

	public CommonQteGroupContext()
	{
		Type = ECommonQteContextType.QteGroup;
	}

	protected override void OnClear()
	{
		if (ContextMap != null)
		{
			foreach (CommonQteContextBase value in ContextMap.Values)
			{
				value.Clear();
			}
			ContextMap = null;
		}
		MainQteContext = null;
	}

	public override SCommonQte? GetConfig()
	{
		if (MainQteContext != null)
		{
			return MainQteContext.Config;
		}
		return Config;
	}

	protected override void OnQteSuccess()
	{
		if (ContextMap == null)
		{
			return;
		}
		foreach (CommonQteContextBase value in ContextMap.Values)
		{
			value.QteSuccess();
		}
	}

	protected override void OnQteFail()
	{
		if (ContextMap == null)
		{
			return;
		}
		foreach (CommonQteContextBase value in ContextMap.Values)
		{
			value.QteFail();
		}
	}

	public override bool CheckQteConditionMatch()
	{
		if (ContextMap == null)
		{
			return true;
		}
		bool result = true;
		float toleranceTime = (GroupConfig?.ToleranceTime ?? 0f) * (float)TimeUtil.Instance.InverseMillisecond;
		foreach (CommonQteContextBase value in ContextMap.Values)
		{
			if (!value.CheckQteConditionMatch() || !value.CheckQteSuccessInTime(toleranceTime))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public override bool CheckQteConditionAndDoSuccess()
	{
		if (CheckQteConditionMatch())
		{
			QteSuccess();
			return true;
		}
		return false;
	}

	public void AddContext(int qteId, CommonQteContextBase context, bool isMainQte)
	{
		if (ContextMap == null)
		{
			ContextMap = new Dictionary<int, CommonQteContextBase>();
		}
		ContextMap[qteId] = context;
		if (isMainQte)
		{
			MainQteContext = context;
		}
	}

	public void OnContextFail(CommonQteContextBase? context)
	{
		if (IsPending() && context != null)
		{
			Dictionary<int, CommonQteContextBase>? contextMap = ContextMap;
			if (contextMap != null && contextMap.ContainsKey(context.QteId))
			{
				QteFail();
			}
		}
	}
}
