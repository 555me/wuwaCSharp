using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;
using Aki.UniverseEditor.Interface.Fbs.Editor;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityTemplateT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public string Name { get; set; }

	public string BlueprintType { get; set; }

	public TComponentsDataT ComponentsData { get; set; }

	public int Id { get; set; }

	public string BpPath { get; set; }

	public EEntity EntityType { get; set; }

	public IWorldEditorTemplateConfigT WorldEditorTemplateConfig { get; set; }

	public EDevelopmentStatus DevelopmentStatus { get; set; }

	public byte NullMask { get; set; }

	public IEntityTemplateT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Name = null;
		BlueprintType = null;
		ComponentsData = null;
		Id = 0;
		BpPath = null;
		EntityType = EEntity.CharacterEntity;
		WorldEditorTemplateConfig = null;
		DevelopmentStatus = EDevelopmentStatus.Developing;
		NullMask = 0;
	}
}
