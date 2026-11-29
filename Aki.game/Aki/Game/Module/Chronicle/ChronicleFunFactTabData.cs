using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Chronicle;

public class ChronicleFunFactTabData
{
	public WanderingTrailsContent Content;

	public List<WanderingTrailsContent> ChildContents = new List<WanderingTrailsContent>();

	public EUiTabViewName TabViewName;
}
