using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillLine : UiPanelBase
{
	public int? StartPosId;

	public int? EndPosId;

	private UUIItem? InactiveNode;

	private UUIItem? ActiveNode;

	private UUIItem? ActiveEffect;

	public RoleSkillLine(int startNodeId, int endNodeId, string color, UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		InactiveNode = uiItem.GetAttachUIChild(0);
		ActiveNode = uiItem.GetAttachUIChild(1);
		ActiveEffect = uiItem.GetAttachUIChild(2);
		StartPosId = startNodeId;
		EndPosId = endNodeId;
		SetColor(color);
	}

	public void SetColor(string color)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveEffect != null)
		{
			ActiveEffect.SetColor(FColor.FromHex(color));
		}
		if (ActiveNode != null)
		{
			ActiveNode.SetColor(FColor.FromHex(color));
		}
	}

	public void SetLineActive(ELineState lineState)
	{
		switch (lineState)
		{
		case ELineState.None:
			RootItem.SetUIActive(false);
			ActiveEffect.SetUIActive(false);
			break;
		case ELineState.InActive:
			RootItem.SetUIActive(true);
			InactiveNode.SetUIActive(true);
			ActiveNode.SetUIActive(false);
			ActiveEffect.SetUIActive(false);
			break;
		case ELineState.Active:
			RootItem.SetUIActive(true);
			InactiveNode.SetUIActive(false);
			ActiveNode.SetUIActive(true);
			ActiveEffect.SetUIActive(true);
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		StartPosId = null;
		EndPosId = null;
		InactiveNode = null;
		ActiveNode = null;
		ActiveEffect = null;
	}
}
