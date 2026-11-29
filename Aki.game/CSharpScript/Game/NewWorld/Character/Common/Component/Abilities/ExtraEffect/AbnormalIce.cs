using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.ExtraEffect;

public class AbnormalIce(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private int _modifierHandle;

	private readonly List<(int, int)> _modifierValue = new List<(int, int)>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		_modifierValue.Clear();
		if (parameters.ExtraEffectParameters_ != null)
		{
			string[] array = ((parameters.ExtraEffectParameters_.Length != 0) ? parameters.ExtraEffectParameters_[0] : "").Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Trim().Split('#');
				_modifierValue.Add((int.Parse(array2[0].Trim()), int.Parse(array2[1].Trim())));
			}
		}
	}

	public override void OnCreated()
	{
	}

	public override object? OnExecute(params object[] args)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
	}

	public override void OnStackIncreased(int newCount, int oldCount, long? instigatorId)
	{
	}

	public override void OnStackDecreased(int newCount, int oldCount, bool bPremature)
	{
	}

	public void ClearModifier()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseAttributeComponent baseAttributeComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.GetComponent<BaseAttributeComponent>() : null);
		if (_modifierHandle != 0)
		{
			baseAttributeComponent?.RemoveModifier((EAttributeType)113, _modifierHandle);
			_modifierHandle = 0;
		}
	}

	public void RefreshModifier(int stackCount)
	{
		ClearModifier();
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseAttributeComponent baseAttributeComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.GetComponent<BaseAttributeComponent>() : null);
		if (baseAttributeComponent == null)
		{
			return;
		}
		int num = 0;
		for (int num2 = _modifierValue.Count - 1; num2 >= 0; num2--)
		{
			var (num3, num4) = _modifierValue[num2];
			if (stackCount >= num3)
			{
				num = num4;
				break;
			}
		}
		_modifierHandle = baseAttributeComponent.AddModifier((EAttributeType)113, new CharacterAttributeTypes.AttributeModifier
		{
			Type = ECalculationPolicyType.AddFromAttr,
			Value1 = num - 10000
		});
	}
}
