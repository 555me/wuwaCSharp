using System;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Manager;
using Cysharp.Threading.Tasks;

[UnitTest]
public class ModelAndControllerTest : UnitTestBase
{
	[Model(0)]
	public class ModelTest : ModelBase
	{
		private static ModelTest? _Instance;

		public string Content { get; set; } = "ModelTest";

		public static ModelTest Instance => _Instance;

		protected override bool OnInit()
		{
			UnitTestSystem.Info("执行ModelTest的Init", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnClear()
		{
			UnitTestSystem.Info("执行ModelTest的Clear", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		public static ModelTest GetOrCreateInstance()
		{
			if (_Instance == null)
			{
				CreateInstance();
			}
			return _Instance;
		}

		public static bool CreateInstance()
		{
			if (_Instance != null)
			{
				return true;
			}
			_Instance = new ModelTest();
			return true;
		}

		public static void CreateStaticDefaultValue()
		{
		}

		public static void ResetStaticDefaultValue()
		{
			_Instance = null;
		}

		static ModelTest()
		{
			StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
		}
	}

	[Controller(0)]
	public class ControllerTest : ControllerBase
	{
		private static ControllerTest? _Instance;

		public static ControllerTest Instance => _Instance;

		protected override bool OnInit()
		{
			UnitTestSystem.Info("执行ControllerTest的Init", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnClear()
		{
			UnitTestSystem.Info("执行ControllerTest的Clear", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		public void TestFunc()
		{
			Log.Instance.Info((ELogModule)86, (ELogAuthor)3, "调用TestFunc", default(ReadOnlySpan<(string, object)>));
		}

		public static ControllerTest GetOrCreateInstance()
		{
			if (_Instance == null)
			{
				CreateInstance();
			}
			return _Instance;
		}

		public static bool CreateInstance()
		{
			if (_Instance != null)
			{
				return true;
			}
			_Instance = new ControllerTest();
			return true;
		}

		public static void CreateStaticDefaultValue()
		{
		}

		public static void ResetStaticDefaultValue()
		{
			_Instance = null;
		}

		static ControllerTest()
		{
			StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
		}
	}

	public override string Name => "ModelAndControllerTest";

	public override UniTask<bool> Run(params object[] args)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelManagerBase)ModelManager.Instance).CreateInstance())
		{
			return UniTask.FromResult<bool>(false);
		}
		if (!((ControllerManagerBase)ControllerManager.Instance).CreateInstance())
		{
			return UniTask.FromResult<bool>(false);
		}
		if (!((ModelManagerBase)ModelManager.Instance).Init())
		{
			return UniTask.FromResult<bool>(false);
		}
		if (!((ControllerManagerBase)ControllerManager.Instance).Init())
		{
			return UniTask.FromResult<bool>(false);
		}
		Log.Instance.Info((ELogModule)86, (ELogAuthor)3, ModelTest.Instance.Content, default(ReadOnlySpan<(string, object)>));
		ControllerTest.Instance.TestFunc();
		if (!((ModelManagerBase)ModelManager.Instance).Clear())
		{
			return UniTask.FromResult<bool>(false);
		}
		((ControllerManagerBase)ControllerManager.Instance).Clear();
		return UniTask.FromResult<bool>(true);
	}
}
