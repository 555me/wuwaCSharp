using CSharpScript.Game.Module.VillageInfr;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToVillageInfrMainView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		string textId = (string)data[0];
		if (!FunctionModel.Instance.IsOpen(10150))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(textId);
		}
		else
		{
			UniTaskExtensions.Forget<int?>(VillageInfrController.Instance.OpenVillageInfrMainView());
		}
		Finish();
	}
}
