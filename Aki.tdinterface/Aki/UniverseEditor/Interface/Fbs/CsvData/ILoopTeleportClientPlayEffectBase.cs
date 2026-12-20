using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ILoopTeleportClientPlayEffectBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELoopTeleportClientEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELoopTeleportClientEffectType.ScreenEffect;
			}
			return (ELoopTeleportClientEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static ILoopTeleportClientPlayEffectBase GetRootAsILoopTeleportClientPlayEffectBase(ByteBuffer _bb)
	{
		return GetRootAsILoopTeleportClientPlayEffectBase(_bb, default);
	}

	public static ILoopTeleportClientPlayEffectBase GetRootAsILoopTeleportClientPlayEffectBase(ByteBuffer _bb, ILoopTeleportClientPlayEffectBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopTeleportClientPlayEffectBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
