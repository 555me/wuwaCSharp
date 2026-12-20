using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderSpecifiedRangeComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TRenderSpecifiedRangeConfig RenderConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRenderSpecifiedRangeConfig.NONE;
			}
			return (TRenderSpecifiedRangeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRenderSpecifiedRangeComponent GetRootAsIRenderSpecifiedRangeComponent(ByteBuffer _bb)
	{
		return GetRootAsIRenderSpecifiedRangeComponent(_bb, default);
	}

	public static IRenderSpecifiedRangeComponent GetRootAsIRenderSpecifiedRangeComponent(ByteBuffer _bb, IRenderSpecifiedRangeComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderSpecifiedRangeComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RenderConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRenderBeforeYourEyesSceneReveal RenderConfigAsIRenderBeforeYourEyesSceneReveal()
	{
		return this.RenderConfig<IRenderBeforeYourEyesSceneReveal>().Value;
	}

	public IRenderBookPage RenderConfigAsIRenderBookPage()
	{
		return this.RenderConfig<IRenderBookPage>().Value;
	}

	public IRenderFlowerBridge RenderConfigAsIRenderFlowerBridge()
	{
		return this.RenderConfig<IRenderFlowerBridge>().Value;
	}

	public IRenderFogBarrier RenderConfigAsIRenderFogBarrier()
	{
		return this.RenderConfig<IRenderFogBarrier>().Value;
	}

	public IRenderQuantumFollowShooter RenderConfigAsIRenderQuantumFollowShooter()
	{
		return this.RenderConfig<IRenderQuantumFollowShooter>().Value;
	}
}
