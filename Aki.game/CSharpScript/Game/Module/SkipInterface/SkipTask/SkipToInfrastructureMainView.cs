using CSharpScript.Game.Module.Infrastructure;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToInfrastructureMainView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<int?>(InfrastructureController.Instance.OpenInfrastructureMainView());
		Finish();
	}
}
