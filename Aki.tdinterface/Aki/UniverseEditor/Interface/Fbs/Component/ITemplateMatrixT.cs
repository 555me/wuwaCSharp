using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITemplateMatrixT
{
	public ESpawnConfigType Type { get; set; }

	public IVector2T MatrixSize { get; set; }

	public List<ITemplateMatrixRowT> TemplateMatrix { get; set; }

	public IVectorInfoT EntityInterval { get; set; }

	public bool IsInitHide { get; set; }

	public List<IGroupDestroyListenConfigT> GroupDestroyListenConfigs { get; set; }

	public List<IChildEntityStateControlT> ChildEntityStateControls { get; set; }

	public List<IActionInfoT> OnNonGroupEntityDestroy { get; set; }

	public IChangeTemplateInstanceStateConfigT NonGroupDestroyChangeInstanceStateConfig { get; set; }

	public byte NullMask { get; set; }

	public ITemplateMatrixT()
	{
		Type = ESpawnConfigType.TemplateMatrix;
		MatrixSize = null;
		TemplateMatrix = null;
		EntityInterval = null;
		IsInitHide = false;
		GroupDestroyListenConfigs = null;
		ChildEntityStateControls = null;
		OnNonGroupEntityDestroy = null;
		NonGroupDestroyChangeInstanceStateConfig = null;
		NullMask = 0;
	}
}
