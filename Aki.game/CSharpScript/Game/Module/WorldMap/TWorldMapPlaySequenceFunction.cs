using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.WorldMap;

public delegate UniTask TWorldMapPlaySequenceFunction(string sequenceName, bool blockClick);
