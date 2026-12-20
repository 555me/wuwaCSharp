using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISkyboxGlobalTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerMode.Distance;
			}
			return (ETriggerMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISkyboxGlobalTrigger GetRootAsISkyboxGlobalTrigger(ByteBuffer _bb)
	{
		return GetRootAsISkyboxGlobalTrigger(_bb, default);
	}

	public static ISkyboxGlobalTrigger GetRootAsISkyboxGlobalTrigger(ByteBuffer _bb, ISkyboxGlobalTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkyboxGlobalTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
