using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.UnitTest;

[UnitTest]
public class UniTaskTest : UnitTestBase
{
	public override string Name => "UniTaskTest";

	public override UniTask<bool> Run(params object[] args)
	{
		throw new NotImplementedException();
	}
}
