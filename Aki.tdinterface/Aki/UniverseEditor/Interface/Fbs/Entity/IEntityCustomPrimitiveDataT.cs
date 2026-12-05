using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityCustomPrimitiveDataT
{
	public int Id { get; set; }

	public List<IEntityCustomPrimitiveData_CustomDataRowT> CustomData { get; set; }

	public IEntityCustomPrimitiveDataT()
	{
		Id = 0;
		CustomData = null;
	}
}
