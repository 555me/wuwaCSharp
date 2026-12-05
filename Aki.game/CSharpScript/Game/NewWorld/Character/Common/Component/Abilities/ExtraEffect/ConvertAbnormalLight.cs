using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.ExtraEffect;

public class ConvertAbnormalLight(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private const int DefaultRemoveEffectId = 1005;

	private const string Reason = "buff额外效果1102";

	private List<(int lowerBound, long buffId)> _targetBuffIds = new List<(int, long)>();

	private int _extractEffectId;

	private int _maxStackCount;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		_targetBuffIds = new List<(int, long)>();
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0 && !string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			string[] array = extraEffectParameters_[0].Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('#');
				if (array2.Length >= 2)
				{
					_targetBuffIds.Add((int.Parse(array2[0]), long.Parse(array2[1])));
				}
			}
		}
		string s = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1])) ? extraEffectParameters_[1] : 1005.ToString());
		_extractEffectId = int.Parse(s);
		string s2 = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2])) ? extraEffectParameters_[2] : "0");
		_maxStackCount = int.Parse(s2);
		string s3 = ((extraEffectParameters_ != null && extraEffectParameters_.Length > 3 && !string.IsNullOrEmpty(extraEffectParameters_[3])) ? extraEffectParameters_[3] : "0");
		TargetType = (EExecutionTargetType)int.Parse(s3);
	}

	public override object? OnExecute(params object[] args)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null)
		{
			return null;
		}
		int num = 0;
		HashSet<int> buffHandleByEffectId = ownerBuffComponent.GetBuffHandleByEffectId(_extractEffectId);
		if (buffHandleByEffectId == null)
		{
			return null;
		}
		foreach (int item in buffHandleByEffectId)
		{
			IActiveBuff buffByHandle = ownerBuffComponent.GetBuffByHandle(item);
			if (buffByHandle != null)
			{
				num += buffByHandle.StackCount;
				if (num > _maxStackCount && _maxStackCount != 0)
				{
					ownerBuffComponent.RemoveBuffByHandle(item, buffByHandle.StackCount - (num - _maxStackCount), "buff额外效果1102");
					num = _maxStackCount;
					break;
				}
				ownerBuffComponent.RemoveBuffByHandle(item, -1, "buff额外效果1102");
			}
		}
		long num2 = 0L;
		for (int num3 = _targetBuffIds.Count - 1; num3 >= 0; num3--)
		{
			var (num4, num5) = _targetBuffIds[num3];
			if (num >= num4)
			{
				num2 = num5;
				break;
			}
		}
		if (num2 <= 0)
		{
			return null;
		}
		GetEffectTarget()?.AddIterativeBuff(num2, Buff, null, isIterable: true, "buff额外效果1102");
		return null;
	}
}
