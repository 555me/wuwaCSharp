using Cysharp.Threading.Tasks;

[UnitTest]
public class LogTest : UnitTestBase
{
	public class Person
	{
		public string Name { get; set; }

		public int Age { get; set; }

		public override string ToString()
		{
			return $"Name: {Name}, Age: {Age}";
		}
	}

	public override string Name => "LogTest";

	public override UniTask<bool> Run(params object[] args)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Person item = new Person
		{
			Name = "John",
			Age = 20
		};
		Debug("这是Debug的Log", ("Person", (object)item));
		Info("这是Info的Log", ("参数1", (object)1));
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("参数1", 1);
		buffer[1] = ("参数2", "abc");
		Warn("这是Warn的Log", buffer);
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("参数1", 1);
		buffer2[1] = ("参数2", "abc");
		buffer2[2] = ("参数3", 0.1f);
		Error("这是Error的Log", buffer2);
		return UniTask.FromResult<bool>(true);
	}
}
