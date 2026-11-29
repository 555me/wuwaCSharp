using Cysharp.Threading.Tasks;

namespace CSharpScript.Core.Define.TdConfigExtensions;

public delegate OneOf<UniTask<object>, object> TFunction(params object[] args);
