using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IRoundStepExecutor
{
	UniTask Execute(ERoundStep step, IReadOnlyList<IExecutableUnit> units, int executionToken);
}
