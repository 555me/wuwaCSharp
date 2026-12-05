using System;
using System.Collections.Generic;

public class AdditionBulletDuration(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private const int DURATION_SCALE_PARAMS_LEN = 2;

	private const int DURATION_SCALE_INDEX_BULLETROWNAME = 0;

	private const int DURATION_SCALE_INDEX_DURATION = 1;

	private readonly Dictionary<string, float> BulletDurationMap = new Dictionary<string, float>();

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		int num = extraEffectParameters_?.Length ?? 0;
		for (int i = 0; i < num; i++)
		{
			string text = extraEffectParameters_[i];
			string[] array = text.Split('#');
			if (array.Length < 2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Buff", BuffId);
				buffer[1] = ("参数", text);
				buffer[2] = ("参数索引", i);
				buffer[3] = ("参数数量", num);
				instance.Error((ELogModule)110, (ELogAuthor)21, "参数数量不足, 需要2个", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				string key = array[0];
				float value = float.Parse(array[1]);
				BulletDurationMap[key] = value;
			}
		}
	}

	public float GetBulletDuration(string bulletRowName)
	{
		float valueOrDefault = BulletDurationMap.GetValueOrDefault(bulletRowName, 0f);
		int stackCount = Buff.StackCount;
		return valueOrDefault * (float)stackCount;
	}

	public static float ApplyEffects(Entity ownerEntity, string bulletRowName)
	{
		float num = 0f;
		bool flag = false;
		BaseBuffComponent component = ownerEntity.GetComponent<BaseBuffComponent>();
		ExtraEffectManager extraEffectManager = component?.BuffEffectManager;
		if (extraEffectManager != null)
		{
			foreach (AdditionBulletDuration item in extraEffectManager.FilterById<AdditionBulletDuration>(EExtraEffectId.AdditionBulletDuration))
			{
				num += item.GetBulletDuration(bulletRowName);
				flag = true;
			}
		}
		if (flag)
		{
			return num;
		}
		if (component != null && component.IsRoleBuffComponent() && component is RoleBuffComponent roleBuffComponent && roleBuffComponent.HasBuffAuthority())
		{
			PlayerBuffComponent formationBuffComp = roleBuffComponent.GetFormationBuffComp();
			if (formationBuffComp?.BuffEffectManager != null)
			{
				foreach (AdditionBulletDuration item2 in formationBuffComp.BuffEffectManager.FilterById<AdditionBulletDuration>(EExtraEffectId.AdditionBulletDuration))
				{
					num += item2.GetBulletDuration(bulletRowName);
				}
			}
		}
		return num;
	}
}
