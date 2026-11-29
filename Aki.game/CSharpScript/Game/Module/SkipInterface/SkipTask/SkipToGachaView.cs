using CSharpScript.Game.Module.Functional;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToGachaView : SkipToMoonChasingBase
{
	protected override void OnRun(params object?[] data)
	{
		FunctionController.Instance.OpenFunctionRelateView(EFunctionType.Gacha);
	}
}
