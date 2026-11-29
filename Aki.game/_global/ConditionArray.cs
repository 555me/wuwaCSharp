public class ConditionArray
{
	private bool[] Conditions;

	private readonly ILogicalStructure Structure;

	public ConditionArray(bool[] conditions, ILogicalStructure structure)
	{
		Conditions = conditions;
		Structure = structure;
	}

	public bool EvaluateByConditions(bool[] conditions)
	{
		Conditions = conditions;
		return Evaluate();
	}

	public bool Evaluate()
	{
		return EvaluateStructure(Structure);
	}

	private bool EvaluateStructure(ILogicalStructure structure)
	{
		if (structure.Index.HasValue)
		{
			return Conditions[structure.Index.Value];
		}
		if (structure.Or != null)
		{
			for (int i = 0; i < structure.Or.Length; i++)
			{
				if (EvaluateStructure(structure.Or[i]))
				{
					return true;
				}
			}
			return false;
		}
		if (structure.And != null)
		{
			for (int j = 0; j < structure.And.Length; j++)
			{
				if (!EvaluateStructure(structure.And[j]))
				{
					return false;
				}
			}
			return true;
		}
		if (structure.Not != null)
		{
			return !EvaluateStructure(structure.Not);
		}
		return false;
	}
}
