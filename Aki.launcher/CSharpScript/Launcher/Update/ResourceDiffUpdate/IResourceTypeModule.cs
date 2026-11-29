using System.Collections.Generic;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate;

public interface IResourceTypeModule
{
	UniTask<bool> PrepareManifests();

	PackClassification ClassifyPacks(ResourceSelectionContext context, ETier tier = ETier.None, bool forceMax = false);

	long GetLocalSize(IReadOnlyList<string> pakNames);

	void Delete(IReadOnlyList<string> pakNames);
}
