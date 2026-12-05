using Aki.Protocol;

namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IMarkShowState
{
	int Id { get; set; }

	bool NeedFocus { get; set; }

	MapMarkShowFlag ShowFlag { get; set; }
}
