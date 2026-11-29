using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDamageView : UiViewBase
{
	private class EComponentDefine
	{
		public const int ArtText1 = 0;

		public const int ArtText2 = 1;

		public const int ArtText3 = 2;
	}

	public PhantomArenaBattleDamageView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIArtText))
		};
	}

	protected override void OnStart()
	{
		int? num = OpenParam as int?;
		if (num.HasValue)
		{
			UUIArtText? artText = GetArtText(0);
			if (artText != null)
			{
				artText.SetText(num.Value.ToString());
			}
			UUIArtText? artText2 = GetArtText(1);
			if (artText2 != null)
			{
				artText2.SetText(num.Value.ToString());
			}
			UUIArtText? artText3 = GetArtText(2);
			if (artText3 != null)
			{
				artText3.SetText(num.Value.ToString());
			}
		}
	}
}
