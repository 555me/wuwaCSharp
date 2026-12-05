using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster;

public interface IPinballMonsterSkillTabItemData
{
	bool IsSelected { get; set; }

	string Name { get; set; }

	Action<int> OnSelected { get; set; }
}
