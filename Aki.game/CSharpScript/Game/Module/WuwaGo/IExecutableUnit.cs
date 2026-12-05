using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IExecutableUnit
{
	bool IsExecute { get; }

	int Id { get; }

	Enum Type { get; }

	UniTask ExecuteAction();

	void OnTick(float delta);
}
