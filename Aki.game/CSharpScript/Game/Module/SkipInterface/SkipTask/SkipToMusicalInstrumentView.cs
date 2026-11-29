using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.MusicalInstrument;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipToMusicalInstrumentView : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int num = Convert.ToInt32(data[0]);
		Finish();
		UniTaskExtensions.Forget(MusicalInstrumentController.Instance.Enter(new MusicalInstrumentEnterParam
		{
			Type = (EInstrumentType)num
		}));
	}
}
