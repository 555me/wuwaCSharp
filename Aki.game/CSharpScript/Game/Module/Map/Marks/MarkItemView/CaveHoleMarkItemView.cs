using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class CaveHoleMarkItemView : ConfigMarkItemView
{
	public CaveHoleMarkItemView(CaveHoleMarkItem holder)
		: base(holder)
	{
	}

	public override void UpdateIcon()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable markConfig = ((CaveHoleMarkItem)Holder).MarkConfig;
		object obj;
		if (!markConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MapMark valueOrDefault = markConfig.GetValueOrDefault();
			obj = valueOrDefault.UnlockMarkPic;
		}
		string text = (string)obj;
		OnIconPathChanged(text ?? "");
	}

	protected override void OnViewRefresh()
	{
		UpdateIcon();
	}

	public override void OnIconPathChanged(string iconPath)
	{
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		LoadIcon(sprite, iconPath);
		MarkItemChildIconHandle.Update();
		MarkItemChildIconHandle.ApplyModified();
	}

	protected override MarkItemChildIconHandle CreateChildIconHandle(IMarkItemComponentContext markComponentContext)
	{
		return new CaveHoleMarkItemChildIconHandle(markComponentContext);
	}
}
