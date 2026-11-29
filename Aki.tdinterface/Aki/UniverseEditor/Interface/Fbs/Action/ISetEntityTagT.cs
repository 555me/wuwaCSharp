namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetEntityTagT
{
	public int EntityId { get; set; }

	public string GameplayTag { get; set; }

	public ESetEntityTagType SetType { get; set; }

	public float DelayTime { get; set; }

	public bool BeforeHide { get; set; }

	public byte NullMask { get; set; }

	public ISetEntityTagT()
	{
		EntityId = 0;
		GameplayTag = null;
		SetType = ESetEntityTagType.Add;
		DelayTime = 0f;
		BeforeHide = false;
		NullMask = 0;
	}
}
