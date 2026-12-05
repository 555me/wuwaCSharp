using CSharpScript.Core.Model;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.Common;

public class AsyncUtil
{
	public static void InitializeEnvironment()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (JsModelManager.Instance.HasInitialized)
		{
			return;
		}
		JsModelManager.Instance.InitializeEnvironment();
		AiConfig.Instance.AsyncAiPerception = true;
		AiConfig.Instance.CppAsyncAiPerception = true;
		if (AiConfig.Instance.CppAsyncAiPerception)
		{
			TArray<FName> val = new TArray<FName>();
			FName[] globalEntityTypeQueryName = EntityHelperConstants.GlobalEntityTypeQueryName;
			foreach (FName val2 in globalEntityTypeQueryName)
			{
				val.Add(val2);
			}
			FKuroAIPerceptionUtils.Initialize(ref val, 496, 15, 9, 0, 1, 2, 3, 16, 0, 0);
		}
	}

	public static void DestroyEnvironment()
	{
		if (JsModelManager.Instance.HasInitialized)
		{
			FKuroAIPerceptionUtils.Clear();
			JsModelManager.Instance.DestroyEnvironment();
		}
	}
}
