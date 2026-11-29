using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2SuccessCameraBehaviorBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhoto2SuccessCameraBehaviorBase GetRootAsITakePhoto2SuccessCameraBehaviorBase(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2SuccessCameraBehaviorBase(_bb, default);
	}

	public static ITakePhoto2SuccessCameraBehaviorBase GetRootAsITakePhoto2SuccessCameraBehaviorBase(ByteBuffer _bb, ITakePhoto2SuccessCameraBehaviorBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2SuccessCameraBehaviorBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2SuccessCameraBehaviorBase> CreateITakePhoto2SuccessCameraBehaviorBase(FlatBufferBuilder builder, ETakePhoto2SuccessCameraBehavior Type = ETakePhoto2SuccessCameraBehavior.KeepOpen)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITakePhoto2SuccessCameraBehaviorBase(builder);
	}

	public static void StartITakePhoto2SuccessCameraBehaviorBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETakePhoto2SuccessCameraBehavior type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITakePhoto2SuccessCameraBehaviorBase> EndITakePhoto2SuccessCameraBehaviorBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2SuccessCameraBehaviorBase>(builder.EndTable());
	}

	public ITakePhoto2SuccessCameraBehaviorBaseT UnPack()
	{
		ITakePhoto2SuccessCameraBehaviorBaseT takePhoto2SuccessCameraBehaviorBaseT = new ITakePhoto2SuccessCameraBehaviorBaseT();
		UnPackTo(takePhoto2SuccessCameraBehaviorBaseT);
		return takePhoto2SuccessCameraBehaviorBaseT;
	}

	public void UnPackTo(ITakePhoto2SuccessCameraBehaviorBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITakePhoto2SuccessCameraBehaviorBase> Pack(FlatBufferBuilder builder, ITakePhoto2SuccessCameraBehaviorBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITakePhoto2SuccessCameraBehaviorBase(builder, _o.Type);
	}
}
