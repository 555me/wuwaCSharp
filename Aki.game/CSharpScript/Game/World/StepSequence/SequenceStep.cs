using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.World.StepSequence;

public delegate UniTask SequenceStep(SequenceContext ctx);
