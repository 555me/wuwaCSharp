using System;

public interface IUniversalSmallItemData<T> where T : Enum
{
	T Type { get; set; }
}
