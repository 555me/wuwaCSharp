using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace CSharpScript.UnitTest;

[UnitTest]
public class EntityTest : UnitTestBase
{
	public class Component1 : EntityComponent
	{
		public float B = 0.1f;

		public string C = "abc";

		public string Content => "这是Component1的内容";

		public override bool NeedCreateInternal => true;

		public override bool NeedInitInternal => true;

		public override bool NeedClearInternal => true;

		public override bool NeedStartInternal => true;

		public override bool NeedActivateInternal => true;

		public override bool NeedEndInternal => true;

		public override bool NeedTickInternal => true;

		protected override bool OnCreate(IEntityArgs? args = null)
		{
			UnitTestSystem.Info($"执行Component1的OnCreate 参数:{args.GetP1<int>()}", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnInitData(IEntityArgs? args = null)
		{
			UnitTestSystem.Info($"执行Component1的OnInitData 参数:{args.GetP1<int>()}", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnInit()
		{
			UnitTestSystem.Info("执行Component1的OnInit", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnStart()
		{
			UnitTestSystem.Info("执行Component1的OnStart", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override void OnActivate()
		{
			UnitTestSystem.Info("执行Component1的OnActivate", default(ReadOnlySpan<(string, object)>));
		}

		protected override void OnTick(float delta)
		{
			UnitTestSystem.Info("执行Component1的OnTick", default(ReadOnlySpan<(string, object)>));
		}

		protected override bool OnEnd()
		{
			UnitTestSystem.Info("执行Component1的OnEnd", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnClear()
		{
			UnitTestSystem.Info("执行Component1的OnClear", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		public override bool ClearComponent(EntityComponent componentTemplate)
		{
			if (!((EntityComponent)this).ClearComponent(componentTemplate))
			{
				return false;
			}
			Component1 component = (Component1)(object)componentTemplate;
			B = component.B;
			C = component.C;
			return true;
		}
	}

	public class Component2 : EntityComponent
	{
		public string Content => "这是Component2的内容";

		public override Type[] Dependencies => new Type[1] { typeof(Component1) };

		public override bool NeedCreateInternal => true;

		public override bool NeedInitInternal => true;

		public override bool NeedClearInternal => true;

		public override bool NeedStartInternal => true;

		public override bool NeedActivateInternal => true;

		public override bool NeedEndInternal => true;

		protected override bool OnCreate(IEntityArgs? args = null)
		{
			UnitTestSystem.Info($"执行Component2的OnCreate 参数:{args.GetP1<int>()}", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnInitData(IEntityArgs? args = null)
		{
			UnitTestSystem.Info($"执行Component2的OnInitData 参数:{args.GetP1<int>()}", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnInit()
		{
			UnitTestSystem.Info("执行Component2的OnInit", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnStart()
		{
			UnitTestSystem.Info("执行Component2的OnStart", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override void OnActivate()
		{
			UnitTestSystem.Info("执行Component2的OnActivate", default(ReadOnlySpan<(string, object)>));
		}

		protected override bool OnEnd()
		{
			UnitTestSystem.Info("执行Component2的OnEnd", default(ReadOnlySpan<(string, object)>));
			return true;
		}

		protected override bool OnClear()
		{
			UnitTestSystem.Info("执行Component2的OnClear", default(ReadOnlySpan<(string, object)>));
			return true;
		}
	}

	public class TestEntity : Entity
	{
		private Dictionary<int, string> content = new Dictionary<int, string>();

		public override bool UsePool => true;

		public TestEntity(int id, int index)
			: base(id, index)
		{
		}

		protected override bool OnCreate(IEntityArgs? args = null)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int p = args.GetP1<int>();
			EntityArgs<int> val = new EntityArgs<int>(p);
			((Entity)this).AddComponent<Component1>((int?)1, (IEntityArgs)(object)val);
			((Entity)this).AddComponent<Component2>((int?)null, (IEntityArgs)(object)val);
			return true;
		}
	}

	private readonly Dictionary<int, TestEntity> _Entities = new Dictionary<int, TestEntity>();

	public override string Name => "EntityTest";

	public override UniTask<bool> Run(params object[] args)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		TestEntity testEntity = EntitySystem.Instance.Create<TestEntity>(0, (IEntityArgs)(object)new EntityArgs<int>(10));
		_Entities.Add(++num, testEntity);
		EntitySystem.Instance.InitData((Entity)(object)testEntity, (IEntityArgs)(object)new EntityArgs<int>(10));
		EntitySystem.Instance.Init((Entity)(object)testEntity);
		EntitySystem.Instance.Start((Entity)(object)testEntity);
		EntitySystem.Instance.Activate((Entity)(object)testEntity);
		Component1 component = ((Entity)testEntity).GetComponent<Component1>();
		component.B = 5.2f;
		component.C = "efg";
		Component2 component2 = ((Entity)testEntity).GetComponent<Component2>();
		Info(component.Content, default(ReadOnlySpan<(string, object)>));
		Info(component2.Content, default(ReadOnlySpan<(string, object)>));
		EntitySystem.Instance.Tick(0.1f);
		EntitySystem.Instance.Destroy((Entity)(object)testEntity);
		Info($"Component1的B还原回默认值0.1f  component1.B = {component.B}", default(ReadOnlySpan<(string, object)>));
		Info("Component1的C还原回默认值abc component1.C = " + component.C, default(ReadOnlySpan<(string, object)>));
		return UniTask.FromResult<bool>(true);
	}
}
