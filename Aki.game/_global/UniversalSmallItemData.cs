using System;

public class UniversalSmallItemData<T> : IUniversalSmallItemData<T> where T : Enum
{
	public T Type { get; set; }
}
