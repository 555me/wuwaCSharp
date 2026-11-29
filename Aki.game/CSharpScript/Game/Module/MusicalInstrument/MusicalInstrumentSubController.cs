using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.MusicalInstrument;

public abstract class MusicalInstrumentSubController
{
	public new abstract EInstrumentType GetType();

	public abstract UniTask<bool> OnEnter(MusicalInstrumentEnterParam param);

	public abstract UniTask<bool> OnExit(MusicalInstrumentExitParam param);

	public virtual void CancelEnter()
	{
	}

	protected MusicalInstrumentSubModel? GetSubModel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return MusicalInstrumentModel.Instance.GetSubModel(GetType());
	}

	public virtual void OnQteCompleted()
	{
	}
}
