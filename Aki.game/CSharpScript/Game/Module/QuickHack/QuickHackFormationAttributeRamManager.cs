using System;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackFormationAttributeRamManager : QuickHackRamManager
{
	private EFormationAttributeId AttributeId;

	public override void Init(int param, Action<float>? onCurrentRamChange = null, Action<float>? onMaxRamChange = null)
	{
		base.Init(param, onCurrentRamChange, onMaxRamChange);
		AttributeId = (EFormationAttributeId)param;
		if (onCurrentRamChange != null)
		{
			FormationAttributeController.Instance.AddValueListener(AttributeId, OnAttributeValueChange);
		}
		if (onMaxRamChange != null)
		{
			FormationAttributeController.Instance.AddMaxListener(AttributeId, OnAttributeMaxChange);
		}
	}

	private void OnAttributeValueChange(EFormationAttributeId attrId, float newValue, float oldValue)
	{
		OnCurrentRamChange?.Invoke(newValue);
	}

	private void OnAttributeMaxChange(EFormationAttributeId attrId, float newValue, float oldValue)
	{
		OnMaxRamChange?.Invoke(newValue);
	}

	public override void Clear()
	{
		if (OnCurrentRamChange != null)
		{
			FormationAttributeController.Instance.RemoveValueListener(AttributeId, OnAttributeValueChange);
		}
		if (OnMaxRamChange != null)
		{
			FormationAttributeController.Instance.RemoveMaxListener(AttributeId, OnAttributeMaxChange);
		}
		AttributeId = (EFormationAttributeId)0;
		base.Clear();
	}

	public override float GetCurrentRam()
	{
		return FormationAttributeController.Instance.GetValue(AttributeId);
	}

	public override float GetMaxRam()
	{
		return FormationAttributeController.Instance.GetMax(AttributeId);
	}

	public override void ChangeRam(float addValue)
	{
		FormationAttributeController.Instance.AddValue(AttributeId, addValue);
	}
}
