using System;

public class AddBuffToAdjacentRoleExecution(RequireAndLimits requireAndLimits) : InitExecution(requireAndLimits)
{
	public long[] ApplyBuffId = Array.Empty<long>();

	public float Distance;

	public ERoleFormationType[]? ApplyRoleFormationType;

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			return;
		}
		Distance = float.Parse(extraEffectParameters_[0]);
		if (extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			string[] array = extraEffectParameters_[1].Split('#');
			ApplyRoleFormationType = new ERoleFormationType[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				ApplyRoleFormationType[i] = (ERoleFormationType)int.Parse(array[i]);
			}
		}
		else
		{
			ApplyRoleFormationType = new ERoleFormationType[3]
			{
				ERoleFormationType.Front,
				ERoleFormationType.Back,
				ERoleFormationType.Stay
			};
		}
		if (extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			string[] array2 = extraEffectParameters_[2].Split('#');
			ApplyBuffId = new long[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				ApplyBuffId[j] = long.Parse(array2[j]);
			}
		}
		else
		{
			ApplyBuffId = new long[1] { BuffId };
		}
	}

	public override object? OnExecute(params object[] args)
	{
		bool flag = default;
		int num;
		if (args.Length != 0)
		{
			object obj = args[0];
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) == 0)
		{
			return null;
		}
		Entity val = OwnerBuffComponent?.GetEntity();
		int valueOrDefault = ((val == null) ? ((int?)null) : val.GetComponent<CreatureDataComponent>()?.GetPlayerId()).GetValueOrDefault();
		Vector val2 = CreatureModel.Instance.GetScenePlayerData(valueOrDefault)?.GetLocation();
		if (val == null || val2 == null)
		{
			return null;
		}
		foreach (SceneTeamItem item in SceneTeamModel.Instance.GetTeamItemsInRange(val2, Distance))
		{
			if (item.GetPlayerId() == valueOrDefault)
			{
				continue;
			}
			EntityHandle entityHandle = item.EntityHandle;
			if (entityHandle == null || entityHandle.Entity == null)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>();
			if (component == null || !component.IsRole() || entityHandle.Id == ((ObjectBase)val).Id)
			{
				continue;
			}
			CharacterBuffComponent component2 = ((Entity)entityHandle.Entity).GetComponent<CharacterBuffComponent>();
			if (component2 != null)
			{
				long[] applyBuffId = ApplyBuffId;
				foreach (long buffId in applyBuffId)
				{
					component2.AddIterativeBuff(buffId, Buff, null, isIterable: false, $"Buff{BuffId}的额外效果导致的共享添加");
				}
			}
		}
		return null;
	}
}
