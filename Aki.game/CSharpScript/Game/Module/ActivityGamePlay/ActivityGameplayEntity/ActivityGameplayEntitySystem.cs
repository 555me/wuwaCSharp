using System;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;

public class ActivityGameplayEntitySystem
{
	[StaticVariableRuleIgnore]
	private static CustomPromise<bool>? EntityReadyPromise;

	[StaticVariableRuleIgnore]
	private static string? EntityReadyReason;

	public static ActivityGameplayEntity? CreateEntity<TData>(EActivityEntityKind kind, TData? data = default(TData?))
	{
		if (!ActivityGameplayEntityDefine.GetActivityEntityComposeMap().TryGetValue(kind, out IActivityEntityComposition value))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)78, "创建Entity失败：未注册的实体种类", new ReadOnlySpan<(string, object)>(("kind", (object)kind)));
			return null;
		}
		ActivityGameplayEntity activityGameplayEntity = new ActivityGameplayEntity();
		foreach (Type component in value.Components)
		{
			activityGameplayEntity.AddComponent(component, data);
		}
		activityGameplayEntity.Init();
		return activityGameplayEntity;
	}

	public static void DestroyEntity(ActivityGameplayEntity? entity)
	{
		entity?.End();
	}

	public static void CreateEntityReadyPromise(string reason)
	{
		if (EntityReadyPromise != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("新Reason", reason);
			buffer[1] = ("旧Reason", EntityReadyReason);
			instance.Error((ELogModule)9, (ELogAuthor)78, "[ActivityGameplayEntitySystem] 重复调用 CreateEntityReadyPromise", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			EntityReadyPromise = new CustomPromise<bool>();
			EntityReadyReason = reason;
			Log.Instance.Info((ELogModule)9, (ELogAuthor)78, "[ActivityGameplayEntitySystem] 创建 EntityReadyPromise", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		}
	}

	public static CustomPromise<bool>? WaitEntityReady()
	{
		return EntityReadyPromise;
	}

	public static void FinishEntityReadyPromise(bool result = true)
	{
		if (EntityReadyPromise != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", EntityReadyReason);
			buffer[1] = ("Result", result);
			instance.Info((ELogModule)9, (ELogAuthor)78, "[ActivityGameplayEntitySystem] 完成 EntityReadyPromise", (ReadOnlySpan<(string, object)>)buffer);
			EntityReadyPromise.SetResult(result);
			EntityReadyPromise = null;
			EntityReadyReason = null;
		}
	}
}
