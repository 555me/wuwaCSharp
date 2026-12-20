using System;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

internal sealed class ChronicleQuestTag(UUIItem root, UUISprite background, UUIText name)
{
	private readonly UiImageSettingModule ImageLoader = new UiImageSettingModule();

	private readonly float NormalWidth = ((UUIItem)background).GetWidth();

	private readonly float NormalHeight = ((UUIItem)background).GetHeight();

	private int? TagId;

	public void Refresh(WanderingTrailsBGroup group)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Nullable branchGroupTag = ChronicleConfig.Instance.GetBranchGroupTag(group);
		int num;
		if (!branchGroupTag.HasValue)
		{
			num = 0;
		}
		else
		{
			QuestTag valueOrDefault = branchGroupTag.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		int tagId = num;
		if (TagId == tagId)
		{
			return;
		}
		Clear();
		TagId = tagId;
		if (!branchGroupTag.HasValue)
		{
			return;
		}
		QuestTag tag = branchGroupTag.GetValueOrDefault();
		name.SetText(string.Empty, true);
		((UUIItem)background).SetWidth(NormalWidth);
		((UUIItem)background).SetHeight(NormalHeight);
		((UUIItem)background).SetUIActive(false);
		ImageLoader.SetSpriteByPathAsync(tag.BgSpritePath, background, tag.UseOriginalSize, (bool success) =>
		{
			if (TagId == tagId)
			{
				((UUIItem)background).SetUIActive(success);
				if (success && tag.UseOriginalSize)
				{
					ShowText();
				}
			}
		});
		if (!tag.UseOriginalSize)
		{
			ShowText();
		}
		void ShowText()
		{
			LguiUtil.Instance.SetLocalTextNew(name, tag.Text);
			((UUIItem)name).SetUIActive(true);
			root.SetUIActive(true);
		}
	}

	public void Clear()
	{
		TagId = null;
		ImageLoader.Clear();
		root.SetUIActive(false);
	}
}
