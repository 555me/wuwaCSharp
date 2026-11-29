using UnrealEngine;

public class VisionNameText
{
	private readonly UUIText? TextComponent;

	public VisionNameText(UUIText textComponent)
	{
		TextComponent = textComponent;
	}

	public void Update(PhantomDataBase data)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		string monsterName = data.GetMonsterName();
		LguiUtil.Instance.SetLocalTextNew(TextComponent, monsterName);
		((UUIItem)TextComponent).SetColor(FColor.FromHex(data.GetNameColor()));
	}
}
