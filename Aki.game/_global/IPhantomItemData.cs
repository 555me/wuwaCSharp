using System.Collections.Generic;

public interface IPhantomItemData
{
	bool IsPhantomData { get; set; }

	int Id { get; set; }

	int Quality { get; set; }

	bool IsEquip { get; set; }

	int Role { get; set; }

	int Level { get; set; }

	bool IsBreach { get; set; }

	int MonsterId { get; set; }

	List<PhantomSortStruct> MainPropMap { get; set; }

	List<PhantomSortStruct> SubPropMap { get; set; }

	bool IsLock { get; set; }

	bool IsDeprecate { get; set; }

	int ConfigId { get; set; }

	int Rarity { get; set; }
}
