using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Guide.GroupInfo;

public class OpeningState : StateBase<GuideGroupInfo, EGuideGroupState>
{
	private bool Entered;

	public OpeningState(GuideGroupInfo owner, EGuideGroupState state, StateMachine<GuideGroupInfo, EGuideGroupState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EGuideGroupState? lastState)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		if (!Entered)
		{
			Entered = true;
			if (base.Owner.FinishPromise != null)
			{
				base.Owner.FinishPromise.SetResult();
				base.Owner.FinishPromise = null;
			}
			base.Owner.FinishPromise = new CustomPromise();
			bool ifPreExecute = base.Owner.GetIfPreExecute();
			if (ifPreExecute)
			{
				base.Owner.SwitchState(EGuideGroupState.Executing);
			}
			EventSystem.Instance.Emit(EEventName.GuideGroupOpening, base.Owner.Id, ifPreExecute);
		}
	}

	protected override void OnExit(EGuideGroupState nextState)
	{
		Entered = false;
	}
}
