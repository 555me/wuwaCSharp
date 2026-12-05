using System;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using UnrealEngine;

[UnitTest]
public class EventTest : UnitTestBase
{
	public override string Name => "EventTest";

	public override UniTask<bool> Run(params object[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<bool>(true);
	}

	private void OnEvent1(EAddEntityType addType, EntityHandle handle, AActor actor)
	{
		Info("[测试用例] OnEvent1", default(ReadOnlySpan<(string, object)>));
	}

	private void OnEvent2(int p1)
	{
		Info("OnEvent2", ("P1", (object)p1));
	}

	private void OnEvent3(int p1, string p2)
	{
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("P1", p1);
		buffer[1] = ("P2", p2);
		Info(" OnEvent3", buffer);
	}

	private void OnEvent4(int p1, string p2, float p3)
	{
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("P1", p1);
		buffer[1] = ("P2", p2);
		buffer[2] = ("P3", p3);
		Info("OnEvent4", buffer);
	}

	private void OnEvent5(int p1, string p2, float p3, DateTime p4)
	{
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("P1", p1);
		buffer[1] = ("P2", p2);
		buffer[2] = ("P3", p3);
		buffer[3] = ("P4", p4);
		Info("OnEvent5", buffer);
	}

	private void OnEvent6(int p1, string p2, float p3, DateTime p4, bool p5)
	{
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("P1", p1);
		buffer[1] = ("P2", p2);
		buffer[2] = ("P3", p3);
		buffer[3] = ("P4", p4);
		buffer[4] = ("P5", p5);
		Info("OnEvent5", buffer);
	}
}
