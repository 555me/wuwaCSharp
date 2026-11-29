using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicEntityMatchT
{
	public IEntityCategoryT Category { get; set; }

	public EEntityCategory CategoryType { get; set; }

	public List<int> EntityIds { get; set; }

	public IEntityStateT State { get; set; }

	public List<EEntityPropertyType> HasProperty { get; set; }

	public List<EEntityPropertyType> NoProperty { get; set; }

	public byte NullMask { get; set; }

	public IDynamicEntityMatchT()
	{
		Category = null;
		CategoryType = EEntityCategory.MonsterMatchType;
		EntityIds = null;
		State = null;
		HasProperty = null;
		NoProperty = null;
		NullMask = 0;
	}
}
