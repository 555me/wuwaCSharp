using System;
using System.Collections.Generic;

public class ModifyCapsuleSize : BuffEffect, IStaticVariableResetter
{
	private static Dictionary<int, int>? _appliedHandleIds;

	protected float Radius;

	protected float HalfHeight;

	protected int AppliedEntityId;

	private static Dictionary<int, int> AppliedHandleIds => _appliedHandleIds;

	static ModifyCapsuleSize()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_appliedHandleIds = new Dictionary<int, int>();
	}

	public static void ResetStaticDefaultValue()
	{
		_appliedHandleIds = null;
	}

	public ModifyCapsuleSize(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length > 1)
		{
			Radius = float.Parse(extraEffectParameters_[0]);
			HalfHeight = float.Parse(extraEffectParameters_[1]);
		}
	}

	public override void OnCreated()
	{
		if (Radius <= 0f || HalfHeight <= 0f || HalfHeight < Radius)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("BuffId", BuffId);
			buffer[1] = ("Radius", Radius);
			buffer[2] = ("HalfHeight", HalfHeight);
			instance.Error((ELogModule)113, (ELogAuthor)6, "ModifyCapsuleSize配置了错误的胶囊体大小，要求半径与半高均大于0且半高不小于半径", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Entity? ownerEntity = OwnerEntity;
		CharacterActorComponent characterActorComponent = ((ownerEntity != null) ? ownerEntity.GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent != null)
		{
			AppliedEntityId = ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id;
			AppliedHandleIds[AppliedEntityId] = ActiveHandleId;
			characterActorComponent.SetRadiusAndHalfHeight(Radius, HalfHeight);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		if (AppliedEntityId == 0)
		{
			return;
		}
		int appliedEntityId = AppliedEntityId;
		AppliedEntityId = 0;
		if (AppliedHandleIds.TryGetValue(appliedEntityId, out var value) && value == ActiveHandleId)
		{
			AppliedHandleIds.Remove(appliedEntityId);
			Entity val = EntitySystem.Instance.Get(appliedEntityId);
			if (val != null)
			{
				val.GetComponent<CharacterActorComponent>()?.ResetCapsuleRadiusAndHeight();
			}
		}
	}

	public override string GetDebugEffectString()
	{
		return $"修改胶囊体大小为半径{Radius}、半高{HalfHeight}，移除时恢复默认值";
	}
}
