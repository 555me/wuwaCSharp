using System;
using System.Collections.Generic;

namespace CSharpScript.Core.Extension;

public class Comparer
{
	public class DescendingComparer<T> : IComparer<T> where T : IComparable<T>
	{
		public int Compare(T? x, T? y)
		{
			return Comparer<T>.Default.Compare(y, x);
		}
	}
}
