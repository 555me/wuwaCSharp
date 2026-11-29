using System;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;

public class DangoAttributeComponent : ActivityAttributeComponent
{
	public override Type[] Dependencies => new Type[1] { typeof(DangoBrawlDataComponent) };
}
