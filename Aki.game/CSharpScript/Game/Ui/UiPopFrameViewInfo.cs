namespace CSharpScript.Game.Ui;

public class UiPopFrameViewInfo(string resourceId, TUiBehaviourPopTypeCtor ctor)
{
	public string ResourceId = resourceId;

	public TUiBehaviourPopTypeCtor Ctor = ctor;
}
