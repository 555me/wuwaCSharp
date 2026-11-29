using System;
using System.Collections.Generic;

public class ExtraEffectLevelBuff : BuffEffect
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<string, Func<Entity, long, string[], float, float, LevelBuffBase>> _levelBuffFactoryMap = new Dictionary<string, Func<Entity, long, string[], float, float, LevelBuffBase>>
	{
		["LevelBuffSceneItem"] = (Entity entity, long buffId, string[] @params, float param1, float param2) => new LevelBuffSceneItem(entity, buffId, @params, param1, param2),
		["LevelBuffSetWalkableFloorAngle"] = (Entity entity, long buffId, string[] @params, float param1, float param2) => new LevelBuffSetWalkableFloorAngle(entity, buffId, @params, param1, param2)
	};

	private LevelBuffBase? _levelBuff;

	public ExtraEffectLevelBuff(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			string text = extraEffectParameters_[0];
			int num = extraEffectParameters_.Length - 1;
			string[] array = ((num > 0) ? new string[num] : Array.Empty<string>());
			for (int i = 1; i < extraEffectParameters_.Length; i++)
			{
				array[i - 1] = extraEffectParameters_[i];
			}
			float levelValue = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
			float levelValue2 = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
			if (!_levelBuffFactoryMap.TryGetValue(text, out Func<Entity, long, string[], float, float, LevelBuffBase> value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ClassName", text);
				buffer[1] = ("Buff", BuffId);
				instance.Error((ELogModule)33, (ELogAuthor)29, "没有注册玩法效果", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				_levelBuff = value(OwnerEntity, BuffId, array, levelValue, levelValue2);
			}
		}
	}

	public override void OnCreated()
	{
		_levelBuff?.OnCreated();
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		_levelBuff?.OnRemoved(bPremature);
	}

	public override void OnStackIncreased(int newCount, int oldCount, long? instigatorId)
	{
		_levelBuff?.OnStackChanged(newCount, oldCount, bPremature: false);
	}

	public override void OnStackDecreased(int newCount, int oldCount, bool bPremature)
	{
		_levelBuff?.OnStackChanged(newCount, oldCount, bPremature);
	}
}
