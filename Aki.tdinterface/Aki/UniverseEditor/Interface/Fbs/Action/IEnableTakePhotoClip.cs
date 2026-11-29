using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableTakePhotoClip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Enable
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableTakePhotoClip GetRootAsIEnableTakePhotoClip(ByteBuffer _bb)
	{
		return GetRootAsIEnableTakePhotoClip(_bb, default);
	}

	public static IEnableTakePhotoClip GetRootAsIEnableTakePhotoClip(ByteBuffer _bb, IEnableTakePhotoClip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableTakePhotoClip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableTakePhotoClip> CreateIEnableTakePhotoClip(FlatBufferBuilder builder, bool Enable = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEnable(builder, Enable);
		return EndIEnableTakePhotoClip(builder);
	}

	public static void StartIEnableTakePhotoClip(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(0, enable, false);
	}

	public static Offset<IEnableTakePhotoClip> EndIEnableTakePhotoClip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableTakePhotoClip>(builder.EndTable());
	}

	public IEnableTakePhotoClipT UnPack()
	{
		IEnableTakePhotoClipT enableTakePhotoClipT = new IEnableTakePhotoClipT();
		UnPackTo(enableTakePhotoClipT);
		return enableTakePhotoClipT;
	}

	public void UnPackTo(IEnableTakePhotoClipT _o)
	{
		_o.Enable = Enable;
	}

	public static Offset<IEnableTakePhotoClip> Pack(FlatBufferBuilder builder, IEnableTakePhotoClipT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableTakePhotoClip(builder, _o.Enable);
	}
}
