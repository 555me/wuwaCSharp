using System;

public interface ISkipCondition<T> where T : Enum
{
	T ConditionType { get; set; }
}
