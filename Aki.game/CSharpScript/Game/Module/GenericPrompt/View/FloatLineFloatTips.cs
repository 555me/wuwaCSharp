using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class FloatLineFloatTips : GenericPromptFloatTipsBase
{
	private UUIEffectTextAnimation? TextAnimDataComp;

	private ULGUIPlayTweenComponent? TextPlayTweenComp;

	public FloatLineFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		UActorComponent componentByClass = ((UActorComponent)MainText).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		TextAnimDataComp = (UUIEffectTextAnimation?)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)ExtraText).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextPlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		UUIEffectTextAnimation? textAnimDataComp = TextAnimDataComp;
		if (textAnimDataComp != null)
		{
			textAnimDataComp.SetSelectorOffset(1f);
		}
		if (TextPlayTweenComp != null)
		{
			double num = 0.5 * TickDuration;
			double num2 = (((double)TextPlayTweenComp.GetPlayTween().duration > num) ? num : ((double)TextPlayTweenComp.GetPlayTween().duration));
			TextPlayTweenComp.GetPlayTween().duration = (float)num2;
			ULGUIPlayTweenComponent? textPlayTweenComp = TextPlayTweenComp;
			if (textPlayTweenComp != null)
			{
				textPlayTweenComp.Play();
			}
		}
	}
}
