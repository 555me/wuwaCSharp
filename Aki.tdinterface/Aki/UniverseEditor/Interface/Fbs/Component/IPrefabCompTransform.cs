using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPrefabCompTransform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ReferenceActorKey
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPrefabCompTransformItem? Location
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPrefabCompTransformItem).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPrefabCompTransformItem? Rotation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPrefabCompTransformItem).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPrefabCompTransformItem? Scale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPrefabCompTransformItem).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IPrefabCompTransform GetRootAsIPrefabCompTransform(ByteBuffer _bb)
	{
		return GetRootAsIPrefabCompTransform(_bb, default);
	}

	public static IPrefabCompTransform GetRootAsIPrefabCompTransform(ByteBuffer _bb, IPrefabCompTransform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPrefabCompTransform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
