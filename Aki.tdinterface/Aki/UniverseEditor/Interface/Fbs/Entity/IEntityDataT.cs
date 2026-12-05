using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityDataT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public string Name { get; set; }

	public string BlueprintType { get; set; }

	public TComponentsDataT ComponentsData { get; set; }

	public int Id { get; set; }

	public bool InSleep { get; set; }

	public bool IsHidden { get; set; }

	public bool IsClientHidden { get; set; }

	public bool IsAlwaysLoad { get; set; }

	public bool IsClientAlwaysLoad { get; set; }

	public bool IsDeprecated { get; set; }

	public int _PrevTemplateId { get; set; }

	public ITransformT Transform { get; set; }

	public bool IsScaleEnabled { get; set; }

	public int AreaId { get; set; }

	public ushort NullMask { get; set; }

	public IEntityDataT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Name = null;
		BlueprintType = null;
		ComponentsData = null;
		Id = 0;
		InSleep = false;
		IsHidden = false;
		IsClientHidden = false;
		IsAlwaysLoad = false;
		IsClientAlwaysLoad = false;
		IsDeprecated = false;
		_PrevTemplateId = 0;
		Transform = null;
		IsScaleEnabled = false;
		AreaId = 0;
		NullMask = 0;
	}
}
