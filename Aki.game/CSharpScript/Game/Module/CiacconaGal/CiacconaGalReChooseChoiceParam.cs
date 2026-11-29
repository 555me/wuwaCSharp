using System;
using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalReChooseChoiceParam : ICiacconaGalReChooseChoiceParam
{
	public string Text { get; set; }

	public EToggleState TogState
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public string IconResId { get; set; }

	public Action OnClick { get; set; }
}
