using CSharpScript.Game.Module.PhoneMessage.View;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattlePhoneMessageButton : BattleEntranceButton, IPhoneMessageButtonImplement
{
	private enum EChildType
	{
		Button,
		RedDotItem,
		SpriteEnterIcon,
		TexPhoneBlue,
		PanelPrefabHead,
		TexIconHead,
		BubbleItem,
		NiagaraItem
	}

	private PhoneMessageButtonHelper? Helper;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUISprite)));
		ComponentRegisterInfos.Add((3, typeof(UUITexture)));
		ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		ComponentRegisterInfos.Add((5, typeof(UUITexture)));
		ComponentRegisterInfos.Add((6, typeof(UUIItem)));
		ComponentRegisterInfos.Add((7, typeof(UUINiagara)));
	}

	protected override void OnStart()
	{
		base.OnStart();
		Helper = new PhoneMessageButtonHelper(RootItem, RootActor, GetItem(1), GetSprite(2), GetItem(4), GetTexture(5), GetItem(6), GetUiNiagara(7), (string path, UUITexture texture) =>
		{
			SetTextureByPath(path, texture);
		});
		Helper.Init();
	}

	protected override void OnShowBattleChildView()
	{
		base.OnShowBattleChildView();
		Helper?.OnShowBattleChildView();
	}

	protected override void OnHideBattleChildView()
	{
		base.OnHideBattleChildView();
		Helper?.OnHideBattleChildView();
	}

	public override void Reset()
	{
		base.Reset();
		Helper?.Clear();
	}

	public void CheckAndPlayPhoneSequence()
	{
		Helper?.CheckAndPlayPhoneSequence();
	}

	public void PopShowHeadIcon()
	{
		Helper?.PopShowHeadIcon();
	}

	public void HideHeadIcon()
	{
		Helper?.HideHeadIcon();
	}
}
