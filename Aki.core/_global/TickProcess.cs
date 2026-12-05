using System;
using UnrealEngine;

public class TickProcess : IStaticVariableResetter
{
	public readonly int Id;

	private static int Increment;

	private Action<float>? TickCallback;

	private ETickProcessLifeType LifeType;

	private float LifeTime;

	private float PassTime;

	private ETickingGroup GroupInternal = (ETickingGroup)8;

	private string? CreateReason;

	public ETickingGroup Group
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return GroupInternal;
		}
	}

	static TickProcess()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Increment = 0;
	}

	public TickProcess()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Id = ++Increment;
	}

	public void Init(Action<float> callback, ETickingGroup group, ETickProcessLifeType lifeType, float lifeTime = 0f, string? createReason = null)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		TickCallback = callback;
		GroupInternal = group;
		LifeType = lifeType;
		LifeTime = lifeTime;
		PassTime = 0f;
		CreateReason = createReason;
	}

	public bool Tick(float deltaTime)
	{
		if (TickCallback == null)
		{
			if (LifeType == ETickProcessLifeType.Forever)
			{
				Log.Instance.Info((ELogModule)21, (ELogAuthor)37, "[TickProcessSystem] Callback Invalid. 可能存在ForeverCallback未及时注销的情况", ("CreateReason", (object)CreateReason));
			}
			return true;
		}
		TickCallback(deltaTime);
		if (LifeType == ETickProcessLifeType.Once)
		{
			return true;
		}
		if (LifeType == ETickProcessLifeType.Delay)
		{
			PassTime += deltaTime;
			if (PassTime >= LifeTime)
			{
				return true;
			}
		}
		return false;
	}
}
