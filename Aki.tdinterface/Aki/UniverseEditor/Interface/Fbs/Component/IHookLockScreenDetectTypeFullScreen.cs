using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookLockScreenDetectTypeFullScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHookLockScreenDetectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHookLockScreenDetectType.CentralEllipse;
			}
			return (EHookLockScreenDetectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IHookLockScreenDetectTypeFullScreen GetRootAsIHookLockScreenDetectTypeFullScreen(ByteBuffer _bb)
	{
		return GetRootAsIHookLockScreenDetectTypeFullScreen(_bb, default);
	}

	public static IHookLockScreenDetectTypeFullScreen GetRootAsIHookLockScreenDetectTypeFullScreen(ByteBuffer _bb, IHookLockScreenDetectTypeFullScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookLockScreenDetectTypeFullScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
