using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IDeployConfigT
{
	public bool IsShowDeploySettings { get; set; }

	public bool IsEnableInputDeployFolder { get; set; }

	public List<Record_Int_IEntityDeployConfigT> DefaultEntityDeployConfigByLevelId { get; set; }

	public bool IsUseEntityDeployFolder { get; set; }

	public List<Record_Int_IActorDeployConfigT> DefaultActorDeployConfigByLevelId { get; set; }

	public bool IsUseActorDeployFolder { get; set; }

	public bool IsUsePackId { get; set; }

	public List<Record_Int_IntT> DefaultEntityPackIdByLevelId { get; set; }

	public List<IComponentFieldModificationT> PostProcessComponents { get; set; }

	public IDeployConfigT()
	{
		IsShowDeploySettings = false;
		IsEnableInputDeployFolder = false;
		DefaultEntityDeployConfigByLevelId = null;
		IsUseEntityDeployFolder = false;
		DefaultActorDeployConfigByLevelId = null;
		IsUseActorDeployFolder = false;
		IsUsePackId = false;
		DefaultEntityPackIdByLevelId = null;
		PostProcessComponents = null;
	}
}
