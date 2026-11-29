using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoSaveViewOpenParam
{
	List<KurotatoInstInfo> InstInfos { get; set; }

	int DefaultIndex { get; set; }
}
