using System;
using System.Collections.Generic;
using UnrealEngine;

[Model(0)]
public class AnimModel : ModelBase
{
	private const int ScanBudgetPerTick = 16;

	private Dictionary<Type, Func<AbpUpdateHandlerBase>> HandlerFactories = new Dictionary<Type, Func<AbpUpdateHandlerBase>>();

	private Dictionary<TWeakObjectPtr<UAnimInstance>, AbpUpdateHandlerBase?> HandlerMap = new Dictionary<TWeakObjectPtr<UAnimInstance>, AbpUpdateHandlerBase>();

	private List<TWeakObjectPtr<UAnimInstance>> ScanKeys = new List<TWeakObjectPtr<UAnimInstance>>();

	private int ScanCursor;

	private static AnimModel? _Instance;

	public static AnimModel Instance => _Instance;

	protected override bool OnClear()
	{
		ReleaseAllHandlers();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ReleaseAllHandlers();
		return true;
	}

	public void RegisterHandler<TAbp, THandler>() where TAbp : UAnimInstance where THandler : AbpUpdateHandlerBase, new()
	{
		Type typeFromHandle = typeof(TAbp);
		if (HandlerFactories.ContainsKey(typeFromHandle))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("AbpType", typeFromHandle.Name);
			buffer[1] = ("HandlerType", typeof(THandler).Name);
			instance.Warn((ELogModule)29, (ELogAuthor)6, "AnimModel.RegisterHandler 重复注册，后者覆盖前者", (ReadOnlySpan<(string, object)>)buffer);
		}
		HandlerFactories[typeFromHandle] = () => new THandler();
	}

	public AbpUpdateHandlerBase? GetOrCreateHandler(UAnimInstance abp, int entityId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		TWeakObjectPtr<UAnimInstance> val = new TWeakObjectPtr<UAnimInstance>(abp);
		if (HandlerMap.TryGetValue(val, out AbpUpdateHandlerBase value))
		{
			return value;
		}
		AbpUpdateHandlerBase abpUpdateHandlerBase = null;
		Type type = ((object)abp).GetType();
		while (type != null)
		{
			if (HandlerFactories.TryGetValue(type, out Func<AbpUpdateHandlerBase> value2))
			{
				abpUpdateHandlerBase = value2();
				abpUpdateHandlerBase.OnCreate(abp, entityId);
				break;
			}
			type = type.BaseType;
		}
		HandlerMap.Add(val, abpUpdateHandlerBase);
		ScanKeys.Add(val);
		return abpUpdateHandlerBase;
	}

	public void ScanInvalidHandlers()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		int num = Math.Min(16, ScanKeys.Count);
		for (int i = 0; i < num; i++)
		{
			if (ScanKeys.Count == 0)
			{
				ScanCursor = 0;
				break;
			}
			if (ScanCursor >= ScanKeys.Count)
			{
				ScanCursor = 0;
			}
			TWeakObjectPtr<UAnimInstance> key = ScanKeys[ScanCursor];
			if (key.IsValid(false, false))
			{
				ScanCursor++;
				continue;
			}
			if (HandlerMap.Remove(key, out AbpUpdateHandlerBase value))
			{
				value?.OnRelease();
			}
			int index = ScanKeys.Count - 1;
			ScanKeys[ScanCursor] = ScanKeys[index];
			ScanKeys.RemoveAt(index);
		}
	}

	private void ReleaseAllHandlers()
	{
		foreach (AbpUpdateHandlerBase value in HandlerMap.Values)
		{
			value?.OnRelease();
		}
		HandlerMap.Clear();
		ScanKeys.Clear();
		ScanCursor = 0;
	}

	public static AnimModel GetOrCreateInstance()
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
		_Instance = new AnimModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AnimModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
