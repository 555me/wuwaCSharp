using System.Collections.Generic;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCustomizationBaseLogic
{
	protected SQta? QtaConfig;

	protected QtaCustomizationContext? QtaContext;

	protected float PassTime;

	public virtual void OnSetConfig(QtaCustomizationContext qtaContext, SQta qtaConfig, BP_QtaCustomizationBase_C daConfig)
	{
	}

	public virtual void OnQtaStart()
	{
	}

	public virtual List<string>? OnGetActions()
	{
		return null;
	}

	public virtual float GetProgress()
	{
		return 0f;
	}

	public virtual float GetBgProgress(int index = 0)
	{
		return 0f;
	}

	public virtual void OnQtaResponse(bool press = true)
	{
	}

	public virtual void OnUpdateTime(float delta)
	{
	}

	public virtual bool CheckQtaCanEnd()
	{
		return false;
	}

	protected virtual bool CheckIsValid()
	{
		return false;
	}

	public virtual void OnPreEndQta()
	{
		if (QtaContext != null && !QtaContext.IsEnd())
		{
			if (QtaContext.HasResult())
			{
				QtaContext.SetQtaResult(QtaContext.PendingResultType);
			}
			else
			{
				QtaContext.SetQtaResult(CheckIsValid() ? EQtaResult.Success : EQtaResult.Fail);
			}
		}
	}

	public virtual void OnQtaEnd(bool success = false)
	{
	}
}
