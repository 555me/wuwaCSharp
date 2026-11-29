using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;

public class ActivityEntityComposition : IActivityEntityComposition
{
	public List<Type> Components { get; set; } = new List<Type>();
}
