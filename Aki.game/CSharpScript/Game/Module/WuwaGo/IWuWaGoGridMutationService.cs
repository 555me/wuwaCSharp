using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoGridMutationService
{
	UniTask<IWuWaGoMovableFloorBatchResult> ExecuteMovableFloorBatch(IReadOnlyList<MovableFloorController> controllers, string batchSource);
}
