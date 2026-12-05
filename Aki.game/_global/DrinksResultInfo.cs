using System.Collections.Generic;

public class DrinksResultInfo
{
	public int RequireId;

	public List<int> DrinkBase = new List<int>();

	public int Ornament;

	public IReadOnlyList<int>? Batching;
}
