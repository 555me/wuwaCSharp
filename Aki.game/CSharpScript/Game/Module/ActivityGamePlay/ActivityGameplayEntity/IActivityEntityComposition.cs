using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;

public interface IActivityEntityComposition
{
	List<Type> Components { get; set; }
}
