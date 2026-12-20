using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2CloseCameraAfterFinishActions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETakePhoto2SuccessCameraBehavior Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETakePhoto2SuccessCameraBehavior.KeepOpen;
			}
			return (ETakePhoto2SuccessCameraBehavior)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITakePhoto2CloseCameraAfterFinishActions GetRootAsITakePhoto2CloseCameraAfterFinishActions(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2CloseCameraAfterFinishActions(_bb, default);
	}

	public static ITakePhoto2CloseCameraAfterFinishActions GetRootAsITakePhoto2CloseCameraAfterFinishActions(ByteBuffer _bb, ITakePhoto2CloseCameraAfterFinishActions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2CloseCameraAfterFinishActions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
