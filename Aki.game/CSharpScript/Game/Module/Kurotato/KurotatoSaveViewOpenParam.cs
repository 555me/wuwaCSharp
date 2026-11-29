using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoSaveViewOpenParam : IKurotatoSaveViewOpenParam
{
	public List<KurotatoInstInfo> InstInfos { get; set; }

	public int DefaultIndex { get; set; }
}
