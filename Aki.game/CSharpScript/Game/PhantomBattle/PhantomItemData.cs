using System.Collections.Generic;

namespace CSharpScript.Game.PhantomBattle;

public class PhantomItemData : IPhantomItemData
{
	public bool IsPhantomData { get; set; }

	public int Id { get; set; }

	public int Quality { get; set; }

	public bool IsEquip { get; set; }

	public int Role { get; set; }

	public int Level { get; set; }

	public bool IsBreach { get; set; }

	public int MonsterId { get; set; }

	public List<PhantomSortStruct> MainPropMap { get; set; }

	public List<PhantomSortStruct> SubPropMap { get; set; }

	public bool IsLock { get; set; }

	public bool IsDeprecate { get; set; }

	public int ConfigId { get; set; }

	public int Rarity { get; set; }
}
