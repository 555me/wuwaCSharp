using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster;

public class PinballMonsterSkillTabItemData : IPinballMonsterSkillTabItemData
{
	public bool IsSelected { get; set; }

	public string Name { get; set; }

	public Action<int> OnSelected { get; set; }
}
