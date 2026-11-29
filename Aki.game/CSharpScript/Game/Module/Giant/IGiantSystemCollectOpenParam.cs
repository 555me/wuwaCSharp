using Aki.Protocol;

namespace CSharpScript.Game.Module.Giant;

public interface IGiantSystemCollectOpenParam
{
	GiantEcoNetType EcoType { get; set; }

	int IncId { get; set; }
}
